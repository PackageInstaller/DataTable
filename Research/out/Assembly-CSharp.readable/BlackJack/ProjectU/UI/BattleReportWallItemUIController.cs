using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallItemUIController : UIControllerBase
{
	private BattleReportWallShowInfo m_reportInfo;

	public List<BattleReportWallHeroIconUIController> m_leftHeroList = new List<BattleReportWallHeroIconUIController>();

	public List<BattleReportWallHeroIconUIController> m_rightHeroList = new List<BattleReportWallHeroIconUIController>();

	public GameObjectPool<BattleReportWallTagItemUIController> m_tagItemPool = new GameObjectPool<BattleReportWallTagItemUIController>();

	[AutoBind("./ReplayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playBackButton;

	[AutoBind("./TextGroup/NameText ", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftName;

	[AutoBind("./PlayerGroup1/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_leftHeroRoot;

	[AutoBind("./TextGroup/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rightName;

	[AutoBind("./PlayerGroup2/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightHeroRoot;

	[AutoBind("./HeroItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconObj;

	[AutoBind("./TagGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tagRoot;

	[AutoBind("./TagGroup/2WordTagItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tagItem;

	[AutoBind("./TextGroup/TimeText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dateText;

	[AutoBind("./TextGroup/TimeText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./SelfState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_winnerStateCtrl;

	[AutoBind("./EnemyState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_loserStateCtrl;

	[AutoBind("./ReplayButton/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_viewText;

	[AutoBind("./LikeButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_likeText;

	[AutoBind("./LikeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_likeButton;

	[AutoBind("./LikeButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_likeButtonStateCtrl;

	public event Action<BattleReportWallShowInfo> EventOnPlayBackButtonClick;

	public event Action<BattleReportWallShowInfo> EventOnLikeButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_winnerStateCtrl.SetToUIStateExtra("Win");
		m_loserStateCtrl.SetToUIStateExtra("Lose");
		GameObjectUtility.AddControllerToGameObject<BattleReportWallHeroIconUIController>(m_heroIconObj);
		m_heroIconObj.SetActiveSafely(p2: false);
		foreach (GameObject child in m_leftHeroRoot.GetChildren())
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_heroIconObj, child.transform);
			InitHeroIcon(gameObject);
			m_leftHeroList.Add(gameObject.GetComponent<BattleReportWallHeroIconUIController>());
		}
		foreach (GameObject child2 in m_rightHeroRoot.GetChildren())
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(m_heroIconObj, child2.transform);
			InitHeroIcon(gameObject2);
			m_rightHeroList.Add(gameObject2.GetComponent<BattleReportWallHeroIconUIController>());
		}
	}

	private void InitHeroIcon(GameObject p1)
	{
		RectTransform component = m_leftHeroRoot.GetComponent<RectTransform>();
		RectTransform component2 = p1.GetComponent<RectTransform>();
		float num = 1f / component.localScale.x;
		component2.localPosition = Vector3.zero;
		component2.localScale = new Vector3(num, num, num);
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, p2: false);
		EventOnPlayBackButtonClick = null;
		m_playBackButton.AddClickListener(OnPlayBackButtonClick);
		m_likeButton.AddClickListener(OnLikeButtonClick);
		GameObjectUtility.AddControllerToGameObject<BattleReportWallTagItemUIController>(m_tagItem);
		m_tagItemPool.Setup(m_tagItem, m_tagRoot);
		m_tagItem.SetActiveSafely(p2: false);
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public int GetIndex()
	{
		if (m_scrollItemCtrl != null)
		{
			return m_scrollItemCtrl.ItemIndex;
		}
		return 0;
	}

	public void UpdateItem(BattleReportWallShowInfo p1)
	{
		m_reportInfo = p1;
		string p2 = string.Empty;
		string p3 = string.Empty;
		BattleReportWallUtil.GetPlayerName(p1.InstanceId, ref p2, ref p3);
		m_leftName.text = p2;
		m_rightName.text = p3;
		for (int i = 0; i < p1.WinCharIds.Count; i++)
		{
			if (i < p1.WinCharIds.Count)
			{
				m_leftHeroList.get_Item(i).UpdateHeroIcon(p1.WinCharIds.get_Item(i));
			}
			else
			{
				m_leftHeroList.get_Item(i).UpdateEmptyIcon();
			}
		}
		for (int j = 0; j < m_rightHeroList.Count; j++)
		{
			if (j < p1.LoseCharIds.Count)
			{
				m_rightHeroList.get_Item(j).UpdateHeroIcon(p1.LoseCharIds.get_Item(j));
			}
			else
			{
				m_rightHeroList.get_Item(j).UpdateEmptyIcon();
			}
		}
		m_tagItemPool.Deactive();
		int num = 0;
		foreach (ConfigDataBattleReportWallAdvancedRule item in GetAdvanceRuleListWithOrder(p1.Tags))
		{
			if (num < ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallTagCount))
			{
				m_tagItemPool.Allocate().UpdateTag(item.NameStrKey);
				num++;
			}
		}
		DateTime dateTime = new DateTime(p1.CreatedTime);
		m_dateText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XYFormat_X_Month_Y_Day), dateTime.Month, dateTime.Day);
		m_timeText.text = $"/{dateTime.Hour:D2}:{dateTime.Minute:D2}";
		int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallMaxLikeCount);
		int num3 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_BattleReportWallMaxViewCount);
		m_likeText.text = ((p1.LikeCount <= num2) ? p1.LikeCount.ToString() : $"{num2}+");
		m_likeButtonStateCtrl.SetToUIStateExtra((!p1.IsLike) ? "Active" : "Inactive");
		m_viewText.text = ((p1.WatchCount <= num2) ? p1.WatchCount.ToString() : $"{num3}+");
	}

	private List<ConfigDataBattleReportWallAdvancedRule> GetAdvanceRuleListWithOrder(List<int> p1)
	{
		List<ConfigDataBattleReportWallAdvancedRule> list = new List<ConfigDataBattleReportWallAdvancedRule>();
		foreach (int item in p1)
		{
			ConfigDataBattleReportWallAdvancedRule configDataBattleReportWallAdvancedRule = ConfigDataLoader.Instance.GetConfigDataBattleReportWallAdvancedRule(item);
			list.Add(configDataBattleReportWallAdvancedRule);
		}
		list.Sort((ConfigDataBattleReportWallAdvancedRule configDataBattleReportWallAdvancedRule2, ConfigDataBattleReportWallAdvancedRule configDataBattleReportWallAdvancedRule3) => configDataBattleReportWallAdvancedRule2.SortWeight - configDataBattleReportWallAdvancedRule3.SortWeight);
		return list;
	}

	private void OnPlayBackButtonClick()
	{
		if (EventOnPlayBackButtonClick != null)
		{
			EventOnPlayBackButtonClick(m_reportInfo);
		}
	}

	private void OnLikeButtonClick()
	{
		if (EventOnLikeButtonClick != null)
		{
			EventOnLikeButtonClick(m_reportInfo);
		}
	}
}
