using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GNBGLFBKJND
{
	[CompilerGenerated]
	private sealed class KMLKINGDFOA
	{
		public MJHJCPICCOD view;

		public GNBGLFBKJND _003C_003E4__this;

		public GJFGFJBNDPM itemData;

		internal void HNBLBDIIOKB(GameObject go, PointerEventData eventData, int numDeltaSpeed)
		{
			_003C_003E4__this.JHLLALLAPHD?.Invoke(itemData, numDeltaSpeed);
		}

		internal void LBGBEDNNEJF(GameObject go, PointerEventData eventData)
		{
			_003C_003E4__this.GGHHFHIEHOD(view);
		}

		internal void MLAKKGBLBFN()
		{
			if (!view.FMBHABKBHNA())
			{
				_003C_003E4__this.KMPNIFIOEMA?.Invoke(itemData, 1);
			}
		}

		internal void KGOPAEFFEIA()
		{
			_003C_003E4__this.JHLLALLAPHD?.Invoke(itemData, 1);
		}

		internal void JLOPGAANIML(GameObject go, PointerEventData eventData)
		{
			_003C_003E4__this.ALMDLBGCAEL(view);
		}

		internal void CCLIILMEDLJ(GameObject go, PointerEventData eventData, int numDeltaSpeed)
		{
			_003C_003E4__this.KMPNIFIOEMA?.Invoke(itemData, numDeltaSpeed);
		}

		public KMLKINGDFOA()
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

	private const string OILDALFLCJG = "Sel";

	private const int BNDLOPMCIMD = 100;

	private JCFHFONLOLF DMLAAAJAFLL;

	private List<MJHJCPICCOD> LILDDHJOLJF = new List<MJHJCPICCOD>();

	private Action<JCFHFONLOLF> FPAJCCGJPEF;

	private Action<GJFGFJBNDPM, int> KMPNIFIOEMA;

	private Action<GJFGFJBNDPM, int> JHLLALLAPHD;

	private ScrollRect DGDEAALIDFK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IAPCAFKDHLH;

	private GFButton KGMOIDGCJHC;

	private Animator JOEJOFKDFFI;

	private ScrollListChild KFEEKDJCKGC;

	private RectTransform LCJBOPKNICI;

	private Text ODBKPPCJABF;

	private void DHCNKIKDGHN()
	{
		for (int i = 0; i < DMLAAAJAFLL.OLDCFFCHHMK.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i < LILDDHJOLJF.Count)
			{
				mJHJCPICCOD = LILDDHJOLJF.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(KFEEKDJCKGC.JBJILGPFMHJ());
				LILDDHJOLJF.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			KMEADOJHMCE(mJHJCPICCOD, DMLAAAJAFLL.OLDCFFCHHMK.get_Item(i));
		}
		for (int j = DMLAAAJAFLL.OLDCFFCHHMK.Count; j < LILDDHJOLJF.Count; j++)
		{
			LILDDHJOLJF.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
			LILDDHJOLJF.get_Item(j).KKHAKPAOKLN(JMIBAFKJDJF: false);
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KGMOIDGCJHC).onClick = null;
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(KGMOIDGCJHC).onClick = BCALHMJNPNP;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IAPCAFKDHLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GroupName");
		KGMOIDGCJHC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SelectAll");
		JOEJOFKDFFI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_SelectAll");
		KFEEKDJCKGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Item");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
	}

	private void ALMDLBGCAEL(MJHJCPICCOD MPAEEPBKAFK)
	{
		MPAEEPBKAFK.OHJIHOFFOAF(1);
		MPAEEPBKAFK.JFGFJEMDPNI(1);
		MPAEEPBKAFK.MHHDAIGPGJD(2);
		MPAEEPBKAFK.NGPCLGECHKI(100);
		MPAEEPBKAFK.CKDLKBIOEAE();
	}

	public void LPGHBBNLIFA(Action<JCFHFONLOLF> GKGHFHIOAGJ, Action<GJFGFJBNDPM, int> EHOCNIHEGMJ, Action<GJFGFJBNDPM, int> CHBEKJOAPJC, ScrollRect EBKABBCBEID)
	{
		FPAJCCGJPEF = GKGHFHIOAGJ;
		KMPNIFIOEMA = EHOCNIHEGMJ;
		JHLLALLAPHD = CHBEKJOAPJC;
		DGDEAALIDFK = EBKABBCBEID;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public GNBGLFBKJND(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BAPLPIKFMKH();
	}

	public void PKBKGFGNFBL(JCFHFONLOLF KHCCKHAJNEM)
	{
		DMLAAAJAFLL = KHCCKHAJNEM;
		if (DMLAAAJAFLL != null)
		{
			IAPCAFKDHLH.text = DMLAAAJAFLL.DEFNBHAHBOM.AGFPABHGEIL.EFBNCCHMFCE;
			ODBKPPCJABF.text = DMLAAAJAFLL.ALBPDBCKKAB;
			LCJBOPKNICI.gameObject.JMHGAPHAOEO(!string.IsNullOrEmpty(DMLAAAJAFLL.ALBPDBCKKAB));
			DHCNKIKDGHN();
			OLAPJHMODIH();
		}
	}

	public void OLAPJHMODIH()
	{
		if (DMLAAAJAFLL != null)
		{
			if (JOEJOFKDFFI != null)
			{
				JOEJOFKDFFI.SetBool("Sel", DMLAAAJAFLL.OJGNKHMKCDF);
			}
			int num = Mathf.Min(LILDDHJOLJF.Count, DMLAAAJAFLL.OLDCFFCHHMK.Count);
			for (int i = 0; i < num; i++)
			{
				MJHJCPICCOD mJHJCPICCOD = LILDDHJOLJF.get_Item(i);
				GJFGFJBNDPM gJFGFJBNDPM = DMLAAAJAFLL.OLDCFFCHHMK.get_Item(i);
				mJHJCPICCOD.DAMHKOBHHGM((uint)gJFGFJBNDPM.NNEFJKEMBGN, gJFGFJBNDPM.FAKCKFNIDBM);
				mJHJCPICCOD.KKHAKPAOKLN(gJFGFJBNDPM.NNEFJKEMBGN > 0);
			}
		}
	}

	private void KMEADOJHMCE(MJHJCPICCOD MPAEEPBKAFK, GJFGFJBNDPM OEDJAIAEONJ)
	{
		KMLKINGDFOA CS_0024_003C_003E8__locals27 = new KMLKINGDFOA();
		CS_0024_003C_003E8__locals27.view = MPAEEPBKAFK;
		CS_0024_003C_003E8__locals27._003C_003E4__this = this;
		CS_0024_003C_003E8__locals27.itemData = OEDJAIAEONJ;
		CS_0024_003C_003E8__locals27.view.AGBIEHDPONB(CS_0024_003C_003E8__locals27.itemData.FENDEFKPEFH, CS_0024_003C_003E8__locals27.itemData.FAKCKFNIDBM, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, () =>
		{
			if (!CS_0024_003C_003E8__locals27.view.FMBHABKBHNA())
			{
				CS_0024_003C_003E8__locals27._003C_003E4__this.KMPNIFIOEMA?.Invoke(CS_0024_003C_003E8__locals27.itemData, 1);
			}
		}, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
		CS_0024_003C_003E8__locals27.view.ADCLAKLLJGA(DGDEAALIDFK);
		CS_0024_003C_003E8__locals27.view.FJKEEHAEEPM((GameObject go, PointerEventData eventData) =>
		{
			CS_0024_003C_003E8__locals27._003C_003E4__this.GGHHFHIEHOD(CS_0024_003C_003E8__locals27.view);
		}, null);
		CS_0024_003C_003E8__locals27.view.GIEADHDPGBM((GameObject go, PointerEventData eventData, int numDeltaSpeed) =>
		{
			CS_0024_003C_003E8__locals27._003C_003E4__this.KMPNIFIOEMA?.Invoke(CS_0024_003C_003E8__locals27.itemData, numDeltaSpeed);
		});
		CS_0024_003C_003E8__locals27.view.KKHAKPAOKLN(CS_0024_003C_003E8__locals27.itemData.NNEFJKEMBGN > 0);
		CS_0024_003C_003E8__locals27.view.NKIIDOOHOBB(() =>
		{
			CS_0024_003C_003E8__locals27._003C_003E4__this.JHLLALLAPHD?.Invoke(CS_0024_003C_003E8__locals27.itemData, 1);
		});
		CS_0024_003C_003E8__locals27.view.FBIEDOCDLAP((GameObject go, PointerEventData eventData) =>
		{
			CS_0024_003C_003E8__locals27._003C_003E4__this.ALMDLBGCAEL(CS_0024_003C_003E8__locals27.view);
		}, null);
		CS_0024_003C_003E8__locals27.view.BHJCFLHOJKN((GameObject go, PointerEventData eventData, int numDeltaSpeed) =>
		{
			CS_0024_003C_003E8__locals27._003C_003E4__this.JHLLALLAPHD?.Invoke(CS_0024_003C_003E8__locals27.itemData, numDeltaSpeed);
		});
	}

	public void MHEEICBDOEE()
	{
		GIJKHKOKNJF();
		LILDDHJOLJF.Clear();
		DMLAAAJAFLL = null;
		FPAJCCGJPEF = null;
		KMPNIFIOEMA = null;
		JHLLALLAPHD = null;
		DGDEAALIDFK = null;
	}

	private void GGHHFHIEHOD(MJHJCPICCOD MPAEEPBKAFK)
	{
		MPAEEPBKAFK.FNPHJKMHNCC(1);
		MPAEEPBKAFK.FODNHJGGLHD(1);
		MPAEEPBKAFK.ECLJHLHHIEH(2);
		MPAEEPBKAFK.IGLNLOMBIAG(100);
		MPAEEPBKAFK.MPCKKADMPJF();
	}

	private void BCALHMJNPNP(GameObject ILBHDFODPJI)
	{
		FPAJCCGJPEF?.Invoke(DMLAAAJAFLL);
	}
}
