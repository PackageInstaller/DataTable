using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectStrategyUIController : UIControllerBase
{
	public Action ActionOnStrategyBtnClick;

	[AutoBind("./StrategyTag", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_strategyTag;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainTip;

	[AutoBind("./JiaChengGroup/TextScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_strategyText;

	[AutoBind("./JiaChengGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_strategyState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_explainTip.AddClickListener(OnExplainBtnDown);
	}

	public void SetStrategyInfo(string _1, string _1, bool _1)
	{
		m_strategyTag.SetTextSafely(_1);
		m_strategyText.SetTextSafely(_1);
		m_explainTip.SetActiveSafely(_1);
		m_strategyState.SetToUIStateExtra(string.IsNullOrEmpty(_1) ? "Empty" : "Common");
	}

	private void OnExplainBtnDown()
	{
		if (ActionOnStrategyBtnClick != null)
		{
			ActionOnStrategyBtnClick();
		}
	}
}
