using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameFaBaoEffItemCtrl : UIControllerBase
{
	public ConfigDataTearlessGateFacultyEffectInfo m_effectInfo;

	private bool m_isActive;

	[AutoBind("./LeftGroup/InactivateImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_inactivateImage;

	[AutoBind("./LeftGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./ContentText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_contentText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public void ShowItem(ConfigDataTearlessGateFacultyEffectInfo _1, bool _1)
	{
		m_effectInfo = _1;
		m_isActive = _1;
		ShowInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowInternal()
	{
		m_stateCtrl.SetToUIStateExtra(m_isActive ? "Normal" : "Grey");
		m_image.sprite = AssetUtility.GetSprite(m_effectInfo.Icon);
		m_image.SetNativeSize();
		m_titleText.text = m_effectInfo.Name;
		m_contentText.text = m_effectInfo.Desc;
	}
}
