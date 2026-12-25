using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleGradeTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cancelBtn.OnClick.AddListener(OnCancelBtnClick);
	}

	public void Show()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
	}

	private void OnCancelBtnClick()
	{
		m_stateCtrl.SetToUIStateExtra("Close");
	}
}
