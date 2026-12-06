using System.Collections.Generic;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APDCPECLNOM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BDAMPMGHHOH
	{
		public uint MDDNBMECBEA;

		public BDAMPMGHHOH()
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
	}

	private uint MDDNBMECBEA;

	private List<uint> FIHKKNFOEEI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController IKOHONOGMFE;

	private Text BAAIHNNPGNF;

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = JDCDBANLCCB;
		IKOHONOGMFE.FNDPOPNPFMI = GMEFNBIMCGK;
		IKOHONOGMFE.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IKOHONOGMFE.OOBMAFNFHCM();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		MHJLIKCPLAK dataById = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(MDDNBMECBEA);
		if (dataById != null)
		{
			OJNEHPBJOMA dataById2 = LKPKEOCIFAI.MBNMAAKDPEP.GetDataById(dataById.ILJHEPMHHLB);
			if (dataById2 != null)
			{
				FIHKKNFOEEI = new List<uint>(dataById2.BJHIGAPDGBP);
				IKOHONOGMFE.FHFAPLPACHG(FIHKKNFOEEI.Count);
			}
			MPCAEBJJGFD mPCAEBJJGFD = new MPCAEBJJGFD();
			foreach (KeyValuePair<uint, uint> item in dataById.JMPDBBFKALH)
			{
				mPCAEBJJGFD.IMJMMNPMIEH = (int)item.Key;
				mPCAEBJJGFD.INBEPFFJIJG = (int)item.Value;
			}
			OIJFLKHENML dataById3 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(mPCAEBJJGFD.IMJMMNPMIEH);
			if (dataById3 != null)
			{
				BAAIHNNPGNF.text = HOMJKCMHFCE.OEFJKLGKDEC(570183, dataById.BHFAEAPFLME, dataById.AENPHEFPABL, mPCAEBJJGFD.INBEPFFJIJG, dataById3.LOFOELMBDBM.EFBNCCHMFCE);
			}
			else
			{
				BAAIHNNPGNF.text = $"配置的分数溢出奖励配置不存在。world_boss_base_id: {MDDNBMECBEA}, overflow_reward_unit: {mPCAEBJJGFD.IMJMMNPMIEH}";
			}
		}
		else
		{
			BAAIHNNPGNF.text = $"[Debug]传入的世界boss的配置为空，无法展示相应奖励内容，配置的世界boss期数为{MDDNBMECBEA}";
		}
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		base.FALCDMCOLAO();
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

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = null;
		IKOHONOGMFE.FNDPOPNPFMI = null;
		IKOHONOGMFE.PLPAJEHLGFB = null;
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI.DMLAAAJAFLL is IABMDIDOHEP iABMDIDOHEP))
		{
			return;
		}
		LIHCODLJIHA dataById = LKPKEOCIFAI.HLBEBDAMFFM.GetDataById(FIHKKNFOEEI.get_Item(JFDBEBMJNEE));
		iABMDIDOHEP.CPFPFNEPIHC(dataById.EFAOABPGIJN.EFBNCCHMFCE, APCFNMEIDEM.OOIALDOLBOF(dataById.OAHHPBPBHIC));
		iABMDIDOHEP.GFNKJEILEMG(dataById.EGPHPDPKBGL);
		using IEnumerator<KeyValuePair<uint, uint>> enumerator = dataById.MJBEIBBKNIN.GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<uint, uint> current = enumerator.Current;
			iABMDIDOHEP.GGOCFLDOGHF(current.Key, current.Value);
		}
	}

	public APDCPECLNOM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is BDAMPMGHHOH bDAMPMGHHOH)
		{
			MDDNBMECBEA = bDAMPMGHHOH.MDDNBMECBEA;
		}
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		IKOHONOGMFE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mScroll_RewardList");
		BAAIHNNPGNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardHint");
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		IABMDIDOHEP iMBDBDFDNLH = new IABMDIDOHEP(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}
}
