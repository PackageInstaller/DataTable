namespace ApolloUpdate
{
	public class SgameDolphinSpeedCounter
	{
		private string mTimeInterval = "null";

		private DateTime mLastTime;

		private ulong mLastSize;

		private long mTotalSpeed;

		private double mCalcNum;

		public double GetDownloadSpeed(ulong nowSize)
		{
			if (nowSize == mLastSize || mLastSize == 0L)
			{
				mLastTime = getCurrentTime();
				mLastSize = nowSize;
				return 0.0;
			}
			ulong num = nowSize - mLastSize;
			DateTime currentTime = getCurrentTime();
			TimeSpan timeSpan = currentTime - mLastTime;
			mLastTime = currentTime;
			mLastSize = nowSize;
			mTimeInterval = timeSpan.TotalMilliseconds.ToString();
			double num2 = (double)num * 1000.0 / (1024.0 * timeSpan.TotalMilliseconds);
			mTotalSpeed += (long)num2;
			mCalcNum++;
			return num2;
		}

		public string GetTimeInterval()
		{
			return mTimeInterval;
		}

		public double GetAverageSpeed()
		{
			if (mCalcNum != 0.0)
			{
				return (double)mTotalSpeed / mCalcNum;
			}
			return 0.0;
		}

		public void ResetSpeedCounter()
		{
			mLastSize = 0uL;
			mTotalSpeed = 0L;
			mCalcNum = 0.0;
		}

		private DateTime getCurrentTime()
		{
			return DateTime.Now;
		}
	}
}
