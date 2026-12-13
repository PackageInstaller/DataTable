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

	public void UpdateView(ConfigDataPlayerCampLevelInfo _1)
	{
		string text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_CampDiaryTip5), _1.ID);
		m_rewardTitleText.text = text;
		List<BagItem> _2 = new List<BagItem>();
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.Reward, out _2);
		m_itemPool.Deactive();
		for (int i = 0; i < _2.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out var _);
			commonItemIconUIController.SetItemInfo(_2.get_Item(i));
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		int num = m_playerContext.GamePlayer._0024VgD();
		m_receivedState.SetToUIStateExtra((num > _1.ID) ? "Received" : "Normal");
	}

	protected override void OnBindFiledsCompleted()
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, m_itemGroup);
	}
}
