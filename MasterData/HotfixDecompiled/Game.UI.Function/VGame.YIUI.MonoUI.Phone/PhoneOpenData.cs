namespace VGame.YIUI.MonoUI.Phone
{
	public static class PhoneOpenData
	{
		private static Evt_OpenPhoneNew m_Pending;

		private static bool m_HasPending;

		public static void Set(Evt_OpenPhoneNew args)
		{
			m_Pending = args;
			m_HasPending = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static bool TryPeek(out Evt_OpenPhoneNew args)
		{
			int num = 0;
			ref Evt_OpenPhoneNew reference3 = default;
			ref Evt_OpenPhoneNew reference = default;
			Evt_OpenPhoneNew evt_OpenPhoneNew = default;
			while (true)
			{
				ref Evt_OpenPhoneNew reference2;
				Evt_OpenPhoneNew evt_OpenPhoneNew2;
				switch (num)
				{
				case 3:
					reference2 = ref reference3;
					evt_OpenPhoneNew2 = m_Pending;
					goto IL_0056;
				case 1:
					reference2 = ref reference3;
					evt_OpenPhoneNew2 = default;
					goto IL_0056;
				case 2:
					{
						reference = evt_OpenPhoneNew;
						return m_HasPending;
					}
					IL_0056:
					evt_OpenPhoneNew = evt_OpenPhoneNew2;
					reference = ref reference2;
					num = 2;
					continue;
				}
				if (!m_HasPending)
				{
					reference3 = ref args;
					num = 1;
				}
				else
				{
					reference3 = ref args;
					num = 3;
				}
			}
		}

		public static bool TryConsume(out Evt_OpenPhoneNew args)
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
