using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AMJMJJBDGHD : EJFAGBGLCJM
{
	[CompilerGenerated]
	private sealed class MMPPODDGKMO
	{
		public EOICOPLMKAL gunCmdData;

		public MMPPODDGKMO()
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

		internal void HJKDNBMBIPO()
		{
			Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(gunCmdData);
		}
	}

	private List<PJNPACGBAKN> IAOKGBOPDJI = new List<PJNPACGBAKN>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild MFLJIDPHJFE;

	private Button MJJFIFEMOPC;

	private Text MECHKOLEEEN;

	private void CCJKDOPCHOF(GameObject PJIBLJBPEAO)
	{
		AIFHJFOPFIN aIFHJFOPFIN = new AIFHJFOPFIN();
		aIFHJFOPFIN.DOKEHGGFDAJ = false;
		aIFHJFOPFIN.ANDCNHLIADE = Singleton<IPEDFCLPJCD>.Instance.POHBCKDKLAP;
		aIFHJFOPFIN.HDMBMMMJEOP = true;
		Singleton<IPEDFCLPJCD>.Instance.APFLLCOLBPC(aIFHJFOPFIN);
	}

	public override void DBBPPHOCLEC()
	{
		AGHHMENBCAK(HJPAABGGOED == OCIEHHIFJED.PVP);
		if (HJPAABGGOED != OCIEHHIFJED.PVP)
		{
			return;
		}
		int num = 0;
		HBINEAKOOGO hBINEAKOOGO = Singleton<CPODIFCBKBB>.Instance.KEOHCGODJBM(OCIEHHIFJED.PVP);
		List<EOICOPLMKAL> list = new List<EOICOPLMKAL>();
		if (hBINEAKOOGO.CHKKFHNDLNA != null && hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG != null && hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG.Count > 0)
		{
			list = new List<EOICOPLMKAL>();
			foreach (uint item in hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG)
			{
				if (item != 0)
				{
					EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item);
					if (eOICOPLMKAL != null)
					{
						list.Add(eOICOPLMKAL);
					}
				}
			}
		}
		for (int i = list.Count; i < 4; i++)
		{
			list.Add(null);
		}
		for (int j = 0; j < 4; j++)
		{
			MMPPODDGKMO CS_0024_003C_003E8__locals11 = new MMPPODDGKMO();
			CS_0024_003C_003E8__locals11.gunCmdData = list.get_Item(j);
			PJNPACGBAKN pJNPACGBAKN = IAOKGBOPDJI.get_Item(j);
			if (CS_0024_003C_003E8__locals11.gunCmdData == null || CS_0024_003C_003E8__locals11.gunCmdData.IHCHOJFOAAJ == 0L)
			{
				pJNPACGBAKN.BFFCFPMEHDI(JCKLKPMBLED: true);
				pJNPACGBAKN.FKMOPLFDHKC(null);
				continue;
			}
			uint num2 = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(CS_0024_003C_003E8__locals11.gunCmdData.OMPKIALFHKL);
			if (num2 != 0 && num2 != CS_0024_003C_003E8__locals11.gunCmdData.OMPKIALFHKL)
			{
				EOICOPLMKAL eOICOPLMKAL2 = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num2);
				if (eOICOPLMKAL2 != null)
				{
					CS_0024_003C_003E8__locals11.gunCmdData = eOICOPLMKAL2;
				}
			}
			num += CS_0024_003C_003E8__locals11.gunCmdData.EIBILALLMAF;
			pJNPACGBAKN.MOKGPNIBMMG(CS_0024_003C_003E8__locals11.gunCmdData, CS_0024_003C_003E8__locals11.gunCmdData.BOHJCMEPBHO, CS_0024_003C_003E8__locals11.gunCmdData.JJDBINEHHEK);
			pJNPACGBAKN.BFFCFPMEHDI(JCKLKPMBLED: false);
			pJNPACGBAKN.FKMOPLFDHKC(() =>
			{
				Singleton<BAOMMGKLFOI>.Instance.OLOEDELJIAH(CS_0024_003C_003E8__locals11.gunCmdData);
			});
		}
		MECHKOLEEEN.text = num.ToString();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MFLJIDPHJFE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_ChrList");
		MJJFIFEMOPC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Edit");
		MECHKOLEEEN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Power");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public new void MHEEICBDOEE()
	{
	}

	public AMJMJJBDGHD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(MJJFIFEMOPC).onClick = CCJKDOPCHOF;
		for (int i = 0; i < 4; i++)
		{
			IAOKGBOPDJI.Add(new PJNPACGBAKN(MFLJIDPHJFE.GHHMGPGKEBD()));
		}
	}
}
