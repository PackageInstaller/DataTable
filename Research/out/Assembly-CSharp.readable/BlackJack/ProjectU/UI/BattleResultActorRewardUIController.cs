using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultActorRewardUIController : ActorRewardBaseUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private FillAmountController m_expCtrl;

	[AutoBind("./HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_headIconImage;

	[AutoBind("./LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	protected override FillAmountController expCtrl => m_expCtrl;

	protected override void SetLevelText(int p1)
	{
		m_levelText.text = p1.ToString();
	}

	protected override void SetUIState(string p1, Action p2 = null)
	{
		if (p2 != null)
		{
			m_mainStateCtrl.SetToUIStateExtra(p1, p2: false, p3: true, (bool flag) =>
			{
				p2();
			});
		}
		else
		{
			m_mainStateCtrl.SetToUIStateExtra(p1);
		}
	}

	protected override void SetIconImage(int p1)
	{
		UIUtility.SetHeadIcon(m_headIconImage, p1);
	}
}
