using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildManifestoUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_guildManifestoTxt;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgCloseBtn;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bgCloseBtn.OnClick.AddListener(Close);
		m_closeBtn.OnClick.AddListener(Close);
	}

	public void ShowStateCtrl(string _1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		m_guildManifestoTxt.text = _1;
	}

	public void Close()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}
}
