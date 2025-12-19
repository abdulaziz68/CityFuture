using System;
using UnityEngine;

namespace CityFuture.Simulation
{
	[Serializable]
	public class SimulationSettings
	{
		[Range(1, 60)]
		public int minutesPerTick = 10;

		[Range(0.1f, 10f)]
		public float ticksPerSecond = 1f;

		public bool enableGlobalTrade = true;
		public bool enableRegionalCommuting = true;
		public bool enableTourism = true;
		public bool enableDisasters = false;
	}
}
