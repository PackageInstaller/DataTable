using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cysharp.Threading.Tasks;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.KiboDuelArena;

public class SceneComponent : BaseComponent
{
	private const float KiboNavMeshSampleMaxDistance = 3f;

	private KiboDuelSceneData m_SceneData = new KiboDuelSceneData();

	private bool m_ShowBornCollider;

	private int m_ColliderEntityAOIId;

	private KiboArenaMapMono m_MapMono;

	private KiBoSimpleTerrainMono m_kiboSimpleTerrain;

	private readonly UniTaskCompletionSource m_SceneRootReadySource = new UniTaskCompletionSource();

	private bool m_IsDisposed;

	private EffectPool.EffectHandleRef m_SceneEffect;

	private EffectPool.EffectHandleRef m_SceneEffect_Offset;

	private EffectPool.EffectHandleRef m_LineEffect;

	private EffectPool.EffectHandleRef m_SummonRangeEffect;

	private bool m_SummonRangeIsGlobal;

	private bool m_SummonRangeShown;

	public KiboDuelSceneData SceneData => m_SceneData;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_IsDisposed = true;
		m_SceneRootReadySource.TrySetCanceled();
		if (m_MapMono != null)
		{
			Object.Destroy(m_MapMono.gameObject);
			m_MapMono = null;
		}
		m_kiboSimpleTerrain = null;
		ClearAreaEffect();
		HideSummonRangeEffect();
	}

	public override void OnPreload()
	{
		IsPreLoadEnd = false;
		LoadSceneRoot();
	}

	public UniTask WaitSceneRootReady(CancellationToken cancellationToken)
	{
		return m_SceneRootReadySource.Task.AttachExternalCancellation(cancellationToken);
	}

	public override void OnStart()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	public bool GetSimpleTerrainHeight(Vector3 pos, out float height)
	{
		height = float.MinValue;
		if (m_kiboSimpleTerrain != null)
		{
			height = m_kiboSimpleTerrain.ComputeDropPoint(pos);
			return true;
		}
		return false;
	}

	public bool HasSimpleTerrain()
	{
		return m_kiboSimpleTerrain != null;
	}

	public EKiboNavMeshCheckResult CheckKiboNavMesh()
	{
		if (m_MapMono == null || m_MapMono.bluePlayerPos == null || m_MapMono.redPlayerPos == null)
		{
			return EKiboNavMeshCheckResult.InvalidScene;
		}
		Vector3 vector = ((m_MapMono.blueKiboPos != null) ? m_MapMono.blueKiboPos.position : m_MapMono.bluePlayerPos.position);
		Vector3 vector2 = ((m_MapMono.redKiboPos != null) ? m_MapMono.redKiboPos.position : m_MapMono.redPlayerPos.position);
		Vector3 vector3 = (vector + vector2) * 0.5f;
		if (!PathFinder.TryGetGraphIndex(PathFinder.GraphType.Kibo, out var _, vector3))
		{
			return EKiboNavMeshCheckResult.Missing;
		}
		if (!PathFinder.IsAreaLoaded(PathFinder.GraphType.Kibo, vector3))
		{
			return EKiboNavMeshCheckResult.Pending;
		}
		if (!IsKiboNavMeshNearPosition(vector) && !IsKiboNavMeshNearPosition(vector3) && !IsKiboNavMeshNearPosition(vector2))
		{
			return EKiboNavMeshCheckResult.Missing;
		}
		return EKiboNavMeshCheckResult.Valid;
	}

	private static bool IsKiboNavMeshNearPosition(Vector3 position)
	{
		if (!PathFinder.FindNearestStrict(position, out var nearest, PathFinder.GraphType.Kibo, position))
		{
			return false;
		}
		return (nearest - position).sqrMagnitude <= 9f;
	}

	private void LoadSceneRoot()
	{
		PrefabManager.Instance.InstantiateAsync($"Config/KiboDuel/pre_pos_path_root_{m_SceneData.prefabId}.prefab", EAssetOperationModule.World, OnKiBoDuelRootLoaded, null, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
	}

	private void OnKiBoDuelRootLoaded(uint id, GameObject obj)
	{
		if (m_IsDisposed)
		{
			if (obj != null)
			{
				Object.Destroy(obj);
			}
		}
		else if (obj != null)
		{
			if (m_MapMono != null)
			{
				Object.Destroy(m_MapMono.gameObject);
				m_MapMono = null;
			}
			m_MapMono = obj.GetComponent<KiboArenaMapMono>();
			if (null == m_MapMono)
			{
				MJLog.LogError("[KIBO_ARENA]map mono is not exist[{0}]", m_SceneData.prefabId, ELogModule.KiboArena);
				m_SceneRootReadySource.TrySetCanceled();
				return;
			}
			m_kiboSimpleTerrain = m_MapMono.kiboSimpleTerrain;
			m_Data.summonAreaCtrl.Init(m_MapMono);
			m_SceneData.Init(m_MapMono);
			AzurWorld.Instance.SetGameObjectAttachToNode(obj, "[Node-BattleField]");
			InitAreaEffect();
			PlayLineEffect();
			IsPreLoadEnd = true;
			m_SceneRootReadySource.TrySetResult();
		}
		else
		{
			MJLog.LogError("[ARENA] Load scene root failed, prefab:{0}", m_SceneData.prefabId, ELogModule.KiboArena);
			m_SceneRootReadySource.TrySetCanceled();
		}
	}

	private void PlayLineEffect()
	{
		if (!m_LineEffect.IsValid() && TDMediaPackTable.TryGetVfxPrefab("pre_kibo_advance_line", out var vfxPrefab))
		{
			Vector3 scale = new Vector3(m_SceneData.GetScale().x, 1f, 1f);
			Vector3 centerPos = m_Data.summonAreaCtrl.GetCenterPos();
			Vector3 dir = GetAreaDir();
			m_LineEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
			{
				m_LineEffect = effectRef;
				e = effectRef.effect;
				e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
				e.transform.localScale = scale;
				e.Play();
				e.gameObject.transform.rotation = Quaternion.LookRotation(dir);
				e.gameObject.transform.position = centerPos;
			});
		}
	}

	private void InitAreaEffect()
	{
		if (m_SceneEffect.IsValid())
		{
			return;
		}
		float scale = m_SceneData.GetScale().x;
		Vector3 centerPos = m_Data.summonAreaCtrl.GetCenterPos();
		Vector3 dir = GetAreaDir();
		if (!TDMediaPackTable.TryGetVfxPrefab("pre_level_qibobattle_range_red_grid", out var vfxPrefab) || !TDMediaPackTable.TryGetVfxPrefab("pre_level_qibobattle_range_blue_grid", out var blueCampEffectPath))
		{
			return;
		}
		m_SceneEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
			e.transform.position = centerPos + scale / 4f * dir;
			e.transform.rotation = Quaternion.AngleAxis(-90f, Vector3.up) * Quaternion.LookRotation(dir);
			KiboDuelGrid effectGrid = e.gameObject.GetComponent<KiboDuelGrid>();
			effectGrid.InitParts();
			effectGrid.SetOpenDirection(KiboDuelGrid.OpenDirection.Left);
			effectGrid.SetSize(scale / 2f, scale);
			m_SceneEffect_Offset = EffectManager.GetEffectHandleRef(blueCampEffectPath, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectHandleRef) =>
			{
				effect.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
				effect.transform.position = centerPos - scale / 4f * dir;
				effect.transform.rotation = Quaternion.AngleAxis(-90f, Vector3.up) * Quaternion.LookRotation(-dir);
				effectGrid = effect.gameObject.GetComponent<KiboDuelGrid>();
				effectGrid.InitParts();
				effectGrid.SetOpenDirection(KiboDuelGrid.OpenDirection.Left);
				effectGrid.SetSize(scale / 2f, scale);
			});
		});
	}

	private Vector3 GetAreaDir(int offset = 1)
	{
		Vector3 result = offset * (m_SceneData.endPosDict.get_Item(KiboDuelDefine.EnemyCamp) - m_SceneData.endPosDict.get_Item(KiboDuelDefine.SelfCamp)).normalized;
		result.y = 0f;
		return result;
	}

	public void ClearAreaEffect()
	{
		if (m_SceneEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_SceneEffect);
			m_SceneEffect = default;
		}
		if (m_SceneEffect_Offset.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_SceneEffect_Offset);
			m_SceneEffect_Offset = default;
		}
		if (m_LineEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_LineEffect);
			m_LineEffect = default;
		}
	}

	public void ShowSummonRangeEffect(bool isGlobal)
	{
		if (m_SummonRangeShown && m_SummonRangeIsGlobal != isGlobal)
		{
			HideSummonRangeEffect();
		}
		if (m_SummonRangeShown || !TDMediaPackTable.TryGetVfxPrefab(isGlobal ? "pre_common_leitai_dibiao_01" : "pre_common_leitai_dibiao_02", out var vfxPrefab))
		{
			return;
		}
		m_SummonRangeIsGlobal = isGlobal;
		m_SummonRangeShown = true;
		float scale = m_SceneData.GetScale().x;
		Vector3 centerPos = m_Data.summonAreaCtrl.GetCenterPos();
		Vector3 dir = GetAreaDir();
		m_SummonRangeEffect = EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect e, EffectPool.EffectHandleRef effectRef) =>
		{
			if (!m_SummonRangeShown)
			{
				EffectManager.FreeEffectHandleRef(effectRef);
			}
			else
			{
				e = effectRef.effect;
				e.ReBindParent(GlobalEffectManager.globalEffectNode.transform);
				e.transform.localScale = new Vector3(1f, 1f, 20f);
				e.transform.position = (isGlobal ? centerPos : (centerPos - scale / 4f * dir));
				e.transform.rotation = Quaternion.AngleAxis(-90f, Vector3.up) * Quaternion.LookRotation(-dir);
				e.Play();
			}
		});
	}

	public void HideSummonRangeEffect()
	{
		m_SummonRangeShown = false;
		if (m_SummonRangeEffect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(m_SummonRangeEffect);
			m_SummonRangeEffect = default;
		}
	}

	private void OnColliderEntityCreate(IWorldInstance obj)
	{
		if (obj is WorldInstance worldInstance)
		{
			worldInstance.gameObject.SetLayerWithChildren(10);
			AzurWorld.Instance.SetGameObjectAttachToNode(worldInstance.gameObject, "[Node-AirWall]");
		}
		IsPreLoadEnd = true;
	}
}
