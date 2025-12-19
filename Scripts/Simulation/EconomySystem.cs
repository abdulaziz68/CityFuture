using UnityEngine;

namespace CityFuture.Simulation
{
	public class EconomySystem : SimulationSystem
	{
		public float Treasury { get; private set; } = 10000f;
		public float TaxRate { get; set; } = 0.12f;

		public override void Tick(SimulationTime time)
		{
			float revenue = Simulation.Population * TaxRate * 2f;
			float upkeep = Simulation.CityServicesCost;
			Treasury = Mathf.Max(0f, Treasury + revenue - upkeep);
		}
	}
}
