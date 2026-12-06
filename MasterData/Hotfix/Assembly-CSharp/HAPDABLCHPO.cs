using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using XLua.LuaUiBind;

public class HAPDABLCHPO : OHHIHILEOGG
{
	private class FHKCPHMCKHB
	{
		public ScrollListChild LKFLMLIKJMA;

		public SuperGridScrollerController ELJEIKEKHOF;

		public FHKCPHMCKHB(GameObject LLJMDMEOLKJ)
		{
			LuaBindingNew componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			LKFLMLIKJMA = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_StageSlot");
			ELJEIKEKHOF = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mVirtualList_Stage");
		}
	}

	[CompilerGenerated]
	private sealed class LEMJGHDCAOH
	{
		public HAPDABLCHPO _003C_003E4__this;

		public int index;

		public LEMJGHDCAOH()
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

		internal void NEOAIBJIJMH(object data)
		{
			_003C_003E4__this.BBMNEBPFMPL.ELJEIKEKHOF.CHMBEHKCGJE(index, IBNEEGGFFAD: false);
		}
	}

	private uint IEIBFCDKJDK;

	private bool DAOGJLFGNKC;

	private List<IIDFICEDMGD> FIEHNFHOPDN = new List<IIDFICEDMGD>();

	private int DIPOHLGEJEK = -1;

	private Action<OBNDPEFMLBD, bool> KBOICCJMEBA;

	private ELFHGMIKNKC IGGJIGCDGHA;

	private FHKCPHMCKHB BBMNEBPFMPL;

	private int EKCBABDMJHO()
	{
		for (int num = FIEHNFHOPDN.Count - 1; num >= 0; num--)
		{
			if (FIEHNFHOPDN.get_Item(num).JJJALFFELEN() == DIHPDNLGMIN.DILNBEGICNH.Cleared)
			{
				return num;
			}
		}
		return 0;
	}

	private void MNGKHPDOAPL()
	{
		HGPJADMBEPJ(DIPOHLGEJEK);
	}

	public new void OOBMAFNFHCM()
	{
		BBMNEBPFMPL.ELJEIKEKHOF.FHFAPLPACHG(FIEHNFHOPDN.Count);
		BBMNEBPFMPL.ELJEIKEKHOF.OOBMAFNFHCM();
		MNGKHPDOAPL();
	}

	public void LGLEMHPNJBP(DIHPDNLGMIN.GNJLHHLJNPO CKNFLAKJNKG)
	{
		int mFKPKHGPOCK;
		if (CKNFLAKJNKG == DIHPDNLGMIN.GNJLHHLJNPO.OnBack || CKNFLAKJNKG == DIHPDNLGMIN.GNJLHHLJNPO.OnTop)
		{
			mFKPKHGPOCK = MENEACDFOBM();
		}
		else
		{
			mFKPKHGPOCK = ((CKNFLAKJNKG != DIHPDNLGMIN.GNJLHHLJNPO.OnRecover || IEIBFCDKJDK != 17) ? MENEACDFOBM() : PAHMACNGEPH());
		}
		JHLCHFDPPJE(mFKPKHGPOCK);
		MNGKHPDOAPL();
	}

	public void FALCDMCOLAO()
	{
		foreach (IIDFICEDMGD item in FIEHNFHOPDN)
		{
			item.GCOIBHGFMOC();
		}
		FIEHNFHOPDN.Clear();
		FIEHNFHOPDN = null;
		IGGJIGCDGHA?.OFCHJEBIIKP();
		IGGJIGCDGHA = null;
		DIPOHLGEJEK = -1;
		DAOGJLFGNKC = false;
	}

	private void CHGBCHAEMPI(int HJCCJOPIPAL, int DIPOHLGEJEK)
	{
		OBNDPEFMLBD arg = KNKAEPAFCLG().FJMJPJOFKKC();
		HIOBMNLJINA(HJCCJOPIPAL);
		HIOBMNLJINA(DIPOHLGEJEK);
		KBOICCJMEBA?.Invoke(arg, DAOGJLFGNKC);
	}

	public IIDFICEDMGD KNKAEPAFCLG()
	{
		return FIEHNFHOPDN.get_Item(DIPOHLGEJEK);
	}

	private int PAHMACNGEPH()
	{
		for (int num = FIEHNFHOPDN.Count - 1; num >= 0; num--)
		{
			if (FIEHNFHOPDN.get_Item(num).FJMJPJOFKKC().BJHIGAPDGBP == DIHPDNLGMIN.MCHKBIGGFKB)
			{
				return num;
			}
		}
		return 0;
	}

	[CompilerGenerated]
	private void JCDPEDKIPEB(int MFKPKHGPOCK, OBNDPEFMLBD ONKJNAPBILD)
	{
		JHLCHFDPPJE(MFKPKHGPOCK);
	}

	private int POKHOCAACMN(uint NGIMHPDBJMF)
	{
		if (NGIMHPDBJMF == 0)
		{
			for (int num = FIEHNFHOPDN.Count - 1; num >= 0; num--)
			{
				if (FIEHNFHOPDN.get_Item(num).JJJALFFELEN() == DIHPDNLGMIN.DILNBEGICNH.NotCleared)
				{
					return num;
				}
			}
		}
		else
		{
			for (int i = 0; i < FIEHNFHOPDN.Count; i++)
			{
				if (FIEHNFHOPDN.get_Item(i).FJMJPJOFKKC().IHCHOJFOAAJ == NGIMHPDBJMF)
				{
					return i;
				}
			}
		}
		return -1;
	}

	public void HCGEOCMKBIB()
	{
		BBMNEBPFMPL.ELJEIKEKHOF.HCGEOCMKBIB();
	}

	private void HIMBKINKAJM(LoopGridViewItem HPPBJHDCLJE)
	{
	}

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		base.FCHGPGONDMM(KGLHBNLBMMA);
		if (KGLHBNLBMMA)
		{
			MNGKHPDOAPL();
		}
	}

	private void HGPJADMBEPJ(int JFDBEBMJNEE)
	{
		LEMJGHDCAOH CS_0024_003C_003E8__locals5 = new LEMJGHDCAOH();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals5.index > 0)
		{
			IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object data) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.BBMNEBPFMPL.ELJEIKEKHOF.CHMBEHKCGJE(CS_0024_003C_003E8__locals5.index, IBNEEGGFFAD: false);
			});
		}
	}

	public void FPNOHLNDBLA(uint NGIMHPDBJMF)
	{
		int mFKPKHGPOCK = POKHOCAACMN(NGIMHPDBJMF);
		JHLCHFDPPJE(mFKPKHGPOCK);
	}

	private void JHLCHFDPPJE(int MFKPKHGPOCK)
	{
		if (MFKPKHGPOCK >= 0 && MFKPKHGPOCK < FIEHNFHOPDN.Count && DIPOHLGEJEK != MFKPKHGPOCK)
		{
			int dIPOHLGEJEK = DIPOHLGEJEK;
			DIPOHLGEJEK = MFKPKHGPOCK;
			CHGBCHAEMPI(dIPOHLGEJEK, DIPOHLGEJEK);
		}
	}

	private void GKCCJFLEPMH(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		if (FIEHNFHOPDN != null)
		{
			IIDFICEDMGD iIDFICEDMGD = FIEHNFHOPDN.get_Item(JFDBEBMJNEE);
			iIDFICEDMGD.JFMPBAPKJHD(HPPBJHDCLJE.HEBBAPGFALO);
			if (iIDFICEDMGD.CMHGEDJMCAC() == DIPOHLGEJEK)
			{
				iIDFICEDMGD.MLOGMAKDOEA();
			}
			else
			{
				iIDFICEDMGD.IGHBHNGFACP();
			}
			iIDFICEDMGD.OOBMAFNFHCM();
		}
	}

	private int MENEACDFOBM()
	{
		if (FLBLEMNDOAL())
		{
			return FIEHNFHOPDN.Count - 1;
		}
		for (int num = FIEHNFHOPDN.Count - 1; num >= 0; num--)
		{
			if (FIEHNFHOPDN.get_Item(num).JJJALFFELEN() == DIHPDNLGMIN.DILNBEGICNH.NotCleared)
			{
				return num;
			}
		}
		return EKCBABDMJHO();
	}

	public HAPDABLCHPO(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		BBMNEBPFMPL = new FHKCPHMCKHB(IIHMKDNGOAA.gameObject);
		BBMNEBPFMPL.ELJEIKEKHOF.FNDPOPNPFMI = HIMBKINKAJM;
		BBMNEBPFMPL.ELJEIKEKHOF.PLPAJEHLGFB = GKCCJFLEPMH;
	}

	public void PKBKGFGNFBL(uint IEIBFCDKJDK, uint CIFLHACKJHO, bool DAOGJLFGNKC, DIHPDNLGMIN.GNJLHHLJNPO CKNFLAKJNKG)
	{
		this.IEIBFCDKJDK = IEIBFCDKJDK;
		this.DAOGJLFGNKC = DAOGJLFGNKC;
		FIEHNFHOPDN = AJLCACJAGHP();
		DIPOHLGEJEK = -1;
		int num = POKHOCAACMN(CIFLHACKJHO);
		if (num != -1)
		{
			JHLCHFDPPJE(num);
		}
		else
		{
			LGLEMHPNJBP(CKNFLAKJNKG);
		}
	}

	private bool FLBLEMNDOAL()
	{
		foreach (IIDFICEDMGD item in FIEHNFHOPDN)
		{
			if (item.JJJALFFELEN() != DIHPDNLGMIN.DILNBEGICNH.Cleared)
			{
				return false;
			}
		}
		return true;
	}

	private List<IIDFICEDMGD> AJLCACJAGHP()
	{
		List<OBNDPEFMLBD> list = Singleton<KILGDGPEMBF>.Instance.PDDFAEPPAPA(IEIBFCDKJDK);
		if (list == null)
		{
			return null;
		}
		List<IIDFICEDMGD> list2 = new List<IIDFICEDMGD>();
		CPCBPKGPFOG dataById = LKPKEOCIFAI.NLLBDMOIFII.GetDataById(IEIBFCDKJDK);
		for (int i = 0; i < list.Count; i++)
		{
			IIDFICEDMGD iIDFICEDMGD = new IIDFICEDMGD(null);
			iIDFICEDMGD.PKBKGFGNFBL(dataById, list.get_Item(i), i, (int MFKPKHGPOCK, OBNDPEFMLBD ONKJNAPBILD) =>
			{
				JHLCHFDPPJE(MFKPKHGPOCK);
			}, DAOGJLFGNKC);
			list2.Add(iIDFICEDMGD);
		}
		return list2;
	}

	public override void GCOIBHGFMOC()
	{
		IEIBFCDKJDK = 0u;
		DIPOHLGEJEK = -1;
		FIEHNFHOPDN = null;
		BBMNEBPFMPL = null;
	}

	public void ACKDHECIDAL(Action<OBNDPEFMLBD, bool> JJKNCOLEFOO)
	{
		KBOICCJMEBA = JJKNCOLEFOO;
	}

	private void HIOBMNLJINA(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= FIEHNFHOPDN.Count)
		{
			return;
		}
		IIDFICEDMGD iIDFICEDMGD = FIEHNFHOPDN.get_Item(JFDBEBMJNEE);
		if (iIDFICEDMGD.IMKADLHHKHI)
		{
			if (iIDFICEDMGD.CMHGEDJMCAC() == DIPOHLGEJEK)
			{
				iIDFICEDMGD.MLOGMAKDOEA();
			}
			else
			{
				iIDFICEDMGD.IGHBHNGFACP();
			}
			iIDFICEDMGD.OOBMAFNFHCM();
		}
	}
}
