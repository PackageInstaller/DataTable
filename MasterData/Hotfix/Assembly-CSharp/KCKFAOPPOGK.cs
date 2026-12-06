using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class KCKFAOPPOGK : global::MMAJNENNFBA<KCKFAOPPOGK>
{
	public abstract class LLCMFDFIEAD : global::LKIEDBJHDOG<KCKFAOPPOGK>
	{
		protected void POKNMPLHGLK(uint EBIKBKEKOHI, global::MKDDICDOMJM<KCKFAOPPOGK> HDHFMFLADDJ)
		{
			POKNMPLHGLK((int)EBIKBKEKOHI, HDHFMFLADDJ);
		}
	}

	private TouchPad EMFKICKDLEK;

	private bool LFHBBEKMOLJ;

	private global::KNKMJFCBJNF<KCKFAOPPOGK> GPMLOFKNPPO;

	private Vector2 JDADGOJMHJA;

	private Transform KNCBDOCBBNN;

	private int NFDOKEJBPFK;

	[CompilerGenerated]
	private bool FDLMHMKMINO__BackingField;

	private bool CHCAPIDKNMN = true;

	public bool DHPNPMMOBDL;

	public TouchPad MHONLICDDJJ => EMFKICKDLEK;

	public bool NMBFAHLNFFF
	{
		[CompilerGenerated]
		get
		{
			return FDLMHMKMINO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FDLMHMKMINO__BackingField = value;
		}
	}

	public bool BCMAIJFKEEF
	{
		get
		{
			return CHCAPIDKNMN;
		}
		set
		{
			CHCAPIDKNMN = value;
		}
	}

	public bool KEBMABNPABM
	{
		get
		{
			return LFHBBEKMOLJ;
		}
		set
		{
			LFHBBEKMOLJ = value;
		}
	}

	public event OMGODOJBKKM IJCBFELFGGC;

	public event GOOHIANAIAM FDMKNGNFHJC;

	public event OMGODOJBKKM NHFANPHGCOD;

	public event Action BOJPFIKEOBN;

	public event HLLKGCFLJNO NPIJFDHBCOF;

	public event PHELPJFFHBE NEJDFHJHFGB;

	public event Action KEODKKCHOLO;

	public event FMALKNAEFPO GKFKNEJDNNC;

	public event Action CKCABIBMEJP;

	public event OMGODOJBKKM DBNCFEEOGDP;

	public event GOOHIANAIAM MGGPHFKEMJO;

	public event OMGODOJBKKM LMHNAJHJAHH;

	public event Action DJPDMKNDLEI;

	private void EJBCJFAFLBP()
	{
		int touchCount = GFInput.touchCount;
		if (touchCount != 1 && touchCount != 2 && touchCount == 0)
		{
			JDADGOJMHJA = Vector2.zero;
			CLOIGAPKOJL(0u);
		}
	}

	public TouchPad DEMGDPBGADO(string MBFGMCLCHKC)
	{
		if (EMFKICKDLEK == null || !EMFKICKDLEK.gameObject.activeInHierarchy)
		{
			Transform transform = Singleton<KOOODOBOGBA>.Instance.LCLMCDEGNKG.Find("TouchPad");
			if (transform == null)
			{
				return null;
			}
			TouchPad component = transform.GetComponent<TouchPad>();
			component.DEMGDPBGADO(1f);
			DJKKOBENJEK(component);
		}
		return EMFKICKDLEK;
	}

	public void KELIHLCOCIH(Vector2 PLBJLNMMDCI)
	{
		DBNCFEEOGDP?.Invoke(PLBJLNMMDCI);
	}

	public override void CLOLOIGJNFF()
	{
		NMBFAHLNFFF = true;
		KEBMABNPABM = true;
		GPMLOFKNPPO = global::KNKMJFCBJNF<KCKFAOPPOGK>.CPHAJOBJLKL("InputFsm", this, null, new MJPAFHPKOOO(), new CNBIMGCGEIC(), new CJAHMNEELJA(), new IEKMJBOFBMA(), new MDLOGLCNEJN(), new IELCLEDKMPG(), new ONFHPDDOIPC(), new PADAAPGDMCD());
		GPMLOFKNPPO.Start<MJPAFHPKOOO>();
	}

	public void BKICADLPEDF()
	{
		KEODKKCHOLO?.Invoke();
	}

	public void EHDPOBBHDML(float EIKCADFNADP)
	{
		if (BCMAIJFKEEF && NEJDFHJHFGB != null)
		{
			NEJDFHJHFGB(EIKCADFNADP);
		}
	}

	public Vector2 HANAAILBLBF()
	{
		return JDADGOJMHJA;
	}

	public void DFBAAIJOCBL(float DLGKCNPIMMD, float EIKCADFNADP)
	{
		GKFKNEJDNNC?.Invoke(DLGKCNPIMMD, EIKCADFNADP);
	}

	public void PMGNLAAMHCO()
	{
		if (DJPDMKNDLEI != null)
		{
			DJPDMKNDLEI();
		}
	}

	public void HKFMPDFDGAC()
	{
		CKCABIBMEJP?.Invoke();
	}

	public void CABBBFHHILF(Vector2 PLBJLNMMDCI, Vector2 MKEMAJFGGCH)
	{
		MGGPHFKEMJO?.Invoke(PLBJLNMMDCI, MKEMAJFGGCH);
	}

	public void DJKKOBENJEK(TouchPad MJPCPFGKPMJ)
	{
		EMFKICKDLEK = MJPCPFGKPMJ;
	}

	private void NEDNBFJOHEC()
	{
		if (GFInput.GetMouseButtonDown(0) || GFInput.GetMouseButtonUp(0) || GFInput.GetMouseButton(0))
		{
			return;
		}
		if (GFInput.GetMouseButtonDown(1))
		{
			_ = Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD;
			return;
		}
		if (GFInput.GetMouseButtonUp(1))
		{
			_ = Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD;
			return;
		}
		if (GFInput.GetMouseButton(1))
		{
			_ = Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD;
			return;
		}
		if (Input.GetAxis("Mouse ScrollWheel") != 0f)
		{
			if (!Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD)
			{
				EHDPOBBHDML(Input.GetAxis("Mouse ScrollWheel"));
				NFDOKEJBPFK = 3;
			}
			return;
		}
		CLOIGAPKOJL(0u);
		JDADGOJMHJA = Vector2.zero;
		if (NFDOKEJBPFK > 0)
		{
			NFDOKEJBPFK--;
			if (NFDOKEJBPFK == 0)
			{
				PMGNLAAMHCO();
			}
		}
	}

	public void JJBCCLFJNIK(Vector2 CDNBFBNDOAL, Vector2 MKEMAJFGGCH)
	{
		if (FDMKNGNFHJC != null)
		{
			FDMKNGNFHJC(CDNBFBNDOAL, MKEMAJFGGCH);
		}
	}

	public TouchPad DEMGDPBGADO()
	{
		if (EMFKICKDLEK == null || !EMFKICKDLEK.gameObject.activeInHierarchy)
		{
			KNCBDOCBBNN = Singleton<KOOODOBOGBA>.Instance.BANBOOHPDGP.transform;
			if (KNCBDOCBBNN == null)
			{
				return null;
			}
			TouchPad component = KNCBDOCBBNN.GetComponent<TouchPad>();
			KNCBDOCBBNN.GetComponent<CanvasRenderer>().cullTransparentMesh = true;
			Graphic[] components = KNCBDOCBBNN.GetComponents<Graphic>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].color = new Color(1f, 1f, 1f, 0f);
			}
			component.DEMGDPBGADO(1f);
			DJKKOBENJEK(component);
		}
		EMFKICKDLEK?.gameObject?.SetActive(value: true);
		return EMFKICKDLEK;
	}

	public void OnDrag(Vector2 HIBJHKBGELE)
	{
		if (GFInput.touchCount <= 1)
		{
			CLOIGAPKOJL(2u, HIBJHKBGELE);
		}
		else if (GFInput.touchCount == 2)
		{
			FKHDPGIIOGM();
		}
	}

	private void CLOIGAPKOJL(uint EBIKBKEKOHI, object KADMGCKFHND = null)
	{
		GPMLOFKNPPO.CLOIGAPKOJL(this, (int)EBIKBKEKOHI, KADMGCKFHND);
	}

	public void LIFMAKIDOIC(Vector2 HIBJHKBGELE)
	{
		JDADGOJMHJA = HIBJHKBGELE;
		LAMDHKACOKG lAMDHKACOKG = new LAMDHKACOKG
		{
			AAOPHNMCDBF = HIBJHKBGELE,
			MLBGGGPCBLM = HIBJHKBGELE
		};
		CLOIGAPKOJL(4u, lAMDHKACOKG);
	}

	public void NBFBHIHMHDB(Vector2 CDNBFBNDOAL)
	{
		if (NHFANPHGCOD != null)
		{
			NHFANPHGCOD(CDNBFBNDOAL);
		}
	}

	public void MPGHEACPBPN(Vector2 HIBJHKBGELE)
	{
		JDADGOJMHJA = HIBJHKBGELE;
		LAMDHKACOKG lAMDHKACOKG = new LAMDHKACOKG
		{
			AAOPHNMCDBF = HIBJHKBGELE,
			MLBGGGPCBLM = HIBJHKBGELE
		};
		CLOIGAPKOJL(4u, lAMDHKACOKG);
	}

	public void FJKPHKGNIPE(Vector2 PLBJLNMMDCI)
	{
		LMHNAJHJAHH?.Invoke(PLBJLNMMDCI);
	}

	public void PJAGHCHBCJF()
	{
		if (BOJPFIKEOBN != null)
		{
			BOJPFIKEOBN();
		}
	}

	public override void HIMGLOBHPPI()
	{
		if (NMBFAHLNFFF)
		{
			if (Input.anyKeyDown)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1009u, this, GFInput.mousePosition);
			}
			NEDNBFJOHEC();
			GPMLOFKNPPO.Update(Time.deltaTime, Time.unscaledDeltaTime);
		}
	}

	public override void AOLIBMFIGEL()
	{
		base.AOLIBMFIGEL();
		GPMLOFKNPPO.KDJGOAOGOLM();
	}

	public void PMKOKONONOB(Vector2 HIBJHKBGELE)
	{
		if (GFInput.touchCount <= 1)
		{
			JDADGOJMHJA = HIBJHKBGELE;
			CLOIGAPKOJL(1u, HIBJHKBGELE);
		}
		else if (GFInput.touchCount == 2)
		{
			FKHDPGIIOGM();
		}
	}

	public void HMKAPIPMIPJ(Vector2 HIBJHKBGELE)
	{
		JDADGOJMHJA = HIBJHKBGELE;
		LAMDHKACOKG lAMDHKACOKG = new LAMDHKACOKG
		{
			AAOPHNMCDBF = HIBJHKBGELE,
			MLBGGGPCBLM = HIBJHKBGELE
		};
		CLOIGAPKOJL(4u, lAMDHKACOKG);
	}

	private void FKHDPGIIOGM()
	{
		if (KEBMABNPABM)
		{
			Touch touch = GFInput.GetTouch(0);
			Touch touch2 = GFInput.GetTouch(1);
			LAMDHKACOKG lAMDHKACOKG = new LAMDHKACOKG
			{
				AAOPHNMCDBF = touch.position,
				MLBGGGPCBLM = touch2.position
			};
			CLOIGAPKOJL(4u, lAMDHKACOKG);
		}
	}

	public void LPJJHDJELFO(Vector2 HIBJHKBGELE)
	{
		if (GFInput.touchCount <= 1)
		{
			JDADGOJMHJA = HIBJHKBGELE;
			CLOIGAPKOJL(3u, HIBJHKBGELE);
		}
		else if (GFInput.touchCount == 2)
		{
			FKHDPGIIOGM();
		}
	}

	public void ACBMPDLGHJG()
	{
		if (EMFKICKDLEK != null)
		{
			EMFKICKDLEK.gameObject?.SetActive(value: false);
		}
	}

	public void CPEKJKIBFBA(Vector2 CDNBFBNDOAL)
	{
		if (IJCBFELFGGC != null)
		{
			IJCBFELFGGC(CDNBFBNDOAL);
		}
	}

	public void IADCBOFCHGM(Vector2 JFALBMDDMJM, int CBGFDCIAHJH)
	{
		if (NPIJFDHBCOF != null)
		{
			NPIJFDHBCOF(JFALBMDDMJM, CBGFDCIAHJH);
		}
	}

	public void CLMHKIKNFKA(bool OKNHELJJGAC)
	{
		if (KNCBDOCBBNN != null)
		{
			KNCBDOCBBNN.gameObject.SetActive(OKNHELJJGAC);
		}
	}
}
