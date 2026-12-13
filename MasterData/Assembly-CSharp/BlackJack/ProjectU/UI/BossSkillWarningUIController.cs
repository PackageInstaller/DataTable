using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BossSkillWarningUIController : UIControllerBase
{
	public long m_id;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./NoticGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tipText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState.SetActiveSafely(_1: false);
		m_id = -1L;
	}

	public void ShowBossSkillWarningTip(long _1, string _1)
	{
		m_id = _1;
		m_mainUIState.SetToUIStateExtra("Show");
		m_tipText.text = _1;
	}

	public void HideBossSkillWarningTip(long _1, bool _1 = false)
	{
		if (_1 || _1 == m_id)
		{
			m_id = -1L;
			m_mainUIState.SetToUIStateExtra("Close");
			m_mainUIState.SetActiveSafely(_1: false);
		}
	}
}
