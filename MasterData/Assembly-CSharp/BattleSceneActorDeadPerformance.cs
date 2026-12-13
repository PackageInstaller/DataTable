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

		private void OnInfoEnd(Info _1)
		{
			m_runningInfoList.Remove(_1);
			if (m_runningInfoList.Count == 0)
			{
				Action actionOnEnd = m_actionOnEnd;
				m_actionOnEnd = null;
				actionOnEnd?.Invoke();
			}
		}

		public void Play(int _1, bool _1, Action _1)
		{
			m_actionOnEnd = _1;
			m_runningInfoList.AddRange(m_infoList);
			foreach (Info info in m_infoList)
			{
				info.Play(_1, _1);
			}
		}

		public void Tick(float _1)
		{
			foreach (Info info in m_infoList)
			{
				info.Tick(_1);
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
				obj.SetActiveSafely(_1: true);
			}
		}

		protected override void OnTriggered(bool _1)
		{
			foreach (GameObject obj in objList)
			{
				obj.SetActiveSafely(_1: false);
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
				obj.SetActiveSafely(_1: false);
			}
		}

		protected override void OnTriggered(bool _1)
		{
			foreach (GameObject obj in objList)
			{
				obj.SetActiveSafely(_1: true);
			}
			NotifyEnd();
		}
	}

	[Serializable]
	private class HideHpBarInfo : Info
	{
		protected override void OnTriggered(bool _1)
		{
			BattleSceneActorOverride battleSceneActorOverride = BattleSceneActorManager.Instance.GetSceneActor(m_actorId) as BattleSceneActorOverride;
			if (battleSceneActorOverride != null && battleSceneActorOverride.rootSceneActor != null)
			{
				foreach (KeyValuePair<int, SceneActorBase> item in battleSceneActorOverride.rootSceneActor.actorMap)
				{
					Singleton<EventManager>.Instance._0024VNb(EventID.HideSceneActorBlood, item.Value.ActorId);
				}
				return;
			}
			Singleton<EventManager>.Instance._0024VNb(EventID.HideSceneActorBlood, m_actorId);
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

		protected override void OnTriggered(bool _1)
		{
			if (_1)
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

		protected override void OnTick(float _1)
		{
			m_timer.Tick(_1);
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

		public void Play(int _1, bool _1)
		{
			m_actorId = _1;
			if (_1)
			{
				OnTriggered(_1: true);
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

		public void Tick(float _1)
		{
			if (m_isStart)
			{
				m_curTime += _1;
				if (m_curTime >= time)
				{
					m_isStart = false;
					OnTriggered(_1: false);
				}
			}
			OnTick(_1);
		}

		protected virtual void OnTriggered(bool _1)
		{
		}

		protected virtual void OnTick(float _1)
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

	public void Play(int _1, bool _1, Action _1)
	{
		int num = 0;
		BattleSceneActorOverride battleSceneActorOverride = BattleSceneActorManager.Instance.GetSceneActor(_1) as BattleSceneActorOverride;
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
			performanceInfo.Play(_1, _1, _1);
		}
		else
		{
			_1?.Invoke();
		}
	}

	public void ResetState(int _1)
	{
		int num = 0;
		BattleSceneActorOverride battleSceneActorOverride = BattleSceneActorManager.Instance.GetSceneActor(_1) as BattleSceneActorOverride;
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
