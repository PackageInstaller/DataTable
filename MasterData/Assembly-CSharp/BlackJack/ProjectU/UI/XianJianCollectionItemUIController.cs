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

	public void UpdateItem(ConfigDataCollectionInfo p1, bool p2)
	{
		CollectionId = p1.ID;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ItemId);
		bool flag = !PlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_CollectionItem, CollectionId);
		IsEmpty = !p2;
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		string p3;
		if (IsEmpty)
		{
			p3 = "Empty";
		}
		else
		{
			p3 = (flag ? "New" : "Normal");
		}
		m_stateCtrl.SetToUIStateExtra(p3, p2: false, p3: false);
		UpdateReward();
	}

	public void UpdateReward()
	{
		ConfigDataCollectionInfo configDataCollectionInfo = ConfigDataLoader.Instance.GetConfigDataCollectionInfo(CollectionId);
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataCollectionInfo.Reward);
		int p = 0;
		if (PlayerContext.GamePlayer._0024RhD(CollectionId, out p) && configDataDropGroupInfo != null)
		{
			ItemInfo itemInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(configDataDropGroupInfo.ConstantDropIds.get_Item(0)).DropRewards.get_Item(0);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			m_reward.SetActiveSafely(p2: true);
			m_rewardImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_rewardText.SetActiveSafely(p2: false);
		}
		else
		{
			m_reward.SetActiveSafely(p2: false);
		}
	}

	public void RegisterItemClickEvent(Action<UIControllerBase> p1)
	{
		EventOnClick += p1;
	}

	public void SetSelected(bool p1)
	{
		if (!IsEmpty)
		{
			m_selectedImage.SetActiveSafely(p1);
			if (p1)
			{
				PlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_CollectionItem, CollectionId);
				m_stateCtrl.SetToUIStateExtra("Normal", p2: false, p3: false);
			}
		}
	}

	private void OnClick(UIControllerBase p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(p1);
		}
	}
}
