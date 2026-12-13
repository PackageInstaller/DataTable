using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XianJianCollectionItemUIController : UIControllerBase
{
	private const string m_normalState = "Normal";

	private const string m_emptyState = "Empty";

	private const string m_newState = "New";

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectedImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Reward/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardImage;

	[AutoBind("./Reward/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardText;

	[AutoBind("./Reward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reward;

	public bool IsEmpty { get; set; }

	public int CollectionId { get; set; }

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	private event Action<UIControllerBase> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_button", OnClick);
	}

	public void UpdateItem(ConfigDataCollectionInfo _1, bool _1)
	{
		CollectionId = _1.ID;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		bool flag = !PlayerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_CollectionItem, CollectionId);
		IsEmpty = !_1;
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		string text;
		if (IsEmpty)
		{
			text = "Empty";
		}
		else
		{
			text = (flag ? "New" : "Normal");
		}
		m_stateCtrl.SetToUIStateExtra(text, false, false);
		UpdateReward();
	}

	public void UpdateReward()
	{
		ConfigDataCollectionInfo configDataCollectionInfo = ConfigDataLoader.Instance.GetConfigDataCollectionInfo(CollectionId);
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataCollectionInfo.Reward);
		int  = 0;
		if (PlayerContext.GamePlayer._0024rbD(CollectionId, out ) && configDataDropGroupInfo != null)
		{
			ItemInfo itemInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0)).DropRewards.get_Item(0);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			m_reward.SetActiveSafely(_1: true);
			m_rewardImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_rewardText.SetActiveSafely(_1: false);
		}
		else
		{
			m_reward.SetActiveSafely(_1: false);
		}
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> _1)
	{
		EventOnClick += _1;
	}

	public void SetSelected(bool _1)
	{
		if (!IsEmpty)
		{
			m_selectedImage.SetActiveSafely(_1);
			if (_1)
			{
				PlayerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_CollectionItem, CollectionId);
				m_stateCtrl.SetToUIStateExtra("Normal", false, false);
			}
		}
	}

	private void OnClick(UIControllerBase _1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(_1);
		}
	}
}
