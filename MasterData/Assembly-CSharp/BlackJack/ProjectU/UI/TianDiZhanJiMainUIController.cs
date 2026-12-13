using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiMainUIController : UIControllerBase
{
	private TianDiZhanJiUITask.UIType m_uiType;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root/Main/TopGroup/TopTitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	[AutoBind("./Root/Main/TopGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_topCanvasGroup;

	[AutoBind("./Root/Main/TopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnBtn;

	[AutoBind("./Root/Main/TopGroup/InfoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./Root/Main/TopGroup/Energy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_energyGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
	}

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(TianDiZhanJiUITask.UIType _1)
	{
		m_uiType = _1;
		RefreshTitle(_1);
		RefreshEnergy(_1);
	}

	private void RefreshTitle(TianDiZhanJiUITask.UIType _1)
	{
		switch (_1)
		{
		default:
			m_titleStateCtrl.SetToUIStateExtra("Yinianchengmo", true, false);
			break;
		case TianDiZhanJiUITask.UIType.Story:
			m_titleStateCtrl.SetToUIStateExtra("Plot", true, false);
			break;
		case TianDiZhanJiUITask.UIType.Challenge:
			m_titleStateCtrl.SetToUIStateExtra("Challenge", true, false);
			break;
		}
	}

	private void RefreshEnergy(TianDiZhanJiUITask.UIType _1)
	{
		m_energyGroup.SetActiveSafely(_1 != TianDiZhanJiUITask.UIType.Home);
	}
}
