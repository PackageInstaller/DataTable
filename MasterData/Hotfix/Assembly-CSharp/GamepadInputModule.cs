using System.Collections.Generic;
using CommonFrameWork;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UI;

public class GamepadInputModule : PlatformInputModuleBase
{
	public static class MCBJLDHHEFP
	{
		public class FBJDGJEHHNC
		{
			private const float EFJOMMOAJCJ = 0.5f;

			private NDLPBGGFIIO.AMPBGAJFEGK EMAKOKGAOJJ;

			private Vector2 JHLKHHDBEMP;

			private Vector2 AKCNDPCAEIO;

			private int IDJEMEKHPPH;

			private float EOAAPDFIPDN;

			private float LGNDNDDLIPA;

			private Vector2 HMEMFFIJEOJ(Vector2 OMFJJHKHKNC)
			{
				if (Mathf.Approximately(OMFJJHKHKNC.x, 0f) && Mathf.Approximately(OMFJJHKHKNC.y, 0f))
				{
					return Vector2.zero;
				}
				float x = OMFJJHKHKNC.x;
				float y = OMFJJHKHKNC.y;
				float num = Mathf.Abs(x);
				float num2 = Mathf.Abs(y);
				if (num > num2 || Mathf.Approximately(num, num2))
				{
					x = Mathf.Sign(OMFJJHKHKNC.x);
					y = 0f;
				}
				else
				{
					x = 0f;
					y = Mathf.Sign(OMFJJHKHKNC.y);
				}
				return new Vector2(x, y);
			}

			public FBJDGJEHHNC(NDLPBGGFIIO.AMPBGAJFEGK NLKCIKONAAH)
			{
				EMAKOKGAOJJ = NLKCIKONAAH;
			}

			public void HDNIMDBPBFN()
			{
				float unscaledTime = Time.unscaledTime;
				if (unscaledTime >= EOAAPDFIPDN + 0.5f)
				{
					IDJEMEKHPPH = 0;
				}
				EOAAPDFIPDN = unscaledTime;
				JHLKHHDBEMP.x = 0f;
				JHLKHHDBEMP.y = 0f;
				Vector2 vector = NDLPBGGFIIO.NABAGNDJHEK(EMAKOKGAOJJ, out var _);
				if (Mathf.Approximately(vector.x, 0f) && Mathf.Approximately(vector.y, 0f))
				{
					IDJEMEKHPPH = 0;
					return;
				}
				bool flag = IDJEMEKHPPH == 0;
				AKCNDPCAEIO = vector;
				bool flag2 = Vector2.Dot(vector, AKCNDPCAEIO) > 0f;
				if (!flag)
				{
					if (flag2 && IDJEMEKHPPH == 1)
					{
						flag = unscaledTime > LGNDNDDLIPA + current.moveStep1Duration;
					}
					else if (IDJEMEKHPPH > 1)
					{
						flag = unscaledTime > LGNDNDDLIPA + current.moveStep1Duration;
					}
				}
				if (!flag)
				{
					return;
				}
				float magnitude = vector.magnitude;
				if (magnitude >= 0.6f)
				{
					float num = vector.x / magnitude;
					float num2 = vector.y / magnitude;
					int num3 = ((!(num < 0f)) ? 1 : (-1));
					int num4 = ((!(num2 < 0f)) ? 1 : (-1));
					if (num * (float)num3 > current.moveThreashold)
					{
						JHLKHHDBEMP.x = num3;
					}
					if (num2 * (float)num4 > current.moveThreashold)
					{
						JHLKHHDBEMP.y = num4;
					}
				}
				if (JHLKHHDBEMP.x != 0f || JHLKHHDBEMP.y != 0f)
				{
					if (!flag2)
					{
						IDJEMEKHPPH = 0;
					}
					IDJEMEKHPPH++;
					LGNDNDDLIPA = unscaledTime;
				}
			}

			public Vector2 IHNFFIGAHIM()
			{
				return JHLKHHDBEMP;
			}
		}

		private static Dictionary<NDLPBGGFIIO.AMPBGAJFEGK, FBJDGJEHHNC> HEOENBEKABP = new Dictionary<NDLPBGGFIIO.AMPBGAJFEGK, FBJDGJEHHNC>();

		public static FBJDGJEHHNC CHIGLOLAOII(NDLPBGGFIIO.AMPBGAJFEGK NLKCIKONAAH)
		{
			if (HEOENBEKABP.TryGetValue(NLKCIKONAAH, out var value))
			{
				return value;
			}
			value = new FBJDGJEHHNC(NLKCIKONAAH);
			HEOENBEKABP.set_Item(NLKCIKONAAH, value);
			return value;
		}
	}

	private ProfilerMarker CJEDIDHIAGD = new ProfilerMarker("GamepadInputModuleProcess");

	public static GamepadInputModule current;

	private PHOGFDNJFID GBGBMENKGCC;

	private Vector2Int PALNGIABCAP = new Vector2Int(0, 0);

	private int NCBBNNNHIDJ;

	private Vector2 GCAIIHKEPHA = new Vector2(0f, 0f);

	private float NKIHLJMHJEJ;

	public float moveThreashold = 0.38268343f;

	public float moveStep1Duration = 0.5f;

	public float moveStep2Duration = 1f / 9f;

	private HashSet<HIDInputActionBinding> EHKLFGAGOGE;

	public static BPJEGEMLOPH LKCODMINMBB => Singleton<NNIJOGMCHKA>.Instance.EMLACPILNKI().CCHPBMLEGCN.mode;

	public JOEAEEGDMCB BEFLEJOKBMF(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA)
	{
		return GPLIFAJGCBE(EPCAPMFKLCA);
	}

	private void AEFBPJHEMPL()
	{
	}

	public void DNPLAIIOGFG(PHOGFDNJFID GEEIOAEFEIG)
	{
	}

	public override void HMEKFIKMPND()
	{
		if (NCLIFGJMABN.GHPAMKPLBJK())
		{
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
			Input.simulateMouseWithTouches = true;
		}
		for (int i = 0; i < KOOODOBOGBA.FLKLDEEBJEE.Count; i++)
		{
			GPLIFAJGCBE(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i))?.EBIKHOOHOCH();
		}
		HOKJLPADDBM.FBOEBPJGJEM = false;
	}

	private void JJEOBPEJHEG()
	{
	}

	public override void JNFMKNGDHFL(HIDInputActionBinding EKKHGACDHMG)
	{
		EHKLFGAGOGE.Add(EKKHGACDHMG);
	}

	private bool KLLNPGKPJOH(HIDInputActionBinding PEGKPGKABMP)
	{
		NDLPBGGFIIO.HACJFDKDGEB primaryAction = PEGKPGKABMP.PrimaryAction;
		if (primaryAction == NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel)
		{
			if (Singleton<NNIJOGMCHKA>.Instance.PELHPLLNJNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel))
			{
				return false;
			}
			for (int i = 0; i < KOOODOBOGBA.FLKLDEEBJEE.Count; i++)
			{
				HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i));
				if (!Singleton<NNIJOGMCHKA>.Instance.LHLMIEMGDEG(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i)) && hIDInputBindMainPage != null && hIDInputBindMainPage.Status == MPHHOBGBBKB.Hooked && hIDInputBindMainPage.ANMAJOAIGMI())
				{
					return true;
				}
			}
		}
		if (GBGBMENKGCC != null && GBGBMENKGCC.IFKPJJBMAMA(primaryAction))
		{
			return true;
		}
		return false;
	}

	protected override void EIDLJPPAEEK()
	{
		GameRoot.Instance.EBKFKJAHFDH(JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
	}

	public bool PBMNLFJMBPH(JOEAEEGDMCB ALDLAMFEKOG, int PPGCDMEENGI, int LMMCINMBONN)
	{
		if (ALDLAMFEKOG.JGAEEDHJJGJ() == Time.frameCount)
		{
			return true;
		}
		JOEAEEGDMCB jOEAEEGDMCB = ALDLAMFEKOG.OPBAFLIGHLF(PPGCDMEENGI, LMMCINMBONN);
		if (jOEAEEGDMCB != null)
		{
			Graphic graphic = ((ALDLAMFEKOG.HBEEGBFEOLF && !jOEAEEGDMCB.GHAJCPMMLAJ) ? ALDLAMFEKOG.BMMECAIJMGN() : null);
			object obj = ((ALDLAMFEKOG.HBEEGBFEOLF && !jOEAEEGDMCB.GHAJCPMMLAJ) ? ALDLAMFEKOG.ICOGGLOKGGK() : null);
			RectTransform rectTransform = null;
			if (obj is MonoBehaviour monoBehaviour)
			{
				rectTransform = monoBehaviour.GetComponent<RectTransform>();
			}
			if (graphic == null && rectTransform == null)
			{
				jOEAEEGDMCB.GDFHLHNKIPL(JMIBAFKJDJF: true);
				BBEDDCDELON(jOEAEEGDMCB);
				jOEAEEGDMCB.OEMJMBAPGAO();
				ALDLAMFEKOG.GBANMKONEFB();
				return true;
			}
			if (graphic != null)
			{
				Vector3 position = graphic.rectTransform.position;
				jOEAEEGDMCB.GDFHLHNKIPL(JMIBAFKJDJF: true);
				if (jOEAEEGDMCB.OGELFBACAHG(position))
				{
					if (jOEAEEGDMCB.FMKFMGKNOCL() == NavigableGridActiveMode.Replace)
					{
						ALDLAMFEKOG.EBIKHOOHOCH();
					}
					BBEDDCDELON(jOEAEEGDMCB);
				}
				else
				{
					jOEAEEGDMCB.GDFHLHNKIPL(JMIBAFKJDJF: false);
				}
				ALDLAMFEKOG.GBANMKONEFB();
				return true;
			}
			if (rectTransform != null)
			{
				Vector3 position2 = rectTransform.position;
				jOEAEEGDMCB.GDFHLHNKIPL(JMIBAFKJDJF: true);
				if (jOEAEEGDMCB.OGELFBACAHG(position2))
				{
					if (jOEAEEGDMCB.FMKFMGKNOCL() == NavigableGridActiveMode.Replace)
					{
						ALDLAMFEKOG.EBIKHOOHOCH();
					}
					BBEDDCDELON(jOEAEEGDMCB);
				}
				else
				{
					jOEAEEGDMCB.GDFHLHNKIPL(JMIBAFKJDJF: false);
				}
				ALDLAMFEKOG.GBANMKONEFB();
				return true;
			}
		}
		return false;
	}

	private void FHCJIKAAGON()
	{
		for (int i = 0; i < KOOODOBOGBA.FLKLDEEBJEE.Count; i++)
		{
			HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i));
			if (!Singleton<NNIJOGMCHKA>.Instance.LHLMIEMGDEG(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i)) && (!(hIDInputBindMainPage != null) || !hIDInputBindMainPage.CNHFFANOGKF()))
			{
				JOEAEEGDMCB jOEAEEGDMCB = GPLIFAJGCBE(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i));
				if (jOEAEEGDMCB != null && FHCJIKAAGON(jOEAEEGDMCB))
				{
					break;
				}
			}
		}
	}

	public void NHBNEIOBBAJ(MonoBehaviour IEELGIJIDAL, bool ADMMFHHDPOI = false)
	{
		if (PKDGPAJBEAC())
		{
			PAHCEPANCHG.OGFNOGCAKBF(IEELGIJIDAL, ADMMFHHDPOI);
		}
	}

	public void HPLJKFPDDLE(MonoBehaviour IEELGIJIDAL)
	{
		if (PKDGPAJBEAC() && !(IEELGIJIDAL == null))
		{
			PAHCEPANCHG.LLLNKOEOENH(IEELGIJIDAL);
		}
	}

	public void EBIKHOOHOCH(MonoBehaviour IEELGIJIDAL)
	{
		if (PKDGPAJBEAC() && !(IEELGIJIDAL == null))
		{
			PAHCEPANCHG.MEAAOJPGFPI(IEELGIJIDAL);
		}
	}

	public void GPIGJBAODPG(NavigableGridBase JCMPGFFGENB)
	{
		if (!(JCMPGFFGENB == null))
		{
			HIDInputBindMainPage hIDInputBindMainPage = JCMPGFFGENB.IGNIHPPEKHK();
			if ((bool)hIDInputBindMainPage)
			{
				hIDInputBindMainPage.FICECIGOPOH(JCMPGFFGENB);
			}
		}
	}

	private bool JNADANCNAPB(object BPNAMLNEDMJ, HIDInputActionBinding EKKHGACDHMG)
	{
		NDLPBGGFIIO.HACJFDKDGEB primaryAction = EKKHGACDHMG.PrimaryAction;
		if (primaryAction == NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit)
		{
			if (Singleton<NNIJOGMCHKA>.Instance.PELHPLLNJNG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit))
			{
				return false;
			}
			if (BPNAMLNEDMJ is Button iEELGIJIDAL)
			{
				NHBNEIOBBAJ(iEELGIJIDAL, ADMMFHHDPOI: true);
				return true;
			}
			if (BPNAMLNEDMJ is NavigableGridBase { activeMode: NavigableGridActiveMode.Append } navigableGridBase)
			{
				BBEDDCDELON(navigableGridBase);
				return true;
			}
			if (BPNAMLNEDMJ is EMBNEFCNLFN eMBNEFCNLFN)
			{
				eMBNEFCNLFN.DIAOCBNCOLB();
				return true;
			}
		}
		return false;
	}

	private object OFMOMJAOFLB()
	{
		for (int i = 0; i < KOOODOBOGBA.FLKLDEEBJEE.Count; i++)
		{
			JOEAEEGDMCB jOEAEEGDMCB = GPLIFAJGCBE(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i));
			if (jOEAEEGDMCB != null && jOEAEEGDMCB is GFPSNavigableGrid { submitAction: NDLPBGGFIIO.HACJFDKDGEB.None } gFPSNavigableGrid)
			{
				object obj = gFPSNavigableGrid.ICOGGLOKGGK();
				if (obj != null)
				{
					return obj;
				}
			}
		}
		return null;
	}

	private void FMCMKNOCGBK()
	{
		JJEOBPEJHEG();
		HDNIMDBPBFN();
		FHCJIKAAGON();
		DCCLHMNKKJB();
	}

	protected override void GJHNHAPMEBK()
	{
	}

	public void BBEDDCDELON(JOEAEEGDMCB JCMPGFFGENB)
	{
		if (JCMPGFFGENB == null || JCMPGFFGENB.IGNIHPPEKHK() == null)
		{
			return;
		}
		KOOODOBOGBA.OFPKOLFGBEM uIGroup = JCMPGFFGENB.IGNIHPPEKHK().UIGroup;
		JOEAEEGDMCB jOEAEEGDMCB = GPLIFAJGCBE(uIGroup);
		if (jOEAEEGDMCB != JCMPGFFGENB)
		{
			HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(uIGroup);
			HIDInputBindMainPage hIDInputBindMainPage2 = JCMPGFFGENB.IGNIHPPEKHK();
			if (hIDInputBindMainPage == hIDInputBindMainPage2 && JCMPGFFGENB.FMKFMGKNOCL() == NavigableGridActiveMode.Replace && jOEAEEGDMCB != null && jOEAEEGDMCB.AFFJPPPMDLD())
			{
				jOEAEEGDMCB.EBIKHOOHOCH();
			}
			if (JCMPGFFGENB is NavigableGridBase jCMPGFFGENB)
			{
				hIDInputBindMainPage2.JOBHNFGDKEM(jCMPGFFGENB);
			}
		}
	}

	private JOEAEEGDMCB GPLIFAJGCBE(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA)
	{
		HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(EPCAPMFKLCA);
		if (hIDInputBindMainPage != null)
		{
			return hIDInputBindMainPage.OJKIFHFNOOF();
		}
		return null;
	}

	private void DCCLHMNKKJB()
	{
		object obj = OFMOMJAOFLB();
		bool flag = false;
		foreach (HIDInputActionBinding item in EHKLFGAGOGE)
		{
			if (NDLPBGGFIIO.NMEAPNCHJDD(item.PrimaryAction))
			{
				if (obj != null && JNADANCNAPB(obj, item))
				{
					flag = true;
					break;
				}
				if (KLLNPGKPJOH(item))
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			AEFBPJHEMPL();
		}
		AJLFALOAOGM();
	}

	public override void CLMHKIKNFKA()
	{
		if (NCLIFGJMABN.GHPAMKPLBJK())
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
			Input.simulateMouseWithTouches = false;
		}
		HOKJLPADDBM.FBOEBPJGJEM = true;
		EIDLJPPAEEK();
	}

	public override void LPGHBBNLIFA()
	{
		current = this;
		EHKLFGAGOGE = new HashSet<HIDInputActionBinding>();
	}

	public JOEAEEGDMCB BEFLEJOKBMF(HIDInputBindMainPage MAHPHEKDJFC)
	{
		if (MAHPHEKDJFC == null)
		{
			return null;
		}
		return BEFLEJOKBMF(MAHPHEKDJFC.UIGroup);
	}

	private bool FHCJIKAAGON(JOEAEEGDMCB ALDLAMFEKOG)
	{
		if (ALDLAMFEKOG != null)
		{
			bool flag = ALDLAMFEKOG.NDHADJJPAMN(PALNGIABCAP.x, PALNGIABCAP.y);
			if (!flag && ALDLAMFEKOG is GFPSNavigableGrid gFPSNavigableGrid && gFPSNavigableGrid.FODGCMLGBBG())
			{
				Vector2 vector = NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick);
				if (vector.magnitude >= 0.6f)
				{
					PALNGIABCAP.x = (((double)Mathf.Abs(vector.x) > 0.5) ? ((vector.x > 0f) ? 1 : (-1)) : 0);
					PALNGIABCAP.y = (((double)Mathf.Abs(vector.y) > 0.5) ? ((!(vector.y > 0f)) ? 1 : (-1)) : 0);
				}
			}
			if ((PALNGIABCAP.x != 0 || PALNGIABCAP.y != 0) && !flag)
			{
				if (!ALDLAMFEKOG.IJAMOBGGLAC(new Vector2Int(PALNGIABCAP.x, PALNGIABCAP.y)))
				{
					return true;
				}
				if (PBMNLFJMBPH(ALDLAMFEKOG, PALNGIABCAP.x, PALNGIABCAP.y))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void DJDHCBOKDCK()
	{
		FMCMKNOCGBK();
		EHKLFGAGOGE.Clear();
		DELDAFAAHMO.Clear();
	}

	private void AJLFALOAOGM()
	{
		for (int i = 0; i < KOOODOBOGBA.FLKLDEEBJEE.Count; i++)
		{
			HIDInputBindMainPage hIDInputBindMainPage = HOKJLPADDBM.OAHODFNJPPH(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i));
			if (!Singleton<NNIJOGMCHKA>.Instance.LHLMIEMGDEG(KOOODOBOGBA.FLKLDEEBJEE.get_Item(i)) && hIDInputBindMainPage != null && hIDInputBindMainPage.Status == MPHHOBGBBKB.Hooked && hIDInputBindMainPage.DNBMGDNAPFO())
			{
				hIDInputBindMainPage.EBPEMFOMHBO();
				break;
			}
		}
	}

	private void HDNIMDBPBFN()
	{
		PALNGIABCAP.x = 0;
		PALNGIABCAP.y = 0;
		float unscaledTime = Time.unscaledTime;
		Vector2 vector = NDLPBGGFIIO.NABAGNDJHEK(NDLPBGGFIIO.AMPBGAJFEGK.LeftStick, out var ADIKGLENNDB);
		bool flag = ADIKGLENNDB && NCBBNNNHIDJ == 0;
		if (Mathf.Approximately(vector.x, 0f) && Mathf.Approximately(vector.y, 0f))
		{
			NCBBNNNHIDJ = 0;
			return;
		}
		bool flag2 = Vector2.Dot(vector, GCAIIHKEPHA) > 0f;
		if (!flag)
		{
			if (flag2 && NCBBNNNHIDJ == 1)
			{
				flag = unscaledTime > NKIHLJMHJEJ + moveStep1Duration;
			}
			else if (NCBBNNNHIDJ > 1)
			{
				flag = unscaledTime > NKIHLJMHJEJ + moveStep2Duration;
			}
		}
		if (!flag)
		{
			return;
		}
		float magnitude = vector.magnitude;
		if (magnitude >= 0.6f)
		{
			float num = vector.x / magnitude;
			float num2 = vector.y / magnitude;
			int num3 = ((!(num < 0f)) ? 1 : (-1));
			int num4 = ((!(num2 < 0f)) ? 1 : (-1));
			if (num * (float)num3 > moveThreashold)
			{
				PALNGIABCAP.x = num3;
			}
			if (num2 * (float)num4 > moveThreashold)
			{
				PALNGIABCAP.y = num4;
			}
		}
		if (PALNGIABCAP.x != 0 || PALNGIABCAP.y != 0)
		{
			if (!flag2)
			{
				NCBBNNNHIDJ = 0;
			}
			NCBBNNNHIDJ++;
			NKIHLJMHJEJ = unscaledTime;
			GCAIIHKEPHA = vector;
		}
		else
		{
			NCBBNNNHIDJ = 0;
		}
	}
}
