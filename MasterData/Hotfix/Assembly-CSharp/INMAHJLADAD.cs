using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class INMAHJLADAD : EHKDLBMHLFP
{
	private uint JDELLKJPCJH;

	private long DFENLGALDEA;

	private List<KILNBMOJIIC> GOFEHDHDGLO = new List<KILNBMOJIIC>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button DCIBENLFOJL;

	private GFButton GDAFPBPJKPG;

	private RectTransform HFGHFMJGDEH;

	private Text ALECGJNLLNK;

	private RectTransform OLOGEPBAGOD;

	private GFButton ILNKDMJMHFB;

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		OLOGEPBAGOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReceive");
		ILNKDMJMHFB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AllReceive");
	}

	private void JDMKHEGFDNO()
	{
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			if (!(MLLNNPOCEDM == null))
			{
				Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
				OOGCGBKHKNN();
				JNHOADHOJAO();
			}
		});
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
	}

	private void OOGCGBKHKNN()
	{
		for (int num = GOFEHDHDGLO.Count - 1; num >= 0; num--)
		{
			GOFEHDHDGLO.get_Item(num).MHEEICBDOEE();
		}
		GOFEHDHDGLO.Clear();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		OOGCGBKHKNN();
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(ILNKDMJMHFB).onClick = FHFNGGGOEKD;
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		NEKLCEJJFMD dataById = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(JDELLKJPCJH);
		if (dataById == null)
		{
			return;
		}
		DBHMABLLBBC dataById2 = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(dataById.LBCILEGCOFH);
		if (dataById2 == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = dataById2.NCJEBBJBGDG;
		if (repeatedField == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<DKLFMKBIOFE>.Instance.JPDNAKAHPNA(repeatedField[i]) == 1)
			{
				list.Add(repeatedField[i]);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		Singleton<DKLFMKBIOFE>.Instance.IFCMKDKDMIM(list, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				JDMKHEGFDNO();
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OJEBPCEDGBL();
		JNHOADHOJAO();
	}

	private void HIBECECNPBA()
	{
		NEKLCEJJFMD dataById = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(JDELLKJPCJH);
		if (dataById == null)
		{
			return;
		}
		DBHMABLLBBC dataById2 = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(dataById.LBCILEGCOFH);
		if (dataById2 == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = dataById2.NCJEBBJBGDG;
		if (repeatedField == null)
		{
			return;
		}
		bool jMIBAFKJDJF = false;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<DKLFMKBIOFE>.Instance.JPDNAKAHPNA(repeatedField[i]) == 1)
			{
				jMIBAFKJDJF = true;
				break;
			}
		}
		OLOGEPBAGOD.EJIOKCJNFOL(jMIBAFKJDJF);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override long DMOHGDOLALP()
	{
		return DFENLGALDEA;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public INMAHJLADAD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			EAPEDGBEHOM eAPEDGBEHOM = (EAPEDGBEHOM)BLBAOLKJKLI.CEGOMBCLFEM;
			JDELLKJPCJH = eAPEDGBEHOM.HADLJHNHFNC;
			DFENLGALDEA = eAPEDGBEHOM.ONICPOLHFEP;
		}
	}

	[CompilerGenerated]
	private void LJDCDEGFOGH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			JDMKHEGFDNO();
		}
	}

	[CompilerGenerated]
	private void EBFPKOJLCOP()
	{
		if (!(MLLNNPOCEDM == null))
		{
			Singleton<DKLFMKBIOFE>.Instance.LPMJBJNIIGE();
			OOGCGBKHKNN();
			JNHOADHOJAO();
		}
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

	private void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		DKJMJIOECON.OBBFGHGHGON = false;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void JNHOADHOJAO()
	{
		uint num = LKPKEOCIFAI.ILFCLAHACMP.GetDataById(JDELLKJPCJH).LBCILEGCOFH;
		List<uint> list = LKPKEOCIFAI.KFPMLHNNPML.GetDataById(num).NCJEBBJBGDG.ToList();
		list.Sort((uint a, uint b) =>
		{
			int num3 = Singleton<DKLFMKBIOFE>.Instance.JPDNAKAHPNA(a);
			int num4 = Singleton<DKLFMKBIOFE>.Instance.JPDNAKAHPNA(b);
			if (num3 == num4)
			{
				uint num5 = LKPKEOCIFAI.IGLBBPMDHKN.GetDataById(a).PAPJDGEPNMB;
				uint num6 = LKPKEOCIFAI.IGLBBPMDHKN.GetDataById(b).PAPJDGEPNMB;
				if (num5 != num6)
				{
					return num5.CompareTo(num6);
				}
				return a.CompareTo(b);
			}
			return (num3 == 2 || num4 == 1) ? 1 : (-1);
		});
		ScrollListChild component = HFGHFMJGDEH.GetComponent<ScrollListChild>();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			uint iHCHOJFOAAJ = list.get_Item(num2);
			KILNBMOJIIC kILNBMOJIIC = new KILNBMOJIIC(component.GHHMGPGKEBD());
			kILNBMOJIIC.PKBKGFGNFBL(iHCHOJFOAAJ);
			kILNBMOJIIC.NACJGPJCCJF(JDMKHEGFDNO);
			GOFEHDHDGLO.Add(kILNBMOJIIC);
		}
		HIBECECNPBA();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
