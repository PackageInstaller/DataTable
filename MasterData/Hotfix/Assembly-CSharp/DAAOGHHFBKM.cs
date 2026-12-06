using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DAAOGHHFBKM
{
	private bool NJGKICPJIHN;

	private BMPEMEFFIAJ OECNAIJNGDM;

	private GameObject GBIGBOCAAGN;

	private GameObject HFMIBCDLNOE;

	private Scene LKMHFEBFOGP;

	private BLIIKKBHHBD GMPJMPPMMHN;

	public void GCOIBHGFMOC()
	{
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(OECNAIJNGDM.JFALKJFCCDE))
		{
			Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(OECNAIJNGDM.JFALKJFCCDE);
		}
		GMPJMPPMMHN.GCOIBHGFMOC();
	}

	public void IBCFINMOFJL()
	{
		KKOJCGCFJPP(OECNAIJNGDM);
	}

	public void Start()
	{
		GMPJMPPMMHN.Start();
	}

	public void FPNPPHIPMGF()
	{
		SceneManager.SetActiveScene(LKMHFEBFOGP);
		MHHAIEKFFEC(NMBFAHLNFFF: true);
		GMPJMPPMMHN.LPGHBBNLIFA();
	}

	public DAAOGHHFBKM()
	{
		string eHPLDGOLFJJ = "Assets/ArtsResource/Scene/Aimo/04Aimo_SelectPlayer/04Aimo_SelectPlayer.unity";
		bool oHFDBPPNDNM = true;
		OECNAIJNGDM = new BMPEMEFFIAJ(eHPLDGOLFJJ, GetType(), oHFDBPPNDNM);
		GMPJMPPMMHN = new BLIIKKBHHBD();
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	private void KKOJCGCFJPP(BMPEMEFFIAJ ODIPPHPCNNO)
	{
		NJGKICPJIHN = false;
		if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(ODIPPHPCNNO.JFALKJFCCDE))
		{
			Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH(ODIPPHPCNNO.JFALKJFCCDE, LoadSceneMode.Additive, ODIPPHPCNNO, null, LGKIEPPIJJA);
		}
		else
		{
			LGKIEPPIJJA(ODIPPHPCNNO);
		}
	}

	private void MHHAIEKFFEC(bool NMBFAHLNFFF)
	{
		GameObject[] rootGameObjects = LKMHFEBFOGP.GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			rootGameObjects[i].SetActive(NMBFAHLNFFF);
		}
	}

	private void LGKIEPPIJJA(object BPNAMLNEDMJ)
	{
		NJGKICPJIHN = true;
		string name = OECNAIJNGDM.JFALKJFCCDE.Split(FOLNGIKNDAM.CKOIMEADDLI).Last().Split(FOLNGIKNDAM.NPALCHGPCEG)
			.FirstOrDefault();
		LKMHFEBFOGP = SceneManager.GetSceneByName(name);
		MHHAIEKFFEC(NMBFAHLNFFF: false);
	}
}
