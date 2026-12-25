using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base.HotSpringGame;
using BlackJack.ProjectU.Tick;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameHeartUI : UIControllerBase
{
	public int m_instanceId;

	public GameInstance m_gameInstance;

	public bool m_hasClicked;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUiState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_likabilityNumText;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchBigSmallUIState;

	[AutoBind("./AlphaState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_alphaState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.OnClick.AddListener(() =>
		{
			if (!m_hasClicked)
			{
				ClickLikeBubbleCommand clickLikeBubbleCommand = m_gameInstance._0024Uxc<ClickLikeBubbleCommand>();
				clickLikeBubbleCommand.m_bubbleId = m_instanceId;
				m_gameInstance._0024Wxc(clickLikeBubbleCommand);
			}
		});
	}

	public void Init(int p1, GameInstance p2)
	{
		m_instanceId = p1;
		m_gameInstance = p2;
		m_hasClicked = false;
		LikeBubbleData likeBubbleData = m_gameInstance._0024JXc(p1);
		if (likeBubbleData == null)
		{
			Debug.LogError($"HotSpringGameHeartUI Init error bubbleData==null instanceId:{p1}");
		}
		else
		{
			RefreshUI(likeBubbleData.m_canGetLikabilityValue);
		}
	}

	public void RefreshUI(int p1)
	{
		m_likabilityNumText.text = p1.ToString();
		m_mainUiState.SetToUIStateExtra("Normal", p2: true);
		m_alphaState.SetToUIStateExtra("NormalAlpha", p2: true);
	}

	public void ShowOnClickAnim(Action<bool> p1 = null)
	{
		m_mainUiState.SetToUIStateExtra("AfterClick");
		m_hasClicked = true;
		Singleton<TimerManager>.Instance.Start(1f, () =>
		{
			if (p1 != null)
			{
				p1(obj: true);
			}
		});
	}

	public void SwitchBigOrSmallHeart(bool p1)
	{
		m_switchBigSmallUIState.SetToUIStateExtra(p1 ? "Big" : "Small", p2: true);
	}

	public void ShowFadeOut()
	{
		m_alphaState.SetToUIStateExtra("FadeOut");
	}
}
