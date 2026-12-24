namespace VGame.Model.Network
{
	public static class NetErrorUtils
	{
		public static bool IsTokenError(ConnectorErrorCode errorcode)
		{
						goto __obf_state_1251_default;
			__obf_state_1251_0:
				if (errorcode != (ConnectorErrorCode)(101))
				{
					goto __obf_state_1251_4;
				}
				goto IL_0095;
			__obf_state_1251_2:
				if (errorcode != (ConnectorErrorCode)102)
				{
					goto __obf_state_1251_0;
				}
				goto IL_0095;
			__obf_state_1251_5:
				if (errorcode != (ConnectorErrorCode)104)
				{
					goto __obf_state_1251_2;
				}
				goto IL_0095;
			__obf_state_1251_default:
				if (errorcode != (ConnectorErrorCode)(100))
				{
					goto __obf_state_1251_6;
				}
				goto IL_0095;
			__obf_state_1251_4:
				return errorcode == (ConnectorErrorCode)(212);
			__obf_state_1251_6:
				if (errorcode != (ConnectorErrorCode)(211))
				{
					goto __obf_state_1251_5;
				}
				goto IL_0095;
			__obf_state_1251_1:
				{
					return (byte)(1) != 0;
				}
			IL_0095:
				goto __obf_state_1251_1;


		}
	}
}
