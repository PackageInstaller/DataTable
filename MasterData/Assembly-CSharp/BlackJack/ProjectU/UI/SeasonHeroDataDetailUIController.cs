using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasonHeroDataDetailUIController : UIControllerBase
{
	private CharacterListItemUIController m_heroItemCtrl;

	private GameObjectPool<SeasonDataMissionItemUIController> m_missionItemPool = new GameObjectPool<SeasonDataMissionItemUIController>();

	private GameObjectPool<SeasonDataHistorySimpleUIController> m_historyItemPool = new GameObjectPool<SeasonDataHistorySimpleUIController>();

	private List<SeasonDataEliteItemUIController> m_eliteCtrls = new List<SeasonDataEliteItemUIController>();

	private int m_charId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBG;

	[AutoBind("./Detail/DateGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy;

	[AutoBind("./Detail/DateGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonTitle;

	[AutoBind("./Detail/DateGroup/TextGroup/TitText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title1;

	[AutoBind("./Detail/DateGroup/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_value1;

	[AutoBind("./Detail/DateGroup/TextGroup/TitText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title2;

	[AutoBind("./Detail/DateGroup/TextGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_value2;

	[AutoBind("./Detail/DateGroup/TextGroup/TitText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title3;

	[AutoBind("./Detail/DateGroup/TextGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_value3;

	[AutoBind("./Detail/DateGroup/TextGroup/TitText4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title4;

	[AutoBind("./Detail/DateGroup/TextGroup/Text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_value4;

	[AutoBind("./Detail/DateGroup/TextGroup/TitText5", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title5;

	[AutoBind("./Detail/DateGroup/TextGroup/Text5", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_value5;

	[AutoBind("./Detail/DateGroup/TextGroup/TitText6", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title6;

	[AutoBind("./Detail/DateGroup/TextGroup/Text6", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_value6;

	[AutoBind("./Detail/Decorate/ItemAccumulate/ImageIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_decorateImg;

	[AutoBind("./Detail/Decorate/ItemAccumulate/WinPointGroup/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./Detail/Decorate/ItemAccumulate/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_decorateItem1;

	[AutoBind("./Detail/Decorate/ItemAccumulate/ItemGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_decorateItem2;

	[AutoBind("./Detail/Decorate/ItemAccumulate/ItemGroup/Item3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_decorateItem3;

	[AutoBind("./Detail/Decorate/ScrollView/Viewport/Content/ProgressItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_missionItemProto;

	[AutoBind("./Detail/Decorate/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemRoot;

	[AutoBind("./Detail/History", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_historyState;

	[AutoBind("./Detail/History/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_historyItemProto;

	[AutoBind("./Detail/History/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_historyItemRoot;

	public Action ActionOnCloseBtnClick { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
		m_closeBG.AddClickListener(() =>
		{
			ActionOnCloseBtnClick?.Invoke();
		});
		m_heroItemCtrl = PeakArenaSeasonDataUtils.CreateCharacterListItemCtrl(m_heroItemDummy);
		m_missionItemPool.Setup(m_missionItemProto, m_missionItemRoot);
		m_historyItemPool.Setup(m_historyItemProto, m_historyItemRoot);
		m_eliteCtrls.Add(m_decorateItem1.AddPrefabController<SeasonDataEliteItemUIController>());
		m_eliteCtrls.Add(m_decorateItem2.AddPrefabController<SeasonDataEliteItemUIController>());
		m_eliteCtrls.Add(m_decorateItem3.AddPrefabController<SeasonDataEliteItemUIController>());
	}

	public void ShowUI(int _1, int _1)
	{
		m_mainState.SetToUIStateExtra("Show");
		m_charId = _1;
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(_1);
		string text = ((_1 > 0) ? string.Format(StringTableId.StringTableId_PeakArenaSeasonNumber.GetString(), UIUtility.GetChineseNumbers(configDataPeakArenaSeasonInfo.PlayOffSeasonNum)) : StringTableId.StringTableId_PeakArenaHistorySeason.GetString());
		m_seasonTitle.SetTextSafely(text);
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			staticActor = PeakArenaSeasonDataUtils.GetPeakArenaPublicBoxStaticActorWithPast(_1) as StaticActor;
		}
		m_heroItemCtrl.Initialize(new CharacterShowInfo(staticActor as StaticActor), -1, CharacterListItemUIController.CharacterListItemType.PVPSeasonData);
		m_heroItemCtrl.SetSelect(_1: true);
		FillStaticsInfos(_1, _1);
		FillMissionInfos(_1);
		FillHistoryInfos(_1);
	}

	private void FillStaticsInfos(int _1, int _1)
	{
		PeakArenaCharCategoryType peakArenaCharCategory = ConfigDataLoader.Instance.GetPeakArenaCharCategory(_1);
		switch (peakArenaCharCategory)
		{
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar:
			m_title4.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_AttackDamageMax.GetString());
			m_title5.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_KillMax.GetString());
			m_title6.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_KillTotal.GetString());
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar:
			m_title4.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_DefendDamageMax.GetString());
			m_title5.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_DefendMax.GetString());
			m_title6.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_DefendTotal.GetString());
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar:
			m_title4.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_HpMax.GetString());
			m_title5.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_HealMax.GetString());
			m_title6.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_HealTotal.GetString());
			break;
		case PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar:
			m_title4.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_AttackDamageMax.GetString());
			m_title5.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_DefendDamageMax.GetString());
			m_title6.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_KillTotal.GetString());
			break;
		}
		int num2;
		float num3;
		float num4;
		if (_1 > 0)
		{
			PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = GameStaticVar.gamePlayer._0024hXD(_1);
			if (!peakArenaPlayerSeasonInfo.CharInfos.TryGetValue(_1, out var value))
			{
				return;
			}
			int num = value._0024ZJb(PeakArenaStaticsQueryType.Statistic_WinTotal);
			num2 = value._0024ZJb(PeakArenaStaticsQueryType.Statistic_BattleTotal);
			num3 = ((num2 > 0) ? (1f * (float)num / (float)num2) : 0f);
			num4 = ((peakArenaPlayerSeasonInfo.TotalBattles > 0) ? (1f * (float)num2 / (float)peakArenaPlayerSeasonInfo.TotalBattles) : 0f);
			switch (peakArenaCharCategory)
			{
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar:
				m_value4.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_AttackDamageMax));
				m_value5.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_KillMax));
				m_value6.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_KillTotal));
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar:
				m_value4.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_DefendDamageMax));
				m_value5.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_DefendMax));
				m_value6.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_DefendTotal));
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar:
				m_value4.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_HpMax));
				m_value5.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_HealMax));
				m_value6.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_HealTotal));
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar:
				m_value4.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_AttackDamageMax));
				m_value5.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_DefendDamageMax));
				m_value6.SetTextSafely(value._0024ZJb(PeakArenaStaticsQueryType.Statistic_KillTotal));
				break;
			}
		}
		else
		{
			List<PeakArenaPlayerSeasonInfo> source = GameStaticVar.gamePlayer._0024GXD().ToList();
			List<PeakArenaPlayerSeasonInfo> source2 = source.Where((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.ContainsKey(_1)).ToList();
			int num = source2.Sum((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_WinTotal));
			num2 = source2.Sum((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_BattleTotal));
			num3 = ((num2 > 0) ? (1f * (float)num / (float)num2) : 0f);
			num4 = ((source.Sum((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.TotalBattles) > 0) ? (1f * (float)num2 / (float)source.Sum((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.TotalBattles)) : 0f);
			switch (peakArenaCharCategory)
			{
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_AttackChar:
				m_value4.SetTextSafely(source2.Max((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_AttackDamageMax)));
				m_value5.SetTextSafely(source2.Max((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_KillMax)));
				m_value6.SetTextSafely(source2.Sum((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_KillTotal)));
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_DefendChar:
				m_value4.SetTextSafely(source2.Max((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_DefendDamageMax)));
				m_value5.SetTextSafely(source2.Max((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_DefendMax)));
				m_value6.SetTextSafely(source2.Sum((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_DefendTotal)));
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_HpChar:
				m_value4.SetTextSafely(source2.Max((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_HpMax)));
				m_value5.SetTextSafely(source2.Max((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_HealMax)));
				m_value6.SetTextSafely(source2.Sum((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_HealTotal)));
				break;
			case PeakArenaCharCategoryType.PeakArenaCharCategoryType_WarriorChar:
				m_value4.SetTextSafely(source2.Max((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_AttackDamageMax)));
				m_value5.SetTextSafely(source2.Max((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_DefendDamageMax)));
				m_value6.SetTextSafely(source2.Sum((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos.get_Item(_1)._0024ZJb(PeakArenaStaticsQueryType.Statistic_KillTotal)));
				break;
			}
		}
		m_title1.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_WinRate.GetString());
		m_value1.SetTextSafely(num3.ToString("P1"));
		m_title2.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_BattleTotal.GetString());
		m_value2.SetTextSafely(num2.ToString());
		m_title3.SetTextSafely(StringTableId.StringTableId_PeakArenaStatistic_BattleRate.GetString());
		m_value3.SetTextSafely(num4.ToString("P1"));
	}

	private void FillMissionInfos(int _1)
	{
		PeakArenaCharacterTotalInfo charShowInfo = GameStaticVar.gamePlayer._0024iXD(_1);
		ConfigDataPeakArenaCharStatisticSetupInfo value = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaCharStatisticSetupInfo().LastOrDefault().Value;
		int bloodGroupId = PeakArenaSeasonDataUtils.GetBloodGroupId(_1, value);
		List<ConfigDataPeakArenaBloodTitleInfo> list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaBloodTitleInfo()
			where keyValuePair.Value.GroupID == bloodGroupId
			select keyValuePair.Value into configDataPeakArenaBloodTitleInfo
			orderby configDataPeakArenaBloodTitleInfo.NeedElitePoints
			select configDataPeakArenaBloodTitleInfo).ToList();
		int num = charShowInfo?.ElitePoints ?? 0;
		int num2 = list.FindIndex((ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo) => configDataPeakArenaBloodTitleInfo.ID == charShowInfo?.UnlockBloodTitleId);
		int num3 = Mathf.Min(list.Count, m_eliteCtrls.Count);
		RectTransform rectTransform = m_progressBar.rectTransform;
		float width = rectTransform.rect.width;
		for (int num4 = 0; num4 < num3; num4++)
		{
			m_eliteCtrls.get_Item(num4).FillInfo(list.get_Item(num4), num, num4 <= num2);
			m_eliteCtrls.get_Item(num4).ActionOnUnlockReq = OnDecorateBtnClick;
			float t = ((float)num4 + 1f) / (float)num3;
			RectTransform rectTransform2 = m_eliteCtrls.get_Item(num4).transform as RectTransform;
			if (rectTransform2 != null)
			{
				Vector3 a = rectTransform.TransformPoint(new Vector3(-0.5f * width, 0f, 0f));
				Vector3 b = rectTransform.TransformPoint(new Vector3(0.5f * width, 0f, 0f));
				Vector3 position = Vector3.Lerp(a, b, t);
				Vector3 vector = rectTransform2.parent.InverseTransformPoint(position);
				Vector2 anchoredPosition = rectTransform2.anchoredPosition;
				anchoredPosition.x = vector.x;
				rectTransform2.anchoredPosition = anchoredPosition;
			}
		}
		float fillAmount = 0f;
		if (num3 > 0)
		{
			int needElitePoints = list.get_Item(num3 - 1).NeedElitePoints;
			if (num >= needElitePoints)
			{
				fillAmount = 1f;
			}
			else
			{
				int num5 = 0;
				for (int num6 = 0; num6 < num3; num6++)
				{
					if (num < list.get_Item(num6).NeedElitePoints)
					{
						num5 = num6;
						break;
					}
				}
				int num7 = ((num5 > 0) ? list.get_Item(num5 - 1).NeedElitePoints : 0);
				float num8 = (float)num5 * 1f / (float)num3;
				float num9 = ((float)num5 + 1f) / (float)num3;
				int needElitePoints2 = list.get_Item(num5).NeedElitePoints;
				float num10 = ((needElitePoints2 > num7) ? ((float)(num - num7) / (float)(needElitePoints2 - num7)) : 0f);
				fillAmount = num8 + num10 * (num9 - num8);
			}
		}
		m_progressBar.fillAmount = fillAmount;
		List<int> taskIds = PeakArenaSeasonDataUtils.GetTaskIds(_1, value);
		m_missionItemPool.Deactive();
		foreach (int item in taskIds)
		{
			m_missionItemPool.Allocate().FillInfo(item, _1, value.EliteItemId);
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.EliteItemId);
		m_decorateImg.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
	}

	private void FillHistoryInfos(int _1)
	{
		m_historyItemPool.Deactive();
		int currentSeasonId = GameStaticVar.gamePlayer._0024OZD();
		List<PeakArenaPlayerSeasonInfo> list = (from peakArenaPlayerSeasonInfo in GameStaticVar.gamePlayer._0024GXD()
			where peakArenaPlayerSeasonInfo.SeasonId != currentSeasonId && peakArenaPlayerSeasonInfo.CharInfos.TryGetValue(_1, out var value2) && value2._0024ZJb(PeakArenaStaticsQueryType.Statistic_BattleTotal) > 0
			orderby peakArenaPlayerSeasonInfo.SeasonId descending
			select peakArenaPlayerSeasonInfo).ToList();
		if (list.Count == 0)
		{
			m_historyState.SetToUIStateExtra("None");
			return;
		}
		foreach (PeakArenaPlayerSeasonInfo item in list)
		{
			item.CharInfos.TryGetValue(_1, out var value);
			int num = value?._0024ZJb(PeakArenaStaticsQueryType.Statistic_BattleTotal) ?? 0;
			if (num != 0)
			{
				int num2 = value?._0024ZJb(PeakArenaStaticsQueryType.Statistic_WinTotal) ?? 0;
				m_historyItemPool.Allocate().FillInfo(item.SeasonId, num, num2);
			}
		}
		m_historyState.SetToUIStateExtra("Normal");
	}

	public void CloseUI(Action _1)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag)
			{
				_1?.Invoke();
			}
		});
	}

	private void OnDecorateBtnClick(int _1)
	{
		new PeakArenaBloodTitleUnlockReqNetTask(m_charId, _1).Send((PeakArenaBloodTitleUnlockReqNetTask peakArenaBloodTitleUnlockReqNetTask) =>
		{
			if (peakArenaBloodTitleUnlockReqNetTask != null && peakArenaBloodTitleUnlockReqNetTask.Result == 0)
			{
				ConfigDataPeakArenaBloodTitleInfo configDataPeakArenaBloodTitleInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaBloodTitleInfo(_1);
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataPeakArenaBloodTitleInfo.ItemId);
				ShowRewardUITask.StartUITask(new List<BagItem>
				{
					new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, 1)
				}, _1: false, () =>
				{
					FillMissionInfos(m_charId);
				});
				PeakArenaSeasonDataUtils.UpdateSeasonHeroDataRedPoint(m_charId);
			}
		});
	}
}
