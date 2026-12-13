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

	protected override void SetLevelText(int _1)
	{
		m_levelText.text = _1.ToString();
	}

	protected override void SetUIState(string _1, Action _1 = null)
	{
		if (_1 != null)
		{
			m_mainStateCtrl.SetToUIStateExtra(_1, _1: false, _1: true, delegate
			{
				_1();
			});
		}
		else
		{
			m_mainStateCtrl.SetToUIStateExtra(_1);
		}
	}

	protected override void SetIconImage(int _1)
	{
		UIUtility.SetHeadIcon(m_headIconImage, _1);
	}
}
