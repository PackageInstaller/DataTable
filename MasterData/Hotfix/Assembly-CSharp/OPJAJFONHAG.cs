using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OPJAJFONHAG
{
	public GAFMNKPDBBB JPCDKDEOKMG;

	public int COACHGFPJNP;

	public CDMDIBCMDIF AKNJKOFMJOE;

	private Action<OPJAJFONHAG> FKBEJDPCOBC;

	private Action<OPJAJFONHAG> PPMFAPPEJKA;

	private List<MJHJCPICCOD> ILGGFPCLDGM = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text ACHMCPDFFNM;

	private Text EBFDOKBOKKG;

	private ScrollListChild KOAOKFEEHHA;

	private Animator KNLOEPNJDIK;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private RectTransform OGJAALCKLNM;

	private Button BLEDMIPCNFN;

	private Button GGPMFIEAIDD;

	private GFButton FFMKONOGMHJ;

	[CompilerGenerated]
	private void CPDAFEPBINI(GameObject PJIBLJBPEAO)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 217 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: stloc 25 (out-of-bounds)*/;
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/+ unchecked(/*Error near IL_000d: Stack underflow*/ / /*Error near IL_000a: ldloca 54 (out-of-bounds)*/))
			{
				/*Error: Invalid branch target*/;
			}
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void MDEOPLJMOLO(GameObject PJIBLJBPEAO)
	{
		PPMFAPPEJKA?.Invoke(this);
	}

	public void PKBKGFGNFBL(GAFMNKPDBBB DOIHOGIHGIF, int JFDBEBMJNEE, Action<OPJAJFONHAG> EPBOJJNFDEI, Action<OPJAJFONHAG> KPDKOOCMLDL)
	{
		JPCDKDEOKMG = DOIHOGIHGIF;
		COACHGFPJNP = JFDBEBMJNEE;
		AKNJKOFMJOE = Singleton<ELCLECKEIGP>.Instance.OFKKANLJHPP(DOIHOGIHGIF.IHCHOJFOAAJ);
		FKBEJDPCOBC = EPBOJJNFDEI;
		PPMFAPPEJKA = KPDKOOCMLDL;
		KNLOEPNJDIK.SetBool("Lock", AKNJKOFMJOE == CDMDIBCMDIF.Locked);
		ACHMCPDFFNM.text = DOIHOGIHGIF.MABCCOIFKFN.EFBNCCHMFCE;
		ALECGJNLLNK.text = (JFDBEBMJNEE + 1).ToString("00");
		string text = "";
		switch (AKNJKOFMJOE)
		{
		case CDMDIBCMDIF.Locked:
			text = HOMJKCMHFCE.OEFJKLGKDEC(800502);
			break;
		case CDMDIBCMDIF.Unlocked:
			text = HOMJKCMHFCE.OEFJKLGKDEC(800504);
			break;
		case CDMDIBCMDIF.Claimed:
			text = HOMJKCMHFCE.OEFJKLGKDEC(800505);
			break;
		}
		EBFDOKBOKKG.text = text;
		EBFDOKBOKKG.KJKHOEOBEPE(!string.IsNullOrEmpty(text));
		OGJAALCKLNM.KJKHOEOBEPE(AKNJKOFMJOE == CDMDIBCMDIF.FullUnlock || AKNJKOFMJOE == CDMDIBCMDIF.LackUnlock);
		foreach (KeyValuePair<uint, uint> item in DOIHOGIHGIF.NJOJPMADGME)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(item.Key);
			DCLHIBHKHKB.text = item.Value.ToString();
			DCLHIBHKHKB.color = ((Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item.Key, MDNIILLFDAD: false, 0L) < item.Value) ? OGHFECDKBND.JPDCCPKBBJJ("ff5e41") : OGHFECDKBND.JPDCCPKBBJJ("384b52"));
		}
		List<uint> list = DOIHOGIHGIF.CDLGLPAMBLK.Keys.ToList();
		list.Sort();
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD;
			if (i < ILGGFPCLDGM.Count)
			{
				mJHJCPICCOD = ILGGFPCLDGM.get_Item(i);
			}
			else
			{
				mJHJCPICCOD = new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD());
				ILGGFPCLDGM.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.OEFDOBHINHI(list.get_Item(i), (int)DOIHOGIHGIF.CDLGLPAMBLK[list.get_Item(i)], 0L);
			mJHJCPICCOD.OEHACFHOMIH(AKNJKOFMJOE == CDMDIBCMDIF.Claimed);
		}
		FFMKONOGMHJ.enabled = AKNJKOFMJOE == CDMDIBCMDIF.Locked;
		GGPMFIEAIDD.transform.parent.KJKHOEOBEPE(AKNJKOFMJOE == CDMDIBCMDIF.FullUnlock || AKNJKOFMJOE == CDMDIBCMDIF.LackUnlock);
		BLEDMIPCNFN.transform.parent.KJKHOEOBEPE(AKNJKOFMJOE == CDMDIBCMDIF.Unlocked || AKNJKOFMJOE == CDMDIBCMDIF.Claimed);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public OPJAJFONHAG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BLEDMIPCNFN.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			PPMFAPPEJKA?.Invoke(this);
		});
		GGPMFIEAIDD.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 217 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: stloc 25 (out-of-bounds)*/;
			if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/+ unchecked(/*Error near IL_000d: Stack underflow*/ / /*Error near IL_000a: ldloca 54 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		});
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 217 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: stloc 25 (out-of-bounds)*/;
			if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/+ unchecked(/*Error near IL_000d: Stack underflow*/ / /*Error near IL_000a: ldloca 54 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
			}
			if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		});
	}

	[CompilerGenerated]
	private void HFFHPPKJEPJ(GameObject PJIBLJBPEAO)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 217 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: stloc 25 (out-of-bounds)*/;
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/+ unchecked(/*Error near IL_000d: Stack underflow*/ / /*Error near IL_000a: ldloca 54 (out-of-bounds)*/))
			{
				/*Error: Invalid branch target*/;
			}
		}
		if ((int)/*Error near IL_0011: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public void BFGDLCJNHGK(GAFMNKPDBBB DOIHOGIHGIF)
	{
		PKBKGFGNFBL(DOIHOGIHGIF, COACHGFPJNP, FKBEJDPCOBC, PPMFAPPEJKA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		EBFDOKBOKKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Status");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		OGJAALCKLNM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCurrency");
		BLEDMIPCNFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnPlay");
		GGPMFIEAIDD = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBuy");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in ILGGFPCLDGM)
		{
			item.MHEEICBDOEE();
		}
		ILGGFPCLDGM.Clear();
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
