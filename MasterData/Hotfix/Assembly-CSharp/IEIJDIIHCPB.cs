using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IEIJDIIHCPB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BHHJGPOHPLB
	{
		public IEIJDIIHCPB _003C_003E4__this;

		public int index;

		internal void OMOJKFMINMO(int code)
		{
			_003C_003E4__this.LMONCBPPNJA.get_Item(index).ANBLLJCOING();
		}

		public BHHJGPOHPLB()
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

	private List<uint> OOJMGBABMAM = new List<uint>();

	private List<NMJKFBPHBAJ> LMONCBPPNJA = new List<NMJKFBPHBAJ>();

	private string MMDBAKJCKLJ = "<color=#{0}>{1}/{2}</color>";

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Text NLEOHFMBJJE;

	private ScrollListChild NLKLHGOOPHG;

	private Button HHLCCPMCHCB;

	private Button HLBCLDBCECP;

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void DNBBEIKFFEO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = CIACOGHIOHE;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = PMFPKGHKKNI;
	}

	[CompilerGenerated]
	private void AOJCHIPAEND(int PGJKIKKCAPJ)
	{
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(901704));
		PMFPKGHKKNI(null);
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DNBBEIKFFEO();
		OOJMGBABMAM.AddRange(Singleton<INJOENDPKPA>.Instance.ABONKNPBHOO);
		if (OOJMGBABMAM.Count <= 0)
		{
			int num = Mathf.Min((int)LKPKEOCIFAI.IHMIGPPBMCB.IHKKGBHKEDP, LKPKEOCIFAI.IHMIGPPBMCB.EHKCIHGKCAE.Count);
			for (int i = 0; i < num; i++)
			{
				OOJMGBABMAM.Add(LKPKEOCIFAI.IHMIGPPBMCB.EHKCIHGKCAE[i]);
			}
		}
		CIBHKKGJLFC();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Lobby/MayLingTopIcon");
	}

	public IEIJDIIHCPB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CIACOGHIOHE(GameObject PJIBLJBPEAO)
	{
		if (!OOJMGBABMAM.Except(Singleton<INJOENDPKPA>.Instance.ABONKNPBHOO).Any() && OOJMGBABMAM.Count == Singleton<INJOENDPKPA>.Instance.ABONKNPBHOO.Count)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(901704));
			PMFPKGHKKNI(null);
			return;
		}
		Singleton<INJOENDPKPA>.Instance.FHBOCMDDALD(OOJMGBABMAM, (int PGJKIKKCAPJ) =>
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(901704));
			PMFPKGHKKNI(null);
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		NLEOHFMBJJE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Times");
		NLKLHGOOPHG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
	}

	private void CIBHKKGJLFC()
	{
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IHMIGPPBMCB.EHKCIHGKCAE;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (LMONCBPPNJA.Count <= i)
			{
				LMONCBPPNJA.Add(new NMJKFBPHBAJ(NLKLHGOOPHG.GHHMGPGKEBD()));
			}
			LMONCBPPNJA.get_Item(i).PKBKGFGNFBL(i, repeatedField[i], OOJMGBABMAM.IndexOf(repeatedField[i]) > -1, PFNBOEDKALB);
		}
		AGBLDABAFPD();
	}

	private void PFNBOEDKALB(int JFDBEBMJNEE, uint OHIMDGMPGPH)
	{
		BHHJGPOHPLB CS_0024_003C_003E8__locals6 = new BHHJGPOHPLB();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.index = JFDBEBMJNEE;
		if (LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(OHIMDGMPGPH).OBFLGGFFPNH && Singleton<INJOENDPKPA>.Instance.ANBLLJCOING(OHIMDGMPGPH))
		{
			Singleton<INJOENDPKPA>.Instance.HGAJAFKIFIM(BCJFMOOFIGA.LobbyInter, new List<uint> { OHIMDGMPGPH }, (int code) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.LMONCBPPNJA.get_Item(CS_0024_003C_003E8__locals6.index).ANBLLJCOING();
			});
		}
		if (OOJMGBABMAM.Contains(OHIMDGMPGPH))
		{
			if (OOJMGBABMAM.Count <= 1)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(901703));
				return;
			}
			LMONCBPPNJA.get_Item(CS_0024_003C_003E8__locals6.index).PBAPOINLKED(FBJNKFNGEDP: false);
			OOJMGBABMAM.Remove(OHIMDGMPGPH);
		}
		else
		{
			if (OOJMGBABMAM.Count >= LKPKEOCIFAI.IHMIGPPBMCB.IHKKGBHKEDP)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(901705));
				return;
			}
			LMONCBPPNJA.get_Item(CS_0024_003C_003E8__locals6.index).PBAPOINLKED(FBJNKFNGEDP: true);
			OOJMGBABMAM.Add(OHIMDGMPGPH);
		}
		AGBLDABAFPD();
	}

	private void AGBLDABAFPD()
	{
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.IHKKGBHKEDP;
		if (OOJMGBABMAM.Count >= num)
		{
			NLEOHFMBJJE.text = string.Format(MMDBAKJCKLJ, "F27130", OOJMGBABMAM.Count, LKPKEOCIFAI.IHMIGPPBMCB.IHKKGBHKEDP);
		}
		else
		{
			NLEOHFMBJJE.text = string.Format(MMDBAKJCKLJ, "384B52", OOJMGBABMAM.Count, LKPKEOCIFAI.IHMIGPPBMCB.IHKKGBHKEDP);
		}
	}
}
