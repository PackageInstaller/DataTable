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

	public void FillInfo(ConfigDataAbysslChallengeSweepInfo p1, bool p2, bool p3)
	{
		m_damageRewardItemPool.Deactive();
		AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
		WeekDropInfo weekDropInfo = GameStaticVar.gamePlayer._0024jhD(p1, abyssChallengeRoundInfo.StartTime);
		if (weekDropInfo == null)
		{
			return;
		}
		m_damageNum.SetTextSafely(SoulAbyssUtility.GetFormatDamageNum(p1.StageDamage));
		CommonLogicUtil.ConvertDropIdToBagItemBase(weekDropInfo.DropId, out var p4);
		foreach (BagItem item in p4)
		{
			SoulAbyssNewHardSweepDamageRewardItemUIController soulAbyssNewHardSweepDamageRewardItemUIController = m_damageRewardItemPool.Allocate(out var p5);
			soulAbyssNewHardSweepDamageRewardItemUIController.CommonIconItemCtrl.SetItemInfo(item, item.m_count > 0);
			if (p5)
			{
				soulAbyssNewHardSweepDamageRewardItemUIController.CommonIconItemCtrl.RegisterDefaultItemClick();
			}
			m_mainState.SetToUIStateExtra(p2 ? "HighLight" : "Common", p2: false, p3: true, (bool flag) =>
			{
				m_inheritTag.SetActiveSafely(p3);
			});
		}
	}
}
