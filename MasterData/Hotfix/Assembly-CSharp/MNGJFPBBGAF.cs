using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.SceneManagement;

public class MNGJFPBBGAF : KNNBKLJMOCC, KFINOEEEPJJ, GBGKODMIKAO, AANBDOODFMI, ODNDGNACLCE
{
	private enum AMHOKJMEAPM
	{
		eUnloaded,
		eLightLoaded,
		eLoaded,
		eCached
	}

	private class PPDIHODDCJF
	{
		private Scene OKCPEKGEOBJ;

		private Scene GNCFIFAPNOM;

		private Scene DGFHKFMJGJO;

		private string EFCNFLACLMG;

		private string JBMKNAOCCEC;

		private string ALNNBKMCJDE;

		private string NKFFCGJJMBE;

		private LightingScenarioData DAJPKDLBAOO;

		[CompilerGenerated]
		private SubStageCameraConfig DALCJIPHIDB__BackingField;

		private int LILMDBHLGFC;

		private AMHOKJMEAPM BFOKMJCNCAO;

		private FCJFCGHAPFB FENDNGCHOND;

		[CompilerGenerated]
		private readonly int KIGAFIKBBFM__BackingField;

		public bool HBICIHLNBJC;

		public SubStageCameraConfig LOOPGOFDCAO
		{
			[CompilerGenerated]
			get
			{
				return DALCJIPHIDB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				DALCJIPHIDB__BackingField = value;
			}
		}

		public AMHOKJMEAPM BFNMHCFDELN => BFOKMJCNCAO;

		public int PNNMIGLKFFF => LILMDBHLGFC;

		public int BNFMIPDHKBK
		{
			[CompilerGenerated]
			get
			{
				return KIGAFIKBBFM__BackingField;
			}
		}

		public PPDIHODDCJF(int JFDBEBMJNEE, int EBCMCKNGLDB, Scene BAJDGICEJDE)
		{
			KIGAFIKBBFM__BackingField = JFDBEBMJNEE;
			LILMDBHLGFC = EBCMCKNGLDB;
			OKCPEKGEOBJ = BAJDGICEJDE;
			BFOKMJCNCAO = AMHOKJMEAPM.eUnloaded;
			FENDNGCHOND = LKPKEOCIFAI.NOOIBMODHPA.GetDataById(EBCMCKNGLDB);
			EFCNFLACLMG = KAOFLFGGEPF.CKBCALBNKDG(FENDNGCHOND);
			JBMKNAOCCEC = EFCNFLACLMG.Split(FOLNGIKNDAM.CKOIMEADDLI).Last().Split(FOLNGIKNDAM.NPALCHGPCEG)
				.FirstOrDefault();
			ALNNBKMCJDE = KAOFLFGGEPF.GJOCNFJFGFM(FENDNGCHOND);
			NKFFCGJJMBE = ALNNBKMCJDE.Split(FOLNGIKNDAM.CKOIMEADDLI).Last().Split(FOLNGIKNDAM.NPALCHGPCEG)
				.FirstOrDefault()?.ToLower();
			HBICIHLNBJC = string.Equals(OKCPEKGEOBJ.path, ALNNBKMCJDE, StringComparison.OrdinalIgnoreCase);
		}

		public void OIABGGFHNCL()
		{
			if (BFOKMJCNCAO == AMHOKJMEAPM.eUnloaded)
			{
				return;
			}
			if (GNCFIFAPNOM.IsValid() && GNCFIFAPNOM.isLoaded)
			{
				SceneManager.UnloadSceneAsync(GNCFIFAPNOM);
				if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(EFCNFLACLMG))
				{
					Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(EFCNFLACLMG);
				}
			}
			if (DGFHKFMJGJO.IsValid() && DGFHKFMJGJO.isLoaded)
			{
				SceneManager.UnloadSceneAsync(DGFHKFMJGJO);
				if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(ALNNBKMCJDE))
				{
					Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(ALNNBKMCJDE);
				}
			}
			if (DAJPKDLBAOO != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(DAJPKDLBAOO);
				DAJPKDLBAOO = null;
			}
			BFOKMJCNCAO = AMHOKJMEAPM.eUnloaded;
		}

		private void JKFKAJHBDOJ(object BPNAMLNEDMJ)
		{
			BFOKMJCNCAO = AMHOKJMEAPM.eLightLoaded;
			for (int num = SceneManager.sceneCount - 1; num >= 0; num--)
			{
				Scene sceneAt = SceneManager.GetSceneAt(num);
				if (sceneAt != OKCPEKGEOBJ && sceneAt.name.ToLower().Equals(NKFFCGJJMBE))
				{
					DGFHKFMJGJO = sceneAt;
					break;
				}
			}
			SceneManager.SetActiveScene(DGFHKFMJGJO);
		}

		public void FJCKNDEFDKB()
		{
			if (BFOKMJCNCAO == AMHOKJMEAPM.eLoaded || BFOKMJCNCAO != AMHOKJMEAPM.eCached)
			{
				return;
			}
			if (GNCFIFAPNOM.IsValid())
			{
				GameObject[] rootGameObjects = GNCFIFAPNOM.GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					rootGameObjects[i].SetActive(value: true);
				}
			}
			else
			{
				Debug.LogError("m_ArtScene show isUnValild " + JBMKNAOCCEC);
			}
			if (DGFHKFMJGJO.IsValid())
			{
				SceneManager.SetActiveScene(DGFHKFMJGJO);
				GameObject[] rootGameObjects = DGFHKFMJGJO.GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					rootGameObjects[i].SetActive(value: true);
				}
			}
			else if (!HBICIHLNBJC)
			{
				Debug.LogError("m_LightScene show isUnValild " + NKFFCGJJMBE);
			}
			AIHBFELNJCI();
			BFOKMJCNCAO = AMHOKJMEAPM.eLoaded;
		}

		public void DLKAFOAEAFF()
		{
			if (BFOKMJCNCAO == AMHOKJMEAPM.eUnloaded)
			{
				if (HBICIHLNBJC)
				{
					BFOKMJCNCAO = AMHOKJMEAPM.eLightLoaded;
					SceneManager.SetActiveScene(OKCPEKGEOBJ);
				}
				else
				{
					Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH(ALNNBKMCJDE, LoadSceneMode.Additive, null, null, JKFKAJHBDOJ);
				}
			}
		}

		private void AIHBFELNJCI()
		{
			string lJOKKHADJFE = ALNNBKMCJDE.Replace(".unity", ".asset");
			if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(lJOKKHADJFE))
			{
				DAJPKDLBAOO = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<LightingScenarioData>(lJOKKHADJFE);
				AGDDBEONNHC.HIBNCCMADNM(DAJPKDLBAOO, BPHGHANHEBD: false);
				LightProbes.TetrahedralizeAsync();
			}
		}

		public void PCPHPNFGGFH()
		{
			if (BFOKMJCNCAO == AMHOKJMEAPM.eLightLoaded)
			{
				Singleton<AHLDGDCHIPA>.Instance.IGPEACJJBBH(EFCNFLACLMG, LoadSceneMode.Additive, null, null, MLLJPPDHJKD);
			}
		}

		private void KDDOJFFDFAJ()
		{
			LOOPGOFDCAO = null;
			if (GNCFIFAPNOM.IsValid())
			{
				GameObject[] rootGameObjects = GNCFIFAPNOM.GetRootGameObjects();
				foreach (GameObject gameObject in rootGameObjects)
				{
					LOOPGOFDCAO = gameObject.GetComponentInChildren<SubStageCameraConfig>();
					if (LOOPGOFDCAO != null)
					{
						return;
					}
				}
			}
			else
			{
				Debug.LogError("m_ArtScene isUnValild " + JBMKNAOCCEC);
			}
			if (DGFHKFMJGJO.IsValid())
			{
				GameObject[] rootGameObjects = DGFHKFMJGJO.GetRootGameObjects();
				foreach (GameObject gameObject2 in rootGameObjects)
				{
					LOOPGOFDCAO = gameObject2.GetComponentInChildren<SubStageCameraConfig>();
					if (LOOPGOFDCAO != null)
					{
						break;
					}
				}
			}
			else
			{
				Debug.LogError("m_LightScene isUnValild " + NKFFCGJJMBE);
			}
		}

		public void BNMIMODLHDJ()
		{
			if (BFOKMJCNCAO != AMHOKJMEAPM.eLoaded || BFOKMJCNCAO == AMHOKJMEAPM.eCached)
			{
				return;
			}
			GameObject[] rootGameObjects = GNCFIFAPNOM.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				rootGameObjects[i].SetActive(value: false);
			}
			if (DGFHKFMJGJO.IsValid())
			{
				rootGameObjects = DGFHKFMJGJO.GetRootGameObjects();
				for (int i = 0; i < rootGameObjects.Length; i++)
				{
					rootGameObjects[i].SetActive(value: false);
				}
			}
			BFOKMJCNCAO = AMHOKJMEAPM.eCached;
		}

		private void MLLJPPDHJKD(object BPNAMLNEDMJ)
		{
			GNCFIFAPNOM = SceneManager.GetSceneByName(JBMKNAOCCEC);
			AIHBFELNJCI();
			KDDOJFFDFAJ();
			BFOKMJCNCAO = AMHOKJMEAPM.eLoaded;
		}
	}

	public enum MELBHKPHBBC
	{
		eNone,
		eRequestCapture,
		eWaitingCapture,
		eUnloadingScene,
		eUnloadingCacheScene,
		eLoadingLightScene,
		eLoadingArtScene,
		eLoadingObjects,
		FadeOut
	}

	private List<PPDIHODDCJF> IEGIAMHADEC;

	private PPDIHODDCJF JAFBCFAAIFL;

	private PPDIHODDCJF AOPLFMBGNNF;

	private PPDIHODDCJF CBIPAIKLIGM;

	private MELBHKPHBBC AMDENPJBNDF;

	private int LEACHLINAJK;

	private Scene OKCPEKGEOBJ;

	private LightingScenarioData FHPOEEOKPEF;

	private List<GameObject> CPIHACLCGJK = new List<GameObject>();

	private MLGCBFDMNPA PEIMNEINELE;

	private bool GABBJMNCILD;

	private int JOMMOHDJCLJ;

	private Action GKKPEKJCDKK;

	private Action NADIGHHKJPA;

	private SwitchStageVolumeController BBDOHLGENNF;

	private MMAFDPDBBEK NBLNLFEFDGF;

	public MELBHKPHBBC HBFAEFCEEGG
	{
		get
		{
			return AMDENPJBNDF;
		}
		set
		{
			if (value != AMDENPJBNDF)
			{
				Debug.Log($"BattleSubStageManager State = {value}");
				AMDENPJBNDF = value;
			}
		}
	}

	public bool CEGLHPJPGDC => HBFAEFCEEGG != MELBHKPHBBC.eNone;

	private bool PDBGBJCBGCC
	{
		get
		{
			if (!CABDKIHGEDP.HEFNOEADMCG)
			{
				return GABBJMNCILD;
			}
			return true;
		}
	}

	public int OEOKGIFEJKG
	{
		get
		{
			if (JAFBCFAAIFL != null)
			{
				return IEGIAMHADEC.IndexOf(JAFBCFAAIFL) + 1;
			}
			return 0;
		}
	}

	public int BBCLMNNOGEC
	{
		get
		{
			if (HBFAEFCEEGG == MELBHKPHBBC.eNone)
			{
				return -1;
			}
			return JOMMOHDJCLJ;
		}
	}

	private void CEINDBJOAIL(bool ECACABAAFDJ)
	{
		foreach (GameObject item in CPIHACLCGJK)
		{
			if (item != null)
			{
				item.SetActive(ECACABAAFDJ);
			}
		}
	}

	public void KOLGOMADMEO()
	{
		int num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.OEOKGIFEJKG;
		if (num != 0)
		{
			EKNPLFGLMDG(0, KGLHBNLBMMA: false);
		}
		PEIMNEINELE.HCLHDBKIEJN.CAMKBEFAGKH(num);
		PEIMNEINELE.GIBOGLIBHNJ.CAMKBEFAGKH(num);
		PEIMNEINELE.NAGCHEHLIDE.CAMKBEFAGKH(num);
		HBDHMGPHMPG(num);
	}

	public MNGJFPBBGAF(HNOIJIAPLAD PLIAKPIMEOB)
	{
		NBLNLFEFDGF = new MMAFDPDBBEK(NKKIJGDCLGA.NKAPEHMHMDB);
		OKCPEKGEOBJ = SceneManager.GetActiveScene();
		OKCPEKGEOBJ.GetRootGameObjects(CPIHACLCGJK);
		GameObject item = GameObject.Find("_ArtNode");
		for (int num = CPIHACLCGJK.Count - 1; num >= 0; num--)
		{
			GameObject gameObject = CPIHACLCGJK.get_Item(num);
			if (gameObject.name.Contains("_LevelNode") || gameObject.name.Equals("VirtualCameraRoot") || gameObject.name.Equals("ModelRoleRoot") || gameObject.name.Equals("CoverHintRoot"))
			{
				CPIHACLCGJK.RemoveAt(num);
			}
		}
		CPIHACLCGJK.Add(item);
		GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ConfigPrefab/Config/SwitchStageVolumeController.prefab");
		gameObject2.name = "SwitchStageVolumeController";
		BBDOHLGENNF = gameObject2.GetComponent<SwitchStageVolumeController>();
		BBDOHLGENNF.enabled = false;
		string lJOKKHADJFE = KAOFLFGGEPF.GJOCNFJFGFM(PLIAKPIMEOB).Replace(".unity", ".asset");
		FHPOEEOKPEF = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<LightingScenarioData>(lJOKKHADJFE);
		IEGIAMHADEC = new List<PPDIHODDCJF>();
		foreach (int item2 in PLIAKPIMEOB.FEFGJIJLBMB)
		{
			IEGIAMHADEC.Add(new PPDIHODDCJF(IEGIAMHADEC.Count + 1, item2, OKCPEKGEOBJ));
		}
		JAFBCFAAIFL = null;
		CBIPAIKLIGM = null;
		HBFAEFCEEGG = MELBHKPHBBC.eNone;
	}

	public void PKNFHEFCEIC(Action EPPLJBOFILN = null)
	{
		if (HBFAEFCEEGG != MELBHKPHBBC.eNone)
		{
			Debug.LogError("场景切换还未完成期间无法进行新的切换！");
			return;
		}
		if (JAFBCFAAIFL == null)
		{
			Debug.LogError("在主战场内切主战场！");
			return;
		}
		CBIPAIKLIGM = null;
		JOMMOHDJCLJ = 0;
		NADIGHHKJPA = EPPLJBOFILN;
		FNJHCOAENFF();
	}

	private void FCFIAOHJBME()
	{
		if (CBIPAIKLIGM == null)
		{
			CEINDBJOAIL(ECACABAAFDJ: true);
			SceneManager.SetActiveScene(OKCPEKGEOBJ);
			if (FHPOEEOKPEF != null)
			{
				AGDDBEONNHC.HIBNCCMADNM(FHPOEEOKPEF);
			}
			CHIFOEBIKJC();
		}
		else if (AOPLFMBGNNF != CBIPAIKLIGM)
		{
			CBIPAIKLIGM.DLKAFOAEAFF();
			HBFAEFCEEGG = MELBHKPHBBC.eLoadingLightScene;
		}
		else
		{
			CBIPAIKLIGM.FJCKNDEFDKB();
			CHIFOEBIKJC();
		}
	}

	private void HBDHMGPHMPG(int PFNPEEJGDCC)
	{
		foreach (KeyValuePair<long, BIGJNAILOBD> item in PEIMNEINELE.DKOAFMOOAJI.JKJBKMHKIKK)
		{
			item.Value.CPBHCKIFHKK = PFNPEEJGDCC != item.Value.BNFMIPDHKBK;
		}
	}

	public void MGDHDIMJOAK(int EBOECFBDJOD)
	{
		IEGIAMHADEC.Add(new PPDIHODDCJF(IEGIAMHADEC.Count + 1, EBOECFBDJOD, OKCPEKGEOBJ));
	}

	public void CBGIOMPMLIF(int JFDBEBMJNEE, Action EPPLJBOFILN = null)
	{
		if (HBFAEFCEEGG != MELBHKPHBBC.eNone)
		{
			Debug.LogError("场景切换还未完成期间无法进行新的切换！");
			return;
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= IEGIAMHADEC.Count)
		{
			Debug.LogError($"index = {JFDBEBMJNEE}的副战场不存在！");
			return;
		}
		CBIPAIKLIGM = IEGIAMHADEC.get_Item(JFDBEBMJNEE);
		if (JAFBCFAAIFL == CBIPAIKLIGM)
		{
			Debug.LogError($"当前副战场已经是欲切换的副战场{JFDBEBMJNEE}");
			return;
		}
		JOMMOHDJCLJ = JFDBEBMJNEE + 1;
		NADIGHHKJPA = EPPLJBOFILN;
		FNJHCOAENFF();
	}

	private void Start()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(504u, JOMMOHDJCLJ);
		if (BBDOHLGENNF != null)
		{
			BBDOHLGENNF.PADJHECFOCO(MCHCBNJDIDL: true);
		}
		NADPJEBJMAP();
		FFOOCFFLEKN();
		HBDHMGPHMPG(JOMMOHDJCLJ);
		FCFIAOHJBME();
	}

	private void FNJHCOAENFF()
	{
		PostProcessPass.IsCaptureRequested = true;
		HBFAEFCEEGG = MELBHKPHBBC.eRequestCapture;
	}

	private void NADPJEBJMAP()
	{
		if (PEIMNEINELE == null || PEIMNEINELE.DKOAFMOOAJI == null)
		{
			return;
		}
		if (JAFBCFAAIFL == null)
		{
			EKNPLFGLMDG(0, KGLHBNLBMMA: false);
			if (AOPLFMBGNNF == null || AOPLFMBGNNF == CBIPAIKLIGM)
			{
				return;
			}
			{
				foreach (GEDOJPFMCMG item in PEIMNEINELE.DKOAFMOOAJI.HPKLPFJDIEB(AOPLFMBGNNF.BNFMIPDHKBK))
				{
					if (!item.LADOMFNPHAO)
					{
						item.CPBHCKIFHKK = true;
					}
				}
				return;
			}
		}
		if (CBIPAIKLIGM != null)
		{
			foreach (GEDOJPFMCMG item2 in PEIMNEINELE.DKOAFMOOAJI.HPKLPFJDIEB(OEOKGIFEJKG))
			{
				if (!item2.LADOMFNPHAO)
				{
					item2.CPBHCKIFHKK = true;
				}
			}
			return;
		}
		if (PDBGBJCBGCC)
		{
			foreach (GEDOJPFMCMG item3 in PEIMNEINELE.DKOAFMOOAJI.HPKLPFJDIEB(OEOKGIFEJKG))
			{
				if (!item3.LADOMFNPHAO)
				{
					item3.CPBHCKIFHKK = true;
				}
			}
			return;
		}
		EKNPLFGLMDG(OEOKGIFEJKG, KGLHBNLBMMA: false);
	}

	private void HJAEAKPBBLE()
	{
		PostProcessPass.IsCaptureRequested = false;
	}

	private void CHIFOEBIKJC()
	{
		if (JAFBCFAAIFL != null)
		{
			if (CBIPAIKLIGM != null)
			{
				JAFBCFAAIFL.OIABGGFHNCL();
				HBFAEFCEEGG = MELBHKPHBBC.eUnloadingScene;
			}
			else if (PDBGBJCBGCC)
			{
				JAFBCFAAIFL.OIABGGFHNCL();
				HBFAEFCEEGG = MELBHKPHBBC.eUnloadingScene;
			}
			else
			{
				JAFBCFAAIFL.BNMIMODLHDJ();
				LCLHDLICGCF();
			}
		}
		else
		{
			if (CBIPAIKLIGM == null || !CBIPAIKLIGM.HBICIHLNBJC)
			{
				CEINDBJOAIL(ECACABAAFDJ: false);
			}
			if (AOPLFMBGNNF != null && AOPLFMBGNNF != CBIPAIKLIGM)
			{
				AOPLFMBGNNF.OIABGGFHNCL();
				HBFAEFCEEGG = MELBHKPHBBC.eUnloadingCacheScene;
			}
			else
			{
				LCLHDLICGCF();
			}
		}
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC as MLGCBFDMNPA;
		GABBJMNCILD = IFONOONFFFM.DHJHGPKPPKI();
	}

	private void FFOOCFFLEKN()
	{
		if (PEIMNEINELE == null || PEIMNEINELE.DKOAFMOOAJI == null)
		{
			return;
		}
		PEIMNEINELE.HCLHDBKIEJN.CAMKBEFAGKH(JOMMOHDJCLJ);
		PEIMNEINELE.GIBOGLIBHNJ.CAMKBEFAGKH(JOMMOHDJCLJ);
		PEIMNEINELE.NAGCHEHLIDE.CAMKBEFAGKH(JOMMOHDJCLJ);
		if (CBIPAIKLIGM == null)
		{
			EKNPLFGLMDG(0, KGLHBNLBMMA: true);
			return;
		}
		if (AOPLFMBGNNF != CBIPAIKLIGM)
		{
			foreach (GEDOJPFMCMG item in PEIMNEINELE.DKOAFMOOAJI.HPKLPFJDIEB(JOMMOHDJCLJ))
			{
				if (!item.LADOMFNPHAO)
				{
					item.CPBHCKIFHKK = false;
				}
			}
			return;
		}
		if (PDBGBJCBGCC)
		{
			foreach (GEDOJPFMCMG item2 in PEIMNEINELE.DKOAFMOOAJI.HPKLPFJDIEB(JOMMOHDJCLJ))
			{
				if (!item2.LADOMFNPHAO)
				{
					item2.CPBHCKIFHKK = false;
				}
			}
			return;
		}
		EKNPLFGLMDG(CBIPAIKLIGM.BNFMIPDHKBK, KGLHBNLBMMA: true);
	}

	public void AGOCBNJKFCJ()
	{
		if (AOPLFMBGNNF != null)
		{
			AOPLFMBGNNF.OIABGGFHNCL();
			AOPLFMBGNNF = null;
		}
	}

	public void Release()
	{
		HBFAEFCEEGG = MELBHKPHBBC.eNone;
		JAFBCFAAIFL = null;
		CBIPAIKLIGM = null;
		AOPLFMBGNNF = null;
		if (IEGIAMHADEC != null)
		{
			foreach (PPDIHODDCJF item in IEGIAMHADEC)
			{
				item.OIABGGFHNCL();
			}
			IEGIAMHADEC.Clear();
			IEGIAMHADEC = null;
		}
		OKCPEKGEOBJ = default;
		if (FHPOEEOKPEF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FHPOEEOKPEF);
			FHPOEEOKPEF = null;
		}
		CPIHACLCGJK.Clear();
		NADIGHHKJPA = null;
	}

	private void IGGGOOLHJMD(CustomizeCameraParam OHOBGIGFMNL)
	{
		if (MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB != null)
		{
			MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.HJJBLEHPIIF(OHOBGIGFMNL);
		}
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.PIIILPPHICJ != null)
		{
			Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.PIIILPPHICJ.HJJBLEHPIIF(OHOBGIGFMNL);
		}
		else if (MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB != null)
		{
			MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.HJJBLEHPIIF(OHOBGIGFMNL);
		}
	}

	private void LCLHDLICGCF()
	{
		if (CBIPAIKLIGM == null)
		{
			HBFAEFCEEGG = MELBHKPHBBC.eLoadingObjects;
			IGGGOOLHJMD(null);
		}
		else if (CBIPAIKLIGM != AOPLFMBGNNF)
		{
			CBIPAIKLIGM.PCPHPNFGGFH();
			HBFAEFCEEGG = MELBHKPHBBC.eLoadingArtScene;
		}
		else
		{
			HBFAEFCEEGG = MELBHKPHBBC.eLoadingArtScene;
		}
	}

	public void Update()
	{
		switch (HBFAEFCEEGG)
		{
		case MELBHKPHBBC.eRequestCapture:
			HBFAEFCEEGG = MELBHKPHBBC.eWaitingCapture;
			break;
		case MELBHKPHBBC.eWaitingCapture:
			NBLNLFEFDGF.FJCKNDEFDKB();
			HJAEAKPBBLE();
			Start();
			break;
		case MELBHKPHBBC.eLoadingLightScene:
			if (CBIPAIKLIGM == null || CBIPAIKLIGM.BFNMHCFDELN == AMHOKJMEAPM.eLightLoaded)
			{
				CHIFOEBIKJC();
			}
			break;
		case MELBHKPHBBC.eUnloadingScene:
			if (JAFBCFAAIFL == null || JAFBCFAAIFL.BFNMHCFDELN == AMHOKJMEAPM.eUnloaded)
			{
				JAFBCFAAIFL = null;
				LCLHDLICGCF();
			}
			break;
		case MELBHKPHBBC.eUnloadingCacheScene:
			if (AOPLFMBGNNF == null || AOPLFMBGNNF.BFNMHCFDELN == AMHOKJMEAPM.eUnloaded)
			{
				LCLHDLICGCF();
			}
			break;
		case MELBHKPHBBC.eLoadingArtScene:
			if (CBIPAIKLIGM == null || CBIPAIKLIGM.BFNMHCFDELN == AMHOKJMEAPM.eLoaded)
			{
				if (CBIPAIKLIGM != null && CBIPAIKLIGM.LOOPGOFDCAO != null)
				{
					IGGGOOLHJMD(CBIPAIKLIGM.LOOPGOFDCAO.config);
				}
				HBFAEFCEEGG = MELBHKPHBBC.eLoadingObjects;
			}
			break;
		case MELBHKPHBBC.eLoadingObjects:
		{
			bool flag = true;
			if (PEIMNEINELE != null && PEIMNEINELE.DKOAFMOOAJI != null)
			{
				foreach (GEDOJPFMCMG item in PEIMNEINELE.DKOAFMOOAJI.HPKLPFJDIEB(JOMMOHDJCLJ))
				{
					if (!item.LADOMFNPHAO && item.AEMIODFJKKJ == null)
					{
						if (DebugCenter.Instance.SubStageSwitchLog)
						{
							Debug.LogError($"加载子战场单位{item.GetType()}{item.GPNEDNDNELJ} 未完成");
						}
						flag = false;
						if (!DebugCenter.Instance.SubStageSwitchLog)
						{
							break;
						}
					}
					else if (DebugCenter.Instance.SubStageSwitchLog)
					{
						Debug.LogError($"加载子战场单位{item.GetType()}{item.GPNEDNDNELJ} 完成");
					}
				}
			}
			if (flag)
			{
				EKPALGJNNIE();
			}
			break;
		}
		case MELBHKPHBBC.FadeOut:
			if (BBDOHLGENNF == null || BBDOHLGENNF.CHBHOPHEGHL)
			{
				JKPOJKJHLAM();
				break;
			}
			LEACHLINAJK--;
			if (LEACHLINAJK < 0)
			{
				BBDOHLGENNF.MCMIMJFODLM();
				JKPOJKJHLAM();
			}
			break;
		}
	}

	private void JKPOJKJHLAM()
	{
		HBFAEFCEEGG = MELBHKPHBBC.eNone;
		Singleton<MessageSystemEx>.Instance.SendMessage(101218u);
	}

	private void EKNPLFGLMDG(int JFDBEBMJNEE, bool KGLHBNLBMMA)
	{
		foreach (GEDOJPFMCMG item in PEIMNEINELE.DKOAFMOOAJI.HPKLPFJDIEB(JFDBEBMJNEE))
		{
			if (!item.LADOMFNPHAO)
			{
				if (item.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
				{
					bOJFGPGNBNC.OGBAHCALEMB = !KGLHBNLBMMA;
				}
				else if (item.AEMIODFJKKJ != null)
				{
					item.AEMIODFJKKJ.FPNPPHIPMGF(KGLHBNLBMMA);
				}
				else if (KGLHBNLBMMA && item.CPBHCKIFHKK)
				{
					item.CPBHCKIFHKK = false;
				}
				Singleton<INILNBIPACN>.Instance.GHFKEKEHHMO(item.GPNEDNDNELJ, KGLHBNLBMMA, JNLEFNOFKED.BackgroundMode);
			}
		}
	}

	private void EKPALGJNNIE()
	{
		HBFAEFCEEGG = MELBHKPHBBC.FadeOut;
		NBLNLFEFDGF.BNMIMODLHDJ();
		if (JAFBCFAAIFL != null && CBIPAIKLIGM == null && !PDBGBJCBGCC)
		{
			AOPLFMBGNNF = JAFBCFAAIFL;
		}
		else
		{
			AOPLFMBGNNF = null;
		}
		JAFBCFAAIFL = CBIPAIKLIGM;
		NADIGHHKJPA?.Invoke();
		NADIGHHKJPA = null;
		LEACHLINAJK = 240;
		if (BBDOHLGENNF == null || !BBDOHLGENNF.PADJHECFOCO(MCHCBNJDIDL: false))
		{
			JKPOJKJHLAM();
		}
	}
}
