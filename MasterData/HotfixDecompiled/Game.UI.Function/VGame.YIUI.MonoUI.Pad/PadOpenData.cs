namespace VGame.YIUI.MonoUI.Pad
{
	public static class PadOpenData
	{
		private static Evt_OpenPadNew m_Pending;

		private static bool m_HasPending;

		public static void Set(Evt_OpenPadNew args)
		{
			m_Pending = args;
			m_HasPending = (byte)(1) != 0;
		}

		public static bool TryConsume(out Evt_OpenPadNew args)
		{
			switch (m_HasPending ? 1 : 0)
			{
			default:
				args = default;
				return (byte)(0) != 0;
			case 1:
				args = m_Pending;
				m_Pending = default;
				m_HasPending = (byte)(0) != 0;
				return (byte)(1) != 0;
			}
		}

		public static void Clear()
		{
			m_Pending = default;
			m_HasPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
