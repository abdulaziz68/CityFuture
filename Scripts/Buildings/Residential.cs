using UnityEngine;
using CityFuture.Buildings.Enums;
using CityFuture.Buildings.Helpers;

namespace CityFuture.Buildings{
	public class Residential : Building
	{
		private ResidentialType residential_type;
		private ResidentialSize residential_size;
		private ResidentialVariation residential_variation;
		private int kids, elders, adults;

		// Add building Component to the gameObject
		public static Residential CreateComponent (GameObject where,
		                                           ResidentialType parameter1,
		                                           ResidentialSize parameter2,
		                                           ResidentialVariation parameter3)
		{
			Residential myC = where.AddComponent<Residential>();
			myC.residential_type = parameter1;
			myC.residential_size = parameter2;
			myC.residential_variation = parameter3;

			return myC;
		}

		#region implemented abstract members of Building
		public override int buildingUpgrade()
		{
			int population = kids + elders + adults;
			int progress = Mathf.Clamp(population / 2, 1, 5);
			ApplyUpgradeProgress(progress, 10);
			return getLevel();
		}

		public override int calculateLevel ()
		{
			return getLevel();
		}

		#endregion
	}
}
