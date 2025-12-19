using UnityEngine;

namespace CityFuture.Simulation
{
	public class ZoningSystem : SimulationSystem
	{
		public int ResidentialDemand { get; private set; } = 50;
		public int CommercialDemand { get; private set; } = 50;
		public int IndustrialDemand { get; private set; } = 50;

		public override void Tick(SimulationTime time)
		{
			int jobGap = Simulation.Population - Simulation.JobsAvailable;
			ResidentialDemand = Mathf.Clamp(ResidentialDemand + (jobGap < 0 ? 2 : -1), 0, 100);
			CommercialDemand = Mathf.Clamp(CommercialDemand + (jobGap > 0 ? 2 : -1), 0, 100);
			IndustrialDemand = Mathf.Clamp(IndustrialDemand + (Simulation.Population > 200 ? 1 : -1), 0, 100);
		}
	}
}
