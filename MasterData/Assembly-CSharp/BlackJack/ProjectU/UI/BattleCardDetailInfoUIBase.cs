using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public abstract class BattleCardDetailInfoUIBase : UIControllerBase
{
	public CloseSelfUIWhenClickOut m_closeSelfUIWhenClickOut;

	public BattleCardInstanceInfo m_cardInstanceInfo;

	public bool m_selfIsRight;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./MainRoot/Background/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./MainRoot", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftRightUiState;

	[AutoBind("./MainRoot/TopActorInfo/NameRoot/Name", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./MainRoot/TopActorInfo/CostGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_manaCostText;

	[AutoBind("./MainRoot/TopActorInfo/ActorIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_cardIcon;

	[AutoBind("./MainRoot/TopActorInfo/TypeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_teamTypeUIState;

	public event Action<BattleCardDetailInfoUIBase> EventOnCardDetailUIClose;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeSelfUIWhenClickOut = gameObject.AddComponent<CloseSelfUIWhenClickOut>();
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_bGImage.gameObject);
		m_closeSelfUIWhenClickOut.EventOnCloseUI += () =>
		{
			if (EventOnCardDetailUIClose != null)
			{
				EventOnCardDetailUIClose(this);
			}
		};
	}

	public virtual UIProcess ShowMainUI(bool p1)
	{
		if (p1)
		{
			m_closeSelfUIWhenClickOut.OpenUI();
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public virtual void RefreshUI(BattleCardInstanceInfo p1, bool p2)
	{
		m_selfIsRight = p2;
		m_cardInstanceInfo = p1;
		m_leftRightUiState.SetToUIStateExtra(p2 ? "Right" : "Left", p2: true);
		m_nameText.text = p1.CardName;
		m_manaCostText.text = p1.CurrentCostMana.ToString();
		m_cardIcon.sprite = p1.CardCircleIcon;
		ControllerId activeHandCardControllerId = Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId;
		m_teamTypeUIState.SetToUIStateExtra((p1.ControllerId == activeHandCardControllerId) ? "We" : "Enemy", p2: true);
	}
}
