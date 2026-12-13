using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class DestinyUIMainPanelSignFilterController : UIControllerBase
{
	[AutoBind("./FireButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fireBtn;

	[AutoBind("./IceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_iceBtn;

	[AutoBind("./ElectricButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_electricBtn;

	[AutoBind("./LightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_lightBtn;

	[AutoBind("./DarkButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_darkBtn;

	[AutoBind("./ShadowButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shadowBtn;

	[AutoBind("./GodButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_godBtn;

	[AutoBind("./DemonButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_demonBtn;

	[AutoBind("./AllButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_allBtn;

	[AutoBind("./FireButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fireState;

	[AutoBind("./IceButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_iceState;

	[AutoBind("./ElectricButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_electricState;

	[AutoBind("./LightButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lightState;

	[AutoBind("./DarkButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_darkState;

	[AutoBind("./ShadowButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shadowState;

	[AutoBind("./GodButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_godState;

	[AutoBind("./DemonButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_demonState;

	[AutoBind("./AllButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_allState;

	public event Action<ActorSign> OnSignClickCallBack;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_fireBtn.onClick.AddListener(() =>
		{
			OnSignBtnClick(ActorSign.ActorSign_Fire);
		});
		m_iceBtn.onClick.AddListener(() =>
		{
			OnSignBtnClick(ActorSign.ActorSign_Ice);
		});
		m_electricBtn.onClick.AddListener(() =>
		{
			OnSignBtnClick(ActorSign.ActorSign_Electricity);
		});
		m_lightBtn.onClick.AddListener(() =>
		{
			OnSignBtnClick(ActorSign.ActorSign_Light);
		});
		m_darkBtn.onClick.AddListener(() =>
		{
			OnSignBtnClick(ActorSign.ActorSign_Dusk);
		});
		m_shadowBtn.onClick.AddListener(() =>
		{
			OnSignBtnClick(ActorSign.ActorSign_Shadow);
		});
		m_godBtn.onClick.AddListener(() =>
		{
			OnSignBtnClick(ActorSign.ActorSign_God);
		});
		m_demonBtn.onClick.AddListener(() =>
		{
			OnSignBtnClick(ActorSign.ActorSign_Demon);
		});
		m_allBtn.onClick.AddListener(() =>
		{
			OnSignBtnClick(ActorSign.ActorSign_Unknow);
		});
		m_allState.SetToUIStateExtra("Normal");
		m_fireState.SetToUIStateExtra("Normal");
		m_iceState.SetToUIStateExtra("Normal");
		m_electricState.SetToUIStateExtra("Normal");
		m_lightState.SetToUIStateExtra("Normal");
		m_darkState.SetToUIStateExtra("Normal");
		m_shadowState.SetToUIStateExtra("Normal");
		m_godState.SetToUIStateExtra("Normal");
		m_demonState.SetToUIStateExtra("Normal");
	}

	public void ChangeStateToSign(ActorSign _1, bool _1)
	{
		m_allState.SetToUIStateExtra((_1 == ActorSign.ActorSign_Unknow) ? "Select" : "Normal", _1);
		m_fireState.SetToUIStateExtra((_1 == ActorSign.ActorSign_Fire) ? "Select" : "Normal", _1);
		m_iceState.SetToUIStateExtra((_1 == ActorSign.ActorSign_Ice) ? "Select" : "Normal", _1);
		m_electricState.SetToUIStateExtra((_1 == ActorSign.ActorSign_Electricity) ? "Select" : "Normal", _1);
		m_lightState.SetToUIStateExtra((_1 == ActorSign.ActorSign_Light) ? "Select" : "Normal", _1);
		m_darkState.SetToUIStateExtra((_1 == ActorSign.ActorSign_Dusk) ? "Select" : "Normal", _1);
		m_shadowState.SetToUIStateExtra((_1 == ActorSign.ActorSign_Shadow) ? "Select" : "Normal", _1);
		m_godState.SetToUIStateExtra((_1 == ActorSign.ActorSign_God) ? "Select" : "Normal", _1);
		m_demonState.SetToUIStateExtra((_1 == ActorSign.ActorSign_Demon) ? "Select" : "Normal", _1);
	}

	private void OnSignBtnClick(ActorSign _1)
	{
		if (OnSignClickCallBack != null)
		{
			OnSignClickCallBack(_1);
		}
	}
}
