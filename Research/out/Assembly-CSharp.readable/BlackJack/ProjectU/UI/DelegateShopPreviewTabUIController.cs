using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateShopPreviewTabUIController : ToggleUIController
{
	public enum EState
	{
		On,
		Off
	}

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_btn;

	[AutoBind("./TextLight", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_textLight;

	[AutoBind("./TextGrey", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_textGrey;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClicked);
	}

	public void UpdateView(DelegateDistrictInfo p1)
	{
		m_textLight.text = p1.configInfo.Name;
		m_textGrey.text = p1.configInfo.Name;
	}

	protected override void OnToggleViewChanged(bool p1)
	{
		SetState((!p1) ? EState.Off : EState.On);
	}

	public void SetState(EState p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1), p2, p3, p4);
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.On => "Light", 
			EState.Off => "Grey", 
			_ => string.Empty, 
		};
	}
}
