using System;
using System.Collections.Generic;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using UnityEngine;

public class BattleSceneActorDeadPerformance : MonoBehaviour
{
	[Serializable]
	private class PerformanceInfo
	{
		public int layerId;

		public List<ShowObjectInfo> showObjList = new List<ShowObjectInfo>();

		public List<HideObjectInfo> hideObjList = new List<HideObjectInfo>();

		public List<EffectInfo> effectList = new List<EffectInfo>();

		public List<HideHpBarInfo> hideHpBarList = new List<HideHpBarInfo>();

		private List<Info> m_infoList = new List<Info>();

		private List<Info> m_runningInfoList = new List<Info>();

		private Action m_actionOnEnd;

		public void Init()
		{
			m_infoList.Clear();
			m_actionOnEnd = null;
			foreach (ShowObjectInfo showObj in showObjList)
			{
				m_infoList.Add(showObj);
			}
			foreach (HideObjectInfo hideObj in hideObjList)
			{
				m_infoList.Add(hideObj);
			}
			foreach (EffectInfo effect in effectList)
			{
				m_infoList.Add(effect);
			}
			foreach (HideHpBarInfo hideHpBar in hideHpBarList)
			{
				m_infoList.Add(hideHpBar);
			}
			foreach (Info info in m_infoList)
			{
				info.actionOnEnd = OnInfoEnd;
			}
		}

		private void OnInfoEnd(Info p1)
		{
			m_runningInfoList.Remove(p1);
			if (m_runningInfoList.Count == 0)
			{
				Action actionOnEnd = m_actionOnEnd;
				m_actionOnEnd = null;
				actionOnEnd?.Invoke();
			}
		}

		public void Play(int p1, bool p2, Action p3)
		{
			m_actionOnEnd = p3;
			m_runningInfoList.AddRange(m_infoList);
			foreach (Info info in m_infoList)
			{
				info.Play(p1, p2);
			}
		}

		public void Tick(float p1)
		{
			foreach (Info info in m_infoList)
			{
				info.Tick(p1);
			}
		}

		public void Reset()
		{
			m_actionOnEnd = null;
			foreach (Info info in m_infoList)
			{
				info.Reset();
			}
		}
	}

	[Serializable]
	private class HideObjectInfo : Info
	{
		public List<GameObject> objList = new List<GameObject>();

		protected override void OnReset()
		{
			base.OnReset();
			foreach (GameObject obj in objList)
			{
				obj.SetActiveSafely(p2: true);
			}
		}

		protected override void OnTriggered(bool p1)
		{
			foreach (GameObject obj in objList)
			{
				obj.SetActiveSafely(p2: false);
			}
			NotifyEnd();
		}
	}

	[Serializable]
	private class ShowObjectInfo : Info
	{
		public List<GameObject> objList = new List<GameObject>();

		protected override void OnReset()
		{
			base.OnReset();
			foreach (GameObject obj in objList)
			{
				obj.SetActiveSafely(p2: false);
			}
		}

		protected override void OnTriggered(bool p1)
		{
			foreach (GameObject obj in objList)
			{
				obj.SetActiveSafely(p2: true);
			}
			NotifyEnd();
		}
	}

	[Serializable]
	private class HideHpBarInfo : Info
	{
		protected override void OnTriggered(bool p1)
		{
			BattleSceneActorOverride battleSceneActorOverride = BattleSceneActorManager.Instance.GetSceneActor(m_actorId) as BattleSceneActorOverride;
			if (battleSceneActorOverride != null && battleSceneActorOverride.rootSceneActor != null)
			{
				foreach (KeyValuePair<int, SceneActorBase> item in battleSceneActorOverride.rootSceneActor.actorMap)
				{
					Singleton<EventManager>.Instance._0024BOb(EventID.HideSceneActorBlood, item.Value.ActorId);
				}
				return;
			}
			Singleton<EventManager>.Instance._0024BOb(EventID.HideSceneActorBlood, m_actorId);
		}
	}

	[Serializable]
	private class EffectInfo : Info
	{
		public float showTime = 1f;

		public List<int> effectIdList = new List<int>();

		private Timer m_timer = new Timer();

		protected override void OnReset()
		{
			base.OnReset();
			m_timer.Reset();
		}

		protected override void OnTriggered(bool p1)
		{
			if (p1)
			{
				NotifyEnd();
				return;
			}
			foreach (int effectId in effectIdList)
			{
				Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
				{
					EfxId = effectId,
					ActorId = m_actorId,
					Offset = Vector3.zero,
					AddActorContainer = true
				});
			}
			m_timer.Start(showTime, NotifyEnd);
		}

		protected override void OnTick(float p1)
		{
			m_timer.Tick(p1);
		}
	}

	private class Info
	{
		public float time;

		protected int m_actorId;

		private float m_curTime;

		private bool m_isStart;

		public Action<Info> actionOnEnd;

		public bool IsPlaying()
		{
			return m_isStart;
		}

		public void Play(int p1, bool p2)
		{
			m_actorId = p1;
			if (p2)
			{
				OnTriggered(p1: true);
			}
			else
			{
				m_isStart = true;
			}
		}

		public void Reset()
		{
			OnReset();
		}

		protected virtual void OnReset()
		{
			m_curTime = 0f;
			m_isStart = false;
		}

		public void Tick(float p1)
		{
			if (m_isStart)
			{
				m_curTime += p1;
				if (m_curTime >= time)
				{
					m_isStart = false;
					OnTriggered(p1: false);
				}
			}
			OnTick(p1);
		}

		protected virtual void OnTriggered(bool p1)
		{
		}

		protected virtual void OnTick(float p1)
		{
		}

		protected void NotifyEnd()
		{
			if (actionOnEnd != null)
			{
				actionOnEnd(this);
			}
		}
	}

	[SerializeField]
	private List<PerformanceInfo> m_performanceList = new List<PerformanceInfo>();

	public void Init()
	{
		foreach (PerformanceInfo performance in m_performanceList)
		{
			performance.Init();
		}
	}

	public void Play(int p1, bool p2, Action p3)
	{
		int num = 0;
		BattleSceneActorOverride battleSceneActorOverride = BattleSceneActorManager.Instance.GetSceneActor(p1) as BattleSceneActorOverride;
		if (battleSceneActorOverride != null)
		{
			num = battleSceneActorOverride.layerIndex;
		}
		PerformanceInfo performanceInfo = null;
		foreach (PerformanceInfo performance in m_performanceList)
		{
			if (performance.layerId == num)
			{
				performanceInfo = performance;
				break;
			}
		}
		if (performanceInfo != null)
		{
			performanceInfo.Play(p1, p2, p3);
		}
		else
		{
			p3?.Invoke();
		}
	}

	public void ResetState(int p1)
	{
		int num = 0;
		BattleSceneActorOverride battleSceneActorOverride = BattleSceneActorManager.Instance.GetSceneActor(p1) as BattleSceneActorOverride;
		if (battleSceneActorOverride != null)
		{
			num = battleSceneActorOverride.layerIndex;
		}
		foreach (PerformanceInfo performance in m_performanceList)
		{
			if (performance.layerId == num)
			{
				performance.Reset();
				break;
			}
		}
	}

	private void Update()
	{
		foreach (PerformanceInfo performance in m_performanceList)
		{
			performance.Tick(Time.deltaTime);
		}
	}
}
