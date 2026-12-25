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
		m_mainUIState.SetActiveSafely(p2: false);
		m_id = -1L;
	}

	public void ShowBossSkillWarningTip(long p1, string p2)
	{
		m_id = p1;
		m_mainUIState.SetToUIStateExtra("Show");
		m_tipText.text = p2;
	}

	public void HideBossSkillWarningTip(long p1, bool p2 = false)
	{
		if (p2 || p1 == m_id)
		{
			m_id = -1L;
			m_mainUIState.SetToUIStateExtra("Close");
			m_mainUIState.SetActiveSafely(p2: false);
		}
	}
}
