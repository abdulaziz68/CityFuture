using UnityEngine;
using CityFuture.General.Enums;
using CityFuture.Buildings.Enums;

namespace CityFuture.Buildings{
	public abstract class Building : MonoBehaviour
	{
		[SerializeField]
		private int lotSize;
		[SerializeField]
		private DensityType density;
		[SerializeField]
		private int level;
		[SerializeField]
		private int occupants;
		[SerializeField]
		private int happiness;
		[SerializeField]
		private float income, expenses, liquid_earnings, highWage, midWage, lowWage;
		[SerializeField]
		private bool isEnergy, isWater;
		[SerializeField]
		private int to_upgrade; // Amount left to upgrade density

		protected virtual void Awake()
		{
			InitializeDefaults();
		}

		protected void InitializeDefaults()
		{
			lotSize = 0;
			density = DensityType.Low;
			level = 1;
			occupants = 0;
			happiness = 10;
			isEnergy = false;
			isWater = false;
			income = 0;
			expenses = 0;
			liquid_earnings = income - expenses;
			to_upgrade = 10;
		}

		public abstract int buildingUpgrade();
		public abstract int calculateLevel();

		protected bool ApplyUpgradeProgress(int progress, int threshold)
		{
			if (threshold <= 0)
			{
				return false;
			}

			to_upgrade -= Mathf.Max(progress, 0);
			if (to_upgrade > 0)
			{
				return false;
			}

			to_upgrade = threshold;
			if (density == DensityType.Low)
			{
				density = DensityType.Median;
			}
			else if (density == DensityType.Median)
			{
				density = DensityType.High;
			}

			level = Mathf.Max(level + 1, 1);
			return true;
		}

		#region Setter/Getter methods
		public int getTo_upgrade(){
			return this.to_upgrade;
		}
		public void setTo_upgrade(int value){
			this.to_upgrade = value;
		}

		// Get the wages of this building
		public float getWage(SocialStatus wageRank){
			if(wageRank == SocialStatus.LowClass)
				return this.lowWage;
			else if(wageRank == SocialStatus.MiddleClass)
				return this.midWage;
			else
				return this.highWage;
		}

		public void setWage(SocialStatus wageRank, float wage)
		{
			if (wageRank == SocialStatus.LowClass)
			{
				lowWage = wage;
			}
			else if (wageRank == SocialStatus.MiddleClass)
			{
				midWage = wage;
			}
			else
			{
				highWage = wage;
			}
		}

		// get level
		public int getLevel()
		{
			return this.level;
		}

		// set level
		public void setLevel(int level)
		{
			this.level = level;
		}

		public int Occupants
		{
			get => occupants;
			set => occupants = Mathf.Max(0, value);
		}

		public DensityType Density
		{
			get => density;
			set => density = value;
		}
		#endregion
	}
}
