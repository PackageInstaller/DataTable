using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using LogEngine;
using Sirenix.OdinInspector;
using UI._3DModel.FacilityBarrack;
using UnityEngine;
using UnityEngine.Rendering;

namespace AVG3DSystem;

public class AVG3DMainSystem : MonoSingleton<AVG3DMainSystem>
{
	public enum BKEDMGFHNPH
	{
		Immune,
		Day,
		Night
	}

	[CompilerGenerated]
	private sealed class GAEKLKCJLAB
	{
		public AVG3DMainSystem _003C_003E4__this;

		public BIMHIAPDNGO avg3DMetaData;

		public GAEKLKCJLAB()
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

		internal void ENHPAMCMNPL()
		{
			_003C_003E4__this.AFCNKFAELJK.PEHPPFLMAMF();
			if (!avg3DMetaData.DDBBDMFGOFN && !avg3DMetaData.CEGLHPJPGDC)
			{
				avg3DMetaData.KEJBAKJOBOF();
			}
			_003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.FKFBMCFFBNP(avg3DMetaData);
			avg3DMetaData.GCAEECLLDMD = false;
			_003C_003E4__this.AFCNKFAELJK.KBECHKOOGKI();
		}
	}

	[CompilerGenerated]
	private sealed class PKPLNHNHNGL
	{
		public BIMHIAPDNGO ContinuousAVG3DMetaData;

		public AVG3DMainSystem _003C_003E4__this;

		public PKPLNHNHNGL()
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

		internal void OOABGMBJJBH()
		{
			LoggerHelper.Info("[AVG3D] PlayContinuousAVG3D Do Not Need day night switch" + $"AvgId = {ContinuousAVG3DMetaData.BJHIGAPDGBP}, FileName = {ContinuousAVG3DMetaData.BPOBEPCMNIC}");
			_003C_003E4__this.AFCNKFAELJK.IOCBLBEMLBF(ContinuousAVG3DMetaData);
		}
	}

	[CompilerGenerated]
	private sealed class BHDMFIMBFKJ
	{
		public BIMHIAPDNGO dayNightMetaData;

		public AVG3DMainSystem _003C_003E4__this;

		internal void DKMEGBBPGJL()
		{
			dayNightMetaData.GCAEECLLDMD = true;
			uint num = _003C_003E4__this.BNKHHPKDMAP(dayNightMetaData);
			if (num != 0)
			{
				LobbyHelper.EGGCOLENKMM((int)(num - 1));
			}
			else
			{
				LobbyHelper.EGGCOLENKMM(0);
			}
			Singleton<FBMILMFLJFI>.Instance.LADJEOPPLMH(KLPOLAPCBLG: false, CBNCMFIAABF: true);
			Singleton<ELCLECKEIGP>.Instance.BPGINKKCGEE(dayNightMetaData);
			_003C_003E4__this.AFCNKFAELJK.MPKAPMFAOAK();
		}

		internal void JLICCOFKNFN()
		{
			_003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.EnableEndBlackScreen = false;
			_003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.ForceCloseEnhanceBlack = false;
			DKMEGBBPGJL();
		}

		public BHDMFIMBFKJ()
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

	[CompilerGenerated]
	private sealed class KEOKPHFPIKN
	{
		public GPDCPOHFKPD model;

		public uint gunId;

		internal void GOOPJGPPMII()
		{
			Transform head = model.LLJMDMEOLKJ.GetComponent<ModelBonesGroup>().Head;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HHCMIKJJFEK>(head);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IMMHICLAOND(gunId);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HHJGFJKAKJM(model.EJCKGNGCMLF?.Head ?? model.LLJMDMEOLKJ.transform);
		}

		public KEOKPHFPIKN()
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

	[CompilerGenerated]
	private sealed class AEKGLEIDNEM
	{
		public float elapsedTime;

		public float duration;

		public Transform target;

		public Vector3 startWorld;

		public Vector3 initialVelocity;

		public Vector3 a;

		public Vector3 rotation;

		public AVG3DMainSystem _003C_003E4__this;

		public int id;

		public AEKGLEIDNEM()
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

		internal void OJGNANPBIIB()
		{
			elapsedTime = Mathf.Min(elapsedTime + Time.deltaTime, duration);
			target.position = DNJMPMJOCIO.LOFOLDDJJFB(startWorld, initialVelocity, a, elapsedTime);
			target.rotation = Quaternion.Euler(target.rotation.eulerAngles + rotation);
			if (elapsedTime >= duration)
			{
				_003C_003E4__this.AFCNKFAELJK?.BAECKMHJHKB?.AHOLKABINKB?.OECNENIDECO(id);
				_003C_003E4__this.ActiveItemThrowTaskIdList.set_Item(target, -1);
			}
		}
	}

	[CompilerGenerated]
	private static AVG3DMainSystem DHBKPJJECND__BackingField;

	[SerializeField]
	private AVG3DEngine engine;

	private BIMHIAPDNGO OCOBNKEAJOB;

	[SerializeField]
	private bool useCommanderPosition;

	[SerializeField]
	private bool dayNightSwitchTest;

	[SerializeField]
	private bool getModelFromModelRoot;

	[SerializeField]
	private uint tempGunId;

	[SerializeField]
	private uint tempClothId;

	[KLHOELNDKEP]
	public string plotAvgIdEditor = "S00101";

	[SerializeField]
	public bool FakeLobbyAVG3DEditor;

	[KLHOELNDKEP]
	[SerializeField]
	public List<uint> ContinuousIdEditor = new List<uint>();

	[SerializeField]
	[KLHOELNDKEP]
	public List<string> ContinuousNameEditor = new List<string>();

	public CKLPIAHBPMB.IJKFGJDLBMN batteryMode;

	private GameObject JFCEAEDNPOP;

	public Transform ItemThrowTarget;

	public Vector3 ItemThrowItemTransPos;

	public Vector3 ItemThrowItemTransRot;

	public float ItemThrowItemTransScale = 1f;

	public Dictionary<Transform, int> ActiveItemThrowTaskIdList = new Dictionary<Transform, int>();

	public Vector3 ItemThrowStartWorld = Vector3.zero;

	public Vector3 ItemThrowInitialVelocity = new Vector3(0f, 2.5f, -10f);

	public float ItemThrowGravity = 4f;

	public float ItemThrowResistanceXZ;

	public Vector3 ItemThrowRotation;

	public float ItemThrowDuration = 1.45f;

	public float ItemThrowGoalSphereRadius = 0.04f;

	public new static AVG3DMainSystem IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public AVG3DEngine AFCNKFAELJK => engine;

	private string CGNKLOCANLM => $"当前XZ向量长度: {new Vector3(ItemThrowInitialVelocity.x, 0f, ItemThrowInitialVelocity.z).magnitude}";

	[KLHOELNDKEP]
	private ValueDropdownList<string> BPBNOKFMJPM()
	{
		ValueDropdownList<string> valueDropdownList = new ValueDropdownList<string>();
		foreach (NOIEPNFADMM item in LKPKEOCIFAI.HNDHGACNFMG.GetList())
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item.NONLFBHJEGI);
			if (dataById != null && dataById.FJOHFBDLKDH != null && dataById.FJOHFBDLKDH.Length > 0)
			{
				LOAFHNPIJMJ dataById2 = LKPKEOCIFAI.GOLJKKHFKPG.GetDataById(dataById.FJOHFBDLKDH[0]);
				valueDropdownList.Add(item.AICBHBLGGFL.EFBNCCHMFCE + "_" + dataById2.DJAJFGJAAFC, dataById2.DJAJFGJAAFC);
			}
		}
		return valueDropdownList;
	}

	[KLHOELNDKEP]
	public void KBECHKOOGKI()
	{
		BPDCGJDEKDC(OCOBNKEAJOB, () =>
		{
			AFCNKFAELJK.IBLHFEPPAHI.FKFBMCFFBNP(OCOBNKEAJOB);
			AFCNKFAELJK.KBECHKOOGKI();
		});
	}

	public void NBOIJKJOFEK()
	{
		AFCNKFAELJK.DGCOGCFCDML();
	}

	[KLHOELNDKEP]
	public void KIGEMKDFDJM()
	{
		GCFMOALFGOF("Y00102");
		KBECHKOOGKI();
	}

	[KLHOELNDKEP]
	public void FLCLEJBBEPP()
	{
		Transform itemThrowTarget = ItemThrowTarget;
		if (itemThrowTarget == null)
		{
			LoggerHelper.Error("[AVG3D-Test] 目标为空!!");
			return;
		}
		if (AFCNKFAELJK?.BAECKMHJHKB?.AHOLKABINKB == null)
		{
			LoggerHelper.Error("[AVG3D-Test] ItemManager!!");
			return;
		}
		if (ActiveItemThrowTaskIdList.TryGetValue(itemThrowTarget, out var value) && value >= 0)
		{
			AFCNKFAELJK.BAECKMHJHKB.AHOLKABINKB.OECNENIDECO(value);
		}
		ActiveItemThrowTaskIdList.set_Item(itemThrowTarget, -1);
	}

	[KLHOELNDKEP]
	public void LEMAFAJHMBC()
	{
		GCFMOALFGOF("A00101");
	}

	public void ALGGDNHIJGC()
	{
		Transform itemThrowTarget = ItemThrowTarget;
		if (itemThrowTarget == null)
		{
			LoggerHelper.Error("[AVG3D-Test] AVG3D AVG3DItemManager targetItem == null.");
			return;
		}
		itemThrowTarget.transform.localPosition = ItemThrowItemTransPos;
		itemThrowTarget.transform.localRotation = Quaternion.Euler(ItemThrowItemTransRot);
		itemThrowTarget.transform.localScale = new Vector3(ItemThrowItemTransScale, ItemThrowItemTransScale, ItemThrowItemTransScale);
	}

	[KLHOELNDKEP]
	public void CFNAJPABAOM(uint GLMHFKJLMDP, uint AOFLPHNJFON)
	{
		Singleton<ELCLECKEIGP>.Instance.NLBKFMGNEHK(GLMHFKJLMDP, AOFLPHNJFON);
	}

	private void OnDisable()
	{
		LoggerHelper.Info("[AVG3D] AVG3DMainSystem！(Inactive / Disabled)");
	}

	private uint BNKHHPKDMAP(BIMHIAPDNGO FPEHCHBININ)
	{
		if (FPEHCHBININ == null || FPEHCHBININ.AEMNNNLIDJP == null)
		{
			return 0u;
		}
		uint result = FPEHCHBININ.AEMNNNLIDJP.POEAKFJMHPM;
		if (dayNightSwitchTest)
		{
			result = ((!LobbyHelper.ELPMFBDPLID()) ? 1u : 2u);
		}
		return result;
	}

	private void BPDCGJDEKDC(BIMHIAPDNGO FPEHCHBININ, Action PJOEPJLIBJB = null, bool AKIIEHMCJBI = false)
	{
		BHDMFIMBFKJ CS_0024_003C_003E8__locals7 = new BHDMFIMBFKJ();
		CS_0024_003C_003E8__locals7.dayNightMetaData = FPEHCHBININ;
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (CCJIHBLELGJ(CS_0024_003C_003E8__locals7.dayNightMetaData))
		{
			if (AKIIEHMCJBI)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
				{
					CS_0024_003C_003E8__locals7._003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.EnableEndBlackScreen = false;
					CS_0024_003C_003E8__locals7._003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.ForceCloseEnhanceBlack = false;
					CS_0024_003C_003E8__locals7.DKMEGBBPGJL();
				});
			}
			else
			{
				CS_0024_003C_003E8__locals7.DKMEGBBPGJL();
			}
		}
		else
		{
			PJOEPJLIBJB();
		}
	}

	[KLHOELNDKEP]
	public void NDODHLKGLAF()
	{
		GCFMOALFGOF("Y00503");
		KBECHKOOGKI();
	}

	private void OnEnable()
	{
		LoggerHelper.Info("[AVG3D] AVG3DMainSystem (Active)");
	}

	public T DLEONICKLKD<T>() where T : class
	{
		if (engine == null)
		{
			return null;
		}
		if (typeof(T) == typeof(AVG3DSelectionManager))
		{
			return engine.DKNAPGFFHBI as T;
		}
		if (typeof(T) == typeof(AVG3DConfig))
		{
			return engine.AKFBPHIKGDJ as T;
		}
		if (typeof(T) == typeof(AVG3DUguiManager))
		{
			return engine.CAEHMHJDEHC as T;
		}
		if (typeof(T) == typeof(AVG3DMessageWindowManager))
		{
			return engine.MGBOHCMHCOJ as T;
		}
		if (typeof(T) == typeof(AVG3DDataManager))
		{
			return engine.IBLHFEPPAHI as T;
		}
		if (typeof(T) == typeof(AVG3DTime))
		{
			return engine.FJGEBJEBPJG as T;
		}
		if (typeof(T) == typeof(AVG3DVirtualCameraManager))
		{
			return engine.GGADMIEBMAC as T;
		}
		if (typeof(T) == typeof(AVG3DCameraManager))
		{
			return engine.HIENJGPMOIE as T;
		}
		if (typeof(T) == typeof(AVG3DSoundManager))
		{
			return engine.EEIOAOJHJIA as T;
		}
		if (typeof(T) == typeof(AVG3DCharacterManager))
		{
			return engine.IEMJPCPOJKP as T;
		}
		if (typeof(T) == typeof(AVG3DBacklogManager))
		{
			return engine.JNPKJNOJHMP as T;
		}
		if (typeof(T) == typeof(AVG3DBlackScreenManager))
		{
			return engine.JFMGJDABEPB as T;
		}
		if (typeof(T) == typeof(AVG3DTimelineManager))
		{
			return engine.MIAELJHKMCK as T;
		}
		if (typeof(T) == typeof(AOMFIHOHBEE))
		{
			return engine.BCGKKBBDKBO as T;
		}
		return null;
	}

	[KLHOELNDKEP]
	public void ADPPDKEFLAO()
	{
		GCFMOALFGOF("G03601");
	}

	public void ALBHKINJFIK(BIMHIAPDNGO IGLGGKLFOHA, string FGLFAKPDCAB = "")
	{
		PKPLNHNHNGL CS_0024_003C_003E8__locals17 = new PKPLNHNHNGL();
		CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData = IGLGGKLFOHA;
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		try
		{
			if (!FKJLMABNILC.CADKMNDGKFK(CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BPOBEPCMNIC, out var _))
			{
				LoggerHelper.Error("[AVG3D] AVG3D播放失败！PlayContinuousAVG3D " + $"avgId={CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BJHIGAPDGBP}, avgFileName={CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BPOBEPCMNIC}");
				AFCNKFAELJK.MPKAPMFAOAK();
			}
			else if (AFCNKFAELJK.PKDGPAJBEAC)
			{
				if (AFCNKFAELJK.IBLHFEPPAHI == null || AFCNKFAELJK.IBLHFEPPAHI.MetaData == null)
				{
					LoggerHelper.Info("[AVG3D] PlayContinuousAVG3D Engine.IsRunning Engine.DataManager.MetaData == null");
					AFCNKFAELJK.MPKAPMFAOAK();
					return;
				}
				LoggerHelper.Info("[AVG3D] PlayContinuousAVG3D Engine.IsRunning " + $"NewAvgId = {CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BJHIGAPDGBP}, NewAvgFileName = {CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BPOBEPCMNIC}");
				CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.JAHCDHJCNAE = FGLFAKPDCAB;
				BPDCGJDEKDC(CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData, () =>
				{
					LoggerHelper.Info("[AVG3D] PlayContinuousAVG3D Do Not Need day night switch" + $"AvgId = {CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BJHIGAPDGBP}, FileName = {CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BPOBEPCMNIC}");
					CS_0024_003C_003E8__locals17._003C_003E4__this.AFCNKFAELJK.IOCBLBEMLBF(CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData);
				}, AKIIEHMCJBI: true);
			}
			else
			{
				LoggerHelper.Error("[AVG3D] PlayContinuousAVG3D Engine Is Not Running " + $"NewAvgId = {CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BJHIGAPDGBP}, NewAvgFileName = {CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BPOBEPCMNIC}");
				AFCNKFAELJK.MPKAPMFAOAK();
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error("[AVG3D]  AVG3D播放失败！PlayContinuousAVG3D " + $"avgId={CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BJHIGAPDGBP}, avgFileName={CS_0024_003C_003E8__locals17.ContinuousAVG3DMetaData.BPOBEPCMNIC}, exception={arg}");
			AFCNKFAELJK.MPKAPMFAOAK();
		}
	}

	[KLHOELNDKEP]
	private ValueDropdownList<CKLPIAHBPMB.IJKFGJDLBMN> ALHBNFDMPPN()
	{
		ValueDropdownList<CKLPIAHBPMB.IJKFGJDLBMN> valueDropdownList = new ValueDropdownList<CKLPIAHBPMB.IJKFGJDLBMN>();
		foreach (CKLPIAHBPMB.IJKFGJDLBMN value in Enum.GetValues(typeof(CKLPIAHBPMB.IJKFGJDLBMN)))
		{
			valueDropdownList.Add(value);
		}
		return valueDropdownList;
	}

	private bool CCJIHBLELGJ(BIMHIAPDNGO FPEHCHBININ)
	{
		LoggerHelper.Info($"[AVG3D] CheckNeedDayNightSwitch AvgId = {FPEHCHBININ.BJHIGAPDGBP}, FileName = {FPEHCHBININ.BPOBEPCMNIC}");
		if (!FPEHCHBININ.PBBCJAOBHCJ)
		{
			return false;
		}
		uint num = BNKHHPKDMAP(FPEHCHBININ);
		if (num == 1 && !LobbyHelper.ELPMFBDPLID())
		{
			return true;
		}
		if (num == 2 && LobbyHelper.ELPMFBDPLID())
		{
			return true;
		}
		return false;
	}

	[KLHOELNDKEP]
	public void ABEHOMGKKNI()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCookSendDialog, new LJCLNCFCLFE.DPGCEOGLKIB(1001u));
	}

	public void PLLKEOCPGBB(string KOKKEMABOMA)
	{
		GameObject gameObject = engine.BAECKMHJHKB.AHOLKABINKB.HNOGMECDACG(KOKKEMABOMA);
		if (gameObject == null)
		{
			LoggerHelper.Info("未找到目标");
		}
		else
		{
			ItemThrowTarget = gameObject.transform;
		}
	}

	private void GLDCGPNGGDD()
	{
	}

	[KLHOELNDKEP]
	public void DGCOGCFCDML()
	{
		NBOIJKJOFEK();
	}

	[KLHOELNDKEP]
	public void HJKBGIBHMPG()
	{
		NKNLABCGIGD();
	}

	[CompilerGenerated]
	private void OAEPLKPOGLJ()
	{
		Debug.LogError("3333");
		JFBBAACJADL();
	}

	public void NKNLABCGIGD()
	{
		AFCNKFAELJK.HJKBGIBHMPG();
	}

	[KLHOELNDKEP]
	public void JFBBAACJADL()
	{
		ALDDGIOOJEO();
	}

	[KLHOELNDKEP]
	public void OBBFGHGHGON()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComNetworkWaitDialog, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
	}

	[KLHOELNDKEP]
	public void HPHJJPNDFJG()
	{
		GCFMOALFGOF("Y00201");
		KBECHKOOGKI();
	}

	[KLHOELNDKEP]
	public void JNCJBPAGCMC()
	{
		AEKGLEIDNEM CS_0024_003C_003E8__locals33 = new AEKGLEIDNEM();
		CS_0024_003C_003E8__locals33._003C_003E4__this = this;
		CS_0024_003C_003E8__locals33.target = ItemThrowTarget;
		CS_0024_003C_003E8__locals33.initialVelocity = ItemThrowInitialVelocity;
		float itemThrowGravity = ItemThrowGravity;
		float itemThrowResistanceXZ = ItemThrowResistanceXZ;
		CS_0024_003C_003E8__locals33.rotation = ItemThrowRotation;
		CS_0024_003C_003E8__locals33.duration = ItemThrowDuration;
		if (CS_0024_003C_003E8__locals33.target == null)
		{
			LoggerHelper.Error("[AVG3D-Test] 目标为空!!");
			return;
		}
		if (AFCNKFAELJK?.BAECKMHJHKB?.AHOLKABINKB == null)
		{
			LoggerHelper.Error("[AVG3D-Test] ItemManager!!");
			return;
		}
		if (ActiveItemThrowTaskIdList.TryGetValue(CS_0024_003C_003E8__locals33.target, out CS_0024_003C_003E8__locals33.id) && CS_0024_003C_003E8__locals33.id >= 0)
		{
			AFCNKFAELJK.BAECKMHJHKB.AHOLKABINKB.OECNENIDECO(CS_0024_003C_003E8__locals33.id);
		}
		CS_0024_003C_003E8__locals33.a = new Vector3(itemThrowResistanceXZ, 0f - itemThrowGravity, itemThrowResistanceXZ);
		CS_0024_003C_003E8__locals33.startWorld = ItemThrowStartWorld;
		CS_0024_003C_003E8__locals33.elapsedTime = 0f;
		CS_0024_003C_003E8__locals33.id = AFCNKFAELJK.BAECKMHJHKB.AHOLKABINKB.JAKEBIAHLDN(() =>
		{
			CS_0024_003C_003E8__locals33.elapsedTime = Mathf.Min(CS_0024_003C_003E8__locals33.elapsedTime + Time.deltaTime, CS_0024_003C_003E8__locals33.duration);
			CS_0024_003C_003E8__locals33.target.position = DNJMPMJOCIO.LOFOLDDJJFB(CS_0024_003C_003E8__locals33.startWorld, CS_0024_003C_003E8__locals33.initialVelocity, CS_0024_003C_003E8__locals33.a, CS_0024_003C_003E8__locals33.elapsedTime);
			CS_0024_003C_003E8__locals33.target.rotation = Quaternion.Euler(CS_0024_003C_003E8__locals33.target.rotation.eulerAngles + CS_0024_003C_003E8__locals33.rotation);
			if (CS_0024_003C_003E8__locals33.elapsedTime >= CS_0024_003C_003E8__locals33.duration)
			{
				CS_0024_003C_003E8__locals33._003C_003E4__this.AFCNKFAELJK?.BAECKMHJHKB?.AHOLKABINKB?.OECNENIDECO(CS_0024_003C_003E8__locals33.id);
				CS_0024_003C_003E8__locals33._003C_003E4__this.ActiveItemThrowTaskIdList.set_Item(CS_0024_003C_003E8__locals33.target, -1);
			}
		});
		ActiveItemThrowTaskIdList.set_Item(CS_0024_003C_003E8__locals33.target, CS_0024_003C_003E8__locals33.id);
	}

	private Vector3 EIALBCNEMJL()
	{
		return ItemThrowStartWorld;
	}

	[CompilerGenerated]
	private void CMFOODDLOLL()
	{
		AFCNKFAELJK.IBLHFEPPAHI.FKFBMCFFBNP(OCOBNKEAJOB);
		AFCNKFAELJK.KBECHKOOGKI();
	}

	[KLHOELNDKEP]
	public void HLGCKGONNJD(string LOFOELMBDBM = "M00101", string FGLFAKPDCAB = "")
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && useCommanderPosition)
		{
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
			OCOBNKEAJOB = new BIMHIAPDNGO(LOFOELMBDBM, new BIMHIAPDNGO.PHBOCIGOKEC(transform.position, transform.rotation, transform.localScale));
		}
		else
		{
			OCOBNKEAJOB = new BIMHIAPDNGO(LOFOELMBDBM);
		}
		ALBHKINJFIK(OCOBNKEAJOB);
	}

	private new void Awake()
	{
		IMEHFOJFKKB = this;
		LKPKEOCIFAI.GOLJKKHFKPG.ForcePreLoadAll();
	}

	[KLHOELNDKEP]
	public void FIDFFBIOFGE(string IGCJFEMAFAG = "Lobby_Dual_Scene_LevaSSR02")
	{
		if (!(IGCJFEMAFAG == "") && Enum.IsDefined(typeof(OPAIOHOAACK), IGCJFEMAFAG))
		{
			OPAIOHOAACK iHDOLLGDFEG = (OPAIOHOAACK)Enum.Parse(typeof(OPAIOHOAACK), IGCJFEMAFAG);
			if (Singleton<DAKEBNIBNDP>.Instance.IFFHGPEIJDB(iHDOLLGDFEG) != null)
			{
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(iHDOLLGDFEG);
			}
		}
	}

	[KLHOELNDKEP]
	public bool DKHLPPHHOFF()
	{
		if (ContinuousIdEditor.Count > 0 && ContinuousNameEditor.Count > 0 && ContinuousIdEditor.Count == ContinuousNameEditor.Count)
		{
			return true;
		}
		return false;
	}

	public void ANAGPNKONCC()
	{
		LoggerHelper.Info("==AVG SetCommanderNeutralShadowCastOff");
		if (!(AFCNKFAELJK != null) || !(AFCNKFAELJK.IBLHFEPPAHI != null) || AFCNKFAELJK.IBLHFEPPAHI.MetaData == null)
		{
			return;
		}
		GameObject cBLHGECALJF = AFCNKFAELJK.IBLHFEPPAHI.MetaData.CBLHGECALJF;
		if (!(cBLHGECALJF != null))
		{
			return;
		}
		SkinnedMeshRenderer[] componentsInChildren = cBLHGECALJF.GetComponentsInChildren<SkinnedMeshRenderer>();
		if (componentsInChildren == null)
		{
			return;
		}
		SkinnedMeshRenderer[] array = componentsInChildren;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
		{
			if (skinnedMeshRenderer != null)
			{
				skinnedMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
				LoggerHelper.Info("==AVG CommanderNeutral 关闭阴影投射 = " + skinnedMeshRenderer.gameObject.name);
			}
		}
	}

	[KLHOELNDKEP]
	public void HCMGBLJGDEN()
	{
		Singleton<ELCLECKEIGP>.Instance.PMDAJNFLJKP();
	}

	[KLHOELNDKEP]
	public void OLPBEKELNOB(Vector3 MKEMAJFGGCH, string KEPFOCNKMLC = "Sharkry", string LJOKKHADJFE = "Lobby_MoodBubble_Confusion10")
	{
		if (JFCEAEDNPOP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JFCEAEDNPOP);
		}
		GameObject gameObject = engine.IBLHFEPPAHI.MetaData.JIPOHBMMHEL(KEPFOCNKMLC);
		if (gameObject != null)
		{
			JFCEAEDNPOP = ONKGIFBGIGG.DLMNIFLOHFI(gameObject, LJOKKHADJFE, MKEMAJFGGCH);
		}
	}

	[KLHOELNDKEP]
	public void NFLCLLGHMJJ(uint GLMHFKJLMDP = 1039u, string KANBFHACCCK = "P01502")
	{
		KEOKPHFPIKN CS_0024_003C_003E8__locals9 = new KEOKPHFPIKN();
		CS_0024_003C_003E8__locals9.gunId = GLMHFKJLMDP;
		AFCNKFAELJK.PEHPPFLMAMF();
		if (OCOBNKEAJOB != null)
		{
			OCOBNKEAJOB.NIJCKENBIHJ();
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && useCommanderPosition)
		{
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
			OCOBNKEAJOB = new BIMHIAPDNGO(KANBFHACCCK, new BIMHIAPDNGO.PHBOCIGOKEC(transform.position, transform.rotation, transform.localScale));
		}
		else
		{
			OCOBNKEAJOB = new BIMHIAPDNGO(KANBFHACCCK);
		}
		CS_0024_003C_003E8__locals9.model = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.ILFCCCHKGHN(CS_0024_003C_003E8__locals9.gunId);
		if (tempGunId != 0 && tempClothId != 0)
		{
			OCOBNKEAJOB.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
			{
				new BIMHIAPDNGO.NKPEAEEOLKI(CS_0024_003C_003E8__locals9.gunId, CS_0024_003C_003E8__locals9.model)
			});
		}
		OCOBNKEAJOB.LGHBDIOAGOM = true;
		OCOBNKEAJOB.AOGMLPPEDNC(() =>
		{
			Transform head = CS_0024_003C_003E8__locals9.model.LLJMDMEOLKJ.GetComponent<ModelBonesGroup>().Head;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HHCMIKJJFEK>(head);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IMMHICLAOND(CS_0024_003C_003E8__locals9.gunId);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.HHJGFJKAKJM(CS_0024_003C_003E8__locals9.model.EJCKGNGCMLF?.Head ?? CS_0024_003C_003E8__locals9.model.LLJMDMEOLKJ.transform);
		});
		OCOBNKEAJOB.KEJBAKJOBOF();
		AFCNKFAELJK.IBLHFEPPAHI.FKFBMCFFBNP(OCOBNKEAJOB);
		AFCNKFAELJK.KBECHKOOGKI();
	}

	[KLHOELNDKEP]
	public void PHFBHICHNNN()
	{
		GCFMOALFGOF("K01702");
	}

	[KLHOELNDKEP]
	public void DNLNADCHKIP()
	{
		gameObject.SetActive(value: true);
	}

	private void OFJIMOJJNDE()
	{
		Vector3 vector = EIALBCNEMJL();
		Vector3 vector2 = new Vector3(ItemThrowInitialVelocity.x, 0f, ItemThrowInitialVelocity.z);
		if (!(vector2.magnitude < 0.01f))
		{
			float sqrMagnitude = vector2.sqrMagnitude;
			Vector3 normalized = vector2.normalized;
			Vector3 vector3 = vector + vector2;
			float num = Mathf.Min(sqrMagnitude * 0.2f, 0.3f);
			float num2 = num * 0.5f;
			Vector3 vector4 = new Vector3(0f - normalized.z, 0f, normalized.x);
			Gizmos.color = OGHFECDKBND.JPDCCPKBBJJ("66CCFF");
			Gizmos.DrawLine(vector, vector3);
			Gizmos.DrawLine(vector3, vector3 - normalized * num + vector4 * num2);
			Gizmos.DrawLine(vector3, vector3 - normalized * num - vector4 * num2);
		}
	}

	[KLHOELNDKEP]
	public void HFOFKMLCEOF()
	{
		if (!(engine == null))
		{
			engine.BAECKMHJHKB.POMFMHDNKKC.LPIHJHAMCGK(batteryMode);
		}
	}

	[KLHOELNDKEP]
	public void GCFMOALFGOF(string LOFOELMBDBM = "G03401", string FGLFAKPDCAB = "")
	{
		try
		{
			AFCNKFAELJK.PEHPPFLMAMF();
			if (OCOBNKEAJOB != null)
			{
				OCOBNKEAJOB.NIJCKENBIHJ();
			}
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && useCommanderPosition)
			{
				Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
				OCOBNKEAJOB = new BIMHIAPDNGO(LOFOELMBDBM, new BIMHIAPDNGO.PHBOCIGOKEC(transform.position, transform.rotation, transform.localScale));
			}
			else
			{
				OCOBNKEAJOB = new BIMHIAPDNGO(LOFOELMBDBM);
			}
			if (tempGunId != 0 && tempClothId != 0)
			{
				OCOBNKEAJOB.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
				{
					new BIMHIAPDNGO.NKPEAEEOLKI(tempGunId, tempClothId)
				});
			}
			OCOBNKEAJOB.BHCJDEABDCM = getModelFromModelRoot;
			OCOBNKEAJOB.KEJBAKJOBOF();
			OCOBNKEAJOB.JAHCDHJCNAE = FGLFAKPDCAB;
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[AVG3D] StartLoadingScenarioData！avgId={OCOBNKEAJOB.BJHIGAPDGBP}, avgFileName={OCOBNKEAJOB.BPOBEPCMNIC}, exception={arg}");
			AFCNKFAELJK.MPKAPMFAOAK();
		}
	}

	public void NOIEODEGLIH()
	{
		if (ItemThrowTarget == null)
		{
			LoggerHelper.Info("未找到目标");
			return;
		}
		ItemThrowItemTransPos = ItemThrowTarget.position;
		ItemThrowStartWorld = ItemThrowTarget.position;
	}

	[KLHOELNDKEP]
	public void BDJBFKDFLFL()
	{
		GCFMOALFGOF("M00101");
	}

	public BIMHIAPDNGO GABJIKKDGHN()
	{
		if (engine == null || engine.BAECKMHJHKB == null || engine.IBLHFEPPAHI == null)
		{
			return null;
		}
		return engine.IBLHFEPPAHI.MetaData;
	}

	[KLHOELNDKEP]
	public void APNCDCKDJDJ()
	{
		Transform itemThrowTarget = ItemThrowTarget;
		if (itemThrowTarget == null)
		{
			LoggerHelper.Error("[AVG3D-Test] 目标为空!!");
			return;
		}
		Camera camera = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.CameraMgr?.IDIFDAKBCOE;
		if (camera == null)
		{
			LoggerHelper.Error("[AVG3D-Test] 没有找到主相机!!");
			return;
		}
		itemThrowTarget.position = camera.transform.position + camera.transform.forward.normalized;
		ItemThrowItemTransPos = itemThrowTarget.position;
	}

	public void ALDDGIOOJEO()
	{
		AFCNKFAELJK.NADCEHNLHDJ();
	}

	[CompilerGenerated]
	private void KPIIKNMBMAB()
	{
		AFCNKFAELJK.PEHPPFLMAMF();
		if (!OCOBNKEAJOB.DDBBDMFGOFN)
		{
			OCOBNKEAJOB.KEJBAKJOBOF();
		}
		AFCNKFAELJK.IBLHFEPPAHI.FKFBMCFFBNP(OCOBNKEAJOB);
		AFCNKFAELJK.KBECHKOOGKI();
	}

	private void OnDrawGizmosSelected()
	{
		GLDCGPNGGDD();
	}

	[KLHOELNDKEP]
	public void OJCMOACKKKC()
	{
		GCFMOALFGOF("Y00403");
		KBECHKOOGKI();
	}

	public void PLHHPCEHPML(string KANBFHACCCK, string FGLFAKPDCAB = "")
	{
		try
		{
			if (!FKJLMABNILC.CADKMNDGKFK(KANBFHACCCK, out var _))
			{
				LoggerHelper.Error("[AVG3D] AVG3D播放失败！avgId=" + KANBFHACCCK);
				return;
			}
			LoggerHelper.Info("[AVG3D] PlayAVG3D！avgId=" + KANBFHACCCK + ", startPageId=" + FGLFAKPDCAB);
			if (AFCNKFAELJK.PKDGPAJBEAC)
			{
				if (AFCNKFAELJK.IBLHFEPPAHI != null && AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
				{
					LoggerHelper.Error("[AVG3D] PlayAVG3D Engine.IsRunning " + $"OldAvgId = {AFCNKFAELJK.IBLHFEPPAHI.MetaData.BJHIGAPDGBP}, " + "OldAvgFileName = " + AFCNKFAELJK.IBLHFEPPAHI.MetaData.BPOBEPCMNIC + ",NewAvgId = " + KANBFHACCCK);
				}
				else
				{
					LoggerHelper.Error("[AVG3D] PlayAVG3D Engine.IsRunning NewAvgId = " + KANBFHACCCK);
				}
				return;
			}
			OCOBNKEAJOB = new BIMHIAPDNGO(KANBFHACCCK);
			OCOBNKEAJOB.JAHCDHJCNAE = FGLFAKPDCAB;
			BPDCGJDEKDC(OCOBNKEAJOB, () =>
			{
				AFCNKFAELJK.PEHPPFLMAMF();
				if (!OCOBNKEAJOB.DDBBDMFGOFN)
				{
					OCOBNKEAJOB.KEJBAKJOBOF();
				}
				AFCNKFAELJK.IBLHFEPPAHI.FKFBMCFFBNP(OCOBNKEAJOB);
				AFCNKFAELJK.KBECHKOOGKI();
			});
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[AVG3D] AVG3D播放失败！avgId={KANBFHACCCK}, exception={arg}");
			AFCNKFAELJK.MPKAPMFAOAK();
		}
	}

	[KLHOELNDKEP]
	public void CGOGEBMLNDO(float NLEPJEHDPIN)
	{
		Vector3 vector = new Vector3(ItemThrowInitialVelocity.x, 0f, ItemThrowInitialVelocity.z).normalized * NLEPJEHDPIN;
		ItemThrowInitialVelocity = new Vector3(vector.x, ItemThrowInitialVelocity.y, vector.z);
	}

	[KLHOELNDKEP]
	public void JEMNIHGJMEH()
	{
		AFCNKFAELJK.PEHPPFLMAMF();
		if (OCOBNKEAJOB != null)
		{
			OCOBNKEAJOB.NIJCKENBIHJ();
		}
		string oICLNGFHCKK = "K01702";
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && useCommanderPosition)
		{
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
			OCOBNKEAJOB = new BIMHIAPDNGO(oICLNGFHCKK, new BIMHIAPDNGO.PHBOCIGOKEC(transform.position, transform.rotation, transform.localScale));
		}
		else
		{
			OCOBNKEAJOB = new BIMHIAPDNGO(oICLNGFHCKK);
		}
		if (tempGunId != 0 && tempClothId != 0)
		{
			OCOBNKEAJOB.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
			{
				new BIMHIAPDNGO.NKPEAEEOLKI(tempGunId, tempClothId)
			});
		}
		OCOBNKEAJOB.MANDJJAKHKB(0u, new List<BIMHIAPDNGO.CGOOJLLCNAG>
		{
			new BIMHIAPDNGO.CGOOJLLCNAG("1111", () =>
			{
				Debug.LogError("1111");
				JFBBAACJADL();
			}),
			new BIMHIAPDNGO.CGOOJLLCNAG("2222", () =>
			{
				Debug.LogError("2222");
				JFBBAACJADL();
			}),
			new BIMHIAPDNGO.CGOOJLLCNAG("3333", () =>
			{
				Debug.LogError("3333");
				JFBBAACJADL();
			})
		});
		OCOBNKEAJOB.KEJBAKJOBOF();
		AFCNKFAELJK.IBLHFEPPAHI.FKFBMCFFBNP(OCOBNKEAJOB);
	}

	[KLHOELNDKEP]
	public void FCPFCOANLLK()
	{
		foreach (KeyValuePair<uint, List<uint>> item in Singleton<ELCLECKEIGP>.Instance.IBNDAPLPPCE)
		{
			Debug.LogError("gunid " + item.Key);
			foreach (uint item2 in item.Value)
			{
				Debug.LogError("choice " + item2);
			}
		}
	}

	public bool AAFAIEOHGEC()
	{
		if (engine == null)
		{
			return false;
		}
		if (engine.BAECKMHJHKB == null)
		{
			return false;
		}
		return AFCNKFAELJK.PKDGPAJBEAC;
	}

	[CompilerGenerated]
	private void OBADEJGFNJG()
	{
		Debug.LogError("2222");
		JFBBAACJADL();
	}

	private void OBCJNHMEFKN()
	{
		if (!(ItemThrowTarget == null))
		{
			Vector3 vector = EIALBCNEMJL();
			Gizmos.color = OGHFECDKBND.JPDCCPKBBJJ("EE0000");
			Vector3 aCCGGGPIHAM = new Vector3(ItemThrowResistanceXZ, 0f - ItemThrowGravity, ItemThrowResistanceXZ);
			Vector3 vector2 = vector;
			for (int i = 1; i <= 64; i++)
			{
				float lMPKNNDBFFF = ItemThrowDuration * (float)i / 64f;
				Vector3 vector3 = DNJMPMJOCIO.LOFOLDDJJFB(vector, ItemThrowInitialVelocity, aCCGGGPIHAM, lMPKNNDBFFF);
				Gizmos.DrawLine(vector2, vector3);
				vector2 = vector3;
			}
			Gizmos.color = OGHFECDKBND.JPDCCPKBBJJ("66CCFF");
			Gizmos.DrawSphere(vector2, ItemThrowGoalSphereRadius);
		}
	}

	[KLHOELNDKEP]
	public void FHDDIJOECLM()
	{
		AFCNKFAELJK.PEHPPFLMAMF();
		if (OCOBNKEAJOB != null)
		{
			OCOBNKEAJOB.NIJCKENBIHJ();
		}
		string oICLNGFHCKK = "C02501";
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && useCommanderPosition)
		{
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LBOBFOJNCCN();
			OCOBNKEAJOB = new BIMHIAPDNGO(oICLNGFHCKK, new BIMHIAPDNGO.PHBOCIGOKEC(transform.position, transform.rotation, transform.localScale));
		}
		else
		{
			OCOBNKEAJOB = new BIMHIAPDNGO(oICLNGFHCKK);
		}
		if (tempGunId != 0 && tempClothId != 0)
		{
			OCOBNKEAJOB.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
			{
				new BIMHIAPDNGO.NKPEAEEOLKI(tempGunId, tempClothId)
			});
		}
		OCOBNKEAJOB.GKAKGENMOGH(new List<BIMHIAPDNGO.GMIDAFLJADB>
		{
			new BIMHIAPDNGO.GMIDAFLJADB("CoffeeCup", "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Ornament/Lobby_Public_CoffeeA.prefab", EBJEDACDLJL: true),
			new BIMHIAPDNGO.GMIDAFLJADB("CoffeeDish", "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Ornament/Lobby_Public_CoffeeDishA.prefab", EBJEDACDLJL: true),
			new BIMHIAPDNGO.GMIDAFLJADB("CoffeeSpoon", "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Ornament/Lobby_Public_CoffeeSpoonA.prefab", EBJEDACDLJL: true)
		});
		OCOBNKEAJOB.ADFJFDHHEMA(new List<string> { "Cup1" }, new List<string> { "Cup2", "Cup3" });
		OCOBNKEAJOB.KEJBAKJOBOF();
		AFCNKFAELJK.IBLHFEPPAHI.FKFBMCFFBNP(OCOBNKEAJOB);
	}

	[KLHOELNDKEP]
	public void JLJKIBNPKPM(string ACCGGGPIHAM)
	{
		Debug.LogError(BIMHIAPDNGO.PIMONAKJDED(ACCGGGPIHAM));
	}

	[KLHOELNDKEP]
	public void ONDIKIALKJN()
	{
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.TutorialManager.LMJOHLCNKHD)
		{
			Debug.LogError("Is In TutorialOrCanInTutorial");
		}
		else
		{
			Debug.LogError("Is Not In TutorialOrCanInTutorial");
		}
	}

	[CompilerGenerated]
	private void PBGMLJIMHFG()
	{
		Debug.LogError("1111");
		JFBBAACJADL();
	}

	[KLHOELNDKEP]
	public void EPEELDFABMB()
	{
		GCFMOALFGOF("Y00108");
		KBECHKOOGKI();
	}

	public void PLHHPCEHPML(BIMHIAPDNGO OCOBNKEAJOB, string FGLFAKPDCAB = "")
	{
		GAEKLKCJLAB CS_0024_003C_003E8__locals23 = new GAEKLKCJLAB();
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		CS_0024_003C_003E8__locals23.avg3DMetaData = OCOBNKEAJOB;
		try
		{
			if (!FKJLMABNILC.CADKMNDGKFK(CS_0024_003C_003E8__locals23.avg3DMetaData.BPOBEPCMNIC, out var _))
			{
				LoggerHelper.Error($"[AVG3D] AVG3D播放失败！avgId={CS_0024_003C_003E8__locals23.avg3DMetaData.BJHIGAPDGBP}, avgFileName={CS_0024_003C_003E8__locals23.avg3DMetaData.BPOBEPCMNIC}");
				return;
			}
			LoggerHelper.Info($"[AVG3D] PlayAVG3D！avgId={CS_0024_003C_003E8__locals23.avg3DMetaData.BJHIGAPDGBP}, startPageId={FGLFAKPDCAB}");
			if (AFCNKFAELJK.PKDGPAJBEAC)
			{
				if (AFCNKFAELJK.IBLHFEPPAHI != null && AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
				{
					LoggerHelper.Error("[AVG3D] PlayAVG3D Engine.IsRunning " + $"OldAvgId = {AFCNKFAELJK.IBLHFEPPAHI.MetaData.BJHIGAPDGBP}, " + "OldAvgFileName = " + AFCNKFAELJK.IBLHFEPPAHI.MetaData.BPOBEPCMNIC + "," + $"NewAvgId = {CS_0024_003C_003E8__locals23.avg3DMetaData.BJHIGAPDGBP}, NewAvgFileName = {CS_0024_003C_003E8__locals23.avg3DMetaData.BPOBEPCMNIC}");
				}
				else
				{
					LoggerHelper.Error("[AVG3D] PlayAVG3D Engine.IsRunning " + $"NewAvgId = {CS_0024_003C_003E8__locals23.avg3DMetaData.BJHIGAPDGBP}, NewAvgFileName = {CS_0024_003C_003E8__locals23.avg3DMetaData.BPOBEPCMNIC}");
				}
				return;
			}
			this.OCOBNKEAJOB = CS_0024_003C_003E8__locals23.avg3DMetaData;
			CS_0024_003C_003E8__locals23.avg3DMetaData.JAHCDHJCNAE = FGLFAKPDCAB;
			BPDCGJDEKDC(CS_0024_003C_003E8__locals23.avg3DMetaData, () =>
			{
				CS_0024_003C_003E8__locals23._003C_003E4__this.AFCNKFAELJK.PEHPPFLMAMF();
				if (!CS_0024_003C_003E8__locals23.avg3DMetaData.DDBBDMFGOFN && !CS_0024_003C_003E8__locals23.avg3DMetaData.CEGLHPJPGDC)
				{
					CS_0024_003C_003E8__locals23.avg3DMetaData.KEJBAKJOBOF();
				}
				CS_0024_003C_003E8__locals23._003C_003E4__this.AFCNKFAELJK.IBLHFEPPAHI.FKFBMCFFBNP(CS_0024_003C_003E8__locals23.avg3DMetaData);
				CS_0024_003C_003E8__locals23.avg3DMetaData.GCAEECLLDMD = false;
				CS_0024_003C_003E8__locals23._003C_003E4__this.AFCNKFAELJK.KBECHKOOGKI();
			});
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[AVG3D]  AVG3D播放失败！avgId={CS_0024_003C_003E8__locals23.avg3DMetaData.BJHIGAPDGBP}, avgFileName={CS_0024_003C_003E8__locals23.avg3DMetaData.BPOBEPCMNIC}, exception={arg}");
			AFCNKFAELJK.MPKAPMFAOAK();
		}
	}

	[KLHOELNDKEP]
	public void MPHJDNJMPOA()
	{
		BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(new List<uint> { 10170501u, 10170502u, 10170503u, 10170504u, 10170505u, 10170506u });
		bIMHIAPDNGO.FOPAOAMGKIC = "LobbyASMR";
		bIMHIAPDNGO.EIBHDGANHAB((BIMHIAPDNGO.MAJPIPOEAFN info) =>
		{
			string arg = NJLJGIPKOMP.DPNHHMCGAOC(30 + DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
			string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800605), arg);
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), fCMKJABEDAA, null, (object obj) =>
			{
				/*Error near IL_0002: Invalid metadata token*/;
			}, null, KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage);
		});
		IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
	}

	[KLHOELNDKEP]
	public void MLCGAJEPHNH()
	{
		GCFMOALFGOF(plotAvgIdEditor);
		KBECHKOOGKI();
	}
}
