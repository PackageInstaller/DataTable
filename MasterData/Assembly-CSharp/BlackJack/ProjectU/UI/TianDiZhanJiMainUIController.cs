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

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(TianDiZhanJiUITask.UIType p1)
	{
		m_uiType = p1;
		RefreshTitle(p1);
		RefreshEnergy(p1);
	}

	private void RefreshTitle(TianDiZhanJiUITask.UIType p1)
	{
		switch (p1)
		{
		default:
			m_titleStateCtrl.SetToUIStateExtra("Yinianchengmo", p2: true, p3: false);
			break;
		case TianDiZhanJiUITask.UIType.Story:
			m_titleStateCtrl.SetToUIStateExtra("Plot", p2: true, p3: false);
			break;
		case TianDiZhanJiUITask.UIType.Challenge:
			m_titleStateCtrl.SetToUIStateExtra("Challenge", p2: true, p3: false);
			break;
		}
	}

	private void RefreshEnergy(TianDiZhanJiUITask.UIType p1)
	{
		m_energyGroup.SetActiveSafely(p1 != TianDiZhanJiUITask.UIType.Home);
	}
}
