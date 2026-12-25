using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePracticeMapDetailsUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_okBtn;

	[AutoBind("./Detail/RejectButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/BattleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_mapNameTxt;

	[AutoBind("./Detail/BattleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descTxt;

	[AutoBind("./Detail/BattleGroup/BattlefieldImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImg;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(BattleType p1, int p2)
	{
		PracticeMapUIData practiceMapInfo = BattlePracticeSelectMapUITask.GetPracticeMapInfo(p1, p2);
		if (practiceMapInfo != null)
		{
			m_mapNameTxt.text = practiceMapInfo.name;
			m_descTxt.text = practiceMapInfo.desc;
			m_mapImg.sprite = AssetUtility.GetSprite(practiceMapInfo.minMap);
		}
	}
}
