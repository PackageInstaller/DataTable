namespace FrameSync.Utils
{
	public static class FPSUtils
	{
		public class FPSStatInfo
		{
			public string tag;

			public long beginTime;

			internal uint beginFrame;

			public long timeLength;

			public uint frameCount;
		}

		private static uint m_frameIndex = 0u;

		private static Stack<FPSStatInfo> m_stack = new Stack<FPSStatInfo>();

		private static List<FPSStatInfo> m_listResult = new List<FPSStatInfo>();

		public static void Begin(string tag)
		{
			FPSStatInfo fPSStatInfo = new FPSStatInfo();
			fPSStatInfo.tag = tag;
			fPSStatInfo.beginFrame = m_frameIndex;
			fPSStatInfo.beginTime = DateTime.Now.Ticks;
			m_stack.Push(fPSStatInfo);
		}

		public static void End()
		{
			if (m_stack.Count > 0)
			{
				FPSStatInfo fPSStatInfo = m_stack.Pop();
				fPSStatInfo.timeLength = DateTime.Now.Ticks - fPSStatInfo.beginTime;
				fPSStatInfo.frameCount = m_frameIndex - fPSStatInfo.beginFrame;
				m_listResult.Add(fPSStatInfo);
			}
			else
			{
				Debuger.LogError("Begin与End没有成对调用！");
			}
		}

		public static void Update()
		{
			m_frameIndex++;
		}

		public static float GetAverageFPS(string tag)
		{
			long num = 0L;
			uint num2 = 0u;
			for (int i = 0; i < m_listResult.Count; i++)
			{
				FPSStatInfo fPSStatInfo = m_listResult[i];
				if (fPSStatInfo.tag == tag)
				{
					num += fPSStatInfo.timeLength;
					num += fPSStatInfo.frameCount;
				}
			}
			return (float)((double)num2 / TimeUtils.GetSecondsFromTicks(num));
		}

		public static FPSStatInfo[] GetFPSStatInfos()
		{
			return m_listResult.ToArray();
		}

		public static string GetDumpString(bool cluster = false)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (cluster)
			{
				Dictionary<string, long[]> dictionary = new Dictionary<string, long[]>();
				for (int i = 0; i < m_listResult.Count; i++)
				{
					FPSStatInfo fPSStatInfo = m_listResult[i];
					long[] value = null;
					if (!dictionary.TryGetValue(fPSStatInfo.tag, out value))
					{
						value = new long[2];
						dictionary.Add(fPSStatInfo.tag, value);
					}
					value[0] += fPSStatInfo.timeLength;
					value[1] += fPSStatInfo.frameCount;
				}
				stringBuilder.AppendFormat("{0,2}. {1,5} {2}\n", "#", "FPS", "Tag");
				int num = 0;
				foreach (KeyValuePair<string, long[]> item in dictionary)
				{
					string key = item.Key;
					float num2 = (float)((double)item.Value[1] / TimeUtils.GetSecondsFromTicks(item.Value[0]));
					stringBuilder.AppendFormat("{0,2}. {1,5} {2}\n", num, num2, key);
					num++;
				}
				stringBuilder.AppendFormat("-----------------------------\n");
			}
			else
			{
				stringBuilder.AppendFormat("{0,2}. {1,5} {2}\n", "#", "FPS", "Tag");
				for (int j = 0; j < m_listResult.Count; j++)
				{
					FPSStatInfo fPSStatInfo2 = m_listResult[j];
					float num3 = (float)((double)fPSStatInfo2.frameCount / TimeUtils.GetSecondsFromTicks(fPSStatInfo2.timeLength));
					stringBuilder.AppendFormat("{0,2}. {1,5} {2}\n", j, num3, fPSStatInfo2.tag);
				}
				stringBuilder.AppendFormat("-----------------------------\n");
			}
			return stringBuilder.ToString();
		}
	}
}
