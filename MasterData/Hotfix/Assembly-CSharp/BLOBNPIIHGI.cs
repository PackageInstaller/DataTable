using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using Google.Protobuf.Collections;
using PlanarReflections3;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BLOBNPIIHGI : IMHOCDOPHBO
{
	[CompilerGenerated]
	private sealed class IGKHNKNADIB
	{
		public BLOBNPIIHGI _003C_003E4__this;

		public bool enable;

		internal void DGGPMIDDKKM(object o)
		{
			_003C_003E4__this.MDAEHMCHHKI?.gameObject.KLCJCELOAKB(enable);
		}

		public IGKHNKNADIB()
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

	private Scene GMOCPJGDIFN;

	private List<GameObject> IABJFEHMKOB = new List<GameObject>();

	private GameObject GBIGBOCAAGN;

	private GameObject HFMIBCDLNOE;

	private GameObject MJAGMMMCNLI;

	private GameObject JCAGCEDMMFH;

	private GameObject MDAEHMCHHKI;

	private GameObject LCOHLBMMJDL;

	private PlanarReflectionsRenderer BCMCOGEPNHL;

	private PlanarReflectionsCaster DEFAPOEDHLB;

	private bool NJGKICPJIHN;

	private bool MFKJPPDANFP;

	private bool AJBCDNPAEPM;

	private BMPEMEFFIAJ OECNAIJNGDM;

	private Action OAMAANHCCLD;

	private bool CPACJJKDDPK;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private Animator BFNPFCFJAHO;

	private RuntimeAnimatorController FKLCEKDNBNI;

	private string IGCJFEMAFAG;

	private string KBHLJDGLNMJ;

	private float DCKNMONPMNI;

	private LightProbes PDJJJLJLLLC;

	private float PEFFAIJILAG = -1f;

	public void DCEEFKOOPPB(Vector3 OPADFCOKLIM, Vector3 LLKOLAIIBDB)
	{
		MDAEHMCHHKI.transform.localPosition = OPADFCOKLIM;
		MDAEHMCHHKI.transform.localRotation = Quaternion.Euler(LLKOLAIIBDB);
	}

	public void MJMBNMJNGPA(float LNCKHOIOCCK)
	{
		Camera component = MDAEHMCHHKI.GetComponent<Camera>();
		if (component != null)
		{
			component.fieldOfView = LNCKHOIOCCK;
		}
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		KBHLJDGLNMJ = DMLAAAJAFLL.NKLOIHCAJOG;
		DCKNMONPMNI = 0.2f;
		LGKIEPPIJJA();
		HHGDGNMOCJM();
		((Action)DMLAAAJAFLL.JOKJKBCBJAG("OnComplete"))?.Invoke();
	}

	private void CEFACMAMGJM()
	{
		if (NJGKICPJIHN && !AJBCDNPAEPM)
		{
			SceneManager.UnloadSceneAsync(GMOCPJGDIFN);
			AJBCDNPAEPM = true;
		}
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(KBHLJDGLNMJ))
		{
			Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(KBHLJDGLNMJ);
		}
	}

	public BLOBNPIIHGI(string KBHLJDGLNMJ, bool OHFDBPPNDNM = false)
	{
		OECNAIJNGDM = new BMPEMEFFIAJ(KBHLJDGLNMJ, GetType(), OHFDBPPNDNM, HDHBIKMLEON: true);
		CPACJJKDDPK = false;
		AJBCDNPAEPM = false;
		JCAGCEDMMFH = null;
	}

	public void JPJHAGAMBLF()
	{
		if (PDJJJLJLLLC != null)
		{
			LightmapSettings.lightProbes = PDJJJLJLLLC;
		}
		if (PEFFAIJILAG != -1f)
		{
			FAACJNEEKPB.EJEGKPANDLI(PEFFAIJILAG);
		}
	}

	public void HKAHLGJKLJF()
	{
		LightProbes pDJJJLJLLLC = PDJJJLJLLLC;
		if (LightmapSettings.lightProbes != null)
		{
			PDJJJLJLLLC = UnityEngine.Object.Instantiate(LightmapSettings.lightProbes);
			LightmapSettings.lightProbes = null;
		}
		if (pDJJJLJLLLC != null)
		{
			UnityEngine.Object.Destroy(pDJJJLJLLLC);
		}
		SceneManager.SetActiveScene(GMOCPJGDIFN);
		PEFFAIJILAG = FAACJNEEKPB.FGPAGJDCKDG();
		FAACJNEEKPB.EJEGKPANDLI(20f);
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	protected override void MHEEICBDOEE()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		GCOIBHGFMOC();
		base.MHEEICBDOEE();
	}

	public void MHHAIEKFFEC(bool NMBFAHLNFFF)
	{
		foreach (GameObject item in IABJFEHMKOB)
		{
			item.SetActive(NMBFAHLNFFF);
		}
		GBIGBOCAAGN?.SetActive(NMBFAHLNFFF);
		HFMIBCDLNOE?.SetActive(NMBFAHLNFFF);
		if (BCMCOGEPNHL != null)
		{
			BCMCOGEPNHL.enabled = NMBFAHLNFFF;
		}
		if (DEFAPOEDHLB != null)
		{
			DEFAPOEDHLB.enabled = NMBFAHLNFFF;
		}
	}

	public void LLPEKMCICAJ(bool LHAKAMMMCHM)
	{
		if (HFMIBCDLNOE != null)
		{
			HFMIBCDLNOE.SetActive(LHAKAMMMCHM);
		}
		if (GBIGBOCAAGN != null)
		{
			GBIGBOCAAGN.SetActive(LHAKAMMMCHM);
		}
	}

	public void OFFNLDOBFGP(Vector3 HIBJHKBGELE)
	{
	}

	[CompilerGenerated]
	private void FCAFJHHGOOM(string ILNNHDBMNMF, UnityEngine.Object MAMBHNAGHMB, object BPHHALPPCME)
	{
		FKLCEKDNBNI = MAMBHNAGHMB as RuntimeAnimatorController;
		if (FKLCEKDNBNI != null)
		{
			BFNPFCFJAHO.runtimeAnimatorController = FKLCEKDNBNI;
		}
	}

	public BLOBNPIIHGI()
	{
	}

	public void BFGLGPOPCIE(MIKFKHPDJIH NCKJEFLCKJB, bool IGKLHLEOLDB = true)
	{
		uint num = Singleton<NAPNGFEDADM>.Instance.NPIHFANDIDC(OABCBKACBDC.ActivityDarkzone, Singleton<FDBHFFLALCK>.Instance.FKGAHJNLFDI);
		GBLPPLNNJKP dataById = LKPKEOCIFAI.ADOMOOMLOKK.GetDataById(num);
		if (dataById == null)
		{
			Debug.LogError("gameplayData为空");
			return;
		}
		RepeatedField<double> repeatedField = null;
		switch (NCKJEFLCKJB)
		{
		case MIKFKHPDJIH.normal:
			repeatedField = dataById.JHCKEBDPMKE;
			break;
		case MIKFKHPDJIH.inDarkZone:
			repeatedField = dataById.COHGGDOACKJ;
			break;
		case MIKFKHPDJIH.maxLevel:
			repeatedField = dataById.EDMEENFMPGG;
			break;
		}
		if (repeatedField.Count < 6)
		{
			Debug.LogError("位置异常");
			return;
		}
		Vector3 oPADFCOKLIM = new Vector3((float)repeatedField[0], (float)repeatedField[1], (float)repeatedField[2]);
		Vector3 lLKOLAIIBDB = new Vector3((float)repeatedField[3], (float)repeatedField[4], (float)repeatedField[5]);
		CLDMIJFOFJD(oPADFCOKLIM, lLKOLAIIBDB, IGKLHLEOLDB);
		if (repeatedField.Count > 6)
		{
			float lNCKHOIOCCK = (float)repeatedField[6];
			MJMBNMJNGPA(lNCKHOIOCCK);
		}
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		base.DHEEPDDFIEI(KGLHBNLBMMA);
		KLBILGKHGMO(KGLHBNLBMMA);
		LLPEKMCICAJ(KGLHBNLBMMA);
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is CLGELBDAINI)
		{
			JABBHJLFCDD();
		}
		else if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is IIOGOAAHIJH iIOGOAAHIJH)
		{
			iIOGOAAHIJH?.MHHAIEKFFEC(NMBFAHLNFFF: false);
			iIOGOAAHIJH.FBDFDFLEMGI?.KLBILGKHGMO(NMBFAHLNFFF: true);
			iIOGOAAHIJH.FBDFDFLEMGI?.EDFLJAJIHEJ();
		}
	}

	public void CLDMIJFOFJD(Vector3 OPADFCOKLIM, Vector3 LLKOLAIIBDB, bool IGKLHLEOLDB = true)
	{
		float duration = (IGKLHLEOLDB ? 0.2f : 0f);
		GameObject mDAEHMCHHKI = MDAEHMCHHKI;
		if ((object)mDAEHMCHHKI != null)
		{
			mDAEHMCHHKI.transform.DOLocalMove(OPADFCOKLIM, duration).SetEase(Ease.Linear);
		}
		GameObject mDAEHMCHHKI2 = MDAEHMCHHKI;
		if ((object)mDAEHMCHHKI2 != null)
		{
			mDAEHMCHHKI2.transform.DOLocalRotateQuaternion(Quaternion.Euler(LLKOLAIIBDB), duration).SetEase(Ease.Linear);
		}
	}

	public bool CEGLHPJPGDC()
	{
		return MFKJPPDANFP;
	}

	public void IEFAMJKBJJG()
	{
		GameObject lCOHLBMMJDL = LCOHLBMMJDL;
		if ((object)lCOHLBMMJDL != null)
		{
			lCOHLBMMJDL.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		GameObject lCOHLBMMJDL2 = LCOHLBMMJDL;
		if ((object)lCOHLBMMJDL2 != null)
		{
			lCOHLBMMJDL2.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		}
	}

	public void JABBHJLFCDD()
	{
		if (!(BFNPFCFJAHO != null))
		{
			return;
		}
		Singleton<JIHMNDGPNMF>.Instance.CFJODGHFGIN("ActivitySimCafe", (string ILNNHDBMNMF, UnityEngine.Object MAMBHNAGHMB, object BPHHALPPCME) =>
		{
			FKLCEKDNBNI = MAMBHNAGHMB as RuntimeAnimatorController;
			if (FKLCEKDNBNI != null)
			{
				BFNPFCFJAHO.runtimeAnimatorController = FKLCEKDNBNI;
			}
		});
	}

	private void LGKIEPPIJJA(object BPNAMLNEDMJ = null)
	{
		NJGKICPJIHN = true;
		MFKJPPDANFP = false;
		AJBCDNPAEPM = false;
		string empty = string.Empty;
		empty = ((OECNAIJNGDM == null) ? DMLAAAJAFLL.IGCJFEMAFAG.Split('.').FirstOrDefault() : OECNAIJNGDM.JFALKJFCCDE.Split('/').Last().Split('.')
			.FirstOrDefault());
		GMOCPJGDIFN = SceneManager.GetSceneByName(empty);
		if (CPACJJKDDPK)
		{
			CEFACMAMGJM();
			return;
		}
		GameObject[] rootGameObjects = GMOCPJGDIFN.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			string name = gameObject.name;
			if (!(name == "_ArtNode"))
			{
				if (name == "_LightSetting")
				{
					HFMIBCDLNOE = gameObject;
				}
				else
				{
					IABJFEHMKOB.Add(gameObject);
				}
			}
			else
			{
				GBIGBOCAAGN = gameObject;
				JCAGCEDMMFH = gameObject.transform.Find("_Environment/ActivityMachinery")?.gameObject;
				MDAEHMCHHKI = gameObject.transform.Find("_Environment/ActivityMachinery/Camera")?.gameObject;
			}
		}
		if (GBIGBOCAAGN != null)
		{
			BCMCOGEPNHL = GBIGBOCAAGN.GetComponentInChildren<PlanarReflectionsRenderer>();
			DEFAPOEDHLB = GBIGBOCAAGN.GetComponentInChildren<PlanarReflectionsCaster>();
		}
		if (JCAGCEDMMFH != null)
		{
			Transform transform = JCAGCEDMMFH.transform.Find("Dz_dio_machinery_01_skin");
			BFNPFCFJAHO = transform.GetComponent<Animator>();
			LCOHLBMMJDL = transform.Find("Root_M/Dz_dio_machinery_level_up_2")?.gameObject;
			GameObject lCOHLBMMJDL = LCOHLBMMJDL;
			if ((object)lCOHLBMMJDL != null)
			{
				lCOHLBMMJDL.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			}
		}
		KLBILGKHGMO(NMBFAHLNFFF: false);
		OAMAANHCCLD?.Invoke();
	}

	public void MCLMNGHLJPE()
	{
		Singleton<FBMILMFLJFI>.Instance.LOMMDGKGONB(this);
	}

	public void GCOIBHGFMOC()
	{
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		CEFACMAMGJM();
		if (PDJJJLJLLLC != null)
		{
			UnityEngine.Object.Destroy(PDJJJLJLLLC);
		}
		CPACJJKDDPK = true;
		if (JCAGCEDMMFH != null)
		{
			UnityEngine.Object.Destroy(JCAGCEDMMFH);
		}
		LCOHLBMMJDL = null;
		if (FKLCEKDNBNI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FKLCEKDNBNI);
		}
		FKLCEKDNBNI = null;
		DCKNMONPMNI = 0f;
	}

	public void HHGDGNMOCJM()
	{
		uint num = Singleton<NAPNGFEDADM>.Instance.EHNOAMEJGOC;
		int count = LKPKEOCIFAI.CFHDIJEELCI.GetList().Count;
		MIKFKHPDJIH nCKJEFLCKJB = ((num >= count) ? MIKFKHPDJIH.maxLevel : MIKFKHPDJIH.normal);
		BFGLGPOPCIE(nCKJEFLCKJB, IGKLHLEOLDB: false);
	}

	public void AAJAKPIHOGM(Action PJOEPJLIBJB)
	{
		OAMAANHCCLD = (Action)Delegate.Combine(OAMAANHCCLD, PJOEPJLIBJB);
	}

	public void KLBILGKHGMO(bool NMBFAHLNFFF)
	{
		IGKHNKNADIB CS_0024_003C_003E8__locals8 = new IGKHNKNADIB();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.enable = NMBFAHLNFFF;
		MHHAIEKFFEC(CS_0024_003C_003E8__locals8.enable);
		JCAGCEDMMFH?.SetActive(CS_0024_003C_003E8__locals8.enable);
		if (CS_0024_003C_003E8__locals8.enable)
		{
			SceneManager.SetActiveScene(GMOCPJGDIFN);
		}
		float pBJNMIALFIJ = 0f;
		if (CS_0024_003C_003E8__locals8.enable)
		{
			pBJNMIALFIJ = DCKNMONPMNI;
		}
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.MDAEHMCHHKI?.gameObject.KLCJCELOAKB(CS_0024_003C_003E8__locals8.enable);
		});
	}
}
