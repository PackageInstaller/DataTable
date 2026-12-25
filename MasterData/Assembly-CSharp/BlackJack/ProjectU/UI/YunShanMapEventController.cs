using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class YunShanMapEventController : YunShanMapEventControllerBase, IPointerClickHandler, IEventSystemHandler
{
	protected YunShanMapSceneController m_container;

	private ConfigDataYunShanEventInfo m_config;

	private YunShanMapEventDesc Desc => m_desc as YunShanMapEventDesc;

	public YunShanEventTriggerType TriggerType
	{
		get
		{
			if (m_config != null)
			{
				return m_config.TriggerType;
			}
			return YunShanEventTriggerType.YunShanEventTriggerType_None;
		}
	}

	public static YunShanMapEventController CreateEventController(YunShanMapEventDesc p1, YunShanMapSceneController p2)
	{
		YunShanMapEventController yunShanMapEventController = p1.gameObject.AddComponent<YunShanMapEventController>();
		yunShanMapEventController.Init(p1);
		yunShanMapEventController.m_container = p2;
		return yunShanMapEventController;
	}

	protected override void OnInit()
	{
		m_config = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(m_desc.ConfigId);
		if (m_desc.m_bubbleDummy != null && m_desc.m_bubbleDummy.childCount == 0 && m_config != null && !string.IsNullOrEmpty(m_config.BubbleResPath))
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(m_config.BubbleResPath);
			if (asset != null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_desc.m_bubbleDummy, p3: false);
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localPosition = Vector3.zero;
			}
		}
	}

	protected override float GetActorShowRange()
	{
		YunShanMapEventDesc desc = Desc;
		return Mathf.Max(desc.BubbleShowRange + 1f, desc.HaveSpriteRenderer ? (desc.ActorShowRange + 1f) : 0f) + 1f;
	}

	protected override YunShanMapNavAgentController CreateNavAgentController()
	{
		YunShanMapEventDesc desc = Desc;
		YunShanMap2DNavAgentController yunShanMap2DNavAgentController = YunShanMap2DNavAgentController.CreateActorController(desc.m_navAgent);
		yunShanMap2DNavAgentController.SetActorAnimator(desc.m_actorAnimator);
		return yunShanMap2DNavAgentController;
	}

	public override bool CheckIsActive()
	{
		if (m_config == null)
		{
			return true;
		}
		ConfigDataYunShanAreaInfo areaInfo = m_config.GetAreaInfo();
		if (areaInfo == null)
		{
			return false;
		}
		foreach (int preEventId in m_config.PreEventIds)
		{
			if (!YunShanUIUtility.CheckEventFinished(areaInfo.EntryId, preEventId))
			{
				return false;
			}
		}
		if (m_config.DisapperEventIds.Count > 0)
		{
			foreach (int disapperEventId in m_config.DisapperEventIds)
			{
				if (!YunShanUIUtility.CheckEventFinished(areaInfo.EntryId, disapperEventId))
				{
					return true;
				}
			}
		}
		else if (!YunShanUIUtility.CheckEventFinished(areaInfo.EntryId, EventId))
		{
			return true;
		}
		return false;
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (IsRunning)
		{
			if (TriggerType != YunShanEventTriggerType.YunShanEventTriggerType_None)
			{
				AudioPlayUtility.PlayUISound(m_config.IsMaster ? "UI_Menu_CharacterAvatarButton_Click" : "UI_SanXiaWuYi_DaAn");
			}
			HandleEvent();
		}
	}

	private void HandleEvent()
	{
		m_container.HandleEvent(this, p2: false);
	}
}
