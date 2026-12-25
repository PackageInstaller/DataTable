using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RiftUnrealSeaLevelListUIController : UIControllerBase
{
	private int m_chapterId;

	private int m_riftUnrealSeaId;

	private int m_activityId;

	private List<int> m_levelIdList;

	private GameObjectPool<RiftUnrealSeaLevelItemUIController> m_levelItemPool = new GameObjectPool<RiftUnrealSeaLevelItemUIController>();

	[AutoBind("./ViewPort/DetailGroup/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailPanelRoot;

	[AutoBind("./ViewPort/DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_contentRect;

	[AutoBind("./ViewPort", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_viewportRect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public LayoutElement m_detailPanelLayoutElement;

	[AutoBind("./ViewPort/DetailGroup/LevelGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemObj;

	[AutoBind("./ViewPort/DetailGroup/GetInGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialogueDetailRoot;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./ViewPort/DetailGroup/LevelGroup/NoneText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scenarioLockGroup;

	[AutoBind("./ViewPort/DetailGroup/LevelGroup/TextScroll", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scenarioGroup;

	[AutoBind("./ViewPort/DetailGroup/LevelGroup/TextScroll/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scenarioText;

	public int ChapterId => m_chapterId;

	public float Width => m_detailPanelLayoutElement.preferredWidth;

	public event Action<int, int, int> EventOnLevelItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelItemObj.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
		GameObjectUtility.AddControllerToGameObject<RiftUnrealSeaLevelItemUIController>(m_levelItemObj);
		m_levelItemObj.SetActiveSafely(p2: false);
		m_levelItemPool.Setup(m_levelItemObj, m_detailPanelRoot);
	}

	public void UpdateRedPoint(bool p1)
	{
	}

	public void ShowOrHidePanel(bool p1, bool p2)
	{
		m_stateController.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: true, (bool flag) =>
		{
			gameObject.SetActiveSafely(p1);
		});
	}

	public void UpdateLevelList(int p1, int p2, int p3, int p4, List<int> p5)
	{
		m_activityId = p1;
		m_chapterId = p3;
		m_riftUnrealSeaId = p2;
		m_levelIdList = p5;
		m_detailPanelRoot.SetActiveSafely(p2: true);
		m_dialogueDetailRoot.SetActiveSafely(p2: false);
		m_levelItemPool.Deactive();
		RiftUnrealSeaLevelItemUIController riftUnrealSeaLevelItemUIController = null;
		ConfigDataRiftUnrealSeaChapterInfo configDataRiftUnrealSeaChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaChapterInfo(m_chapterId);
		foreach (int item in p5)
		{
			bool p6 = false;
			RiftUnrealSeaLevelItemUIController riftUnrealSeaLevelItemUIController2 = m_levelItemPool.Allocate(out p6);
			if (p6)
			{
				riftUnrealSeaLevelItemUIController2.Init();
				riftUnrealSeaLevelItemUIController2.EventOnFightButtonClick = (Action<int, int, int>)Delegate.Combine(riftUnrealSeaLevelItemUIController2.EventOnFightButtonClick, new Action<int, int, int>(OnLevelItemClick));
			}
			riftUnrealSeaLevelItemUIController2.UpdateLevelItem(m_activityId, m_riftUnrealSeaId, p3, item);
			if (item == p4)
			{
				riftUnrealSeaLevelItemUIController = riftUnrealSeaLevelItemUIController2;
			}
		}
		bool flag = RiftUnrealSeaUtil.IsChapterPass(p3);
		m_scenarioLockGroup.transform.SetAsLastSibling();
		m_scenarioGroup.transform.SetAsLastSibling();
		m_scenarioLockGroup.SetActiveSafely(!flag);
		m_scenarioGroup.SetActiveSafely(flag);
		m_scenarioText.SetTextSafely(configDataRiftUnrealSeaChapterInfo.Scenario);
		if (riftUnrealSeaLevelItemUIController != null)
		{
			gameObject.SetActiveSafely(p2: true);
			RectTransform component = m_detailPanelRoot.GetComponent<RectTransform>();
			RectTransform component2 = riftUnrealSeaLevelItemUIController.GetComponent<RectTransform>();
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_contentRect);
			float num = Mathf.Abs(component2.anchoredPosition.y);
			float num2 = Mathf.Abs(component.anchoredPosition.y);
			if (m_contentRect.rect.height - num - num2 < m_viewportRect.rect.height)
			{
				Vector2 anchoredPosition = m_contentRect.anchoredPosition;
				anchoredPosition.y = m_viewportRect.rect.height - m_contentRect.rect.height;
				m_contentRect.anchoredPosition = anchoredPosition;
			}
			else
			{
				Vector2 anchoredPosition2 = m_contentRect.anchoredPosition;
				anchoredPosition2.y = -1f * (num + num2);
				m_contentRect.anchoredPosition = anchoredPosition2;
			}
		}
	}

	private void OnLevelItemClick(int p1, int p2, int p3)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(p1, p2, p3);
		}
	}
}
