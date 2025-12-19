using UnityEngine;

namespace CityFuture.Simulation
{
	public class TransportSystem : SimulationSystem
	{
		public int CongestionIndex { get; private set; } = 10;

		public override void Tick(SimulationTime time)
		{
			int commuters = Mathf.RoundToInt(Simulation.Population * 0.6f);
			int roadCapacity = Mathf.Max(Simulation.RoadCapacity, 1);
			CongestionIndex = Mathf.Clamp((commuters * 100) / roadCapacity, 0, 100);
		}
	}
}
