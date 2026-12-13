using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouChooseEventChooseItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./MaterialChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./DescriptionPanel/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./TopGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./DescriptionPanel/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	public ConfigDataXiyouChooseEffectInfo EffectInfo { get; private set; }

	public bool IsSelected { get; private set; }

	public bool IsValid { get; private set; }

	public int ErrorCode { get; private set; }

	public void UpdateView(ConfigDataXiyouChooseEffectInfo _1, bool _1, int _1)
	{
		EffectInfo = _1;
		IsValid = _1;
		ErrorCode = _1;
		m_name.SetTextSafely(_1.Name);
		m_stateCtrl.SetToUIStateExtra(_1 ? "Normal" : "Grey", false, false);
		UpdateDesc();
	}

	public void SetSelected(bool _1, bool _1)
	{
		IsSelected = _1;
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselect", _1);
		UpdateDesc();
	}

	private void UpdateDesc()
	{
		m_desc.SetTextSafely(IsSelected ? EffectInfo.SelectDesc : EffectInfo.NormalDesc);
	}
}
