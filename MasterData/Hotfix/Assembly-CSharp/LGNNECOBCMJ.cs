using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.EventSystems;

public class LGNNECOBCMJ : IDEHOABKLNI, IDisposable
{
	[CompilerGenerated]
	private sealed class FHIHIIBEHNC
	{
		public LGNNECOBCMJ _003C_003E4__this;

		public Transform source;

		public bool isList;

		internal void KAIHNMOMJIP(PointerEventData data, Vector3 pos)
		{
			_003C_003E4__this.LLOGDGPNFNJ(data.position);
		}

		internal void PLBDPIOGJDM(PointerEventData data, Vector3 pos)
		{
			_003C_003E4__this.FEEJPOONKEC(data.position);
		}

		internal void ONFPLBINNPM(PointerEventData data, Vector3 pos)
		{
			_003C_003E4__this.FIKBFIPGNJJ();
		}

		internal void KPGBFGEJGPJ(PointerEventData data, Vector3 pos)
		{
			_003C_003E4__this.DIAOCBNCOLB();
		}

		public FHIHIIBEHNC()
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

		internal void MBGPDGIGOKJ(PointerEventData data, Vector3 pos)
		{
			_003C_003E4__this.BHNGFOKMCNL(source, isList, data.position);
		}
	}

	private const float HKAHJHGPMPC = 2f;

	private readonly FreeStickerWall EHMKFMIJBOA;

	private readonly List<StickerDragHelper> PEOIPDAIGAJ = new List<StickerDragHelper>();

	private IBLDPOHLPNP FDFGILHIDGA;

	private FreeStickerWall.JPFGGEFGCEG IKDCKHKFJJH;

	private Vector2 MNMONHALFDI;

	private Vector2 AJNICOLKKKO;

	private Vector2 MIGGAKCDNIN;

	private float NCDHKOIICMB;

	private bool CJEMFHIHFHL;

	private bool NCLKOJGHIFA;

	private bool DKCDILOEFKD;

	private bool EHDGAABFIEF;

	private bool HGDMAFBJOGM = true;

	[CompilerGenerated]
	private bool CKFJLHEFAFB__BackingField;

	public bool JKJPIGNMGBG
	{
		[CompilerGenerated]
		get
		{
			return CKFJLHEFAFB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CKFJLHEFAFB__BackingField = value;
		}
	}

	public bool MDJHNFDFDJD => HGDMAFBJOGM;

	public void DNGOOEBKGBL(Transform IMJEPJKHLDA, bool PBJHLBAFNMG)
	{
		FHIHIIBEHNC CS_0024_003C_003E8__locals15 = new FHIHIIBEHNC();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.source = IMJEPJKHLDA;
		CS_0024_003C_003E8__locals15.isList = PBJHLBAFNMG;
		if (!CS_0024_003C_003E8__locals15.isList && CS_0024_003C_003E8__locals15.source.GetComponent<LobbyTouchPad>() == null)
		{
			CS_0024_003C_003E8__locals15.source.gameObject.AddComponent<LobbyTouchPad>();
		}
		StickerDragHelper stickerDragHelper = StickerDragHelper.GMBACJEEACH(CS_0024_003C_003E8__locals15.source.gameObject);
		stickerDragHelper.FreeDrag = false;
		stickerDragHelper.JCAKONIBKAK = CS_0024_003C_003E8__locals15.isList;
		stickerDragHelper.onMousePointerDown = (PointerEventData data, Vector3 pos) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.BHNGFOKMCNL(CS_0024_003C_003E8__locals15.source, CS_0024_003C_003E8__locals15.isList, data.position);
		};
		stickerDragHelper.onMouseClick = (PointerEventData data, Vector3 pos) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.DIAOCBNCOLB();
		};
		stickerDragHelper.onBeginDrag = (PointerEventData data, Vector3 pos) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.LLOGDGPNFNJ(data.position);
		};
		stickerDragHelper.onDrag = (PointerEventData data, Vector3 pos) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.FEEJPOONKEC(data.position);
		};
		stickerDragHelper.onEndDrag = (PointerEventData data, Vector3 pos) =>
		{
			CS_0024_003C_003E8__locals15._003C_003E4__this.FIKBFIPGNJJ();
		};
		stickerDragHelper.onCancelDrag = FLKHFKCODLD;
		if (!PEOIPDAIGAJ.Contains(stickerDragHelper))
		{
			PEOIPDAIGAJ.Add(stickerDragHelper);
		}
	}

	private void FEEJPOONKEC(Vector2 CKGHCEKCCJG)
	{
		if (!HGDMAFBJOGM || GFInput.touchCount >= 2)
		{
			FLKHFKCODLD();
		}
		else if (JKJPIGNMGBG)
		{
			DKCDILOEFKD = true;
			if (!NCLKOJGHIFA && IKDCKHKFJJH != null && EHDNBOBOHGE(CKGHCEKCCJG, out var PLBJLNMMDCI))
			{
				IKDCKHKFJJH.MFAEDABLJDB.gameObject.SetActive(value: true);
				IKDCKHKFJJH.MDOEPDEILIN.localPosition = EHMKFMIJBOA.BCBJBHOCOKG(IKDCKHKFJJH, PLBJLNMMDCI + MIGGAKCDNIN);
				EHMKFMIJBOA.NLEOJKAIKEF(IKDCKHKFJJH);
				KOHCIDOHBHN();
			}
		}
	}

	public void CEDGMMGKKFF(Transform IEELGIJIDAL)
	{
	}

	private void LLOGDGPNFNJ(Vector2 CKGHCEKCCJG)
	{
		if (!HGDMAFBJOGM || GFInput.touchCount >= 2)
		{
			FLKHFKCODLD();
			return;
		}
		JKJPIGNMGBG = true;
		if (!NCLKOJGHIFA && IKDCKHKFJJH != null)
		{
			IKDCKHKFJJH.MFAEDABLJDB.gameObject.SetActive(value: true);
			EHMKFMIJBOA.COFPBKOCJDD(IKDCKHKFJJH);
			KOHCIDOHBHN();
		}
	}

	public void KOLCBCMFNIL(bool IKHJIKDELOK)
	{
	}

	public void MCBFENJDEBG()
	{
		if (IKDCKHKFJJH != null)
		{
			EHMKFMIJBOA.BPHECINOEEH(IKDCKHKFJJH);
			IKDCKHKFJJH = null;
			KOHCIDOHBHN();
		}
	}

	private void FIKBFIPGNJJ()
	{
		if (!JKJPIGNMGBG)
		{
			return;
		}
		JKJPIGNMGBG = false;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(!HGDMAFBJOGM);
		if (NCLKOJGHIFA)
		{
			NCLKOJGHIFA = false;
		}
		else if (IKDCKHKFJJH != null)
		{
			EHMKFMIJBOA.COFPBKOCJDD(IKDCKHKFJJH);
			if (!DKCDILOEFKD || !EHMKFMIJBOA.COAJIAIFHLN(IKDCKHKFJJH, HGHPPBCFBID: true))
			{
				KCCFLHAEGFG();
				HHFFFELNHFH(801813);
			}
			KOHCIDOHBHN();
		}
	}

	private void DIAOCBNCOLB()
	{
		if (HGDMAFBJOGM && !DKCDILOEFKD && IKDCKHKFJJH != null && !IKDCKHKFJJH.CMGJMNLMCPC)
		{
			EBLBPCCMANG(IKDCKHKFJJH, EHMKFMIJBOA.OCIPEFDNGOB * 0.5f, 801836);
		}
	}

	public void FLKHFKCODLD()
	{
		bool flag = JKJPIGNMGBG;
		JKJPIGNMGBG = false;
		if (flag || EHDGAABFIEF || (IKDCKHKFJJH != null && !IKDCKHKFJJH.CMGJMNLMCPC))
		{
			KCCFLHAEGFG();
		}
		if (flag && IKDCKHKFJJH != null)
		{
			EHMKFMIJBOA.COFPBKOCJDD(IKDCKHKFJJH);
		}
		EHDGAABFIEF = false;
		NCLKOJGHIFA = false;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(!HGDMAFBJOGM);
		KOHCIDOHBHN();
	}

	private static void HHFFFELNHFH(int IHCHOJFOAAJ)
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(IHCHOJFOAAJ));
	}

	public void BJFKKLHCIPI()
	{
		if (IKDCKHKFJJH == null || !IKDCKHKFJJH.CMGJMNLMCPC || IKDCKHKFJJH.MFAEDABLJDB.IKFKMEDHPLI.PAPJDGEPNMB != 1)
		{
			return;
		}
		FreeStickerWall.JPFGGEFGCEG iKDCKHKFJJH = IKDCKHKFJJH;
		if (!EHMKFMIJBOA.MGNHEFDOHCB(iKDCKHKFJJH.MFAEDABLJDB.IKFKMEDHPLI, 0u))
		{
			BIOIMGPIOLB(iKDCKHKFJJH.MFAEDABLJDB.IKFKMEDHPLI.PAPJDGEPNMB, 0u);
			return;
		}
		IKDCKHKFJJH = EHMKFMIJBOA.CPHAJOBJLKL(iKDCKHKFJJH.MFAEDABLJDB.IKFKMEDHPLI, 0u);
		if (IKDCKHKFJJH != null)
		{
			IKDCKHKFJJH.MDOEPDEILIN.rotation = iKDCKHKFJJH.MDOEPDEILIN.rotation;
			IKDCKHKFJJH.MDOEPDEILIN.mirror = iKDCKHKFJJH.MDOEPDEILIN.mirror;
			EBLBPCCMANG(IKDCKHKFJJH, iKDCKHKFJJH.MDOEPDEILIN.localPosition + Vector2.right * iKDCKHKFJJH.OIIJCLGOLKF.DPMEPAOLEDB.x * 2f, 801813);
		}
	}

	public void FGDCPAKJOIM(PointerEventData DMLAAAJAFLL)
	{
		if (EHDGAABFIEF)
		{
			EHDGAABFIEF = false;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(!HGDMAFBJOGM);
			if (IKDCKHKFJJH != null)
			{
				EHMKFMIJBOA.DCEAPBACIGD(IKDCKHKFJJH, IKDCKHKFJJH.MDOEPDEILIN.rotation);
			}
			KOHCIDOHBHN();
		}
	}

	public float MMKHDCDGAFJ()
	{
		return 1f;
	}

	public void BPDGKJGCMMO(PointerEventData DMLAAAJAFLL)
	{
		if (EHDGAABFIEF && IKDCKHKFJJH != null && !(Camera.main == null))
		{
			Vector2 PLBJLNMMDCI;
			if (GFInput.touchCount >= 2)
			{
				FLKHFKCODLD();
			}
			else if (EHDNBOBOHGE(DMLAAAJAFLL.position, out PLBJLNMMDCI))
			{
				Vector2 localPosition = IKDCKHKFJJH.MDOEPDEILIN.localPosition;
				IKDCKHKFJJH.MDOEPDEILIN.rotation = FreeStickerWall.NAIBJLBFKPI(NCDHKOIICMB + Vector2.SignedAngle(AJNICOLKKKO - localPosition, PLBJLNMMDCI - localPosition));
				IKDCKHKFJJH.KHHAIAPMDAF();
				KOHCIDOHBHN();
			}
		}
	}

	public void CKIFFKJBKHI(StickerClickDragItem OIAPNLFMIFI)
	{
	}

	private static Rect JBNLKHNAPIJ(Vector2 AHODKMPDNEP, Vector2 HIDMHKCBMGC)
	{
		return Rect.MinMaxRect(Mathf.Min(AHODKMPDNEP.x, HIDMHKCBMGC.x) - 2f, Mathf.Min(AHODKMPDNEP.y, HIDMHKCBMGC.y) - 2f, Mathf.Max(AHODKMPDNEP.x, HIDMHKCBMGC.x) + 2f, Mathf.Max(AHODKMPDNEP.y, HIDMHKCBMGC.y) + 2f);
	}

	private void KOHCIDOHBHN()
	{
		bool flag = HGDMAFBJOGM && IKDCKHKFJJH != null && IKDCKHKFJJH.MFAEDABLJDB != null && IKDCKHKFJJH.MFAEDABLJDB.gameObject.activeSelf;
		bool lOILLEENKPO = !flag || EHMKFMIJBOA.AKDGPIDJFHN(IKDCKHKFJJH, IKDCKHKFJJH.MDOEPDEILIN.localPosition, IKDCKHKFJJH.MDOEPDEILIN.rotation, IKDCKHKFJJH.MDOEPDEILIN.mirror);
		EHMKFMIJBOA.FDJGLPPONLL(flag ? new OCBCMFOBANC?(IKDCKHKFJJH.OIIJCLGOLKF) : ((OCBCMFOBANC?)null), lOILLEENKPO, flag ? IKDCKHKFJJH : null);
		EHMKFMIJBOA.BLOIFAAMCEG(HGDMAFBJOGM, flag ? IKDCKHKFJJH : null);
		if (FDFGILHIDGA == null)
		{
			return;
		}
		if (IKDCKHKFJJH == null || IKDCKHKFJJH.MFAEDABLJDB == null || !IKDCKHKFJJH.MFAEDABLJDB.gameObject.activeSelf || Camera.main == null)
		{
			FDFGILHIDGA.AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		Canvas componentInParent = FDFGILHIDGA.IIOABMACGMK.GetComponentInParent<Canvas>();
		RectTransform rectTransform = FDFGILHIDGA.IIOABMACGMK.parent as RectTransform;
		Rect rect = IKDCKHKFJJH.OIIJCLGOLKF.KLHFEKGGHDN;
		Vector3 position = EHMKFMIJBOA.MEEDMDMIPFM.TransformPoint(new Vector3(rect.center.x, rect.center.y, IKDCKHKFJJH.NKHJDBBCCPL));
		Vector3 vector = Camera.main.WorldToScreenPoint(position);
		if (vector.z <= 0f || rectTransform == null || componentInParent == null)
		{
			FDFGILHIDGA.AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, vector, componentInParent.worldCamera, out var localPoint);
		FDFGILHIDGA.IIOABMACGMK.localPosition = new Vector3(localPoint.x, localPoint.y, 0f);
		Vector3 vector2 = Camera.main.WorldToScreenPoint(EHMKFMIJBOA.MEEDMDMIPFM.TransformPoint(new Vector3(rect.xMin, rect.yMin, IKDCKHKFJJH.NKHJDBBCCPL)));
		Rect rect2 = JBNLKHNAPIJ(HIDMHKCBMGC: Camera.main.WorldToScreenPoint(EHMKFMIJBOA.MEEDMDMIPFM.TransformPoint(new Vector3(rect.xMax, rect.yMax, IKDCKHKFJJH.NKHJDBBCCPL))), AHODKMPDNEP: vector2);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, rect2.min, componentInParent.worldCamera, out var localPoint2);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, rect2.max, componentInParent.worldCamera, out var localPoint3);
		FDFGILHIDGA.IIOABMACGMK.localScale = Vector3.one;
		((RectTransform)FDFGILHIDGA.IIOABMACGMK).sizeDelta = new Vector2(Mathf.Abs(localPoint3.x - localPoint2.x), Mathf.Abs(localPoint3.y - localPoint2.y));
		FDFGILHIDGA.AGHHMENBCAK(IDJOLHPECMD: true);
		FDFGILHIDGA.DHPLLDELCHG(IKDCKHKFJJH, lOILLEENKPO);
	}

	public uint FKJPOBHCLGH(int JFDBEBMJNEE)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public LGNNECOBCMJ(FreeStickerWall JDEPGPMNDLF)
	{
		EHMKFMIJBOA = JDEPGPMNDLF;
	}

	private void LKANDFCFDME()
	{
		MNMONHALFDI = IKDCKHKFJJH.MDOEPDEILIN.localPosition;
		NCDHKOIICMB = IKDCKHKFJJH.MDOEPDEILIN.rotation;
		CJEMFHIHFHL = IKDCKHKFJJH.MDOEPDEILIN.mirror;
	}

	public void FHDEKAPOBLL(PointerEventData DMLAAAJAFLL)
	{
		if (IKDCKHKFJJH != null && IKDCKHKFJJH.HFMEINEPBBE == COAFAECBGHI.Circle && !IKDCKHKFJJH.MFAEDABLJDB.IKFKMEDHPLI.CGCDEOAOIAO)
		{
			LKANDFCFDME();
			if (EHDNBOBOHGE(DMLAAAJAFLL.position, out AJNICOLKKKO))
			{
				EHDGAABFIEF = true;
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(KBMCMMKGLBK: true);
			}
		}
	}

	public void GJCOODMPONI()
	{
		if (IKDCKHKFJJH != null && !IKDCKHKFJJH.MFAEDABLJDB.IKFKMEDHPLI.ONNHDJNINMJ && !IKDCKHKFJJH.MFAEDABLJDB.OKLIOBFOMNI)
		{
			LKANDFCFDME();
			EHMKFMIJBOA.OCIELCIDCJJ(IKDCKHKFJJH);
			KOHCIDOHBHN();
		}
	}

	private bool EHDNBOBOHGE(Vector2 CKGHCEKCCJG, out Vector2 PLBJLNMMDCI)
	{
		PLBJLNMMDCI = default;
		if (Camera.main == null || EHMKFMIJBOA.MEEDMDMIPFM == null)
		{
			return false;
		}
		Ray ray = Camera.main.ScreenPointToRay(CKGHCEKCCJG);
		if (!new Plane(EHMKFMIJBOA.MEEDMDMIPFM.forward, EHMKFMIJBOA.MEEDMDMIPFM.position).Raycast(ray, out var enter) || enter < 0f)
		{
			return false;
		}
		Vector3 vector = EHMKFMIJBOA.MEEDMDMIPFM.InverseTransformPoint(ray.GetPoint(enter));
		if (!HDPDHEEPPCE.KHJMECKLPGG(vector.x) || !HDPDHEEPPCE.KHJMECKLPGG(vector.y))
		{
			return false;
		}
		PLBJLNMMDCI = vector;
		return true;
	}

	private void BHNGFOKMCNL(Transform IMJEPJKHLDA, bool PBJHLBAFNMG, Vector2 CKGHCEKCCJG)
	{
		if (!HGDMAFBJOGM || GFInput.touchCount >= 2)
		{
			return;
		}
		FLKHFKCODLD();
		IKDCKHKFJJH = null;
		NCLKOJGHIFA = false;
		DKCDILOEFKD = false;
		AJNICOLKKKO = CKGHCEKCCJG;
		if (PBJHLBAFNMG)
		{
			StickerClickDragItem component = IMJEPJKHLDA.GetComponent<StickerClickDragItem>();
			if (component == null)
			{
				return;
			}
			uint fODFCDFMHCG = (component.OKLIOBFOMNI ? component.FHIOIPCEOKC : 0u);
			if (!EHMKFMIJBOA.MGNHEFDOHCB(component.IKFKMEDHPLI, fODFCDFMHCG))
			{
				BIOIMGPIOLB(component.IKFKMEDHPLI.PAPJDGEPNMB, fODFCDFMHCG);
				return;
			}
			IKDCKHKFJJH = EHMKFMIJBOA.CPHAJOBJLKL(component.IKFKMEDHPLI, fODFCDFMHCG);
			if (IKDCKHKFJJH == null)
			{
				return;
			}
			IKDCKHKFJJH.MFAEDABLJDB.gameObject.SetActive(value: false);
			MIGGAKCDNIN = Vector2.zero;
		}
		else
		{
			if (Camera.main == null)
			{
				return;
			}
			Ray ray = Camera.main.ScreenPointToRay(CKGHCEKCCJG);
			float maxDistance = float.MaxValue;
			foreach (FreeStickerWall.JPFGGEFGCEG item in EHMKFMIJBOA.Items)
			{
				BoxCollider component2 = item.MFAEDABLJDB.GetComponent<BoxCollider>();
				if (item.CMGJMNLMCPC && component2 != null && component2.Raycast(ray, out var hitInfo, maxDistance))
				{
					maxDistance = hitInfo.distance;
					IKDCKHKFJJH = item;
				}
			}
			if (IKDCKHKFJJH == null)
			{
				NCLKOJGHIFA = true;
				FDFGILHIDGA?.AGHHMENBCAK(IDJOLHPECMD: false);
				return;
			}
			if (!EHDNBOBOHGE(CKGHCEKCCJG, out var PLBJLNMMDCI))
			{
				IKDCKHKFJJH = null;
				return;
			}
			MIGGAKCDNIN = IKDCKHKFJJH.MDOEPDEILIN.localPosition - PLBJLNMMDCI;
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(KBMCMMKGLBK: true);
		LKANDFCFDME();
		KOHCIDOHBHN();
	}

	private void EBLBPCCMANG(FreeStickerWall.JPFGGEFGCEG OIAPNLFMIFI, Vector2 JKHBNJIDIBE, int CCNKFFAOBOL)
	{
		if (EHMKFMIJBOA.GLBOFIHACLD(OIAPNLFMIFI, JKHBNJIDIBE, out var OPADFCOKLIM))
		{
			OIAPNLFMIFI.MDOEPDEILIN.localPosition = OPADFCOKLIM;
			OIAPNLFMIFI.MFAEDABLJDB.gameObject.SetActive(value: true);
			if (EHMKFMIJBOA.COAJIAIFHLN(OIAPNLFMIFI))
			{
				LKANDFCFDME();
				KOHCIDOHBHN();
				return;
			}
		}
		EHMKFMIJBOA.BPHECINOEEH(OIAPNLFMIFI);
		IKDCKHKFJJH = null;
		FDFGILHIDGA?.AGHHMENBCAK(IDJOLHPECMD: false);
		HHFFFELNHFH(CCNKFFAOBOL);
	}

	private void KCCFLHAEGFG()
	{
		if (IKDCKHKFJJH != null)
		{
			if (!IKDCKHKFJJH.CMGJMNLMCPC)
			{
				EHMKFMIJBOA.BPHECINOEEH(IKDCKHKFJJH);
				IKDCKHKFJJH = null;
				return;
			}
			IKDCKHKFJJH.MDOEPDEILIN.localPosition = MNMONHALFDI;
			IKDCKHKFJJH.MDOEPDEILIN.rotation = NCDHKOIICMB;
			IKDCKHKFJJH.MDOEPDEILIN.mirror = CJEMFHIHFHL;
			IKDCKHKFJJH.KHHAIAPMDAF();
		}
	}

	public void Update()
	{
		if (GFInput.touchCount >= 2 && (JKJPIGNMGBG || EHDGAABFIEF))
		{
			FLKHFKCODLD();
		}
		KOHCIDOHBHN();
	}

	public void JHOCKKGGJHB(List<int> CJGGMGEDAPJ, bool JCECOLIPJCB)
	{
	}

	private void BIOIMGPIOLB(uint PHJKLBOLCNI, uint FODFCDFMHCG)
	{
		if (FODFCDFMHCG == 0 && !EHMKFMIJBOA.ACLGIJCHDAB())
		{
			PDOCNHDPILG.DLPJCGHFIBL(LCHIIKEKINL.LPIDLEJDGIB);
		}
		else
		{
			HHFFFELNHFH(CKGOHEAIACG.HDEIANKJOOA(PHJKLBOLCNI));
		}
	}

	public void JPBHBJMEBGO()
	{
		if (IKDCKHKFJJH != null && !IKDCKHKFJJH.MFAEDABLJDB.IKFKMEDHPLI.CGCDEOAOIAO)
		{
			LKANDFCFDME();
			EHMKFMIJBOA.DCEAPBACIGD(IKDCKHKFJJH, IKDCKHKFJJH.MDOEPDEILIN.rotation + 90f);
			KOHCIDOHBHN();
		}
	}

	public EPFKIBBIEGH LNNOAFIDNEL(int JFDBEBMJNEE)
	{
		return EPFKIBBIEGH.Empty;
	}

	public void OCHEEHEMFOP(bool DOPNDNCHIAB, bool KGDEIOGMOMH = true)
	{
		FLKHFKCODLD();
		HGDMAFBJOGM = DOPNDNCHIAB;
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(!DOPNDNCHIAB);
		if (KGDEIOGMOMH)
		{
			EHMKFMIJBOA.KMMLLIOPPNN(DOPNDNCHIAB);
		}
		IKDCKHKFJJH = null;
		EHMKFMIJBOA.FDJGLPPONLL(null);
		EHMKFMIJBOA.BLOIFAAMCEG(DOPNDNCHIAB, null);
		FDFGILHIDGA?.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void BGHDKLHLGAE(IBLDPOHLPNP FDLHPABKAIH)
	{
		FLKHFKCODLD();
		FDFGILHIDGA?.AGHHMENBCAK(IDJOLHPECMD: false);
		FDFGILHIDGA = FDLHPABKAIH;
		FDLHPABKAIH.NMOMHHPIHIB(this);
		FDLHPABKAIH.AGHHMENBCAK(IDJOLHPECMD: false);
		IKDCKHKFJJH = null;
	}

	public void Dispose()
	{
		FLKHFKCODLD();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.GJMJHADOJFE(KBMCMMKGLBK: false);
		foreach (StickerDragHelper item in PEOIPDAIGAJ)
		{
			if (!(item == null))
			{
				item.onMousePointerDown = null;
				item.onMouseClick = null;
				item.onBeginDrag = null;
				item.onDrag = null;
				item.onEndDrag = null;
				item.onCancelDrag = null;
			}
		}
		PEOIPDAIGAJ.Clear();
		IKDCKHKFJJH = null;
		FDFGILHIDGA?.AGHHMENBCAK(IDJOLHPECMD: false);
		FDFGILHIDGA = null;
	}
}
