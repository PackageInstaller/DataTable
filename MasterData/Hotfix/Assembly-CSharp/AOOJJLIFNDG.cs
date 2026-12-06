using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class AOOJJLIFNDG : OIDHGFNNGGL
{
	[CompilerGenerated]
	private sealed class OPCLEONELDP
	{
		public EGEBICHCFIF config;

		public OPCLEONELDP()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void GPEDHCFNGOH(int errorCode)
		{
			if (errorCode.PDGJBGCPCDD())
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, config.PEPBEAFNFPJ);
			}
		}
	}

	public AOOJJLIFNDG()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public bool BKMHMDGCDIF(EGEBICHCFIF OHOBGIGFMNL)
	{
		return true;
	}

	public float IJILLMPIOLP(EGEBICHCFIF OHOBGIGFMNL)
	{
		uint num = Singleton<PDAFHONNGIH>.Instance.EMIMDEMAGFC;
		for (int i = 0; i < LKPKEOCIFAI.NFHGNKKDPII.CLJEGOKADDJ.Length; i++)
		{
			if (LKPKEOCIFAI.NFHGNKKDPII.CLJEGOKADDJ[i] == num)
			{
				return i;
			}
		}
		return 0f;
	}

	public void PHFHIEMKNMH(EGEBICHCFIF OHOBGIGFMNL, float IMBDBDFDNLH)
	{
		OPCLEONELDP CS_0024_003C_003E8__locals2 = new OPCLEONELDP();
		CS_0024_003C_003E8__locals2.config = OHOBGIGFMNL;
		int num = Mathf.RoundToInt(IMBDBDFDNLH);
		if (num < 0 || num >= LKPKEOCIFAI.NFHGNKKDPII.CLJEGOKADDJ.Length)
		{
			LoggerHelper.Error($"好友等级设置的档位({num})超出了可设置范围，将修改为0");
			num = 0;
		}
		uint iMBDBDFDNLH = 0u;
		if (LKPKEOCIFAI.NFHGNKKDPII.CLJEGOKADDJ.Length > 0)
		{
			iMBDBDFDNLH = LKPKEOCIFAI.NFHGNKKDPII.CLJEGOKADDJ[num];
		}
		GPDIBPKLDDO dKMPBDOFJNA = new GPDIBPKLDDO
		{
			EKJELDGNEGF = iMBDBDFDNLH
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, (int errorCode) =>
		{
			if (errorCode.PDGJBGCPCDD())
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(5010u, null, CS_0024_003C_003E8__locals2.config.PEPBEAFNFPJ);
			}
		});
	}
}
