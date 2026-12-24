namespace YIUIFramework
{
	public class AppTick
	{
		private static readonly AppTick g_inst = new AppTick();

		private int m_lastTick;

		private int m_count;

		public static int Count
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2431))
				{
					return WrappersManagerImpl.GetPatch(2431).__Gen_Wrap_104();
				}
				return g_inst.Get();
			}
		}

		public AppTick()
		{
			m_lastTick = Environment.TickCount;
		}

		public int Get()
		{
			if (WrappersManagerImpl.IsPatched(2432))
			{
				return WrappersManagerImpl.GetPatch(2432).__Gen_Wrap_88(this);
			}
			int tickCount = Environment.TickCount;
			if (tickCount < m_lastTick)
			{
				m_count += int.MaxValue - m_lastTick;
				m_count += tickCount - int.MinValue;
			}
			else
			{
				m_count += tickCount - m_lastTick;
			}
			m_lastTick = tickCount;
			return m_count;
		}
	}
}
