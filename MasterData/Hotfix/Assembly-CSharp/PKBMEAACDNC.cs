using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class PKBMEAACDNC
{
	public class CPLBBAONDED
	{
		private const string HAHBOOIPBJM = "{0}_FadeIn";

		private const string DFIDJDLGNGL = "{0}_FadeOut";

		public RectTransform GLDNEEPFKBM;

		public RectTransform PHNFNAAHDKH;

		private Text KCPDIIAOLFM;

		private Image ILEJAOBKNLC;

		private Animator OKFLJFIDGIM;

		private int CMEGGJIACEG;

		private Color PDJKAAOBEIB;

		[CompilerGenerated]
		private bool ENGPPNFKDCM__BackingField;

		public bool NEMLINKNEIO
		{
			[CompilerGenerated]
			get
			{
				return ENGPPNFKDCM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ENGPPNFKDCM__BackingField = value;
			}
		}

		public void EHGBIOKEKLC(bool LBJDCAEGOIE)
		{
			NEMLINKNEIO = LBJDCAEGOIE;
			Color pDJKAAOBEIB = PDJKAAOBEIB;
			pDJKAAOBEIB.a = (LBJDCAEGOIE ? DMAIBPDOCDD.PBKBLLLCGDI.PNOFMGLCHJJ : PDJKAAOBEIB.a);
			ILEJAOBKNLC.color = pDJKAAOBEIB;
			PHNFNAAHDKH.gameObject.SetActive(LBJDCAEGOIE);
		}

		public void DCGKBKCBBCI(Sprite IFECOKPIPNB)
		{
			ILEJAOBKNLC.sprite = IFECOKPIPNB;
		}

		public void IOEJPFKCHKD(string EFBNCCHMFCE)
		{
			KCPDIIAOLFM.text = EFBNCCHMFCE;
		}

		public bool AOGOILLLLJN(int FKBBOPHFHMA, bool KOIOGLNOFPH = false)
		{
			if (!KOIOGLNOFPH && CMEGGJIACEG == FKBBOPHFHMA)
			{
				return false;
			}
			CMEGGJIACEG = FKBBOPHFHMA;
			return true;
		}

		public void NIKDLGHJKDO(int NCKJEFLCKJB)
		{
			if (!(OKFLJFIDGIM == null))
			{
				string trigger = string.Format((NCKJEFLCKJB == 1) ? "{0}_FadeIn" : "{0}_FadeOut", CMEGGJIACEG);
				OKFLJFIDGIM.SetTrigger(trigger);
			}
		}

		public CPLBBAONDED(GameObject PJIBLJBPEAO)
		{
			GLDNEEPFKBM = PJIBLJBPEAO.GetComponent<RectTransform>();
			Transform transform = PJIBLJBPEAO.transform;
			PHNFNAAHDKH = transform.Find("Icon_ArrowAirection").GetComponent<RectTransform>();
			KCPDIIAOLFM = transform.Find("GrpNum/Text_Num").GetComponent<Text>();
			ILEJAOBKNLC = transform.Find("Icon_Mark1").GetComponent<Image>();
			OKFLJFIDGIM = transform.GetComponent<Animator>();
			OKFLJFIDGIM.keepAnimatorControllerStateOnDisable = true;
			PDJKAAOBEIB = ILEJAOBKNLC.color;
		}
	}

	private Dictionary<uint, CPLBBAONDED> JOIGBODPCEI = new Dictionary<uint, CPLBBAONDED>();

	private EDOHDEOGEMI JGGKJKDCCHD;

	private BDMBBEEBBJP MIBPPPFCKEE;

	private string HPNHJNDDDDN;

	private HGELPKFCDEB APGOKKJEBPC;

	private Camera NPDMJDHNAMK
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}
	}

	public void HBCCIIGBIFP(uint IHCHOJFOAAJ, int? NCKJEFLCKJB)
	{
		if (JOIGBODPCEI.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			if (NCKJEFLCKJB.HasValue)
			{
				value.AOGOILLLLJN(NCKJEFLCKJB.Value, KOIOGLNOFPH: true);
			}
			value.NIKDLGHJKDO(2);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object data) =>
			{
				Object.DestroyImmediate((data as CPLBBAONDED).GLDNEEPFKBM.gameObject);
			}, value);
			JOIGBODPCEI.Remove(IHCHOJFOAAJ);
		}
	}

	public void FAMCGCDDACA(Dictionary<uint, EPGBMPBMCMA> JIOHEAJCIKL)
	{
		foreach (KeyValuePair<uint, CPLBBAONDED> item3 in JOIGBODPCEI)
		{
			if (!JIOHEAJCIKL.TryGetValue(item3.Key, out var value))
			{
				continue;
			}
			CPLBBAONDED value2 = item3.Value;
			RectTransform gLDNEEPFKBM = value2.GLDNEEPFKBM;
			if (gLDNEEPFKBM.gameObject.activeInHierarchy)
			{
				Vector3 vector = value.JCCIHFHEHOM();
				Vector3 vector2 = DMAIBPDOCDD.CNEGNMJOJDI.IDIFDAKBCOE.WorldToScreenPoint(vector);
				bool flag = JGGKJKDCCHD.PDCEPMPBDBB(vector2);
				if (flag != value2.NEMLINKNEIO)
				{
					value2.EHGBIOKEKLC(flag);
				}
				if (flag)
				{
					(Vector3 screenPos, float angleZ) tuple = JGGKJKDCCHD.HHOHPHEFKBK(vector, vector2, flag);
					Vector3 item = tuple.screenPos;
					float item2 = tuple.angleZ;
					vector2 = item;
					value2.PHNFNAAHDKH.localEulerAngles = new Vector3(0f, 0f, item2);
				}
				Vector3 vector3 = vector - MIBPPPFCKEE.COAJIAIFHLN.NNIKPDKALCI;
				RectTransformUtility.ScreenPointToLocalPointInRectangle(APGOKKJEBPC.LCOCFLDABAJ, vector2, NPDMJDHNAMK, out var localPoint);
				gLDNEEPFKBM.anchoredPosition = localPoint;
				string eFBNCCHMFCE = string.Format(HPNHJNDDDDN, (int)vector3.magnitude);
				value2.IOEJPFKCHKD(eFBNCCHMFCE);
			}
		}
	}

	private void PCKGMFBEJBA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		foreach (CPLBBAONDED value in JOIGBODPCEI.Values)
		{
			value.NIKDLGHJKDO(1);
		}
	}

	public void GCOIBHGFMOC()
	{
		JOIGBODPCEI.Clear();
		LINGBHFODCF();
	}

	public void NAFEPAEHFDK(uint IHCHOJFOAAJ, LLJHFDJMNJB AKIINMPBPHP)
	{
		LLJHFDJMNJB lLJHFDJMNJB = AKIINMPBPHP.Clone() as LLJHFDJMNJB;
		CPLBBAONDED cPLBBAONDED = new CPLBBAONDED(APGOKKJEBPC.JFFAGHMPGNK(lLJHFDJMNJB.INNMEIDPAPA));
		Sprite iFECOKPIPNB = CKABOMNFOLJ.EOOJPPCBNLE<Sprite>(JIHMNDGPNMF.IOGKBLJBFIL(string.Format(DMAIBPDOCDD.PBKBLLLCGDI.AKNHIEINMBC, lLJHFDJMNJB.CJCKOKJLBBL)));
		cPLBBAONDED.DCGKBKCBBCI(iFECOKPIPNB);
		JOIGBODPCEI.set_Item(IHCHOJFOAAJ, cPLBBAONDED);
	}

	private void FGJBANIBOHB()
	{
		MessageSystemEx messageSystemEx = Singleton<MessageSystemEx>.Instance;
		messageSystemEx.AddListener(1110004u, PCKGMFBEJBA);
		messageSystemEx.AddListener(110032u, PCKGMFBEJBA);
		messageSystemEx.AddListener(110045u, PCKGMFBEJBA);
	}

	private void GDFIBFEANOH()
	{
		float nJMFAFGLCED = (float)LKPKEOCIFAI.FNDKCHDODEH.JJLEAMGNHPC;
		float oJLPLMFIJGM = (float)LKPKEOCIFAI.FNDKCHDODEH.DPNNHMCMDHK;
		JGGKJKDCCHD = new EDOHDEOGEMI(Screen.width, Screen.height, nJMFAFGLCED, oJLPLMFIJGM);
	}

	private void LINGBHFODCF()
	{
		MessageSystemEx messageSystemEx = Singleton<MessageSystemEx>.Instance;
		messageSystemEx.RemoveListener(1110004u, PCKGMFBEJBA);
		messageSystemEx.RemoveListener(110032u, PCKGMFBEJBA);
		messageSystemEx.RemoveListener(110045u, PCKGMFBEJBA);
	}

	public void LPGHBBNLIFA(PFEJOJFDBCN HKJJCBCNLNA)
	{
		APGOKKJEBPC = HKJJCBCNLNA as HGELPKFCDEB;
		GDFIBFEANOH();
		HPNHJNDDDDN = HOMJKCMHFCE.OEFJKLGKDEC(903480);
		MIBPPPFCKEE = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
		FGJBANIBOHB();
	}

	public void MLLCPJNACFE(uint FGPMAENBCIF, int FKBBOPHFHMA)
	{
		if (JOIGBODPCEI.TryGetValue(FGPMAENBCIF, out var value) && value.AOGOILLLLJN(FKBBOPHFHMA))
		{
			value.NIKDLGHJKDO(1);
		}
	}
}
