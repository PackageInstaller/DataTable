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

	public override bool TryGet(string p1, ref bool p2)
	{
		switch (p1)
		{
		case "addActorContainer":
			p2 = m_addActorContainer;
			return true;
		case "isCleanInEnd":
			p2 = m_isCleanInEnd;
			return true;
		case "stopWithAnim":
			p2 = m_stopWithAnim;
			return true;
		case "isFollow":
			p2 = m_isFollow;
			return true;
		case "isLoop":
			p2 = m_isLoop;
			return true;
		case "isLockRotation":
			p2 = m_isLockRotation;
			return true;
		case "isBScale":
			p2 = m_isBScale;
			return true;
		case "isDistortion":
			p2 = m_isDistortion;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public override bool TryGet(string p1, ref int p2)
	{
		switch (p1)
		{
		case "efxId":
			p2 = m_efxId;
			return true;
		case "attachType":
			p2 = (int)m_efxAttachType;
			return true;
		case "socketType":
			p2 = (int)m_socketType;
			return true;
		case "lockType":
			p2 = (int)m_lockType;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public bool TryGet(string p1, ref DramaAttachType p2)
	{
		if (p1 != null && p1 == "attachType")
		{
			p2 = m_efxAttachType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public bool TryGet(string p1, ref CharacterSocketType p2)
	{
		if (p1 != null && p1 == "socketType")
		{
			p2 = m_socketType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public bool TryGet(string p1, ref DramaLockType p2)
	{
		if (p1 != null && p1 == "lockType")
		{
			p2 = m_lockType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public bool TryGet(string p1, ref Vector3 p2)
	{
		if (p1 != null && p1 == "dir")
		{
			p2 = m_dir;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			p2 = m_duration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, bool p2)
	{
		switch (p1)
		{
		case "addActorContainer":
			m_addActorContainer = p2;
			break;
		case "isCleanInEnd":
			m_isCleanInEnd = p2;
			break;
		case "stopWithAnim":
			m_stopWithAnim = p2;
			break;
		case "isFollow":
			m_isFollow = p2;
			break;
		case "isLoop":
			m_isLoop = p2;
			break;
		case "isLockRotation":
			m_isLockRotation = p2;
			break;
		case "isBScale":
			m_isBScale = p2;
			break;
		case "isDistortion":
			m_isDistortion = p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, int p2)
	{
		switch (p1)
		{
		case "efxId":
			m_efxId = p2;
			break;
		case "attachType":
			m_efxAttachType = (DramaAttachType)p2;
			break;
		case "socketType":
			m_socketType = (CharacterSocketType)p2;
			break;
		case "lockType":
			m_lockType = (DramaLockType)p2;
			break;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 != null && p1 == "duration")
		{
			m_duration = p2;
		}
		base.Set(p1, p2);
	}

	public void Set(string p1, Vector3 p2)
	{
		if (p1 != null && p1 == "dir")
		{
			m_dir = p2;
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
			MonoSingleton<DramaManager>.Instance.FindTimeline(Seq.TimelineId).FindDramaBaseList<DramaPlayEfx>(m_mutexTag).ForEach((DramaPlayEfx p1) =>
			{
				p1.Clean();
			});
		}
	}

	private void OnPlayAnimChanged()
	{
		Stop();
	}

	private void PlayActorEfxById(int p1, int p2)
	{
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = p1,
			ActorId = p2,
			Offset = Vector3.zero,
			AddActorContainer = m_addActorContainer,
			MapType = ((!isScenePerformance) ? MapType.E_BATTLE : MapType.E_MAIN),
			IsDistortion = m_isDistortion,
			OwnerActorId = m_ownerActorId
		});
		PlayEffectSound(num);
		m_efxInstanceIdList.Add(num);
		UpdateLockRotation(num, p2);
	}

	private void PlayPosEfxById(int p1, Grid2D p2)
	{
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p2);
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = p1,
			Offset = posFollowGrid2D,
			MapType = ((!isScenePerformance) ? MapType.E_BATTLE : MapType.E_MAIN),
			IsDistortion = m_isDistortion,
			OwnerActorId = m_ownerActorId
		});
		PlayEffectSound(num);
		m_efxInstanceIdList.Add(num);
		UpdateLockRotation(num, m_ownerActorId);
	}

	private void PlayActorEfxByPath(string p1, int p2)
	{
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxPath = p1,
			SocketType = m_socketType,
			IsFollow = m_isFollow,
			IsLockRotation = m_isLockRotation,
			IsBScale = m_isBScale,
			ActorId = p2,
			Offset = Vector3.zero,
			AddActorContainer = m_addActorContainer,
			MapType = ((!isScenePerformance) ? MapType.E_BATTLE : MapType.E_MAIN),
			IsDistortion = m_isDistortion,
			OwnerActorId = m_ownerActorId
		});
		PlayEffectSound(num);
		m_efxInstanceIdList.Add(num);
		UpdateLockRotation(num, p2);
	}

	private void PlayPosEfxByPath(string p1, Grid2D p2)
	{
		Vector3 posFollowGrid2D = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(p2);
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxPath = p1,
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

	private void UpdateLockRotation(long p1, int p2)
	{
		if (m_lockType == DramaLockType.None)
		{
			return;
		}
		Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(p1);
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
			int num = ((m_lockType == DramaLockType.Owner) ? m_ownerActorId : p2);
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

	private void PlayEffectSound(long p1)
	{
		Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(p1);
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

	protected override void OnTick(float p1)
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
		m_duration -= p1;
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

	public void AddTargetPos(Grid2D p1)
	{
		m_targetPosList.Add(p1);
	}

	public void AddActorId(int p1)
	{
		if (!m_actorIdList.Contains(p1))
		{
			m_actorIdList.Add(p1);
		}
	}

	public void AddActorIdList(IEnumerable<int> p1)
	{
		m_actorIdList.AddRange(p1);
	}

	public void SetOwnerActorId(int p1)
	{
		m_ownerActorId = p1;
	}

	public void CollectBattleResources(BattleResourceCollectContext p1, BattleResourcePlan p2)
	{
		if (p1 != null && p2 != null)
		{
			if (!string.IsNullOrEmpty(m_efxPath))
			{
				p1.AddCharacterEffectPath(p2, m_efxPath, BattleResourcePriority.Optional, "DramaPlayEfx.Path");
			}
			else
			{
				p1.AddCharacterEffect(p2, m_efxId, BattleResourcePriority.Optional, "DramaPlayEfx.Id");
			}
		}
	}
}
