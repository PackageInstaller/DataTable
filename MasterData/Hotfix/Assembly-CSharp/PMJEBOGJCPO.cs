using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Playstation.SDKBridge;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMJEBOGJCPO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class NFDGOHKDOIB
	{
		public double PLOJGEPEHHL;

		public Action HMICNONLKOM;

		public NFDGOHKDOIB(double CCFNJIAIHMB, Action HOGJIIKOOPL = null)
		{
			PLOJGEPEHHL = CCFNJIAIHMB;
			HMICNONLKOM = HOGJIIKOOPL;
		}
	}

	private uint LBDGPDDJFGL;

	private double CCFNJIAIHMB;

	private Action HOGJIIKOOPL;

	private CEDNOHPGLMO KFMMLJMOCMP;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button DFKHKPJCBEP;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private Text ALECGJNLLNK;

	private ScrollListChild DFHJOEODLNM;

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		Singleton<MessageSystemEx>.Instance.SendMessage(1378u, null);
	}

	private void DHKANLEIBBF(GameObject PJIBLJBPEAO)
	{
		PMFPKGHKKNI(null);
		Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(LBDGPDDJFGL, (int JENJHNLHGFO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			Singleton<MessageSystemEx>.Instance.SendMessage(1379u, null);
			if (HOGJIIKOOPL != null)
			{
				HOGJIIKOOPL();
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		if (MMCIMBBDCPD.CEGOMBCLFEM is NFDGOHKDOIB nFDGOHKDOIB)
		{
			CCFNJIAIHMB = nFDGOHKDOIB.PLOJGEPEHHL;
			HOGJIIKOOPL = nFDGOHKDOIB.HMICNONLKOM;
		}
		CABFAEFNFJI();
		EAIELJDFLDI();
		ALECGJNLLNK.text = CCFNJIAIHMB.ToString();
		if (KFMMLJMOCMP == null)
		{
			KFMMLJMOCMP = new CEDNOHPGLMO(DFHJOEODLNM.transform);
		}
		List<LDLDDKKCPLH> list = Singleton<OILGONAIODM>.Instance.JAHGMBHBOMN(101u);
		LDLDDKKCPLH lDLDDKKCPLH = null;
		double num = 0.0;
		for (int i = 0; i < list.Count; i++)
		{
			LDLDDKKCPLH lDLDDKKCPLH2 = list.get_Item(i);
			if (lDLDDKKCPLH == null || lDLDDKKCPLH2.LJIKGLFJAPD > lDLDDKKCPLH.LJIKGLFJAPD)
			{
				lDLDDKKCPLH = lDLDDKKCPLH2;
			}
			KHLHEMECDPM kHLHEMECDPM = lDLDDKKCPLH2.NDNLKANMBJF();
			double num2 = lDLDDKKCPLH2.HNBNOGKEIIL.get_Item(0).INBEPFFJIJG;
			double num3 = 0.0;
			if (lDLDDKKCPLH2.JFJCAGEAKFK != 0)
			{
				if (kHLHEMECDPM.GBMNGHHEMOC.Count > 0)
				{
					foreach (KeyValuePair<uint, uint> item in kHLHEMECDPM.GBMNGHHEMOC)
					{
						num3 = item.Value;
					}
				}
			}
			else
			{
				foreach (KeyValuePair<uint, uint> item2 in kHLHEMECDPM.EMFCOKOFPJI)
				{
					num3 = item2.Value;
				}
			}
			double num4 = num2 + num3;
			Debug.LogWarning("total count " + num4);
			if (num4 >= CCFNJIAIHMB && (num == 0.0 || num4 < num))
			{
				num = num4;
				LBDGPDDJFGL = lDLDDKKCPLH2.IHCHOJFOAAJ;
				KFMMLJMOCMP.JBPKCCPHNCO(lDLDDKKCPLH2);
			}
		}
		if (num == 0.0 && lDLDDKKCPLH != null)
		{
			LBDGPDDJFGL = lDLDDKKCPLH.IHCHOJFOAAJ;
			KFMMLJMOCMP.JBPKCCPHNCO(lDLDDKKCPLH);
		}
	}

	public PMJEBOGJCPO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		PlaystationSDKBridge.IMEHFOJFKKB.EPJFBEGCNHC(FANGAPKCDGL.Right);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BELMFFBCGBO(GameObject PJIBLJBPEAO)
	{
		PMFPKGHKKNI(null);
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
		if (mCCHHLJGDBF != null)
		{
			if (mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == LODPNJFOIBN.UIStorePanelV2.GetHashCode())
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1381u, null);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(5102);
			}
		}
	}

	[CompilerGenerated]
	private void LKPKBAPOMGN(int JENJHNLHGFO)
	{
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		Singleton<MessageSystemEx>.Instance.SendMessage(1379u, null);
		if (HOGJIIKOOPL != null)
		{
			HOGJIIKOOPL();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DFHJOEODLNM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Item");
	}

	protected override void FALCDMCOLAO()
	{
		PlaystationSDKBridge.IMEHFOJFKKB.MBBJCBGPEMG();
		if (KFMMLJMOCMP != null)
		{
			UnityEngine.Object.Destroy(KFMMLJMOCMP.IIOABMACGMK.gameObject);
			KFMMLJMOCMP = null;
		}
		base.FALCDMCOLAO();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		PlaystationSDKBridge.IMEHFOJFKKB.MBBJCBGPEMG();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void EAIELJDFLDI()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP).onClick = BELMFFBCGBO;
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO).onClick = DHKANLEIBBF;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
