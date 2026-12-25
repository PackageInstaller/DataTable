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

	public void UpdateView(ConfigDataXiyouChooseEffectInfo p1, bool p2, int p3)
	{
		EffectInfo = p1;
		IsValid = p2;
		ErrorCode = p3;
		m_name.SetTextSafely(p1.Name);
		m_stateCtrl.SetToUIStateExtra(p2 ? "Normal" : "Grey", p2: false, p3: false);
		UpdateDesc();
	}

	public void SetSelected(bool p1, bool p2)
	{
		IsSelected = p1;
		m_selectStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Unselect", p2);
		UpdateDesc();
	}

	private void UpdateDesc()
	{
		m_desc.SetTextSafely(IsSelected ? EffectInfo.SelectDesc : EffectInfo.NormalDesc);
	}
}
