using UnityEngine;

namespace CityFuture.Simulation
{
	public class PopulationSystem : SimulationSystem
	{
		public int Population { get; private set; } = 100;
		public int JobsAvailable { get; set; } = 120;

		public override void Tick(SimulationTime time)
		{
			int housingCapacity = Simulation.HousingCapacity;
			int desirability = Mathf.Clamp(Simulation.CityDesirability, 0, 100);
			int growth = Mathf.RoundToInt((desirability / 100f) * 5f);

			Population = Mathf.Clamp(Population + growth, 0, housingCapacity);
		}
	}
}
