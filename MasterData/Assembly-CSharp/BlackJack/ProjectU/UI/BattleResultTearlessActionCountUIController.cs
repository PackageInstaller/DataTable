using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultTearlessActionCountUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./LevelTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_countText;

	private bool m_canStart;

	public override bool canStart => m_canStart;

	protected override void OnStartProcess()
	{
		End();
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_canStart = true;
		m_countText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MoziEndTurn), GetTurnCount());
	}

	private int GetTurnCount()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024gCd();
				if (battleResultStatInfo != null)
				{
					return battleResultStatInfo.m_battleTurnCount;
				}
			}
		}
		return 0;
	}
}
