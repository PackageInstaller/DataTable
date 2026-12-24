namespace ApolloUpdate
{
	public class ApolloUpdateSpeedCounter
	{
		private uint currentSize;

		private uint lastCurrentSize;

		private LinkedList<uint> mSpeedCountList = new LinkedList<uint>();

		private uint speed;

		private bool doTimer;

		public float timer = 1f;

		public void StartSpeedCounter()
		{
			doTimer = true;
			mSpeedCountList.Clear();
			lastCurrentSize = 0u;
			timer = 0f;
			speed = 0u;
		}

		public void StopSpeedCounter()
		{
			doTimer = false;
			mSpeedCountList.Clear();
			lastCurrentSize = 0u;
			timer = 0f;
			speed = 0u;
		}

		public void SetSize(uint size)
		{
			currentSize = size;
		}

		public void SpeedCounter()
		{
			if (!doTimer)
			{
				return;
			}
			timer -= Time.deltaTime;
			if (timer <= 0f)
			{
				timer = 1f;
				uint value = currentSize - lastCurrentSize;
				lastCurrentSize = currentSize;
				if (mSpeedCountList.Count >= 5)
				{
					mSpeedCountList.RemoveFirst();
					mSpeedCountList.AddLast(value);
				}
				else
				{
					mSpeedCountList.AddLast(value);
				}
				speed = value;
			}
		}

		public uint GetSpeed()
		{
			uint num = 1u;
			uint num2 = 0u;
			ulong num3 = 0uL;
			foreach (uint mSpeedCount in mSpeedCountList)
			{
				num3 += mSpeedCount * num * num;
				num2 += num * num;
				num++;
			}
			return (uint)(num3 / ((num2 == 0) ? 1 : num2));
		}

		public uint GetCurrentSpeed()
		{
			return speed;
		}
	}
}
