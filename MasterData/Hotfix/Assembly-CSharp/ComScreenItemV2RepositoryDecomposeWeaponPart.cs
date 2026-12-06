using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;

public class ComScreenItemV2RepositoryDecomposeWeaponPart : ComScreenItemV2WeaponPartMultiBase
{
	public List<CELIGHEOLLK> _sortList = new List<CELIGHEOLLK>();

	private LFCOCHEGOEO LKIBKBCCKGL;

	public override string APPKJGCOPBM => "WeaponPartDecomposeSortType";

	public override void AKHPANHMLIF()
	{
		if (_sortList.Count > 0)
		{
			SortId = _sortList.get_Item(0).BJHIGAPDGBP;
			OIBPFMIJDFM(_sortList.get_Item(0));
		}
	}

	public override void AIKOOBOIANL()
	{
		base.AIKOOBOIANL();
		foreach (CELIGHEOLLK sort in _sortList)
		{
			PDHNMMKJDLN pDHNMMKJDLN = HECIANNKDEB();
			pDHNMMKJDLN.OGFBBIAJFJN(sort.BJHIGAPDGBP);
			pDHNMMKJDLN.MHCBHMHCEJC(sort.MOLMKCBPIAH);
			pDHNMMKJDLN.GAMHCHLKMLK(DOPNDNCHIAB: false);
			pDHNMMKJDLN.NKKEJDKGIKJ(SortId == sort.BJHIGAPDGBP);
		}
	}

	public override void AMKMDIKFMGE(object LCHDHKPOFMB)
	{
		base.AMKMDIKFMGE(LCHDHKPOFMB);
		_sortList = (List<CELIGHEOLLK>)LCHDHKPOFMB;
		SortId = _sortList.get_Item(0).BJHIGAPDGBP;
		AKHPANHMLIF();
	}

	public override object FNOOFEDENDP()
	{
		return DABCNBANMPF;
	}

	public override void MHEEICBDOEE()
	{
		if (LKIBKBCCKGL != null)
		{
			LKIBKBCCKGL.MHEEICBDOEE();
		}
		base.MHEEICBDOEE();
	}

	public override void LGCNDICBEGJ()
	{
		base.LGCNDICBEGJ();
		DABCNBANMPF = Singleton<IDIKFEAIMIJ>.Instance.BOAGIFNEPBF(DABCNBANMPF);
		MEIPBMPHEOL();
		DABCNBANMPF = DABCNBANMPF.OrderBy((PACDLCIAFCK d) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (uint)(int)/*OpCode not supported: Nop*/;
		}).ToList();
	}

	public override void OBIBHNGNHKN()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/* /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBE*/;
	}

	public override void ELJBEGGFCNM(object JPFCMHEDDEJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch (7)
		{
		default:
			/*Error: End of method reached without returning.*/;
		case 0:
			/*Error: Invalid branch target*/;
		case 1:
			/*Error: Invalid branch target*/;
		case 2:
			/*Error: Invalid branch target*/;
		case 3:
			/*Error: Invalid branch target*/;
		case 4:
			/*Error: Invalid branch target*/;
		case 5:
			/*Error: Invalid branch target*/;
		case 6:
			/*Error: Invalid branch target*/;
		case 7:
			/*Error: Invalid branch target*/;
		case 8:
			/*Error: Invalid branch target*/;
		}
	}

	public override void MPCNKJNKGOL()
	{
		base.MPCNKJNKGOL();
		IsDown = false;
		mBtn_TypeScreen.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
		OCILDFPDHKJ.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
		OBIBHNGNHKN();
	}

	public override void JOOFGGJHMFM()
	{
		ComScreenItemState = NNGNPFEBGIL.Filter;
		if (AFCBDPIKLJJ)
		{
			if (LKIBKBCCKGL == null)
			{
				LBBJGGFKIDJ();
				GFMEDFCPMEL();
				return;
			}
			LKIBKBCCKGL.LBLDLGMGLDM();
			LKIBKBCCKGL.JHMMIDOEIAM(0, HOMJKCMHFCE.OEFJKLGKDEC(80044));
			long count = LKPKEOCIFAI.DDJCIOEBNLP.Count;
			for (int i = 0; i < count; i++)
			{
				EPNHOJCKGEP dataByIndex = LKPKEOCIFAI.DDJCIOEBNLP.GetDataByIndex(i);
				LKIBKBCCKGL.JHMMIDOEIAM((int)dataByIndex.JFDCJHCLCCB, dataByIndex.MOLMKCBPIAH.EFBNCCHMFCE);
			}
			LKIBKBCCKGL.EJMLENENKKI(FilterId);
			LKIBKBCCKGL.ONGJLKNNCJL(mBtn_TypeScreen.transform as RectTransform, IsDown);
		}
		else
		{
			HDEPLPCJLMC();
		}
	}

	public void JDHALOAOEBD(ScrollListChild MFFIEMNDCDO, UIBlockHepler FCFMIALNAJC)
	{
		if (LKIBKBCCKGL != null)
		{
			LKIBKBCCKGL.MHEEICBDOEE();
		}
		LKIBKBCCKGL = new LFCOCHEGOEO(MFFIEMNDCDO, FCFMIALNAJC);
		LKIBKBCCKGL.OACFIDFCHHH(COKELMKPMAO.transform as RectTransform);
		LKIBKBCCKGL.IFAJMPHCJPN(GBKFJFJMMOD);
		LKIBKBCCKGL.AKKFHGCDFIO();
	}

	private void GBKFJFJMMOD(int EAMJDLKEBIC)
	{
		if (LKIBKBCCKGL == null)
		{
			GFMEDFCPMEL();
		}
		else
		{
			LKIBKBCCKGL.AKKFHGCDFIO();
		}
		if (CEONKPCCCBO == null)
		{
			AENOHOOAJKC();
		}
		MKELGFFAMPP = EAMJDLKEBIC;
		ECMMPHNOABF();
		CEONKPCCCBO.PGGIPMNNIKI();
	}
}
