using System.Collections.Generic;
using CameraFSMCtrl;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using GraphSettings;
using UnityEngine;

public class OLEECLBMIHM
{
	public AFOBGIMHABL KBACKOIFPOF = new AFOBGIMHABL();

	public NMBNGJHBDEM MCOADFPCHJP;

	private EJGDHNKAFLA AOBFGCLJDHH;

	private CinemachineBrain GDLLPEMKJDD;

	private CameraCtrlRoot FKGKFEFGOHN;

	private Camera HKCJENBLAFI;

	private HashSet<uint> CEAIHOFKPCB = new HashSet<uint>();

	private CinemachineBlenderSettings GMFPKALKCDA;

	private CameraStateBlenderSettings OLEFAKMOAFC;

	private int LNMLCLDNBHK;

	private bool KNCGCMOCEGH;

	private bool PLAMODMBBOM;

	public Camera NKAPEHMHMDB => HKCJENBLAFI;

	public void PNEHFIAFMOP<T>(MJBKCICAJLL[] BJFADKFHDDO) where T : NMBNGJHBDEM, new()
	{
		if (PLAMODMBBOM)
		{
			Debug.LogError("禁止重复初始化摄像机状态机");
			return;
		}
		PLAMODMBBOM = true;
		MCOADFPCHJP = new T();
		MCOADFPCHJP.LPGHBBNLIFA(HKCJENBLAFI, this);
		ENGKDCKFCCE dPCPNOJGPBI = new ENGKDCKFCCE();
		AOBFGCLJDHH = new EJGDHNKAFLA(MCOADFPCHJP, dPCPNOJGPBI, BJFADKFHDDO);
	}

	public void NIMAJCCANDJ(uint EBIKBKEKOHI)
	{
		if (CEAIHOFKPCB.Contains(EBIKBKEKOHI))
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(EBIKBKEKOHI, EEKHCFIHBEP);
			CEAIHOFKPCB.Remove(EBIKBKEKOHI);
		}
	}

	public void LKOLLIOIEBI()
	{
		float aANEOANGHGB = ((LNMLCLDNBHK == Time.frameCount) ? 0f : Time.unscaledDeltaTime);
		AOBFGCLJDHH?.Update(Time.deltaTime, aANEOANGHGB);
	}

	public global::LKIEDBJHDOG<EJGDHNKAFLA> OBAJNFKKENH()
	{
		return AOBFGCLJDHH.FFFGAJGEOLP.LNIBOOHEIAD;
	}

	public void GCOIBHGFMOC()
	{
		FKGKFEFGOHN = null;
		HKCJENBLAFI = null;
		if (AOBFGCLJDHH != null)
		{
			AOBFGCLJDHH.KDJGOAOGOLM();
			AOBFGCLJDHH = null;
		}
		if (KBACKOIFPOF != null)
		{
			KBACKOIFPOF.PHMHPHKHHJD();
		}
		if (MCOADFPCHJP != null)
		{
			MCOADFPCHJP.GCOIBHGFMOC();
			MCOADFPCHJP = null;
		}
		foreach (uint item in CEAIHOFKPCB)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(item, EEKHCFIHBEP);
		}
		if (GMFPKALKCDA != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(GMFPKALKCDA);
			GMFPKALKCDA = null;
		}
		if (OLEFAKMOAFC != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OLEFAKMOAFC);
			OLEFAKMOAFC = null;
		}
		CEAIHOFKPCB.Clear();
	}

	public void OIDPMOEIMBI(string AHECOIPJOEA, string JPKHHMOHLHK)
	{
		CinemachineBrain cinemachineBrain = HKCJENBLAFI.gameObject.GetComponent<CinemachineBrain>();
		if (cinemachineBrain == null)
		{
			cinemachineBrain = HKCJENBLAFI.gameObject.AddComponent<CinemachineBrain>();
		}
		GMFPKALKCDA = (CinemachineBlenderSettings)Singleton<JIHMNDGPNMF>.Instance.IODGKIAMDNN(AHECOIPJOEA);
		cinemachineBrain.m_CustomBlends = GMFPKALKCDA;
		OLEFAKMOAFC = (CameraStateBlenderSettings)Singleton<JIHMNDGPNMF>.Instance.IODGKIAMDNN(JPKHHMOHLHK);
		cinemachineBrain.m_DefaultBlend = OLEFAKMOAFC.m_DefaultBlend;
	}

	private void EEKHCFIHBEP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		AOBFGCLJDHH.OBMNGKAELJJ(IHIJNGMLPPK);
	}

	public void EJJEANEGLFD(string AHECOIPJOEA, string JPKHHMOHLHK)
	{
		if (KNCGCMOCEGH)
		{
			Debug.LogError("禁止重复初始化摄像机");
			return;
		}
		KNCGCMOCEGH = true;
		GCOIBHGFMOC();
		HKCJENBLAFI = null;
		FKGKFEFGOHN = Object.FindObjectOfType<CameraCtrlRoot>();
		if (FKGKFEFGOHN == null || FKGKFEFGOHN.mainCamera == null)
		{
			Debug.LogError("当前场景找不到MainCamera,请确认是否存在MainCamera且未被隐藏!");
			return;
		}
		HKCJENBLAFI = FKGKFEFGOHN.mainCamera;
		if (HKCJENBLAFI.GetComponent<CameraProfileData>() == null)
		{
			HKCJENBLAFI.gameObject.AddComponent<CameraProfileData>();
		}
		KBACKOIFPOF.FOKKKJPIAMN(FKGKFEFGOHN.cameraPoolRoot);
		OIDPMOEIMBI(AHECOIPJOEA, JPKHHMOHLHK);
		if (!HKCJENBLAFI.TryGetComponent(typeof(StreamingController), out var _))
		{
			HKCJENBLAFI.gameObject.AddComponent<StreamingController>();
		}
	}

	public void POKNMPLHGLK(uint EBIKBKEKOHI)
	{
		if (!CEAIHOFKPCB.Contains(EBIKBKEKOHI))
		{
			Singleton<MessageSystemEx>.Instance.AddListener(EBIKBKEKOHI, EEKHCFIHBEP);
			CEAIHOFKPCB.Add(EBIKBKEKOHI);
		}
	}

	public void JAGDAPNEEJO<T>(object LCHDHKPOFMB = null) where T : MJBKCICAJLL
	{
		AOBFGCLJDHH.FFFGAJGEOLP.Start<T>(LCHDHKPOFMB);
	}

	public void OBOONDNMPED<T>(object LCHDHKPOFMB = null) where T : MJBKCICAJLL
	{
		AOBFGCLJDHH.FFFGAJGEOLP.OBOONDNMPED<T>(LCHDHKPOFMB);
	}
}
