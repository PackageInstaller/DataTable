using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameMainAudienceItemUIController : UIControllerBase
{
	private List<string> m_shapeList = new List<string> { "1", "2", "3", "4", "5", "6" };

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelShowState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelTypeState;

	[AutoBind("./Root/Emotion", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_emotionState;

	[AutoBind("./Root/Emotion/Root/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_emotionTypeState;

	private int m_currentEmotionIndex;

	private int m_currentIncome;

	private int m_emotionTimerId;

	public int SlotIndex { get; private set; }

	public bool IsShowingEmotion => m_emotionTimerId > 0;

	public event Action<int, int> EventOnEmotionEnd;

	public void SetSlotIndex(int p1)
	{
		SlotIndex = p1;
	}

	public void ShowEmotion(SimulationGameUtil.EmotionType p1, int p2, int p3)
	{
		EndEmotion();
		m_currentEmotionIndex = p3;
		m_currentIncome = p2;
		string emotionStateName = SimulationGameUtil.EmotionSpawnInfo.GetEmotionStateName(p1);
		m_emotionState.SetToUIStateExtra("Show");
		m_emotionTypeState.SetToUIStateExtra(emotionStateName);
		m_emotionTimerId = Singleton<TimerManager>.Instance.Start(3f, OnEmotionTimerEnd);
	}

	public void EndEmotion()
	{
		if (!IsShowingEmotion)
		{
			return;
		}
		int currentEmotionIndex = m_currentEmotionIndex;
		int currentIncome = m_currentIncome;
		if (m_emotionTimerId > 0)
		{
			Singleton<TimerManager>.Instance.Stop(m_emotionTimerId);
			m_emotionTimerId = 0;
		}
		if (m_emotionState != null)
		{
			m_emotionState.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
			{
				m_emotionState.SetActiveSafely(p2: false);
			});
		}
		if (EventOnEmotionEnd != null)
		{
			EventOnEmotionEnd(currentEmotionIndex, currentIncome);
		}
	}

	public void SetShape()
	{
		if (m_panelTypeState != null)
		{
			int index = UnityEngine.Random.Range(0, m_shapeList.Count);
			m_panelTypeState.SetToUIStateExtra(m_shapeList.get_Item(index));
			m_panelShowState.SetToUIStateExtra("Show");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SlotIndex = transform.GetSiblingIndex();
	}

	private void OnEmotionTimerEnd()
	{
		EndEmotion();
	}
}
