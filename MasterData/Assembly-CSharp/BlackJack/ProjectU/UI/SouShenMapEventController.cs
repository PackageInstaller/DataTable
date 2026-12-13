using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class SouShenMapEventController : YunShanMapEventControllerBase, IPointerClickHandler, IEventSystemHandler
{
	protected const float EventUnloadActorDistanceFactor = 2f;

	protected SouShenMapSceneController m_container;

	private ConfigDataSouShenExploreEventInfo m_config;

	private int m_countDownTime;

	private GameObject m_countDownObject;

	private TextMesh m_countDownText;

	private SouShenMapActorChangeMaterialContainer m_matsContainer;

	private SpriteRenderer[] m_spriteRendererList;

	private bool m_actorLoaded;

	private GameObject m_actorObject;

	private SouShenMapEventDesc Desc => m_desc as SouShenMapEventDesc;

	public SouShenExploreEventTriggerType TriggerType
	{
		get
		{
			if (m_config != null)
			{
				return m_config.TriggerType;
			}
			return SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_None;
		}
	}

	public bool IsBattleEvent
	{
		get
		{
			if (m_config != null)
			{
				if (m_config.TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleNormal && m_config.TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleBoss)
				{
					return m_config.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_BattleMonsterRefiner;
				}
				return true;
			}
			return false;
		}
	}

	public bool HaveCountDown => m_countDownTime > 0;

	public bool HaveCD
	{
		get
		{
			if (m_config.TriggerType == SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_Puzzle)
			{
				return m_config.Param2 > 0;
			}
			return false;
		}
	}

	public int SubIndex { get; private set; }

	public event Action<GameObject, bool> EventOnLoadActorChange;

	public static SouShenMapEventController CreateEventController(SouShenMapEventDesc _1, SouShenMapSceneController _1, int _1)
	{
		SouShenMapEventController souShenMapEventController = _1.gameObject.AddComponent<SouShenMapEventController>();
		souShenMapEventController.Init(_1);
		souShenMapEventController.m_container = _1;
		souShenMapEventController.SubIndex = _1;
		return souShenMapEventController;
	}

	public void Clear()
	{
		UnloadActor();
	}

	protected override void OnInit()
	{
		Clear();
		m_config = ConfigDataLoader.Instance.GetConfigDataSouShenExploreEventInfo(m_desc.ConfigId);
		string text = ((m_config != null && !string.IsNullOrEmpty(m_config.BubbleResPath)) ? m_config.BubbleResPath : Desc.m_bubbleResPath);
		if (m_desc.m_bubbleDummy != null && m_desc.m_bubbleDummy.childCount == 0 && !string.IsNullOrEmpty(text))
		{
			GameObject gameObject = SouShenUIUtility.InstantiateByPath(text, m_desc.m_bubbleDummy);
			if (gameObject != null)
			{
				gameObject.transform.localPosition = new Vector3(0f, 0f, Desc.m_is3DActor ? 1.5f : 0f);
			}
		}
		m_countDownTime = 0;
		if (m_config != null)
		{
			foreach (SouShenExploreEventUnlockCondition unlockCondition in m_config.UnlockConditions)
			{
				if (unlockCondition.Type == SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_FixedTime)
				{
					m_countDownTime = Math.Max(m_countDownTime, unlockCondition.P1);
				}
			}
		}
		SouShenMapEventDesc desc = Desc;
		if ((!HaveCountDown && !HaveCD) || !(desc.m_countDownDummy != null))
		{
			return;
		}
		if (desc.m_countDownDummy.childCount == 0)
		{
			string text2 = "Assets/GameProject/RuntimeAssets/Scenes/YunShanSeries/Common_ABS/Prefabs/Bubbles_CountingDown.prefab";
			m_countDownObject = SouShenUIUtility.InstantiateByPath(text2, desc.m_countDownDummy);
		}
		else
		{
			m_countDownObject = desc.m_countDownDummy.GetChild(0).gameObject;
		}
		if (m_countDownObject != null)
		{
			m_countDownText = m_countDownObject.GetComponentInChildren<TextMesh>(includeInactive: true);
			SpriteRenderer[] componentsInChildren = m_countDownObject.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
			if (desc.SpriteRendererArray == null)
			{
				desc.SpriteRendererArray = new List<SpriteRenderer>(componentsInChildren.Length);
			}
			desc.SpriteRendererArray.AddRange(componentsInChildren);
			m_countDownObject.SetActiveSafely(_1: false);
		}
	}

	protected override YunShanMapNavAgentController CreateNavAgentController()
	{
		SouShenMapEventDesc desc = Desc;
		if (desc.Is3DActor)
		{
			return YunShanMap3DNavAgentController.CreateActorController(desc.m_navAgent);
		}
		return YunShanMap2DNavAgentController.CreateActorController(desc.m_navAgent);
	}

	private void LoadActor()
	{
		if (m_actorLoaded)
		{
			return;
		}
		UnloadActor();
		if (m_desc == null)
		{
			return;
		}
		SouShenMapEventDesc desc = Desc;
		m_actorLoaded = true;
		string text = ((m_config != null && !string.IsNullOrEmpty(m_config.ActorResPath)) ? m_config.ActorResPath : Desc.m_actorResPath);
		if (!string.IsNullOrEmpty(text))
		{
			m_actorObject = SouShenUIUtility.InstantiateFromPool(text, desc.m_actorDummy);
		}
		if (desc.Is3DActor)
		{
			if (m_actorObject != null)
			{
				m_actorObject.transform.localRotation = Quaternion.Euler(desc.m_rotateFor3DActor);
				Animator component = m_actorObject.GetComponent<Animator>();
				if (component != null)
				{
					component.enabled = true;
				}
			}
			YunShanMap3DNavAgentController yunShanMap3DNavAgentController = m_navAgentCtrl as YunShanMap3DNavAgentController;
			if (yunShanMap3DNavAgentController != null)
			{
				yunShanMap3DNavAgentController.SetActorRoot(m_actorObject);
			}
			m_matsContainer = m_actorObject.GetOrAddComponent<SouShenMapActorChangeMaterialContainer>();
			if (m_matsContainer != null)
			{
				m_matsContainer.Init();
			}
		}
		else if (m_actorObject != null)
		{
			Animator component2 = m_actorObject.GetComponent<Animator>();
			if (component2 != null)
			{
				YunShanMap2DNavAgentController yunShanMap2DNavAgentController = m_navAgentCtrl as YunShanMap2DNavAgentController;
				if (yunShanMap2DNavAgentController != null)
				{
					yunShanMap2DNavAgentController.SetActorAnimator(component2);
				}
			}
			m_spriteRendererList = m_actorObject.GetComponentsInChildren<SpriteRenderer>(includeInactive: true);
		}
		if (EventOnLoadActorChange != null)
		{
			EventOnLoadActorChange(m_actorObject, arg2: true);
		}
	}

	private void UnloadActor()
	{
		if (m_actorLoaded)
		{
			m_actorLoaded = false;
			if (m_matsContainer != null)
			{
				m_matsContainer.UnInit();
			}
			m_matsContainer = null;
			m_spriteRendererList = null;
			if (EventOnLoadActorChange != null)
			{
				EventOnLoadActorChange(m_actorObject, arg2: false);
			}
			SouShenUIUtility.DestroyToPool(m_actorObject);
			m_actorObject = null;
		}
	}

	protected override void SetActorAlpha(float _1)
	{
		LoadActor();
		if (m_matsContainer != null)
		{
			m_matsContainer.SetActorAlpha(_1);
		}
		if (m_spriteRendererList != null)
		{
			SpriteRenderer[] spriteRendererList = m_spriteRendererList;
			foreach (SpriteRenderer spriteRenderer in spriteRendererList)
			{
				if (!(spriteRenderer == null))
				{
					Color color = spriteRenderer.color;
					color.a = _1;
					spriteRenderer.color = color;
				}
			}
		}
		if (m_countDownText != null)
		{
			Color color2 = m_countDownText.color;
			color2.a = _1;
			m_countDownText.color = color2;
		}
		base.SetActorAlpha(_1);
	}

	protected override void OnTick()
	{
		if (!IsEnable || (!HaveCountDown && !HaveCD) || !(m_countDownText != null))
		{
			return;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (HaveCD)
		{
			DateTime puzzleFreezeTime = Singleton<SouShenLocalDataManager>.Instance.GetPuzzleFreezeTime(m_config.ID);
			m_countDownObject.SetActiveSafely(currServerTime <= puzzleFreezeTime);
			if (currServerTime <= puzzleFreezeTime)
			{
				m_countDownText.text = UIUtility.TimeSpanToStringHMS(puzzleFreezeTime - currServerTime);
			}
		}
		else
		{
			if (!HaveCountDown || !GameStaticVar.gamePlayer._0024fbD(EventId, out var ))
			{
				return;
			}
			DateTime dateTime = .AddMinutes(m_countDownTime).AddSeconds(1.0);
			if (dateTime > currServerTime)
			{
				m_countDownObject.SetActiveSafely(_1: true);
				m_countDownText.text = UIUtility.TimeSpanToStringHMS(dateTime - currServerTime);
				return;
			}
			m_countDownTime = 0;
			m_countDownObject.SetActiveSafely(_1: false);
			if (m_container != null && m_config.IsFinishAfterFixedTime)
			{
				m_container.FinishEvent(this);
			}
		}
	}

	protected override void OnCheckForDistance(float _1)
	{
		if (_1 > m_actorShowRange * 2f && m_actorLoaded)
		{
			UnloadActor();
		}
	}

	public override bool CheckIsActive()
	{
		if (m_config == null && isActiveAndEnabled)
		{
			return true;
		}
		foreach (SouShenExploreEventUnlockCondition unlockCondition in m_config.UnlockConditions)
		{
			if (unlockCondition.Type == SouShenExploreEventUnlockType.SouShenExploreEventUnlockType_FixedTime)
			{
				if (!GameStaticVar.gamePlayer._0024fbD(EventId, out var _))
				{
					return false;
				}
			}
			else if (!GameStaticVar.gamePlayer._0024EbD(m_config.ID, unlockCondition))
			{
				return false;
			}
		}
		if (SubIndex > 0 && Singleton<SouShenLocalDataManager>.Instance.GetRandomValueByEventId(m_config.ID, out var _2, out var _3) && SubIndex - 1 != _3 % _2)
		{
			return false;
		}
		if (m_config.DisapperEventIds.Count > 0)
		{
			foreach (int disapperEventId in m_config.DisapperEventIds)
			{
				if (!SouShenUIUtility.CheckEventFinished(disapperEventId))
				{
					return true;
				}
			}
		}
		else if (!SouShenUIUtility.CheckEventFinished(EventId))
		{
			return true;
		}
		return false;
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (IsRunning)
		{
			if (TriggerType != SouShenExploreEventTriggerType.SouShenExploreEventTriggerType_None)
			{
				AudioPlayUtility.PlayUISound(m_config.IsMaster ? "UI_Menu_CharacterAvatarButton_Click" : "UI_SanXiaWuYi_DaAn");
			}
			HandleEvent();
		}
	}

	private void HandleEvent()
	{
		if (m_config != null)
		{
			if (HaveCountDown && !m_config.IsFinishAfterFixedTime)
			{
				TipWindowUITask.ShowTipWindow(13862, TipWindowUITask.TipType.Normal);
			}
			else if (m_container != null)
			{
				m_container.HandleEvent(this, _1: false);
			}
		}
	}
}
