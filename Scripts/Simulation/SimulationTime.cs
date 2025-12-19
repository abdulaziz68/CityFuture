using System;

namespace CityFuture.Simulation
{
	[Serializable]
	public struct SimulationTime
	{
		public int Day;
		public int Hour;
		public int Minute;

		public SimulationTime(int day, int hour, int minute)
		{
			Day = day;
			Hour = hour;
			Minute = minute;
		}

		public void AdvanceMinutes(int minutesToAdvance)
		{
			Minute += minutesToAdvance;
			while (Minute >= 60)
			{
				Minute -= 60;
				Hour += 1;
			}

			while (Hour >= 24)
			{
				Hour -= 24;
				Day += 1;
			}
		}

		public override string ToString()
		{
			return $"Day {Day} {Hour:00}:{Minute:00}";
		}
	}
}
