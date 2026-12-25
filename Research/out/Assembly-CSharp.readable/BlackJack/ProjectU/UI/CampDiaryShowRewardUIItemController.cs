using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampDiaryShowRewardUIItemController : UIControllerBase
{
	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./RewardTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardTitleText;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./ReceivedState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_receivedState;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void UpdateView(ConfigDataPlayerCampLevelInfo p1)
	{
		string text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CampDiaryTip5), p1.ID);
		m_rewardTitleText.text = text;
		List<BagItem> p2 = new List<BagItem>();
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.Reward, out p2);
		m_itemPool.Deactive();
		for (int i = 0; i < p2.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out var _);
			commonItemIconUIController.SetItemInfo(p2.get_Item(i));
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		int num = m_playerContext.GamePlayer._0024wmD();
		m_receivedState.SetToUIStateExtra((num > p1.ID) ? "Received" : "Normal");
	}

	protected override void OnBindFiledsCompleted()
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, m_itemGroup);
	}
}
