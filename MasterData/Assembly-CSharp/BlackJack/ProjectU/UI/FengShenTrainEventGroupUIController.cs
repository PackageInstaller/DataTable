using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainEventGroupUIController : UIControllerBase
{
	private class FengShenTrainEventToggleUIController : UIControllerBase
	{
		private int m_index;

		[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController m_stateCtrl;

		[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
		public ButtonEx m_button;

		private event Action<int> EventOnButtonClick;

		public void Init(int _1)
		{
			m_index = _1;
			m_button.onClick.RemoveListener(OnButtonClick);
			m_button.onClick.AddListener(OnButtonClick);
			EventOnButtonClick = null;
		}

		public void SetToUIStateExtra(string _1)
		{
			m_stateCtrl.SetToUIStateExtra(_1);
		}

		public bool CheckCurrentUIState(string _1)
		{
			return m_stateCtrl.CheckCurrentUIState(_1);
		}

		public void AddClickListener(Action<int> _1)
		{
			EventOnButtonClick += _1;
		}

		public void SetButtonActive(bool _1)
		{
			m_button.interactable = _1;
		}

		private void OnButtonClick()
		{
			if (EventOnButtonClick != null)
			{
				EventOnButtonClick(m_index);
			}
		}
	}

	private FengShenTrainingInfo m_trainInfo;

	private int m_index;

	private GameObjectPool<FengShenTrainEventToggleUIController> m_eventTogglePool = new GameObjectPool<FengShenTrainEventToggleUIController>();

	private List<FengShenTrainEventToggleUIController> m_eventToggleList = new List<FengShenTrainEventToggleUIController>();

	private GameObjectPoolIns m_eventTextPool = new GameObjectPoolIns();

	private List<Text> m_eventTextList = new List<Text>();

	[AutoBind("./TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public EmptyImage m_scrollRectClickArea;

	[AutoBind("./TextGroup/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_eventContent;

	[AutoBind("./TextGroup/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_eventLayout;

	[AutoBind("./TextGroup/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_eventDescText;

	[AutoBind("./TextGroup/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_eventDescTextRect;

	[AutoBind("./RemainText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_eventReleaseDayText;

	[AutoBind("./SlideButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventToggleRoot;

	[AutoBind("./SlideButtonGroup/SlideButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_eventToggleItemObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		int num = 0;
		m_eventToggleList.Clear();
		foreach (GameObject child in m_eventToggleRoot.GetChildren())
		{
			GameObjectUtility.AddControllerToGameObject<FengShenTrainEventToggleUIController>(child);
			num++;
		}
		GameObjectUtility.AddControllerToGameObject<FengShenTrainEventToggleUIController>(m_eventToggleItemObj);
		m_eventTogglePool.Setup(m_eventToggleItemObj, m_eventToggleRoot);
		m_eventToggleItemObj.SetActiveSafely(_1: false);
		m_eventTextPool.Setup(m_eventDescText.gameObject, m_eventContent.gameObject);
		m_eventDescText.SetActiveSafely(_1: false);
	}

	public void InitEventEffectInfo(FengShenTrainingInfo _1)
	{
		StopAllCoroutines();
		m_scrollRectClickArea.raycastTarget = true;
		m_trainInfo = _1;
		m_index = 0;
		if (m_trainInfo.EventEffectGroups.Count > 0)
		{
			gameObject.SetActiveSafely(_1: true);
			m_eventTextPool.Deactive();
			m_eventTogglePool.Deactive();
			m_eventToggleList.Clear();
			m_eventTextList.Clear();
			for (int i = 0; i < m_trainInfo.EventEffectGroups.Count; i++)
			{
				ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(m_trainInfo.EventEffectGroups.get_Item(i).GroupId);
				bool _2 = false;
				FengShenTrainEventToggleUIController fengShenTrainEventToggleUIController = m_eventTogglePool.Allocate(out _2);
				if (_2)
				{
					fengShenTrainEventToggleUIController.Init(i);
					fengShenTrainEventToggleUIController.AddClickListener(OnEventToggleClick);
				}
				m_eventToggleList.Add(fengShenTrainEventToggleUIController);
				_2 = false;
				Text component = m_eventTextPool.Allocate(out _2).GetComponent<Text>();
				component.SetTextSafely(configDataFengShenEffectGroupInfo.EffectDesc);
				m_eventTextList.Add(component);
				m_eventToggleList.get_Item(i).SetActiveSafely(_1: true);
				m_eventToggleList.get_Item(i).SetButtonActive(_1: true);
			}
			UpdateEventInfo();
		}
		else
		{
			gameObject.SetActiveSafely(_1: false);
		}
	}

	private void UpdateEventInfo(bool _1 = true)
	{
		ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(m_trainInfo.EventEffectGroups.get_Item(m_index).GroupId);
		if (_1)
		{
			for (int i = 0; i < m_eventTextList.Count; i++)
			{
				m_eventTextList.get_Item(i).SetActiveSafely(i == m_index);
			}
		}
		int lifeTime = m_trainInfo.EventEffectGroups.get_Item(m_index).LifeTime;
		if (lifeTime == 0)
		{
			m_eventReleaseDayText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Common_Remain) + ConfigDataUtils._0024KGb(StringTableId.StringTableId_Forever));
		}
		else
		{
			m_eventReleaseDayText.SetTextSafely(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Common_Remain) + string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_XFormat_X_Day), lifeTime));
		}
		for (int j = 0; j < m_eventToggleList.Count; j++)
		{
			if (m_eventToggleList.get_Item(j).gameObject.activeSelf)
			{
				m_eventToggleList.get_Item(j).SetToUIStateExtra((m_index == j) ? "Activate" : "Inactivate");
			}
		}
	}

	private void Update()
	{
		UpdateEventEffectInfo();
	}

	private void UpdateEventEffectInfo()
	{
		if (m_trainInfo != null && gameObject.activeInHierarchy && m_scrollRectClickArea.raycastTarget && !(m_eventContent.rect.width < m_scrollRect.viewport.rect.width))
		{
			if (m_eventContent.anchoredPosition.x < -1f * (m_eventContent.rect.width - m_scrollRect.viewport.rect.width * 0.6f))
			{
				OnEventToggleClick(m_index + 1);
			}
			else if (m_eventContent.anchoredPosition.x > m_scrollRect.viewport.rect.width * 0.4f)
			{
				OnEventToggleClick(m_index - 1);
			}
		}
	}

	private void OnEventToggleClick(int _1)
	{
		if (m_eventToggleList.IsIndexValid(_1) && m_eventTextList.IsIndexValid(_1) && _1 != m_index)
		{
			StopAllCoroutines();
			StartCoroutine(DoPlayChangeEvent(_1, m_index));
		}
	}

	private IEnumerator DoPlayChangeEvent(int _1, int _1)
	{
		m_scrollRect.StopMovement();
		m_scrollRect.enabled = false;
		m_scrollRectClickArea.raycastTarget = false;
		for (int i = 0; i < m_eventToggleList.Count; i++)
		{
			m_eventToggleList.get_Item(i).SetButtonActive(_1: false);
		}
		float num = m_eventContent.anchoredPosition.x;
		int beginIndex = ((_1 < _1) ? _1 : _1);
		int endIndex = ((_1 < _1) ? _1 : _1);
		for (int j = beginIndex; j <= endIndex; j++)
		{
			m_eventTextList.get_Item(j).SetActiveSafely(_1: true);
		}
		if (_1 > _1)
		{
			for (int num2 = _1 - 1; num2 >= _1; num2--)
			{
				num -= m_eventTextList.get_Item(num2).rectTransform.rect.width + m_eventLayout.spacing;
			}
		}
		Vector2 anchoredPosition = m_eventContent.anchoredPosition;
		anchoredPosition.x = num;
		m_eventContent.anchoredPosition = anchoredPosition;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_scrollRect.viewport);
		float startX = m_eventContent.anchoredPosition.x;
		float endX = 0f;
		if (_1 < _1)
		{
			for (int k = beginIndex; k <= endIndex; k++)
			{
				if (k != endIndex)
				{
					endX -= m_eventTextList.get_Item(k).rectTransform.rect.width + m_eventLayout.spacing;
				}
			}
		}
		float totalTime = 0.8f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float t = Mathf.Clamp01(time / totalTime);
			float num3 = Mathf.Lerp(startX, endX, t);
			anchoredPosition = m_eventContent.anchoredPosition;
			anchoredPosition.x = num3;
			m_eventContent.anchoredPosition = anchoredPosition;
			int num4 = beginIndex;
			float num5 = 0f;
			for (int l = beginIndex; l < endIndex; l++)
			{
				num5 -= m_eventTextList.get_Item(l).rectTransform.rect.width + m_eventLayout.spacing;
				if (num3 < num5)
				{
					num4 = l + 1;
				}
			}
			if (num4 != m_index)
			{
				m_index = num4;
				UpdateEventInfo(_1: false);
			}
			yield return null;
		}
		m_index = _1;
		UpdateEventInfo();
		anchoredPosition = m_eventContent.anchoredPosition;
		anchoredPosition.x = 0f;
		m_eventContent.anchoredPosition = anchoredPosition;
		for (int m = 0; m < m_eventToggleList.Count; m++)
		{
			m_eventToggleList.get_Item(m).SetButtonActive(_1: true);
		}
		m_scrollRect.enabled = true;
		m_scrollRect.StopMovement();
		m_scrollRectClickArea.raycastTarget = true;
	}
}
