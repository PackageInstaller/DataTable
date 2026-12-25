using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultBuddhaUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BeforeLevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_preText;

	[AutoBind("./NowLevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_curText;

	private bool m_canStart;

	public override bool canStart => m_canStart;

	protected override void OnStartProcess()
	{
		End();
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_canStart = true;
		m_preText.text = p1.preBuddhaLevel.ToString();
		m_curText.text = p1.curBuddhaLevel.ToString();
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}
}
