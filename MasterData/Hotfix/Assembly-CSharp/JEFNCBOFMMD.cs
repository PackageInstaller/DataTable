using System.Diagnostics;
using CommonFrameWork;
using GF2.GM;
using GF2.Message;
using UnityEngine;

public class JEFNCBOFMMD
{
	private long JHBFOPPBOFC;

	private SimpleLine KJBABHPBJPN;

	private CombatReporterPanel PFCHJOAMBGH;

	private Transform ALCADABCODH;

	private void HHIIMINIFKL()
	{
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.HandOfGod))
		{
			if (KJBABHPBJPN == null)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
				gameObject.GetComponent<MeshRenderer>().enabled = false;
				KJBABHPBJPN = gameObject.AddComponent<SimpleLine>();
			}
			if (GFInput.GetMouseButtonDown(2))
			{
				FOHLPBCEFAP();
			}
			if (GFInput.GetMouseButton(2) && JHBFOPPBOFC != 0L)
			{
				NKDFLLOLEDL();
			}
			if (GFInput.GetMouseButtonUp(2) && JHBFOPPBOFC != 0L)
			{
				JLJNDBMBGBP(JHBFOPPBOFC);
			}
		}
	}

	[Conditional("DEBUG")]
	public void Update()
	{
		HHIIMINIFKL();
		OGEMJOOOCFH();
	}

	[Conditional("DEBUG_MODEL")]
	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(9000001u, JLINELCIIIE);
		Object.Destroy(PFCHJOAMBGH);
	}

	private void AILNAOEHPPO()
	{
		if (PFCHJOAMBGH == null)
		{
			Singleton<JIHMNDGPNMF>.Instance.FAFMDKNLKKH("Combat/other/CombatReporter.prefab", CEEBHMGGGEN);
			return;
		}
		OMGDEJNHOGM();
		PFCHJOAMBGH.FJCKNDEFDKB();
	}

	private void CEEBHMGGGEN(string AJHOHMNKFJH, Object MHKAFCPGLBK, object KBPOAHCNKOE)
	{
		PFCHJOAMBGH = ((GameObject)MHKAFCPGLBK).GetComponent<CombatReporterPanel>();
		PFCHJOAMBGH.NPDMGKJOMDO();
		OMGDEJNHOGM();
	}

	[Conditional("DEBUG_MODEL")]
	public void NPDMGKJOMDO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(9000001u, JLINELCIIIE);
	}

	private void JLJNDBMBGBP(long LAPHKKDGLKP)
	{
		Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
		if (!(camera == null))
		{
			OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
			if (oGNDAJIEOHA != null && oGNDAJIEOHA.IMGJCKONECM != null)
			{
				Vector2 vector = GFInput.mousePosition;
				NCNLJOAEJGK nCNLJOAEJGK = LAPHFPGPNCG.EBENBDHIDGB(camera, oGNDAJIEOHA.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL, vector.x, vector.y, out var _);
				Singleton<MessageSystemEx>.Instance.SendMessage(230009u, LAPHKKDGLKP, nCNLJOAEJGK.GPNEDNDNELJ);
				JHBFOPPBOFC = 0L;
				KJBABHPBJPN.gameObject.SetActive(value: false);
			}
		}
	}

	private void JLINELCIIIE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AILNAOEHPPO();
	}

	private void OMGDEJNHOGM()
	{
		if (ALCADABCODH == null)
		{
			ALCADABCODH = GameObject.Find("UICanvasRoot/Canvas/BattleUI").transform;
		}
		PFCHJOAMBGH.transform.SetParent(ALCADABCODH);
		RectTransform component = PFCHJOAMBGH.GetComponent<RectTransform>();
		component.anchoredPosition = Vector2.zero;
		component.localPosition = Vector3.zero;
		component.sizeDelta = Vector2.zero;
		component.localScale = Vector3.one;
	}

	public JEFNCBOFMMD()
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

	private void NKDFLLOLEDL()
	{
		Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
		if (!(camera == null))
		{
			OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
			if (oGNDAJIEOHA != null)
			{
				Vector2 vector = GFInput.mousePosition;
				NCNLJOAEJGK nCNLJOAEJGK = LAPHFPGPNCG.EBENBDHIDGB(camera, oGNDAJIEOHA.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL, vector.x, vector.y, out var _);
				FEAOJHGABFL fEAOJHGABFL = oGNDAJIEOHA.DKOAFMOOAJI.PICEMFNAOGB(JHBFOPPBOFC);
				KJBABHPBJPN.gameObject.SetActive(value: true);
				KJBABHPBJPN.startPoint = fEAOJHGABFL.AMPNKEIAONA;
				KJBABHPBJPN.endPoint = nCNLJOAEJGK.DNDDFBCEICN;
			}
		}
	}

	private void FOHLPBCEFAP()
	{
		JHBFOPPBOFC = 0L;
		Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
		if (camera == null)
		{
			return;
		}
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		if (oGNDAJIEOHA == null || oGNDAJIEOHA.IMGJCKONECM == null || JHBFOPPBOFC != 0L)
		{
			return;
		}
		Vector2 vector = GFInput.mousePosition;
		MCKPPIFHLGM mCKPPIFHLGM = oGNDAJIEOHA.IMGJCKONECM.PHOLBPNDNGM;
		if (mCKPPIFHLGM == null)
		{
			return;
		}
		NCNLJOAEJGK nCNLJOAEJGK = LAPHFPGPNCG.EBENBDHIDGB(camera, oGNDAJIEOHA.IMGJCKONECM.JINMJKMEGOE.CPOBJFOOOEL, vector.x, vector.y, out var _);
		if (nCNLJOAEJGK != null)
		{
			long num = mCKPPIFHLGM.HIHGMJKGBID(nCNLJOAEJGK.GPNEDNDNELJ);
			if (num != 0L)
			{
				JHBFOPPBOFC = num;
			}
		}
	}

	private void OGEMJOOOCFH()
	{
		if (Input.GetKey(KeyCode.RightAlt) && Input.GetKey(KeyCode.G) && Singleton<OGNDAJIEOHA>.Instance != null)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIOrderSLGSelectPanel, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		if (Input.GetKey(KeyCode.RightAlt) && Input.GetKeyDown(KeyCode.B) && Singleton<OGNDAJIEOHA>.Instance != null)
		{
			AILNAOEHPPO();
		}
	}
}
