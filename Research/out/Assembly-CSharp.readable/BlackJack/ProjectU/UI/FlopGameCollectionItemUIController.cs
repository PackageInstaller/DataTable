using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameCollectionItemUIController : UIControllerBase
{
	public Action<FlopGameCollectionItemUIController> EventOnItemClick;

	private static string s_titleNumFormat = "{0}<size=35>/{1}</size>";

	private FlopGameCollectionSeriesData m_seriesData;

	private FlopGameCollectionItemData m_itemData;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public LayoutElement m_layout;

	[AutoBind("./TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./TitleGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./TitleGroup/WinLevel1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_boxStateCtrl;

	[AutoBind("./TitleGroup/WinLevel1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_boxBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImg;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	public bool isTitle { get; private set; }

	public int id
	{
		get
		{
			if (isTitle)
			{
				if (m_seriesData == null)
				{
					return 0;
				}
				return m_seriesData.id;
			}
			if (m_itemData == null)
			{
				return 0;
			}
			return m_itemData.id;
		}
	}

	public int missionId
	{
		get
		{
			if (isTitle)
			{
				if (m_seriesData == null)
				{
					return 0;
				}
				return m_seriesData.missionId;
			}
			if (m_itemData == null)
			{
				return 0;
			}
			return m_itemData.missionId;
		}
	}

	public ConfigDataMissionInfo missionCfg
	{
		get
		{
			if (isTitle)
			{
				if (m_seriesData == null)
				{
					return null;
				}
				return m_seriesData.missionCfg;
			}
			if (m_itemData == null)
			{
				return null;
			}
			return m_itemData.missionCfg;
		}
	}

	public FlopGameRewardState rewardState
	{
		get
		{
			if (isTitle)
			{
				if (m_seriesData == null)
				{
					return FlopGameRewardState.CanNotGet;
				}
				return m_seriesData.rewardState;
			}
			if (m_itemData == null)
			{
				return FlopGameRewardState.CanNotGet;
			}
			return m_itemData.rewardState;
		}
	}

	public int rewardDropGroupId => missionCfg?.DropReward ?? 0;

	public FlopGameCollectionSeriesData seriesData => m_seriesData;

	public FlopGameCollectionItemData itemData => m_itemData;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemBtnClick);
		SetButtonClickListener("m_boxBtn", OnRewardBtnClick);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnItemClick = null;
		m_seriesData = null;
		m_itemData = null;
	}

	public void RefreshForTitle(FlopGameCollectionSeriesData p1)
	{
		isTitle = true;
		m_seriesData = p1;
		FlopGameRewardState flopGameRewardState = p1?.rewardState ?? FlopGameRewardState.CanNotGet;
		m_rootStateCtrl.SetToUIStateExtra("TitleGroup", p2: true, p3: false);
		m_redPointObj.SetActiveSafely(p2: false);
		switch (flopGameRewardState)
		{
		case FlopGameRewardState.CanGet:
			m_boxStateCtrl.SetToUIStateExtra("CanOpen", p2: true, p3: false);
			break;
		case FlopGameRewardState.HasGot:
			m_boxStateCtrl.SetToUIStateExtra("Open", p2: true, p3: false);
			break;
		default:
			m_boxStateCtrl.SetToUIStateExtra("Normal", p2: true, p3: false);
			break;
		}
		if (p1 != null)
		{
			m_titleTxt.text = p1.seriesName;
			transform.name = p1.id.ToString();
			int num = 0;
			for (int i = 0; i < p1.items.Count; i++)
			{
				if (p1.items.get_Item(i).isCollected)
				{
					num++;
				}
			}
			m_numTxt.text = string.Format(s_titleNumFormat, num, p1.items.Count);
		}
		else
		{
			m_titleTxt.text = string.Empty;
			m_numTxt.text = string.Format(s_titleNumFormat, 0, 0);
		}
	}

	public void RefreshForItem(FlopGameCollectionItemData p1)
	{
		isTitle = false;
		m_itemData = p1;
		FlopGameRewardState flopGameRewardState = p1?.rewardState ?? FlopGameRewardState.CanNotGet;
		m_redPointObj.SetActiveSafely(flopGameRewardState == FlopGameRewardState.CanGet);
		if (p1 != null)
		{
			transform.name = p1.id.ToString();
			m_itemImg.sprite = AssetUtility.GetSprite(p1.iconRes);
			m_rootStateCtrl.SetToUIStateExtra(p1.isCollected ? "Normal" : "Unknown", p2: true, p3: false);
		}
		else
		{
			m_itemImg.sprite = null;
			m_rootStateCtrl.SetToUIStateExtra("Unknown", p2: true, p3: false);
		}
	}

	private void OnItemBtnClick(UIControllerBase p1)
	{
		if (!isTitle && EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnRewardBtnClick(UIControllerBase p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}
}
