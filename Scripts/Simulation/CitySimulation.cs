using System.Collections.Generic;
using UnityEngine;

namespace CityFuture.Simulation
{
	public class CitySimulation : MonoBehaviour
	{
		[SerializeField]
		private SimulationSettings settings = new SimulationSettings();

		private float tickAccumulator;
		private SimulationTime time;
		private readonly List<ISimulationSystem> systems = new List<ISimulationSystem>();

		public int Population => populationSystem.Population;
		public int JobsAvailable => populationSystem.JobsAvailable;
		public int HousingCapacity { get; set; } = 500;
		public int RoadCapacity { get; set; } = 200;
		public int CityDesirability { get; set; } = 65;
		public float CityServicesCost { get; set; } = 50f;

		public EconomySystem Economy => economySystem;
		public ZoningSystem Zoning => zoningSystem;
		public TransportSystem Transport => transportSystem;

		private EconomySystem economySystem;
		private PopulationSystem populationSystem;
		private ZoningSystem zoningSystem;
		private TransportSystem transportSystem;

		private void Awake()
		{
			economySystem = new EconomySystem();
			populationSystem = new PopulationSystem();
			zoningSystem = new ZoningSystem();
			transportSystem = new TransportSystem();

			RegisterSystem(economySystem);
			RegisterSystem(populationSystem);
			RegisterSystem(zoningSystem);
			RegisterSystem(transportSystem);
		}

		private void Update()
		{
			if (settings == null || settings.ticksPerSecond <= 0f)
			{
				return;
			}

			tickAccumulator += Time.deltaTime;
			float tickInterval = 1f / settings.ticksPerSecond;

			while (tickAccumulator >= tickInterval)
			{
				tickAccumulator -= tickInterval;
				RunTick();
			}
		}

		private void RunTick()
		{
			time.AdvanceMinutes(settings.minutesPerTick);
			for (int i = 0; i < systems.Count; i++)
			{
				systems[i].Tick(time);
			}
		}

		private void RegisterSystem(ISimulationSystem system)
		{
			system.Initialize(this);
			systems.Add(system);
		}
	}
}
