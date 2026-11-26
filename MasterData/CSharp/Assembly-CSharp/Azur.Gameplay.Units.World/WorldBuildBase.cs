using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class WorldBuildBase : WorldUnit, IWorldCollectBuildPet
{
	public abstract class StageBase
	{
		protected IWorldBuildState m_WorldBuildState;

		protected string m_Path;

		protected uint m_InstanceId;

		protected bool m_IsActive;

		public abstract EStage StageType { get; }

		public GameObject Root { get; protected set; }

		public virtual void Enter(IWorldBuildState owner, string path)
		{
			m_WorldBuildState = owner;
			m_Path = path;
			m_IsActive = true;
			EnsureLoaded();
			if (Root != null)
			{
				SetActive(active: true);
			}
		}

		public virtual void Exit()
		{
			m_IsActive = false;
			SetActive(active: false);
		}

		public virtual void Destroy()
		{
			if (m_InstanceId != 0)
			{
				PrefabManager.Instance.Destroy(m_InstanceId);
				Root = null;
				m_InstanceId = 0u;
			}
			m_WorldBuildState = null;
			m_Path = null;
		}

		protected virtual void EnsureLoaded()
		{
			if (Root != null || m_InstanceId != 0)
			{
				return;
			}
			if (string.IsNullOrEmpty(m_Path))
			{
				MJLog.LogError("{0}: 预制体路径为空，请通过路径获取入口提供。", GetType().Name);
				return;
			}
			m_InstanceId = PrefabManager.Instance.InstantiateAsync(m_Path, EAssetOperationModule.None, (uint instanceId, GameObject obj) =>
			{
				if (instanceId != m_InstanceId)
				{
					PrefabManager.Instance.Destroy(obj);
				}
				else
				{
					Root = obj;
					obj.transform.SetAsFirstSibling();
					AttachUnderEntity(Root);
					SetActive(active: true);
					OnInstantiated();
				}
			}, m_WorldBuildState.GetWorldEntity()?.GetEntity<WorldEntity>()?.GetTransform());
		}

		protected virtual void OnInstantiated()
		{
		}

		public void SetActive(bool active)
		{
			if (Root != null)
			{
				Root.SetActive(active);
			}
		}

		protected void AttachUnderEntity(GameObject obj)
		{
			obj.transform.SetParent(m_WorldBuildState.GetWorldEntity().GetEntity<WorldEntity>()?.GetTransform(), worldPositionStays: false);
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
			obj.SetActive(value: false);
		}
	}

	public class PreviewStage : StageBase
	{
		private FadeClipComponent m_FadeClip;

		public override EStage StageType => EStage.Preview;

		protected override void OnInstantiated()
		{
			AzurWorld.InteractMgr.AddInteractByConfigId(m_WorldBuildState.GetWorldEntity(), 3001);
			m_FadeClip = m_WorldBuildState.GetWorldEntity().GetEntity<WorldEntity>()?.GetTransform().GetComponent<FadeClipComponent>();
			if (m_FadeClip != null)
			{
				m_FadeClip.ForceInitFadeRenderer();
				m_FadeClip.StartFade(EFadeMode.FadeIn);
				m_FadeClip.ForceFade();
			}
			SetWorldCollectInfo();
		}

		protected void SetWorldCollectInfo()
		{
			if (!(Root == null))
			{
				Transform transform = Root.transform.Find("buildingNode");
				if (!(transform == null))
				{
					WorldCollectInfo worldCollectInfo = new WorldCollectInfo
					{
						HadInfo = true,
						OffsetPos = transform.localPosition,
						Scale = transform.localScale,
						Rotation = transform.rotation.eulerAngles,
						UseCustomBuildingCover = false
					};
					m_WorldBuildState.SetWorldCollectInfo(worldCollectInfo);
				}
			}
		}

		public override void Exit()
		{
			base.Exit();
			AzurWorld.InteractMgr.RemoveInteractByConfigId(m_WorldBuildState.GetWorldEntity(), 3001);
		}

		public override void Destroy()
		{
			base.Destroy();
			m_FadeClip = null;
		}
	}

	public class BuildingStage : StageBase
	{
		private const string COLLECT_HIDE_BUILD = "CollectHideBuilding";

		private const string LEVEL_UP_EFFECT_PACK = "pre_home_build_upgrade";

		private int m_LevelUpEffect = -1;

		private int m_CollectBuildTimerId;

		public override EStage StageType => EStage.Building;

		public override void Enter(IWorldBuildState owner, string path)
		{
			base.Enter(owner, path);
			AzurWorld.HUDMgr.SetAllVisible(visible: false, "CollectHideBuilding");
		}

		protected override void OnInstantiated()
		{
			m_WorldBuildState.ReleaseLastStage();
			Animator animator = ((Root != null) ? Root.GetComponentInChildren<Animator>(includeInactive: true) : null);
			if (animator != null)
			{
				animator.enabled = true;
				animator.keepAnimatorStateOnDisable = true;
				animator.Play("open", 0, 0f);
			}
			else
			{
				MJLog.LogError("BuildingStage: 缺少 Animator/Open 动画");
			}
			TimerMgr.instance.Stop(m_CollectBuildTimerId);
			m_CollectBuildTimerId = TimerMgr.instance.Once((float _) =>
			{
				Exit();
				Destroy();
			}, 3f);
			TDHomeCollectionWorld data = TDBaseTable<TDHomeCollectionWorldTable, TDHomeCollectionWorld, int>.GetData(m_WorldBuildState.GetCollectBuidId());
			if (data.id > 0)
			{
				AudioManager.Play(data.buildSound, m_WorldBuildState.GetWorldEntity().entity.transform.gameObject);
			}
			m_WorldBuildState.SetStage(EStage.Final);
			m_LevelUpEffect = MediaPackUtility.MediaPackPlay("pre_home_build_upgrade", m_WorldBuildState.GetWorldEntity(), 3f);
			OnRefreshPlayerPos();
		}

		private void OnRefreshPlayerPos()
		{
			HeroEntity heroEntity = EntityManager.ControllingEntity?.GetEntity<HeroEntity>();
			AliveEntity aliveEntity = ((heroEntity == null || heroEntity.data.mountPetEntity == null || !heroEntity.data.mountPetEntity.IsValid() || !(heroEntity.data.mountPetEntity.entity is MountEntity mountEntity)) ? EntityManager.ControllingEntity?.GetEntity<AliveEntity>() : mountEntity);
			if (aliveEntity == null)
			{
				return;
			}
			float num = 10.5f;
			float num2 = 9f;
			float num3 = 1f;
			WorldCollectInfo worldCollectInfo = m_WorldBuildState.GetWorldCollectInfo();
			if (worldCollectInfo.HadInfo)
			{
				Root.transform.localPosition = worldCollectInfo.OffsetPos;
				Root.transform.rotation = Quaternion.Euler(worldCollectInfo.Rotation);
				if (!worldCollectInfo.UseCustomBuildingCover)
				{
					Root.transform.localScale = worldCollectInfo.Scale;
				}
				num *= worldCollectInfo.Scale.x;
				num2 *= worldCollectInfo.Scale.z;
			}
			Transform transform = Root.transform.Find("centerPoint") ?? Root.transform;
			Vector3 position = aliveEntity.transform.position;
			Vector3 vector = transform.InverseTransformPoint(position);
			float num4 = (0f - num) / 2f - num3;
			float num5 = num / 2f + num3;
			float num6 = (0f - num2) / 2f - num3;
			float num7 = num2 / 2f + num3;
			if (!(vector.x >= num4) || !(vector.x <= num5) || !(vector.z >= num6) || !(vector.z <= num7))
			{
				return;
			}
			Vector3 vector2 = new Vector3(Mathf.Clamp(vector.x, num4, num5), 0f, num7);
			Vector3 vector3 = new Vector3(num5, 0f, Mathf.Clamp(vector.z, num6, num7));
			Vector3 vector4 = new Vector3(Mathf.Clamp(vector.x, num4, num5), 0f, num6);
			Vector3 vector5 = new Vector3(num4, 0f, Mathf.Clamp(vector.z, num6, num7));
			float sqrMagnitude = (vector2 - vector).sqrMagnitude;
			float sqrMagnitude2 = (vector3 - vector).sqrMagnitude;
			float sqrMagnitude3 = (vector4 - vector).sqrMagnitude;
			float sqrMagnitude4 = (vector5 - vector).sqrMagnitude;
			List<(Vector3, float)> list = new List<(Vector3, float)>
			{
				(vector2, sqrMagnitude),
				(vector3, sqrMagnitude2),
				(vector4, sqrMagnitude3),
				(vector5, sqrMagnitude4)
			};
			list.Sort(((Vector3 point, float distSqr) a, (Vector3 point, float distSqr) b) => a.distSqr.CompareTo(b.distSqr));
			bool flag = false;
			for (int num8 = 0; num8 < list.Count; num8++)
			{
				Vector3 item = list.get_Item(num8).Item1;
				Vector3 targetPos = transform.TransformPoint(item);
				if (PhysicalUtility.CheckHitColliderIsValid(position, targetPos, out var hitPos, 5f))
				{
					aliveEntity.SetPosition(hitPos);
					(EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.moveNetwork?.MarkDirty();
					flag = true;
					break;
				}
			}
		}

		public override void Exit()
		{
			if (m_WorldBuildState != null)
			{
				int collectBuidId = m_WorldBuildState.GetCollectBuidId();
				EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.BubbleIconRestoration, VarList.Get() < collectBuidId);
				MediaPackUtility.MediaPackRemove(m_WorldBuildState.GetWorldEntity(), m_LevelUpEffect);
				AzurWorld.HUDMgr.SetAllVisible(visible: true, "CollectHideBuilding");
			}
			base.Exit();
		}

		public override void Destroy()
		{
			m_CollectBuildTimerId = 0;
			TimerMgr.instance.Stop(m_CollectBuildTimerId);
			base.Destroy();
		}
	}

	public class FinalStage : StageBase
	{
		public override EStage StageType => EStage.Final;
	}

	private const int FADE_INTERACT_ID = 3001;

	public virtual void GetWorkPetPos(out Vector3 outPos, out Vector3 outRot)
	{
		outPos = Vector3.zero;
		outRot = Vector3.zero;
	}
}
