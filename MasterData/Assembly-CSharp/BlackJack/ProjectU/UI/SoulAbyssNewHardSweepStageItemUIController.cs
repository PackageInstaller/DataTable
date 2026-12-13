using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardSweepStageItemUIController : UIControllerBase
{
	private GameObjectPool<SoulAbyssNewHardSweepDamageRewardItemUIController> m_damageRewardItemPool = new GameObjectPool<SoulAbyssNewHardSweepDamageRewardItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_damageNum;

	[AutoBind("./LightImageBG", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_inheritTag;

	[AutoBind("./ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardDummyRoot;

	[AutoBind("./ItemScrollView/Viewport/Content/ItemDummy", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_rewardDummyProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_damageRewardItemPool.Setup(m_rewardDummyProto, m_rewardDummyRoot);
	}

	public void FillInfo(ConfigDataAbysslChallengeSweepInfo _1, bool _1, bool _1)
	{
		m_damageRewardItemPool.Deactive();
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024ebD();
		WeekDropInfo weekDropInfo = GameStaticVar.gamePlayer._0024IbD(_1, abyssChallengeRoundInfo.StartTime);
		if (weekDropInfo == null)
		{
			return;
		}
		m_damageNum.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(_1.StageDamage));
		CommonLogicUtil.ConvertDropIdToBagItemBase(weekDropInfo.DropId, out var _2);
		foreach (BagItem item in _2)
		{
			SoulAbyssNewHardSweepDamageRewardItemUIController soulAbyssNewHardSweepDamageRewardItemUIController = m_damageRewardItemPool.Allocate(out var _3);
			soulAbyssNewHardSweepDamageRewardItemUIController.CommonIconItemCtrl.SetItemInfo(item, item.m_count > 0);
			if (_3)
			{
				soulAbyssNewHardSweepDamageRewardItemUIController.CommonIconItemCtrl.RegisterDefaultItemClick();
			}
			m_mainState.SetToUIStateExtra(_1 ? "HighLight" : "Common", _1: false, _1: true, delegate
			{
				m_inheritTag.SetActiveSafely(_1);
			});
		}
	}
}
