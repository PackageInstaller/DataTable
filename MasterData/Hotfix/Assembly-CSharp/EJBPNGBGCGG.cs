using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.MNCandyCatch;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EJBPNGBGCGG : IMHOCDOPHBO
{
	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private bool MNKFNAHGMDL;

	private bool IAMIDLOFLAE;

	private bool KJKGJIHKHMP;

	private int FKBMLHACCDD;

	private const int INPIEHHKMAM = 20;

	private const int BKKOEMMKCJF = 40;

	private const int KBABGMFPIAB = 60;

	private const int CJPGEKGAICM = 80;

	private GameObject NBPKPKALFMB;

	private GameObject OKIFDCIIBPO;

	private List<GameObject> AFPCCDKDILA;

	private Camera HKCJENBLAFI;

	public Scene GAIJCGKOOKH
	{
		[CompilerGenerated]
		get
		{
			return AFFFFNJLBNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFFFFNJLBNO__BackingField = value;
		}
	}

	public override void OGOCLLGKOKB()
	{
		MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.AKJDHHJDOIG(OKIFDCIIBPO, AFPCCDKDILA);
		MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.CFPLPPJHHFG(HKCJENBLAFI);
		Singleton<DMDLBCIBNFF>.Instance.DDDJDACDHKI();
	}

	protected override void MHEEICBDOEE()
	{
		Singleton<HLABMHNEGHL>.Instance.HAMEMBJNMJB();
		Singleton<DMDLBCIBNFF>.Instance.GCOIBHGFMOC();
		MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.GCOIBHGFMOC();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(OKIFDCIIBPO);
		foreach (GameObject item in AFPCCDKDILA)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NBPKPKALFMB);
		BPFLPDBCAJM.IMEHFOJFKKB.NIJCKENBIHJ();
	}

	private void FNAHDDCGJFD()
	{
		if (!MNKFNAHGMDL)
		{
			MNKFNAHGMDL = true;
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(LAKBOGLJOCL.LDKKIHKKMNJ, JOBMGNOBDBF);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		Singleton<DMDLBCIBNFF>.Instance.Update();
	}

	private void JOBMGNOBDBF(string AJHOHMNKFJH, Object MHKAFCPGLBK, object KBPOAHCNKOE)
	{
		NBPKPKALFMB = MHKAFCPGLBK as GameObject;
		NBPKPKALFMB.AddComponent<CandyCatchGameManager>();
		MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.LPGHBBNLIFA();
		FKBMLHACCDD++;
	}

	public EJBPNGBGCGG()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -108)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override int CNPBKPOBKKB()
	{
		switch (FKBMLHACCDD)
		{
		case 0:
			FNAHDDCGJFD();
			return 20;
		case 1:
			MPMPFEEPNCJ();
			return 40;
		case 2:
			PLLJBHAMIMD();
			return 60;
		case 3:
			MKNCONDAIPK();
			return 80;
		default:
			return 100;
		}
	}

	protected override void GDFIIIIBNKO()
	{
		FKBMLHACCDD = 0;
		MNKFNAHGMDL = false;
		IAMIDLOFLAE = false;
		KJKGJIHKHMP = false;
		_ = BPFLPDBCAJM.IMEHFOJFKKB.KJCIKGFCDEP;
		string name = DMLAAAJAFLL.IGCJFEMAFAG.Split(FOLNGIKNDAM.NPALCHGPCEG).FirstOrDefault();
		GAIJCGKOOKH = SceneManager.GetSceneByName(name);
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			string name2 = gameObject.name;
			if (name2 == "Main Camera")
			{
				HKCJENBLAFI = gameObject.GetComponent<Camera>();
				HKCJENBLAFI.transform.localPosition = new Vector3(0f, 0f, -20f);
			}
		}
	}

	private void MPMPFEEPNCJ()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICandyCatchMainPanel);
		FKBMLHACCDD++;
	}

	private void PLLJBHAMIMD()
	{
		if (!IAMIDLOFLAE)
		{
			IAMIDLOFLAE = true;
			Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(BPFLPDBCAJM.IMEHFOJFKKB.CICKLNEGFNH.ENLMGGLOEFO, KDLNIAMOFPN);
		}
	}

	private void MKNCONDAIPK()
	{
		if (!KJKGJIHKHMP)
		{
			KJKGJIHKHMP = true;
			AFPCCDKDILA = new List<GameObject>();
			for (int i = 0; i < BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.HGCNAKJCLEF; i++)
			{
				Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(LAKBOGLJOCL.MDCJHDLDLAP, PLMNEIKHFNO);
			}
		}
	}

	private void KDLNIAMOFPN(string LJOKKHADJFE, object BPHHALPPCME, object KFGMKBJHBGB)
	{
		OKIFDCIIBPO = (GameObject)BPHHALPPCME;
		if (!(OKIFDCIIBPO == null))
		{
			OKIFDCIIBPO.name = BPFLPDBCAJM.IMEHFOJFKKB.CICKLNEGFNH.ENLMGGLOEFO;
			OKIFDCIIBPO.transform.SetParent(MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.mPlayerRoot, worldPositionStays: false);
			OKIFDCIIBPO.transform.localPosition = Vector3.zero;
			OKIFDCIIBPO.transform.localScale = new Vector3(3.5f, 3.5f, 3.5f);
			FKBMLHACCDD++;
		}
	}

	private void PLMNEIKHFNO(string LJOKKHADJFE, object BPHHALPPCME, object KFGMKBJHBGB)
	{
		GameObject gameObject = (GameObject)BPHHALPPCME;
		if (!(gameObject == null))
		{
			gameObject.name = BPFLPDBCAJM.IMEHFOJFKKB.CICKLNEGFNH.AMAECFCGNNP;
			gameObject.transform.SetParent(MonoSingleton<CandyCatchGameManager>.IMEHFOJFKKB.mNpcRoot, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			AFPCCDKDILA.Add(gameObject);
			if (AFPCCDKDILA.Count == BPFLPDBCAJM.IMEHFOJFKKB.EAGGKBDCMPL.HGCNAKJCLEF)
			{
				FKBMLHACCDD++;
			}
		}
	}
}
