using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleScoreRankRewardItemUIController : UIControllerBase
{
	private GameObjectPool<CommonItemIconUIController> m_rewardItemPool = new GameObjectPool<CommonItemIconUIController>();

	public GameObject m_itemObj;

	[AutoBind("./ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./LevelIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numState;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgStateCtrl;

	[AutoBind("./LevelIconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gradeImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_rewardItemRoot.transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.SetActiveSafely(p2: false);
		m_itemObj = gameObject;
	}

	public void Init()
	{
		m_rewardItemPool.Setup(m_itemObj, m_rewardItemRoot);
	}

	public void UpdateItem(GuildBattleGrade p1, int p2, List<ItemInfo> p3)
	{
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)p1);
		m_gradeImage.sprite = AssetUtility.GetSprite(configDataGuildBattleGradeInfo.ResPath);
		m_bgStateCtrl.SetToUIStateExtra((p2 % 2 == 0) ? "White" : "Normal");
		string p4 = "None";
		switch (p2)
		{
		case 0:
			p4 = "First";
			break;
		case 1:
			p4 = "Second";
			break;
		case 2:
			p4 = "Third";
			break;
		case 3:
			p4 = "Fourth";
			break;
		case 4:
			p4 = "Fifth";
			break;
		}
		m_numState.SetToUIStateExtra(p4);
		m_rewardItemPool.Deactive();
		foreach (ItemInfo item in p3)
		{
			CommonItemIconUIController commonItemIconUIController = m_rewardItemPool.Allocate(out var p5);
			commonItemIconUIController.SetItemInfo(item);
			if (p5)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}
}
