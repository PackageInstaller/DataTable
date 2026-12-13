using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameRankRewardUICtrl : UIControllerBase
{
	private List<ConfigDataBotGameRankRewardInfo> m_rewardInfos;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackBGButton;

	[AutoBind("./Detail/Panels/KnockOut/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Detail/Panels/KnockOut/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private EasyObjectPool m_pool;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_pool.CreatePools();
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		BotGameGSEntryInfo entryInfo = GameStaticVar.gamePlayer._0024wfD();
		if (entryInfo == null)
		{
			return;
		}
		List<KeyValuePair<int, ConfigDataBotGameRankRewardInfo>> list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataBotGameRankRewardInfo()
			where keyValuePair.Value.GroupID == entryInfo.Conf.BotDistributeGroupId
			orderby keyValuePair.Key
			select keyValuePair).ToList();
		if (m_rewardInfos == null)
		{
			m_rewardInfos = new List<ConfigDataBotGameRankRewardInfo>(list.Count);
		}
		m_rewardInfos.Clear();
		foreach (KeyValuePair<int, ConfigDataBotGameRankRewardInfo> item in list)
		{
			m_rewardInfos.Add(item.Value);
		}
		m_scrollView.totalCount = m_rewardInfos.Count;
		m_scrollView.RefillCells();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		BotGameRankRewardItemUICtrl botGameRankRewardItemUICtrl = GameObjectUtility.AddControllerToGameObject<BotGameRankRewardItemUICtrl>(_1);
		botGameRankRewardItemUICtrl.Init();
		botGameRankRewardItemUICtrl.RegisterItemNeedFillEvent(OnItemNeedFill);
	}

	private void OnItemNeedFill(UIControllerBase _1)
	{
		BotGameRankRewardItemUICtrl botGameRankRewardItemUICtrl = _1 as BotGameRankRewardItemUICtrl;
		if (!(botGameRankRewardItemUICtrl == null))
		{
			ScrollItemBaseUIController component = botGameRankRewardItemUICtrl.GetComponent<ScrollItemBaseUIController>();
			if (!(component == null))
			{
				int itemIndex = component.ItemIndex;
				ConfigDataBotGameRankRewardInfo configDataBotGameRankRewardInfo = m_rewardInfos.get_Item(itemIndex);
				botGameRankRewardItemUICtrl.UpdateView(itemIndex, configDataBotGameRankRewardInfo);
			}
		}
	}
}
