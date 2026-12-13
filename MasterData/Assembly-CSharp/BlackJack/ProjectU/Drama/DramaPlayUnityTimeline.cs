using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayUnityTimeline : DramaBase, IBattleResourceProvider
{
	private int miTimelineId;

	private GameObject mActor;

	private bool mIsInstant;

	private DramaAttachType m_attachType;

	private Vector3 m_positionOffset;

	private Vector3 m_rotationOffset;

	public Grid2D AttackGrid;

	public Vector3 TargetPosition;

	public Vector3 TargetEuler;

	private TimelineCollection m_collection;

	private bool m_isInLoading;

	private const float mfTimeOffset = 0.06f;

	public DramaAttachType DramaAttachType
	{
		get
		{
			TryGet("attachType", ref m_attachType);
			return m_attachType;
		}
	}

	public override bool TryGet(string _1, ref bool _1)
	{
		if (_1 != null && _1 == "isInstant")
		{
			_1 = mIsInstant;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref int _1)
	{
		switch (_1)
		{
		case "TimelineId":
			_1 = miTimelineId;
			return true;
		case "attachType":
			_1 = (int)m_attachType;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override void Set(string _1, bool _1)
	{
		if (_1 != null && _1 == "isInstant")
		{
			mIsInstant = _1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, int _1)
	{
		switch (_1)
		{
		case "TimelineId":
			miTimelineId = _1;
			break;
		case "attachType":
			m_attachType = (DramaAttachType)_1;
			break;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		TryGet("actorRoot", ref mActor);
		TryGet("PositionOffset", ref m_positionOffset);
		TryGet("RotationOffset", ref m_rotationOffset);
		TryGet("attachType", ref m_attachType);
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		if (mIsInstant)
		{
			mbCheckEnd = true;
		}
		else
		{
			m_isInLoading = true;
			if (m_attachType == DramaAttachType.Self)
			{
				if (!MonoSingleton<TimelineManager>.Instance.PlayTimeline(miTimelineId, mActor, DirectorWrapMode.None))
				{
					Debug.LogError("Can't Create Timeline: " + miTimelineId);
					mbCheckEnd = true;
				}
			}
			else if (m_attachType == DramaAttachType.Dragon)
			{
				Vector3 vector = mActor.transform.TransformPoint(m_positionOffset);
				Vector3 vector2 = mActor.transform.eulerAngles + m_rotationOffset;
				if (!MonoSingleton<TimelineManager>.Instance.PlayTimeline(miTimelineId, vector, vector2, DirectorWrapMode.None))
				{
					Debug.LogError("Can't Create Timeline: " + miTimelineId);
					mbCheckEnd = true;
				}
			}
			else if (m_attachType == DramaAttachType.TargetActor)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(AttackGrid, ActorType.Actor);
				if (sceneActor != null)
				{
					if (!MonoSingleton<TimelineManager>.Instance.PlayTimeline(miTimelineId, sceneActor.gameObject, DirectorWrapMode.None))
					{
						Debug.LogError("Can't Create Timeline: " + miTimelineId);
						mbCheckEnd = true;
					}
				}
				else if (!MonoSingleton<TimelineManager>.Instance.PlayTimeline(miTimelineId, AttackGrid, DirectorWrapMode.None))
				{
					Debug.LogError("Can't Create Timeline: " + miTimelineId);
					mbCheckEnd = true;
				}
			}
			else if (m_attachType == DramaAttachType.TargetPos)
			{
				if (!MonoSingleton<TimelineManager>.Instance.PlayTimeline(miTimelineId, TargetPosition, TargetEuler, DirectorWrapMode.None))
				{
					Debug.LogError("Can't Create Timeline: " + miTimelineId);
					mbCheckEnd = true;
				}
			}
			else if (!MonoSingleton<TimelineManager>.Instance.PlayTimeline(miTimelineId, AttackGrid, DirectorWrapMode.None))
			{
				Debug.LogError("Can't Create Timeline: " + miTimelineId);
				mbCheckEnd = true;
			}
			OnLoadTimelineEnd(MonoSingleton<TimelineManager>.Instance.CurDirector);
		}
		base.OnStart();
	}

	protected override void OnTick(float _1)
	{
		if (mbCheckEnd)
		{
			return;
		}
		if (MonoSingleton<TimelineManager>.Instance.m_currentTimelineId != miTimelineId)
		{
			mbCheckEnd = true;
		}
		else if (!MonoSingleton<TimelineManager>.Instance.IsPlaying(0.06f))
		{
			mbCheckEnd = true;
			if (m_collection != null)
			{
				m_collection.ResetAllActor();
				m_collection = null;
			}
			MonoSingleton<TimelineManager>.Instance.StopTimeline();
		}
		if (null != m_collection && mbCheckEnd)
		{
			m_collection.ResetAllActor();
			m_collection = null;
		}
	}

	private void OnLoadTimelineEnd(PlayableDirector _1)
	{
		m_isInLoading = false;
		if (_1 == null)
		{
			Debug.LogError("OnLoadTimelineEnd Can't Find playableDirector: " + miTimelineId);
			return;
		}
		m_collection = _1.GetComponent<TimelineCollection>();
		if (m_collection != null)
		{
			SceneActorBase origin = ((mActor != null) ? mActor.GetComponent<SceneActorBase>() : null);
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(AttackGrid, ActorType.Actor);
			if (sceneActor != null)
			{
				m_collection.SetTarget(sceneActor);
			}
			m_collection.SetOrigin(origin);
		}
	}

	public void ResetCollectionActor()
	{
		if (!(null == m_collection))
		{
			m_collection.ResetAllActor();
			m_collection = null;
		}
	}

	public void CollectBattleResources(BattleResourceCollectContext _1, BattleResourcePlan _1)
	{
		_1?.AddTimeline(_1, miTimelineId, "DramaPlayUnityTimeline");
	}
}
