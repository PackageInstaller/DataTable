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

	public void UpdateView(DelegateDistrictInfo _1)
	{
		m_textLight.text = _1.configInfo.Name;
		m_textGrey.text = _1.configInfo.Name;
	}

	protected override void OnToggleViewChanged(bool _1)
	{
		SetState((!_1) ? EState.Off : EState.On);
	}

	public void SetState(EState _1, bool _1 = false, bool _1 = true, Action<bool> _1 = null)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1), _1, _1, _1);
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.On => "Light", 
			EState.Off => "Grey", 
			_ => string.Empty, 
		};
	}
}
