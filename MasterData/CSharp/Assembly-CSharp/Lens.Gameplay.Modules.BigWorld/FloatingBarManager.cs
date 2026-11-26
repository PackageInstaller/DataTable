using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Flows;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FloatingBarManager : Singleton<FloatingBarManager>
{
	public enum EPrefabType
	{
		HEAD_INFO_BAR_NORMAL,
		HEAD_INFO_BAR_ELITE,
		HEAD_INFO_BAR_KIBO,
		BUFF_INFO,
		STACK_INFO,
		ENTRY_INFO,
		BUFF_INFO_TMP,
		Max
	}

	public static Action<EFloatingBarType, EntityHandle> RegisterFloatingBarHandle = null;

	public static Action<EFloatingBarType, EntityHandle> UnregisterFloatingBarHandle = null;

	public static Action<EFloatingBarType, EntityHandle> RegisterPetEnterHandle = null;

	public static Action<EFloatingBarType, EntityHandle> RegisterPetExitHaddle = null;

	public static Action<EFloatingBarType, EntityHandle> RegisterMonsterCatchChangeHandle = null;

	public static Action<int, bool> SetFloatingBarVisibleHandle = null;

	public static Action<bool> BattleChangeHandle = null;

	public static bool hideHpBar = false;

	private static string[] s_battle3DUIName = new string[7] { "HEAD_INFO_BAR_NORMAL", "HEAD_INFO_BAR_ELITE", "HEAD_INFO_BAR_KIBO", "BUFF_INFO", "STACK_INFO", "ENTRY_INFO", "BUFF_INFO_TMP" };

	private static string[] s_battle3DUIPrefabAssetPath = new string[7] { "Program/Battle/3DUI/pre_headinfo_normal_canvas_3d.prefab", "Program/Battle/3DUI/pre_headinfo_elite_canvas_3d.prefab", "Program/Battle/3DUI/pre_headinfo_petduel_canvas_3d.prefab", "Program/Battle/3DUI/Buff/pre_buff_item_3d.prefab", "Program/Battle/3DUI/Buff/pre_stack_buff_3d.prefab", "Program/Battle/3DUI/Buff/pre_entry_item_3d.prefab", "Program/Battle/3DUI/Buff/pre_buff_item_3d_tmp.prefab" };

	private GameObject battleHeadManager;

	private const int s_preload_bar_count = 14;

	private GOLoader[] m_prefabLoaderList;

	private GOLoader m_prefabLoader;

	public static Vector3 hidePos = new Vector3(0f, 10000f, -10000f);

	private GOLoader prefabLoader
	{
		get
		{
			if (m_prefabLoader == null || m_prefabLoader.isDispose)
			{
				m_prefabLoader = PrefabManager.Instance.GetLoader("FloatingBarManager");
				m_prefabLoader.UpdateSetting(GOLoaderSetting.Get(7, 21, 10, 3));
			}
			return m_prefabLoader;
		}
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnFlowComplete);
		GameFlow.flowEvent.Listen(EGameFlowEvent.ScenePrepared, OnFlowComplete);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnFlowComplete);
	}

	private void OnFlowComplete(EGameFlowEvent id, VarList args)
	{
		CreatePrefabLoaderList();
		PreInstanceBars(EPrefabType.BUFF_INFO);
		PreInstanceBars(EPrefabType.BUFF_INFO_TMP);
		PreInstanceBars(EPrefabType.STACK_INFO);
		PreInstanceBars(EPrefabType.ENTRY_INFO);
		if (BattleManager.IsInKiBoBattle())
		{
			ClearBars(EPrefabType.HEAD_INFO_BAR_NORMAL);
			ClearBars(EPrefabType.HEAD_INFO_BAR_ELITE);
			PreInstanceBars(EPrefabType.HEAD_INFO_BAR_KIBO);
		}
		else if (!DeviceGradeHelper.IsLowMemoryDevice())
		{
			ClearBars(EPrefabType.HEAD_INFO_BAR_KIBO);
			PreInstanceBars(EPrefabType.HEAD_INFO_BAR_NORMAL);
			PreInstanceBars(EPrefabType.HEAD_INFO_BAR_ELITE);
		}
	}

	public static void SetHead(Transform head_root)
	{
		Singleton<FloatingBarManager>.p_instance.battleHeadManager = head_root.gameObject;
	}

	private void PreInstanceBars(EPrefabType prefabType)
	{
		if (DeviceGradeHelper.IsLowMemoryDevice() || !ResStrategyMgr.PreloadUI.IsPreloadFloatingBar || battleHeadManager == null || m_prefabLoaderList[(int)prefabType] == null)
		{
			return;
		}
		for (int i = 0; i < ResStrategyMgr.PreloadUI.GetPreloadCount((int)prefabType); i++)
		{
			m_prefabLoaderList[(int)prefabType].SpawnAsync(s_battle3DUIPrefabAssetPath[(int)prefabType], (uint u, GameObject o) =>
			{
				m_prefabLoaderList[(int)prefabType].Recycle(o);
			}, Singleton<FloatingBarManager>.p_instance.battleHeadManager.transform, defaultActive: false);
		}
	}

	private void CreatePrefabLoaderList()
	{
		if (ResStrategyMgr.PreloadUI.IsPreloadFloatingBar && m_prefabLoaderList == null)
		{
			m_prefabLoaderList = new GOLoader[7];
			for (int i = 0; i < m_prefabLoaderList.Length; i++)
			{
				m_prefabLoaderList[i] = PrefabManager.Instance.GetLoader(s_battle3DUIName[i]);
				m_prefabLoaderList[i].UpdateSetting(GOLoaderSetting.Get(1, ResStrategyMgr.PreloadUI.GetPreloadCount(i), ResStrategyMgr.PreloadUI.GetPreloadCount(i), ResStrategyMgr.PreloadUI.GetPreloadCount(i)));
			}
		}
	}

	public override void EnterGame()
	{
		base.EnterGame();
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
	}

	public void ClearBars(EPrefabType prefabType)
	{
		(UIManager.GetBlock<BattleHeadInfo3DBlock>() as BattleHeadInfo3DBlock)?.ReleaseFloatingBars(prefabType);
		GOLoader[] prefabLoaderList = m_prefabLoaderList;
		if (((prefabLoaderList != null) ? prefabLoaderList[(int)prefabType] : null) != null)
		{
			m_prefabLoaderList[(int)prefabType]?.Dispose(s_battle3DUIPrefabAssetPath[(int)prefabType]);
		}
		m_prefabLoader?.Dispose(s_battle3DUIPrefabAssetPath[(int)prefabType]);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		(UIManager.GetBlock<BattleHeadInfo3DBlock>() as BattleHeadInfo3DBlock)?.ReleaseAllFloatingBars();
		if (m_prefabLoaderList != null)
		{
			for (int i = 0; i < m_prefabLoaderList.Length; i++)
			{
				m_prefabLoaderList[i]?.Dispose();
			}
			m_prefabLoaderList = null;
		}
		m_prefabLoader?.Dispose();
		m_prefabLoader = null;
		RegisterFloatingBarHandle = null;
		UnregisterFloatingBarHandle = null;
		SetFloatingBarVisibleHandle = null;
	}

	public static void RecycleBattleHead(IHeadAsset component, EPrefabType type)
	{
		if (component is BattleHeadInfo3DComponent battleHeadInfo3DComponent)
		{
			battleHeadInfo3DComponent.Release();
		}
		if (!(component is Component component2) || !(component2.gameObject != null))
		{
			return;
		}
		component2.gameObject.SetActive(value: false);
		component2.transform.position = hidePos;
		if (Singleton<FloatingBarManager>.p_instance == null)
		{
			UnityEngine.Object.Destroy(component2.gameObject);
			return;
		}
		if (ResStrategyMgr.PreloadUI.IsPreloadFloatingBar)
		{
			GOLoader[] prefabLoaderList = Singleton<FloatingBarManager>.p_instance.m_prefabLoaderList;
			GOLoader gOLoader = ((prefabLoaderList != null) ? prefabLoaderList[(int)type] : null);
			if (gOLoader != null && !gOLoader.isDispose)
			{
				gOLoader.Recycle(component2.gameObject);
				return;
			}
		}
		else if (Singleton<FloatingBarManager>.p_instance.m_prefabLoader != null && !Singleton<FloatingBarManager>.p_instance.m_prefabLoader.isDispose)
		{
			Singleton<FloatingBarManager>.p_instance.m_prefabLoader.Recycle(component2.gameObject);
			return;
		}
		UnityEngine.Object.Destroy(component2.gameObject);
	}

	public static void GetBuffCom(EPrefabType type, Action<BuffComponent> onGet)
	{
		using (new ProfilerScopeName("3DHpBarInstance"))
		{
			BuffComponent buffComponent = null;
			if (ResStrategyMgr.PreloadUI.IsPreloadFloatingBar)
			{
				Singleton<FloatingBarManager>.p_instance.CreatePrefabLoaderList();
				GameObject gameObject = Singleton<FloatingBarManager>.p_instance.m_prefabLoaderList[(int)type].Spawn(s_battle3DUIPrefabAssetPath[(int)type]);
				if (gameObject != null)
				{
					buffComponent = gameObject.GetComponent<BuffComponent>();
					buffComponent.gameObject.SetActive(value: true);
					onGet?.Invoke(buffComponent);
				}
				else
				{
					onGet?.Invoke(null);
				}
			}
			else
			{
				GameObject gameObject2 = Singleton<FloatingBarManager>.p_instance.prefabLoader.Spawn(s_battle3DUIPrefabAssetPath[(int)type]);
				if (gameObject2 != null)
				{
					buffComponent = gameObject2.GetComponent<BuffComponent>();
					buffComponent.gameObject.SetActive(value: true);
					onGet?.Invoke(buffComponent);
				}
				else
				{
					onGet?.Invoke(null);
				}
			}
		}
	}

	public static void GetBattleHead(EPrefabType type, Action<BattleHeadInfo3DComponent> onGet)
	{
		using (new ProfilerScopeName("3DHpBarInstance"))
		{
			BattleHeadInfo3DComponent bar = null;
			if (ResStrategyMgr.PreloadUI.IsPreloadFloatingBar)
			{
				Singleton<FloatingBarManager>.p_instance.CreatePrefabLoaderList();
				Singleton<FloatingBarManager>.p_instance.m_prefabLoaderList[(int)type].SpawnAsync(s_battle3DUIPrefabAssetPath[(int)type], (uint uid, GameObject obj) =>
				{
					if (obj != null)
					{
						bar = obj.GetComponent<BattleHeadInfo3DComponent>();
						bar.gameObject.SetActive(value: true);
						onGet?.Invoke(bar);
					}
					else
					{
						onGet?.Invoke(null);
					}
				}, Singleton<FloatingBarManager>.p_instance.battleHeadManager.transform);
				return;
			}
			Singleton<FloatingBarManager>.p_instance.prefabLoader.SpawnAsync(s_battle3DUIPrefabAssetPath[(int)type], (uint uid, GameObject obj) =>
			{
				if (obj != null)
				{
					bar = obj.GetComponent<BattleHeadInfo3DComponent>();
					bar.gameObject.SetActive(value: true);
					onGet?.Invoke(bar);
				}
				else
				{
					onGet?.Invoke(null);
				}
			}, Singleton<FloatingBarManager>.p_instance.battleHeadManager.transform);
		}
	}

	public static void EnterBattle()
	{
		BattleChangeHandle?.Invoke(obj: true);
	}

	public static void ExitBattle()
	{
		BattleChangeHandle?.Invoke(obj: false);
	}

	public static void RegisterPetEnter(EFloatingBarType type, EntityHandle unit)
	{
		RegisterPetEnterHandle?.Invoke(type, unit);
	}

	public static void RegisterPetExit(EFloatingBarType type, EntityHandle unit)
	{
		RegisterPetExitHaddle?.Invoke(type, unit);
	}

	public static void RegisterMonsterCatchChange(EFloatingBarType type, EntityHandle unit)
	{
		RegisterMonsterCatchChangeHandle?.Invoke(type, unit);
	}

	public static void SetFloatingBarVisible(int entityId, bool visible)
	{
		SetFloatingBarVisibleHandle?.Invoke(entityId, visible);
	}

	public static void RegisterFloatingBar(EFloatingBarType type, EntityHandle unit)
	{
		if (!ACF.HasFlag(Macro.OPEN_BloackBattleUIMask, 1) && !ACF.HasFlag(Macro.DEBUG_KiboDuelOptimizationMask, 1) && !hideHpBar)
		{
			RegisterFloatingBarHandle?.Invoke(type, unit);
		}
	}

	public static void UnregisterFloatingBar(EFloatingBarType type, EntityHandle unit)
	{
		if (!ACF.HasFlag(Macro.OPEN_BloackBattleUIMask, 1) && !ACF.HasFlag(Macro.DEBUG_KiboDuelOptimizationMask, 1))
		{
			UnregisterFloatingBarHandle?.Invoke(type, unit);
		}
	}

	public override void Reset()
	{
		base.Reset();
		RegisterFloatingBarHandle = null;
		UnregisterFloatingBarHandle = null;
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnFlowComplete);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.ScenePrepared, OnFlowComplete);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnFlowComplete);
	}
}
