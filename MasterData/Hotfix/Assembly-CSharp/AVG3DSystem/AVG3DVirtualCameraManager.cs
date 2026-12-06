using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using Lobby.World;
using Lobby.World.Furniture;
using LogEngine;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DVirtualCameraManager : MonoBehaviour
{
	public class JDODJMIDLPG
	{
		public string EMNKHKDFJGP = "";

		public string ANOPANMOAIF = "";

		public Vector3 NHOHNBCMMKE;

		public float NMHPOEBBMJA = 1f;

		public float JGICDDIHFEB = 1f;

		public JDODJMIDLPG(string FNKAKKHCMEF, Vector3 NJGAMFFALEM, float KIGNHLECCPB, float CKNOEHJLFNG)
		{
			EMNKHKDFJGP = FNKAKKHCMEF;
			NHOHNBCMMKE = NJGAMFFALEM;
			NMHPOEBBMJA = KIGNHLECCPB;
			JGICDDIHFEB = CKNOEHJLFNG;
		}
	}

	public class DBNMLLOGAML
	{
		public GameObject PDMLHKCCBIK;

		public string EMNKHKDFJGP = "";

		public bool CBBLHGEFCED;

		public string AEIBNKCHIKI;

		public uint KFBMBEHDFCB;

		public OAMNCHAEOIJ NKBBBCINMHL;

		public float IIENJNOJLAN;

		public DBNMLLOGAML(GameObject NEKGPHCCMAB, string FNKAKKHCMEF, bool IKLPKGJJBGA, string NKCDBDHDKOJ, uint DOEFMCBILJM, OAMNCHAEOIJ ECJCFGGMGGM, float ILMDNPMFELL)
		{
			PDMLHKCCBIK = NEKGPHCCMAB;
			EMNKHKDFJGP = FNKAKKHCMEF;
			CBBLHGEFCED = IKLPKGJJBGA;
			AEIBNKCHIKI = NKCDBDHDKOJ;
			KFBMBEHDFCB = DOEFMCBILJM;
			NKBBBCINMHL = ECJCFGGMGGM;
			IIENJNOJLAN = ILMDNPMFELL;
		}
	}

	[CompilerGenerated]
	private sealed class IIOMAILEALK
	{
		public DBNMLLOGAML param;

		public Predicate<CinemachineSmoothPath> _003C_003E9__0;

		internal bool KKCGMHJMNFK(CinemachineSmoothPath x)
		{
			return x.gameObject.name == param.AEIBNKCHIKI;
		}

		public IIOMAILEALK()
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

	private string OBAHBFFMHHP = "";

	private JDODJMIDLPG JHLGGKEJHNL;

	private GameObject BCLPIGDKMFN;

	private RaycastHit[] DEDCBHFBOGK = new RaycastHit[10];

	private Transform DGEINFKIBGN;

	private List<uint> NOPMANMIKLM = new List<uint>();

	private HashSet<uint> GLGJHBPBLKO = new HashSet<uint>();

	[SerializeField]
	protected AVG3DEngine engine;

	private Camera KPADMDOFCMJ;

	[SerializeField]
	private VirtualCameraEvent onVirtualCameraChanged = new VirtualCameraEvent();

	private const uint NDBJKPIJPPA = 2u;

	private string HJJJGENLCKD = "";

	private DBNMLLOGAML BLBAOLKJKLI;

	public GameObject CurrentVirtualCameraGO;

	private int IHGDNBJELNE;

	private uint GMOIAOGMNDF;

	private List<CinemachineVirtualCamera> CPOIKCFALGA = new List<CinemachineVirtualCamera>();

	private List<CinemachineVirtualCamera> CJLDFGGJIJA = new List<CinemachineVirtualCamera>();

	private Dictionary<string, CinemachineVirtualCamera> MPNBDGNIPJP = new Dictionary<string, CinemachineVirtualCamera>();

	private List<CinemachineSmoothPath> HDJGJEHBCOB = new List<CinemachineSmoothPath>();

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);

	public Camera IDIFDAKBCOE => KPADMDOFCMJ;

	public VirtualCameraEvent JJJIBAJONAA => onVirtualCameraChanged;

	public void ADBOGKFGJLH()
	{
		CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = GEBNNOIJCDF();
		if (cinemachineBasicMultiChannelPerlin == null)
		{
			LoggerHelper.Error("AVG3D ClearNoise noiseVC == null.");
		}
		else
		{
			cinemachineBasicMultiChannelPerlin.m_NoiseProfile = null;
		}
	}

	public void KDDKMIGOKLE()
	{
		if (KPADMDOFCMJ == null)
		{
			KPADMDOFCMJ = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.CameraMgr?.IDIFDAKBCOE ?? GameObject.FindWithTag("MainCamera").GetComponent<Camera>();
		}
		LoggerHelper.Info("AVG3D InitVirtualCamera");
		if (AFCNKFAELJK.IBLHFEPPAHI.KKDPCNKOEHF == null)
		{
			LoggerHelper.Info("AVG3D InitVirtualCamera Engine.DataManager.CameraRoot == null");
			return;
		}
		CJLDFGGJIJA = AFCNKFAELJK.IBLHFEPPAHI.KKDPCNKOEHF.GetComponentsInChildren<CinemachineVirtualCamera>(includeInactive: true).ToList();
		LoggerHelper.Info($"AVG3D InitVirtualCamera vcList.Count: {CJLDFGGJIJA.Count}");
		foreach (CinemachineVirtualCamera item in CJLDFGGJIJA)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int i = 0; (long)i < 2L; i++)
		{
			MPELOMMPNDI(i);
		}
		HDJGJEHBCOB = AFCNKFAELJK.IBLHFEPPAHI.KJDJDABADOF.GetComponentsInChildren<CinemachineSmoothPath>(includeInactive: true).ToList();
	}

	private bool GAONBKPOEEL(Transform LECPGMCDNBF, out uint FCPGFIFHLFO, out KOALNCOOKKG ELMFNGIGAFA)
	{
		ELMFNGIGAFA = null;
		FCPGFIFHLFO = 0u;
		FurnitureColliderBind component = LECPGMCDNBF.gameObject.GetComponent<FurnitureColliderBind>();
		if (component == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr == null)
		{
			LoggerHelper.Info("[AVG3D] AVG3DVirtualCameraManager CheckVCHitResultIsStatic furnitureCollider == null");
			return false;
		}
		FCPGFIFHLFO = (uint)component.FurnitureID;
		if (CFFDNBDNIJD(FCPGFIFHLFO))
		{
			LoggerHelper.Info("[AVG3D] AVG3DVirtualCameraManager CheckVCHitResultIsStatic CheckFurnitureIsFinishing == True");
			return false;
		}
		ELMFNGIGAFA = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(FCPGFIFHLFO);
		if (ELMFNGIGAFA == null || ELMFNGIGAFA.GBNCDMBLKMC() == null)
		{
			LoggerHelper.Info("[AVG3D] AVG3DVirtualCameraManager CheckVCHitResultIsStatic furnitureEntity == null");
			return false;
		}
		return true;
	}

	public void NIJCKENBIHJ()
	{
		AIIPPKLFODD();
		HJJJGENLCKD = "";
		CurrentVirtualCameraGO = null;
		BLBAOLKJKLI = null;
		CJLDFGGJIJA = new List<CinemachineVirtualCamera>();
		MPNBDGNIPJP.Clear();
		foreach (CinemachineVirtualCamera item in CPOIKCFALGA)
		{
			DFFOJPOAKJJ(item);
		}
		IHGDNBJELNE = 0;
		KAHKDGBJDGJ();
	}

	private void IBLNABLCGNA()
	{
		if (!DNKKMEPLPGP())
		{
			return;
		}
		Vector3 position = KPADMDOFCMJ.transform.position;
		List<BCFLKLNMPLN> list = new List<BCFLKLNMPLN>();
		list = ((AFCNKFAELJK.BAECKMHJHKB.HPLPHLEFEFM != null) ? AFCNKFAELJK.BAECKMHJHKB.HPLPHLEFEFM.NJHNMAFCMBC : AFCNKFAELJK.IBLHFEPPAHI.CCFPDLPLAAL.NJHNMAFCMBC);
		engine.BAECKMHJHKB.PBCKKPKCLNN.PNJEEOEMAKC();
		foreach (BCFLKLNMPLN item in list)
		{
			string fNKAKKHCMEF = item.FNKAKKHCMEF;
			CinemachineVirtualCamera cinemachineVirtualCamera = AFCNKFAELJK.GGADMIEBMAC.ICPAOEKANDO(fNKAKKHCMEF);
			if (cinemachineVirtualCamera != null)
			{
				position = cinemachineVirtualCamera.transform.position;
			}
			foreach (KeyValuePair<uint, GameObject> item2 in engine.IBLHFEPPAHI.MetaData.FPIBGBDCCNM())
			{
				GameObject value = item2.Value;
				if (!value.activeSelf)
				{
					continue;
				}
				Transform chest = value.transform;
				ModelBonesGroup component = item2.Value.GetComponent<ModelBonesGroup>();
				if (component != null)
				{
					chest = component.Chest;
				}
				if (!DDNEMKIFBDM(chest.position))
				{
					continue;
				}
				Vector3 normalized = (chest.position - position).normalized;
				float maxDistance = Vector3.Distance(position, chest.position);
				int num = Physics.SphereCastNonAlloc(position, 0.5f, normalized, DEDCBHFBOGK, maxDistance);
				float num2 = 60f;
				for (int i = 0; i < num; i++)
				{
					RaycastHit raycastHit = DEDCBHFBOGK[i];
					Vector3 normalized2 = (raycastHit.point - position).normalized;
					float num3 = Vector3.Angle(normalized, normalized2);
					if (raycastHit.point == Vector3.zero && raycastHit.distance == 0f)
					{
						num3 = num2;
					}
					if (num3 <= num2 && AOLKKNPLLBE(raycastHit.collider.transform, out var FCPGFIFHLFO, out var ELMFNGIGAFA) && !FEKCAOCDAIP(FCPGFIFHLFO))
					{
						LoggerHelper.Info("AVG3D AVG3DVirtualCameraManager hit: " + CBIFMKLHAGP(DEDCBHFBOGK[i].collider.transform));
						bool flag = false;
						ELMFNGIGAFA.GBNCDMBLKMC().KJKHOEOBEPE(flag);
						if (flag)
						{
							engine.BAECKMHJHKB.PBCKKPKCLNN.EBIHBIICJCF(FCPGFIFHLFO);
						}
						else
						{
							engine.BAECKMHJHKB.PBCKKPKCLNN.ENIGIHNEHHE(FCPGFIFHLFO);
						}
					}
				}
			}
		}
	}

	private string CBIFMKLHAGP(Transform PPJGFEAOAKE)
	{
		string text = PPJGFEAOAKE.name;
		while (PPJGFEAOAKE.parent != null)
		{
			PPJGFEAOAKE = PPJGFEAOAKE.parent;
			text = PPJGFEAOAKE.name + "/" + text;
		}
		return text;
	}

	private bool AOLKKNPLLBE(Transform LECPGMCDNBF, out uint FCPGFIFHLFO, out KOALNCOOKKG ELMFNGIGAFA)
	{
		FCPGFIFHLFO = 0u;
		ELMFNGIGAFA = null;
		if (LECPGMCDNBF == null)
		{
			LoggerHelper.Info("[AVG3D] AVG3DVirtualCameraManager CheckVCHitResultIsFurniture hitTransform == null");
			return false;
		}
		LoggerHelper.Info("AVG3D AVG3DVirtualCameraManager CheckVCHitResultIsFurniture: " + CBIFMKLHAGP(LECPGMCDNBF));
		if (!GKJCICBCIIE(LECPGMCDNBF, out FCPGFIFHLFO, out ELMFNGIGAFA))
		{
			return GAONBKPOEEL(LECPGMCDNBF, out FCPGFIFHLFO, out ELMFNGIGAFA);
		}
		return true;
	}

	private void DFFOJPOAKJJ(CinemachineVirtualCamera NNHDAJBDKJJ)
	{
		NNHDAJBDKJJ.m_Lens.FieldOfView = 45f;
		NNHDAJBDKJJ.m_Lens.NearClipPlane = 0.1f;
		NNHDAJBDKJJ.m_Lens.FarClipPlane = 5000f;
		NNHDAJBDKJJ.Priority = 10;
		NNHDAJBDKJJ.LookAt = null;
		NNHDAJBDKJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void LAKIEGKPAAG(List<uint> EEKCIDABKPN)
	{
		NOPMANMIKLM.Clear();
		NOPMANMIKLM.AddRange(EEKCIDABKPN);
	}

	public bool FEKCAOCDAIP(uint FCPGFIFHLFO)
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.FurnitureMgr?.MDMPMNLHGDD(FCPGFIFHLFO) ?? false)
		{
			LoggerHelper.Info("[AVG3D] AVG3DVirtualCameraManager CheckFurnitureIdInWhiteList IsMaylingFurniture");
			return true;
		}
		if (NOPMANMIKLM.Contains(FCPGFIFHLFO))
		{
			return true;
		}
		if (OFKNNADBBEH.IHGCLIIHMKD((int)FCPGFIFHLFO))
		{
			return true;
		}
		return false;
	}

	public void CEGNNLGAJLK(JDODJMIDLPG BLBAOLKJKLI)
	{
		LoggerHelper.Info("AVG3D SetNoise camName: " + BLBAOLKJKLI.EMNKHKDFJGP);
		JHLGGKEJHNL = BLBAOLKJKLI;
		OBAHBFFMHHP = BLBAOLKJKLI.EMNKHKDFJGP;
		BCLPIGDKMFN = null;
		if (OBAHBFFMHHP == "")
		{
			if (CurrentVirtualCameraGO == null)
			{
				LoggerHelper.Error("AVG3D SetNoise curNoiseVCName is empty and CurrentVirtualCameraGO == null.");
				return;
			}
			BCLPIGDKMFN = CurrentVirtualCameraGO;
		}
		else
		{
			foreach (CinemachineVirtualCamera item in CJLDFGGJIJA)
			{
				if (item.name == OBAHBFFMHHP)
				{
					BCLPIGDKMFN = item.gameObject;
				}
			}
		}
		DPHPOHIKPPJ();
	}

	public void KAHKDGBJDGJ()
	{
		Array.Clear(DEDCBHFBOGK, 0, DEDCBHFBOGK.Length);
		GLGJHBPBLKO.Clear();
	}

	public void AIIPPKLFODD()
	{
	}

	public CinemachineVirtualCamera ICPAOEKANDO(string IELDKIHNDNN)
	{
		if (MPNBDGNIPJP.ContainsKey(IELDKIHNDNN))
		{
			return MPNBDGNIPJP.get_Item(IELDKIHNDNN);
		}
		foreach (CinemachineVirtualCamera item in CJLDFGGJIJA)
		{
			if (item.name == HJJJGENLCKD)
			{
				MPNBDGNIPJP.set_Item(HJJJGENLCKD, item);
				return item;
			}
		}
		return null;
	}

	private bool CFFDNBDNIJD(uint FCPGFIFHLFO)
	{
		if (GLGJHBPBLKO.Count == 0)
		{
			List<BDFCAFEJNNF> list = LKPKEOCIFAI.EIFIJOAHBNO.GetList();
			for (int i = 0; i < list.Count; i++)
			{
				BDFCAFEJNNF bDFCAFEJNNF = list.get_Item(i);
				if (bDFCAFEJNNF.DLJBHKHHFLG != 1)
				{
					continue;
				}
				foreach (uint item in bDFCAFEJNNF.HGDCIDANMCL)
				{
					GLGJHBPBLKO.Add(item);
				}
			}
		}
		if (GLGJHBPBLKO.Contains(FCPGFIFHLFO))
		{
			return true;
		}
		return false;
	}

	private bool DDNEMKIFBDM(Vector3 AIKBEILBMJH)
	{
		Plane[] planes = GeometryUtility.CalculateFrustumPlanes(KPADMDOFCMJ);
		Bounds bounds = new Bounds(AIKBEILBMJH, new Vector3(1f, 2f, 1f));
		return GeometryUtility.TestPlanesAABB(planes, bounds);
	}

	public bool DNKKMEPLPGP()
	{
		if (engine.IBLHFEPPAHI.EnableRaycastHideFurniture)
		{
			return true;
		}
		return false;
	}

	public CinemachineBrain APLHLKFPNJC()
	{
		CinemachineBrain result = null;
		CinemachineVirtualCamera cinemachineVirtualCamera = DBENLBAGEDC();
		if (cinemachineVirtualCamera != null)
		{
			result = CinemachineCore.Instance.FindPotentialTargetBrain(cinemachineVirtualCamera);
		}
		return result;
	}

	private void MPELOMMPNDI(int AKPKAAGLPHJ)
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = null;
		if (AKPKAAGLPHJ + 1 > CPOIKCFALGA.Count)
		{
			GameObject gameObject = new GameObject($"EmptyCameraGO{AKPKAAGLPHJ}");
			gameObject.transform.SetParent(transform);
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			cinemachineVirtualCamera = gameObject.AddComponent<CinemachineVirtualCamera>();
			cinemachineVirtualCamera.AddCinemachineComponent<CinemachineHardLookAt>();
			CPOIKCFALGA.Add(cinemachineVirtualCamera);
		}
		cinemachineVirtualCamera = CPOIKCFALGA.get_Item(AKPKAAGLPHJ);
		DFFOJPOAKJJ(cinemachineVirtualCamera);
	}

	private bool GKJCICBCIIE(Transform LECPGMCDNBF, out uint FCPGFIFHLFO, out KOALNCOOKKG ELMFNGIGAFA)
	{
		ELMFNGIGAFA = null;
		FCPGFIFHLFO = 0u;
		if (DGEINFKIBGN == null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr != null)
		{
			DGEINFKIBGN = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.FBNHHAFOGMH;
		}
		if (DGEINFKIBGN == null)
		{
			LoggerHelper.Info("[AVG3D] AVG3DVirtualCameraManager CheckVCHitResultIsDynamic _furnitureTransform == null");
			return false;
		}
		FurnitureBinding component = LECPGMCDNBF.gameObject.GetComponent<FurnitureBinding>();
		if (component == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null || MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr == null)
		{
			LoggerHelper.Info("[AVG3D] AVG3DVirtualCameraManager CheckVCHitResultIsDynamic FurnitureBinding == null");
			return false;
		}
		FCPGFIFHLFO = component.furnitureId;
		ELMFNGIGAFA = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(FCPGFIFHLFO);
		if (ELMFNGIGAFA == null || ELMFNGIGAFA.GBNCDMBLKMC() == null)
		{
			LoggerHelper.Info("[AVG3D] AVG3DVirtualCameraManager CheckVCHitResultIsDynamic furnitureEntity == null");
			return false;
		}
		return LECPGMCDNBF.IsChildOf(DGEINFKIBGN.transform);
	}

	public CinemachineVirtualCamera DBENLBAGEDC()
	{
		if (CurrentVirtualCameraGO == null)
		{
			return null;
		}
		return CurrentVirtualCameraGO.GetComponent<CinemachineVirtualCamera>();
	}

	public void MFFFJNBFNAH(DBNMLLOGAML BLBAOLKJKLI)
	{
		IIOMAILEALK CS_0024_003C_003E8__locals18 = new IIOMAILEALK();
		CS_0024_003C_003E8__locals18.param = BLBAOLKJKLI;
		LoggerHelper.Info("AVG3D ActivateVirtualCamera camName: " + CS_0024_003C_003E8__locals18.param.EMNKHKDFJGP);
		HJJJGENLCKD = CS_0024_003C_003E8__locals18.param.EMNKHKDFJGP;
		GameObject currentVirtualCameraGO = CurrentVirtualCameraGO;
		CurrentVirtualCameraGO = null;
		LoggerHelper.Info($"AVG3D ActivateVirtualCamera vcList count {CJLDFGGJIJA.Count}");
		CinemachineBlendDefinition defaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
		if (CS_0024_003C_003E8__locals18.param.NKBBBCINMHL == OAMNCHAEOIJ.Linear)
		{
			defaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Linear, CS_0024_003C_003E8__locals18.param.IIENJNOJLAN);
		}
		else if (CS_0024_003C_003E8__locals18.param.NKBBBCINMHL == OAMNCHAEOIJ.EaseInOut)
		{
			defaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseInOut, CS_0024_003C_003E8__locals18.param.IIENJNOJLAN);
		}
		else if (CS_0024_003C_003E8__locals18.param.NKBBBCINMHL == OAMNCHAEOIJ.EaseIn)
		{
			defaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseIn, CS_0024_003C_003E8__locals18.param.IIENJNOJLAN);
		}
		else if (CS_0024_003C_003E8__locals18.param.NKBBBCINMHL == OAMNCHAEOIJ.EaseOut)
		{
			defaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseOut, CS_0024_003C_003E8__locals18.param.IIENJNOJLAN);
		}
		else if (CS_0024_003C_003E8__locals18.param.NKBBBCINMHL == OAMNCHAEOIJ.HardIn)
		{
			defaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.HardIn, CS_0024_003C_003E8__locals18.param.IIENJNOJLAN);
		}
		else if (CS_0024_003C_003E8__locals18.param.NKBBBCINMHL == OAMNCHAEOIJ.HardOut)
		{
			defaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.HardOut, CS_0024_003C_003E8__locals18.param.IIENJNOJLAN);
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.cameraBrain.m_DefaultBlend = defaultBlend;
		}
		else
		{
			CinemachineBrain cinemachineBrain = IDIFDAKBCOE?.GetComponent<CinemachineBrain>();
			if (cinemachineBrain != null)
			{
				cinemachineBrain.m_DefaultBlend = defaultBlend;
			}
		}
		if (HJJJGENLCKD == "")
		{
			if (IHGDNBJELNE >= CPOIKCFALGA.Count)
			{
				return;
			}
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - GMOIAOGMNDF < 1)
			{
				CurrentVirtualCameraGO = currentVirtualCameraGO;
				return;
			}
			CurrentVirtualCameraGO = CPOIKCFALGA.get_Item(IHGDNBJELNE).gameObject;
			IHGDNBJELNE = (IHGDNBJELNE + 1) % 2;
			GMOIAOGMNDF = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
			{
				Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE;
				CurrentVirtualCameraGO.transform.position = camera.transform.position;
				CurrentVirtualCameraGO.transform.rotation = camera.transform.rotation;
				CurrentVirtualCameraGO.transform.localScale = camera.transform.localScale;
				CurrentVirtualCameraGO.GetComponent<CinemachineVirtualCamera>().m_Lens.FieldOfView = camera.fieldOfView;
			}
			else if (IDIFDAKBCOE != null)
			{
				CurrentVirtualCameraGO.transform.position = IDIFDAKBCOE.transform.position;
				CurrentVirtualCameraGO.transform.rotation = IDIFDAKBCOE.transform.rotation;
				CurrentVirtualCameraGO.transform.localScale = IDIFDAKBCOE.transform.localScale;
				CurrentVirtualCameraGO.GetComponent<CinemachineVirtualCamera>().m_Lens.FieldOfView = IDIFDAKBCOE.fieldOfView;
			}
			CurrentVirtualCameraGO.KJKHOEOBEPE(JLDANEKNAAH: false);
			CurrentVirtualCameraGO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			foreach (CinemachineVirtualCamera item in CJLDFGGJIJA)
			{
				if (item.name == HJJJGENLCKD)
				{
					CurrentVirtualCameraGO = item.gameObject;
					item.KJKHOEOBEPE(JLDANEKNAAH: true);
					if (CS_0024_003C_003E8__locals18.param.AEIBNKCHIKI != "")
					{
						CinemachineSmoothPath path = HDJGJEHBCOB.Find((CinemachineSmoothPath x) => x.gameObject.name == CS_0024_003C_003E8__locals18.param.AEIBNKCHIKI);
						if (!item.gameObject.GetComponent<CinemachineDollyCart>())
						{
							item.gameObject.AddComponent<CinemachineDollyCart>();
						}
						CinemachineDollyCart component = item.gameObject.GetComponent<CinemachineDollyCart>();
						component.m_Path = path;
						component.m_Speed = CS_0024_003C_003E8__locals18.param.KFBMBEHDFCB;
					}
				}
				else
				{
					item.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}
		IBLNABLCGNA();
		onVirtualCameraChanged.Invoke(this, CurrentVirtualCameraGO);
	}

	private CinemachineBasicMultiChannelPerlin GEBNNOIJCDF()
	{
		CinemachineVirtualCamera component = BCLPIGDKMFN.GetComponent<CinemachineVirtualCamera>();
		if (component == null)
		{
			LoggerHelper.Error("AVG3D ChangeNoiseSettings vcComponent == null.");
			return null;
		}
		CinemachineBasicMultiChannelPerlin cinemachineComponent = component.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
		if (cinemachineComponent == null)
		{
			LoggerHelper.Error("AVG3D ChangeNoiseSettings noiseComponent == null.");
			return null;
		}
		return cinemachineComponent;
	}

	private void DPHPOHIKPPJ()
	{
		CinemachineBasicMultiChannelPerlin cinemachineBasicMultiChannelPerlin = GEBNNOIJCDF();
		if (cinemachineBasicMultiChannelPerlin == null)
		{
			LoggerHelper.Error("AVG3D ChangeNoiseSettings noiseVC == null.");
			return;
		}
		cinemachineBasicMultiChannelPerlin.m_PivotOffset = JHLGGKEJHNL.NHOHNBCMMKE;
		cinemachineBasicMultiChannelPerlin.m_FrequencyGain = JHLGGKEJHNL.NMHPOEBBMJA;
		cinemachineBasicMultiChannelPerlin.m_AmplitudeGain = JHLGGKEJHNL.JGICDDIHFEB;
	}
}
