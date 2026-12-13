using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaPlayEfx : DramaBase, IBattleResourceProvider
{
	protected int m_efxId;

	protected string m_efxPath;

	protected CharacterSocketType m_socketType;

	private bool m_isFollow;

	protected bool m_isLoop;

	private bool m_isLockRotation;

	private bool m_isBScale;

	private bool m_isCleanInEnd;

	protected DramaAttachType m_efxAttachType;

	private string m_mutexTag;

	private bool m_stopWithAnim;

	private bool m_isDistortion;

	protected DramaLockType m_lockType;

	private int m_ownerActorId;

	private List<int> m_actorIdList = new List<int>();

	private List<long> m_efxInstanceIdList = new List<long>();

	private List<Grid2D> m_targetPosList = new List<Grid2D>();

	private bool m_addActorContainer;

	private float m_duration;

	private Vector3 m_dir;

	public bool isScenePerformance = true;

	public int efxId => m_efxId;

	public bool isSpecific
	{
		get
		{
			if (m_efxId <= 0)
			{
				return !string.IsNullOrEmpty(m_efxPath);
			}
			return true;
		}
	}

	public override bool TryGet(string _1, ref bool _1)
	{
		switch (_1)
		{
		case "addActorContainer":
			_1 = m_addActorContainer;
			return true;
		case "isCleanInEnd":
			_1 = m_isCleanInEnd;
			return true;
		case "stopWithAnim":
			_1 = m_stopWithAnim;
			return true;
		case "isFollow":
			_1 = m_isFollow;
			return true;
		case "isLoop":
			_1 = m_isLoop;
			return true;
		case "isLockRotation":
			_1 = m_isLockRotation;
			return true;
		case "isBScale":
			_1 = m_isBScale;
			return true;
		case "isDistortion":
			_1 = m_isDistortion;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public override bool TryGet(string _1, ref int _1)
	{
		switch (_1)
		{
		case "efxId":
			_1 = m_efxId;
			return true;
		case "attachType":
			_1 = (int)m_efxAttachType;
			return true;
		case "socketType":
			_1 = (int)m_socketType;
			return true;
		case "lockType":
			_1 = (int)m_lockType;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public bool TryGet(string _1, ref DramaAttachType _1)
	{
		if (_1 != null && _1 == "attachType")
		{
			_1 = m_efxAttachType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public bool TryGet(string _1, ref CharacterSocketType _1)
	{
		if (_1 != null && _1 == "socketType")
		{
			_1 = m_socketType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public bool TryGet(string _1, ref DramaLockType _1)
	{
		if (_1 != null && _1 == "lockType")
		{
			_1 = m_lockType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public bool TryGet(string _1, ref Vector3 _1)
	{
		if (_1 != null && _1 == "dir")
		{
			_1 = m_dir;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			_1 = m_duration;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, bool _1)
	{
		switch (_1)
		{
		case "addActorContainer":
			m_addActorContainer = _1;
			break;
		case "isCleanInEnd":
			m_isCleanInEnd = _1;
			break;
		case "stopWithAnim":
			m_stopWithAnim = _1;
			break;
		case "isFollow":
			m_isFollow = _1;
			break;
		case "isLoop":
			m_isLoop = _1;
			break;
		case "isLockRotation":
			m_isLockRotation = _1;
			break;
		case "isBScale":
			m_isBScale = _1;
			break;
		case "isDistortion":
			m_isDistortion = _1;
			break;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, int _1)
	{
		switch (_1)
		{
		case "efxId":
			m_efxId = _1;
			break;
		case "attachType":
			m_efxAttachType = (DramaAttachType)_1;
			break;
		case "socketType":
			m_socketType = (CharacterSocketType)_1;
			break;
		case "lockType":
			m_lockType = (DramaLockType)_1;
			break;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, float _1)
	{
		if (_1 != null && _1 == "duration")
		{
			m_duration = _1;
		}
		base.Set(_1, _1);
	}

	public void Set(string _1, Vector3 _1)
	{
		if (_1 != null && _1 == "dir")
		{
			m_dir = _1;
		}
	}

	public override bool ParseData()
	{
		TryGet("attachType", ref m_efxAttachType);
		bool result = TryGet("mutexTag", ref m_mutexTag);
		TryGet("efxPath", ref m_efxPath);
		TryGet("socketType", ref m_socketType);
		TryGet("lockType", ref m_lockType);
		TryGet("dir", ref m_dir);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		if (m_stopWithAnim)
		{
			DramaTimeline timeline = Seq.Timeline;
			timeline.actionOnPlayAnimChanged = (Action)Delegate.Combine(timeline.actionOnPlayAnimChanged, new Action(OnPlayAnimChanged));
		}
		if (!string.IsNullOrEmpty(m_efxPath))
		{
			for (int i = 0; i < m_actorIdList.Count; i++)
			{
				PlayActorEfxByPath(m_efxPath, m_actorIdList.get_Item(i));
			}
			for (int j = 0; j < m_targetPosList.Count; j++)
			{
				PlayPosEfxByPath(m_efxPath, m_targetPosList.get_Item(j));
			}
		}
		else if (m_efxId > 0)
		{
			for (int k = 0; k < m_actorIdList.Count; k++)
			{
				PlayActorEfxById(m_efxId, m_actorIdList.get_Item(k));
			}
			for (int l = 0; l < m_targetPosList.Count; l++)
			{
				PlayPosEfxById(m_efxId, m_targetPosList.get_Item(l));
			}
		}
		if (!string.IsNullOrEmpty(m_mutexTag))
		{
			MonoSingleton<DramaManager>.Instance.FindTimeline(Seq.TimelineId).FindDramaBaseList<DramaPlayEfx>(m_mutexTag).ForEach((DramaPlayEfx dramaPlayEfx) =>
			{
				dramaPlayEfx.Clean();
			});
		}
	}

	private void OnPlayAnimChanged()
	{
		Stop();
	}

	private void PlayActorEfxById(int _1, int _1)
	{
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = _1,
			ActorId = _1,
			Offset = Vector3.zero,
			AddActorContainer = m_addActorContainer,
			MapType = ((!isScenePerformance) ? MapType.E_BATTLE : MapType.E_MAIN),
			IsDistortion = m_isDistortion,
			OwnerActorId = m_ownerActorId
		});
		PlayEffectSound(num);
		m_efxInstanceIdList.Add(num);
		UpdateLockRotation(num, _1);
	}

	private void PlayPosEfxById(int _1, Grid2D _1)
	{
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1);
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = _1,
			Offset = posFollowGrid2D,
			MapType = ((!isScenePerformance) ? MapType.E_BATTLE : MapType.E_MAIN),
			IsDistortion = m_isDistortion,
			OwnerActorId = m_ownerActorId
		});
		PlayEffectSound(num);
		m_efxInstanceIdList.Add(num);
		UpdateLockRotation(num, m_ownerActorId);
	}

	private void PlayActorEfxByPath(string _1, int _1)
	{
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxPath = _1,
			SocketType = m_socketType,
			IsFollow = m_isFollow,
			IsLockRotation = m_isLockRotation,
			IsBScale = m_isBScale,
			ActorId = _1,
			Offset = Vector3.zero,
			AddActorContainer = m_addActorContainer,
			MapType = ((!isScenePerformance) ? MapType.E_BATTLE : MapType.E_MAIN),
			IsDistortion = m_isDistortion,
			OwnerActorId = m_ownerActorId
		});
		PlayEffectSound(num);
		m_efxInstanceIdList.Add(num);
		UpdateLockRotation(num, _1);
	}

	private void PlayPosEfxByPath(string _1, Grid2D _1)
	{
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(_1);
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxPath = _1,
			SocketType = m_socketType,
			IsFollow = m_isFollow,
			IsLockRotation = m_isLockRotation,
			IsBScale = m_isBScale,
			Offset = posFollowGrid2D,
			MapType = ((!isScenePerformance) ? MapType.E_BATTLE : MapType.E_MAIN),
			IsDistortion = m_isDistortion,
			OwnerActorId = m_ownerActorId
		});
		PlayEffectSound(num);
		m_efxInstanceIdList.Add(num);
		UpdateLockRotation(num, m_ownerActorId);
	}

	private void UpdateLockRotation(long _1, int _1)
	{
		if (m_lockType == DramaLockType.None)
		{
			return;
		}
		Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(_1);
		if (effect == null)
		{
			return;
		}
		if (m_lockType == DramaLockType.Dir)
		{
			effect.rotation = Quaternion.LookRotation(m_dir.normalized);
			return;
		}
		LockRotation component = effect.GetComponent<LockRotation>();
		if (!(component == null))
		{
			int num = ((m_lockType == DramaLockType.Owner) ? m_ownerActorId : _1);
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
			if (sceneActor == null)
			{
				Debug.LogError($"DramaPlayEfx UpdateLockRotation actor is null actorId = {num}");
				return;
			}
			Vector3 localPosition = sceneActor.transform.localPosition;
			Vector3 localPosition2 = effect.localPosition;
			component.rotation = Quaternion.LookRotation((localPosition - localPosition2).normalized);
		}
	}

	private void PlayEffectSound(long _1)
	{
		Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(_1);
		if (!(effect == null))
		{
			WwiseAudioHelper component = effect.GetComponent<WwiseAudioHelper>();
			if (component != null)
			{
				component.Play();
			}
		}
	}

	protected override bool IsEnd()
	{
		if (mbCheckEnd)
		{
			return !mbKeepLoop;
		}
		return false;
	}

	protected override void OnTick(float _1)
	{
		bool flag = false;
		for (int i = 0; i < m_efxInstanceIdList.Count; i++)
		{
			if (Singleton<BattleSceneEffectManager>.Instance.IsSurvival(m_efxInstanceIdList.get_Item(i)))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			mbCheckEnd = true;
			return;
		}
		m_duration -= _1;
		if (m_duration <= 0f)
		{
			mbCheckEnd = true;
		}
	}

	public void Clean()
	{
		m_isCleanInEnd = true;
		mbCheckEnd = true;
		m_ownerActorId = 0;
		m_actorIdList.Clear();
		m_efxInstanceIdList.Clear();
		Stop();
	}

	public override void Stop()
	{
		if (m_isCleanInEnd)
		{
			foreach (long efxInstanceId in m_efxInstanceIdList)
			{
				if (Singleton<BattleSceneEffectManager>.Instance.IsSurvival(efxInstanceId))
				{
					Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(efxInstanceId);
				}
			}
		}
		base.Stop();
	}

	protected override void OnEnd()
	{
		base.OnEnd();
		if (m_stopWithAnim)
		{
			DramaTimeline timeline = Seq.Timeline;
			timeline.actionOnPlayAnimChanged = (Action)Delegate.Remove(timeline.actionOnPlayAnimChanged, new Action(OnPlayAnimChanged));
		}
	}

	public void AddTargetPos(Grid2D _1)
	{
		m_targetPosList.Add(_1);
	}

	public void AddActorId(int _1)
	{
		if (!m_actorIdList.Contains(_1))
		{
			m_actorIdList.Add(_1);
		}
	}

	public void AddActorIdList(IEnumerable<int> _1)
	{
		m_actorIdList.AddRange(_1);
	}

	public void SetOwnerActorId(int _1)
	{
		m_ownerActorId = _1;
	}

	public void CollectBattleResources(BattleResourceCollectContext _1, BattleResourcePlan _1)
	{
		if (_1 != null && _1 != null)
		{
			if (!string.IsNullOrEmpty(m_efxPath))
			{
				_1.AddCharacterEffectPath(_1, m_efxPath, BattleResourcePriority.Optional, "DramaPlayEfx.Path");
			}
			else
			{
				_1.AddCharacterEffect(_1, m_efxId, BattleResourcePriority.Optional, "DramaPlayEfx.Id");
			}
		}
	}
}
