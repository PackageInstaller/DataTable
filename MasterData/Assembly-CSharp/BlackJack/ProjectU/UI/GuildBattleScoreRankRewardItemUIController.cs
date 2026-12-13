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
		gameObject.SetActiveSafely(_1: false);
		m_itemObj = gameObject;
	}

	public void Init()
	{
		m_rewardItemPool.Setup(m_itemObj, m_rewardItemRoot);
	}

	public void UpdateItem(GuildBattleGrade _1, int _1, List<ItemInfo> _1)
	{
		ConfigDataGuildBattleGradeInfo configDataGuildBattleGradeInfo = ConfigDataLoader.Instance.GetConfigDataGuildBattleGradeInfo((int)_1);
		m_gradeImage.sprite = AssetUtility.GetSprite(configDataGuildBattleGradeInfo.ResPath);
		m_bgStateCtrl.SetToUIStateExtra((_1 % 2 == 0) ? "White" : "Normal");
		string text = "None";
		switch (_1)
		{
		case 0:
			text = "First";
			break;
		case 1:
			text = "Second";
			break;
		case 2:
			text = "Third";
			break;
		case 3:
			text = "Fourth";
			break;
		case 4:
			text = "Fifth";
			break;
		}
		m_numState.SetToUIStateExtra(text);
		m_rewardItemPool.Deactive();
		foreach (ItemInfo item in _1)
		{
			CommonItemIconUIController commonItemIconUIController = m_rewardItemPool.Allocate(out var _2);
			commonItemIconUIController.SetItemInfo(item);
			if (_2)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}
}
