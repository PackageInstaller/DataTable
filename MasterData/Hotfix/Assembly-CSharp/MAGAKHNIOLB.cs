using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MAGAKHNIOLB
{
	[CompilerGenerated]
	private uint ENKOHPAHDIL__BackingField;

	private Action<uint> HIFDKHMDDFC;

	private bool OGLKPEKPCIA;

	private List<MJHJCPICCOD> ILGGFPCLDGM = new List<MJHJCPICCOD>();

	private List<MPCAEBJJGFD> MJBEIBBKNIN = new List<MPCAEBJJGFD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private Text AMFPGGLMNAH;

	private ScrollListChild IAKBAKAEOPC;

	private RectTransform GKDDENBLEGI;

	private RectTransform MDJMMBLOMJP;

	private RectTransform CGJBFMBLFFJ;

	private Button HHLCCPMCHCB;

	public uint IHCHOJFOAAJ
	{
		[CompilerGenerated]
		get
		{
			return ENKOHPAHDIL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ENKOHPAHDIL__BackingField = value;
		}
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, uint CFPDINLKEEA)
	{
		this.IHCHOJFOAAJ = IHCHOJFOAAJ;
		MJNKNGIKHML dataById = LKPKEOCIFAI.HAPFPDHKFJE.GetDataById(IHCHOJFOAAJ);
		if (CFPDINLKEEA > dataById.EHDNIIBHCKE)
		{
			CFPDINLKEEA = dataById.EHDNIIBHCKE;
		}
		JLANDIPLNBF.text = string.Format(dataById.CKDEHPPKOEB.EFBNCCHMFCE, CFPDINLKEEA);
		OGLKPEKPCIA = CFPDINLKEEA >= dataById.EHDNIIBHCKE;
		CGJBFMBLFFJ.KJKHOEOBEPE(!OGLKPEKPCIA);
		MJBEIBBKNIN.Clear();
		foreach (KeyValuePair<uint, uint> item in dataById.MJBEIBBKNIN)
		{
			MJBEIBBKNIN.Add(new MPCAEBJJGFD
			{
				IMJMMNPMIEH = (int)item.Key,
				INBEPFFJIJG = (int)item.Value
			});
		}
		MJBEIBBKNIN.Sort((MPCAEBJJGFD l, MPCAEBJJGFD r) =>
		{
			//IL_0002: Invalid comparison between Unknown and F4
			if ((float)/*Error near IL_0007: Stack underflow*/ <= 4f)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xB2*/;
		});
		for (int num = 0; num < MJBEIBBKNIN.Count; num++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (num < ILGGFPCLDGM.Count)
			{
				mJHJCPICCOD = ILGGFPCLDGM.get_Item(num);
				mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(IAKBAKAEOPC.JBJILGPFMHJ());
				ILGGFPCLDGM.Add(mJHJCPICCOD);
			}
			MPCAEBJJGFD mPCAEBJJGFD = MJBEIBBKNIN.get_Item(num);
			mJHJCPICCOD.OEFDOBHINHI((uint)mPCAEBJJGFD.IMJMMNPMIEH, mPCAEBJJGFD.INBEPFFJIJG, 0L);
		}
		for (int num2 = MJBEIBBKNIN.Count; num2 < ILGGFPCLDGM.Count; num2++)
		{
			ILGGFPCLDGM.get_Item(num2).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	private void IHFNCJFDNOJ(GameObject ILBHDFODPJI)
	{
		HIFDKHMDDFC?.Invoke(IHCHOJFOAAJ);
	}

	public void KOLPEEPJBNM(Action<uint> MJOIPNPBIKH)
	{
		HIFDKHMDDFC = MJOIPNPBIKH;
	}

	public void HHJFKIFEALP(bool PNPKGJGDIMB)
	{
		MDJMMBLOMJP.KJKHOEOBEPE(OGLKPEKPCIA && !PNPKGJGDIMB);
		GKDDENBLEGI.KJKHOEOBEPE(PNPKGJGDIMB);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MAGAKHNIOLB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = IHFNCJFDNOJ;
	}

	public void MHEEICBDOEE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		IAKBAKAEOPC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScroll_Rewards");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
		CGJBFMBLFFJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnFinished");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
	}
}
