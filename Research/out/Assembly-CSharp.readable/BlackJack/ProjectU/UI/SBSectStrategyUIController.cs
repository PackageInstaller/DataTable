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

	public void SetStrategyInfo(string p1, string p2, bool p3)
	{
		m_strategyTag.SetTextSafely(p1);
		m_strategyText.SetTextSafely(p2);
		m_explainTip.SetActiveSafely(p3);
		m_strategyState.SetToUIStateExtra(string.IsNullOrEmpty(p2) ? "Empty" : "Common");
	}

	private void OnExplainBtnDown()
	{
		if (ActionOnStrategyBtnClick != null)
		{
			ActionOnStrategyBtnClick();
		}
	}
}
