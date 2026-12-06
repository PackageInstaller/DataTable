using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ACDCJLOFEON
{
	[CompilerGenerated]
	private sealed class EIPCKMPGFLO
	{
		public int slotIndex;

		public ACDCJLOFEON _003C_003E4__this;

		public EIPCKMPGFLO()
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

		internal void JLHOGDDHPKB()
		{
			_003C_003E4__this.NKAPNPCICEC(slotIndex);
		}
	}

	private BJAGCONLNCK HDEBDJGGADA;

	private MEOIBPJJHFI[] BJDPMBCOHPL;

	private NJEDNGHNLKB ADMMGKDJEEN;

	private RectTransform DFJCMIBCBKP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image LAPLMAKOKHJ;

	private RectTransform JJGICLFADDA;

	private Text HFNPHAELKID;

	private ScrollListChild LCCHAGPNJKJ;

	private ScrollListChild EBFKPHDDGIG;

	private ScrollListChild OEPPEOAOECH;

	private ScrollListChild KHNNLOBFICL;

	private GFButton KPAOICOCGCE;

	private RectTransform GNFHEGJOLAO;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LAPLMAKOKHJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Weapon");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		LCCHAGPNJKJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Exclusive");
		EBFKPHDDGIG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Normal1");
		OEPPEOAOECH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Normal2");
		KHNNLOBFICL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Normal3");
		KPAOICOCGCE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Compare");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
	}

	private void HGCGENOKOLH()
	{
		if (ADMMGKDJEEN != null && ADMMGKDJEEN.LPPNHNIELOA != 0)
		{
			NJEDNGHNLKB nJEDNGHNLKB = LHGCMHEALGI();
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESComComparisonDialog, new GAFHCJHIEBM.APIMMGKPCKG
				{
					GNBHCCKEFNG = nJEDNGHNLKB,
					JOCLPKEJGPM = ADMMGKDJEEN,
					LINPCKEJOHJ = nJEDNGHNLKB.LPPNHNIELOA,
					BDFMLIHEGNP = ADMMGKDJEEN.LPPNHNIELOA,
					NDNFMCIDBHE = 2021019u
				});
			}
		}
	}

	private void INDKFGEBEGB()
	{
		if (!(DFJCMIBCBKP != null) && !(GNFHEGJOLAO == null))
		{
			GameObject gameObject = new GameObject("DetailPosAnchor", typeof(RectTransform));
			DFJCMIBCBKP = gameObject.GetComponent<RectTransform>();
			DFJCMIBCBKP.SetParent(GNFHEGJOLAO, worldPositionStays: false);
			DFJCMIBCBKP.anchorMin = new Vector2(1f, 0.5f);
			DFJCMIBCBKP.anchorMax = new Vector2(1f, 0.5f);
			DFJCMIBCBKP.pivot = new Vector2(1f, 0.5f);
			DFJCMIBCBKP.anchoredPosition = Vector2.zero;
			DFJCMIBCBKP.sizeDelta = Vector2.zero;
		}
	}

	private void PHLDJPJEFPJ(NJEDNGHNLKB NMLJBJBIFMG)
	{
		if (!(JJGICLFADDA == null) && NMLJBJBIFMG != null)
		{
			if (HDEBDJGGADA == null)
			{
				HDEBDJGGADA = new BJAGCONLNCK(JJGICLFADDA);
			}
			HDEBDJGGADA.LLKKLGIOMMI(NMLJBJBIFMG, IIHJOOOFPJD.FDODPNKJOIB.AdvanceGun, null, null);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OGLOHMENKHC()
	{
		if (!(KPAOICOCGCE == null))
		{
			NJEDNGHNLKB nJEDNGHNLKB = LHGCMHEALGI();
			KPAOICOCGCE.interactable = nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0;
		}
	}

	private void OGKHBFHDDLM(NJEDNGHNLKB NMLJBJBIFMG)
	{
		ScrollListChild[] array = new ScrollListChild[4] { LCCHAGPNJKJ, EBFKPHDDGIG, OEPPEOAOECH, KHNNLOBFICL };
		if (BJDPMBCOHPL == null)
		{
			BJDPMBCOHPL = new MEOIBPJJHFI[array.Length];
		}
		bool flag = Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(NMLJBJBIFMG?.LPPNHNIELOA ?? 0);
		int num = MHJIIPMGNOD.NLFJOMJLAKP();
		for (int i = 0; i < array.Length; i++)
		{
			EIPCKMPGFLO CS_0024_003C_003E8__locals4 = new EIPCKMPGFLO();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			ScrollListChild scrollListChild = array[i];
			if (scrollListChild == null)
			{
				continue;
			}
			bool flag2 = i < num;
			scrollListChild.KJKHOEOBEPE(flag2);
			if (!flag2)
			{
				continue;
			}
			if (BJDPMBCOHPL[i] == null)
			{
				if (scrollListChild.transform.childCount == 1)
				{
					scrollListChild.GHHMGPGKEBD();
				}
				BJDPMBCOHPL[i] = new MEOIBPJJHFI(scrollListChild.transform.GetChild(1));
			}
			uint kOKKEMABOMA = MHJIIPMGNOD.BOCFAOLPCHD(NMLJBJBIFMG, i);
			CS_0024_003C_003E8__locals4.slotIndex = i;
			BJDPMBCOHPL[i].PKBKGFGNFBL(kOKKEMABOMA, i == 0, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.NKAPNPCICEC(CS_0024_003C_003E8__locals4.slotIndex);
			});
			BJDPMBCOHPL[i].ILNKJDLPCLL(!flag);
		}
	}

	[CompilerGenerated]
	private void NEOFPBLFFGN(GameObject BPHHALPPCME)
	{
		HGCGENOKOLH();
	}

	public void PKBKGFGNFBL(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM != 0)
		{
			AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
			if (dataById != null)
			{
				HFNPHAELKID.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			if (LAPLMAKOKHJ != null)
			{
				LAPLMAKOKHJ.NOKAKOLECDM(APCFNMEIDEM.LHBOAKNAHIG(MHJIIPMGNOD.POGBFONKPDI(EICKOKPLAJM)));
			}
			INDKFGEBEGB();
			ANKHKMGHHOB.INOHKOKCDFB(IIOABMACGMK, ANKHKMGHHOB.JJPPFNCJNIA.Common, null, DFJCMIBCBKP);
			ADMMGKDJEEN = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM) ?? new NJEDNGHNLKB
			{
				LPPNHNIELOA = EICKOKPLAJM,
				PLOJGEPEHHL = 1
			};
			PHLDJPJEFPJ(ADMMGKDJEEN);
			OGKHBFHDDLM(ADMMGKDJEEN);
			OGLOHMENKHC();
		}
	}

	public void MHEEICBDOEE()
	{
		if (BJDPMBCOHPL != null)
		{
			for (int i = 0; i < BJDPMBCOHPL.Length; i++)
			{
				BJDPMBCOHPL[i]?.MHEEICBDOEE();
				BJDPMBCOHPL[i] = null;
			}
			BJDPMBCOHPL = null;
		}
		HDEBDJGGADA?.MHEEICBDOEE();
		HDEBDJGGADA = null;
		ADMMGKDJEEN = null;
		if (DFJCMIBCBKP != null)
		{
			Object.Destroy(DFJCMIBCBKP.gameObject);
			DFJCMIBCBKP = null;
		}
		ANKHKMGHHOB.INOHKOKCDFB(null, ANKHKMGHHOB.JJPPFNCJNIA.Common, null);
	}

	private NJEDNGHNLKB LHGCMHEALGI()
	{
		if (ADMMGKDJEEN == null || ADMMGKDJEEN.LPPNHNIELOA == 0)
		{
			return null;
		}
		uint num = 0u;
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(ADMMGKDJEEN.LPPNHNIELOA, ignoreEmpty: true);
		if (dataById != null)
		{
			num = dataById.OMPKIALFHKL;
		}
		if (num == 0)
		{
			num = MHJIIPMGNOD.EOCCLCPLHGG(ADMMGKDJEEN.LPPNHNIELOA);
		}
		if (num == 0)
		{
			return null;
		}
		int JFDBEBMJNEE;
		return Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(num, out JFDBEBMJNEE);
	}

	public ACDCJLOFEON(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DLOFEACKEEJ();
	}

	private void DLOFEACKEEJ()
	{
		if (!(KPAOICOCGCE == null))
		{
			MHCKECCEIAH.DCCGIKDBLPO(KPAOICOCGCE).onClick = (GameObject BPHHALPPCME) =>
			{
				HGCGENOKOLH();
			};
		}
	}

	private void NKAPNPCICEC(int MFKPKHGPOCK)
	{
		if (ADMMGKDJEEN != null && ADMMGKDJEEN.LPPNHNIELOA != 0)
		{
			if (!Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(ADMMGKDJEEN.LPPNHNIELOA))
			{
				AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(ADMMGKDJEEN.LPPNHNIELOA, ignoreEmpty: true);
				string text = ((dataById != null) ? dataById.MOLMKCBPIAH.EFBNCCHMFCE : string.Empty);
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2021012, text));
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponPluginPanel, new GHKDIHOMDOO.PDJGACEFIHJ
				{
					EICKOKPLAJM = ADMMGKDJEEN.LPPNHNIELOA,
					MFKPKHGPOCK = MFKPKHGPOCK
				});
			}
		}
	}
}
