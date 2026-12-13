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

public class PeakArenaSeasonDataHeroUIController : UIControllerBase
{
	public Action<int> ActionOnHeroItemClick;

	private GameObjectPool<SeasonHeroItemUIController> m_heroCtrlPool = new GameObjectPool<SeasonHeroItemUIController>();

	private List<CharacterShowInfo> m_currentSeasonCharShowInfos;

	private List<CharacterShowInfo> m_allSeasonCharShowInfos;

	private List<CharacterShowInfo> m_filteredCharShowInfos = new List<CharacterShowInfo>();

	private Dictionary<int, (int battleTimes, int winTimes)> m_charCurrentSeasonStatistic;

	private Dictionary<int, (int battleTimes, int winTimes)> m_charAllSeasonStatistic;

	private int m_showSeasonId = -1;

	private bool m_showCurrentSeason = true;

	private int m_isAscend = 1;

	private PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType m_characterSortType;

	private CharFiltrateInfo m_charFilter = new CharFiltrateInfo(GameFunctionType.GameFunctionType_CharacterLevelUp);

	private PeakArenaSeasonDataHeroSortPanelUIController m_sortPanelCtrl;

	[AutoBind("./YingLingGroup1/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroItemProto;

	[AutoBind("./YingLingGroup1/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemRoot;

	[AutoBind("./ShaiXuanButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_filterBtn;

	[AutoBind("./ShaiXuanButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_filterBtnState;

	[AutoBind("./DangQianButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_seasonBtn;

	[AutoBind("./DangQianButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_seasonBtnText;

	[AutoBind("./DangQianButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_seasonBtnState;

	[AutoBind("./DangQianButton/RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_seasonBtnRedMark;

	[AutoBind("./PaiXv", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortBtn;

	[AutoBind("./PaiXv/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sortBtnText;

	[AutoBindWithParent("../../SortGroupPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sortPanelGo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_seasonBtn.AddClickListener(OnSeasonButtonCb);
		m_filterBtn.AddClickListener(OnFiltrateButtonCb);
		m_sortBtn.AddClickListener(OnSortButtonCb);
		m_sortPanelCtrl = m_sortPanelGo.AddPrefabController<PeakArenaSeasonDataHeroSortPanelUIController>();
		m_sortPanelCtrl.ActionOnChooseCharacterSortType = OnChooseCharacterSortType;
		m_heroCtrlPool.Setup(m_heroItemProto, m_heroItemRoot);
	}

	public void ShowUI(int _1)
	{
		m_showSeasonId = _1;
		EnsureHeroListInfoInit();
		m_seasonBtnText.SetTextSafely(m_showCurrentSeason ? StringTableId.StringTableId_PeakArenaCurrentSeason.GetString() : StringTableId.StringTableId_PeakArenaHistorySeason.GetString());
		bool flag = GameStaticVar.gamePlayer._0024GXD().Any((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo) => peakArenaPlayerSeasonInfo.SeasonId != _1);
		m_seasonBtn.SetActiveSafely(flag);
		UpdateSeasonButtonRedMark(flag);
		m_sortBtnText.SetTextSafely(PeakArenaSeasonDataUtils.GetCharSortTypeStr(m_characterSortType));
		m_filteredCharShowInfos.Sort(HeroListItemCompare);
		m_heroCtrlPool.Deactive();
		foreach (CharacterShowInfo filteredCharShowInfo in m_filteredCharShowInfos)
		{
			SeasonHeroItemUIController seasonHeroItemUIController = m_heroCtrlPool.Allocate();
			int num = 0;
			int num2 = 0;
			if ((m_showCurrentSeason ? m_charCurrentSeasonStatistic : m_charAllSeasonStatistic).TryGetValue(filteredCharShowInfo.m_confInfo.ID, out (int, int) value))
			{
				(num, num2) = value;
			}
			seasonHeroItemUIController.FillInfo(filteredCharShowInfo, num, num2);
			seasonHeroItemUIController.ActionOnHeroItemClick = OnHeroItemClick;
		}
	}

	private void EnsureHeroListInfoInit()
	{
		if (m_showCurrentSeason)
		{
			if (m_currentSeasonCharShowInfos == null || m_currentSeasonCharShowInfos.Count == 0)
			{
				PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo = GameStaticVar.gamePlayer._0024hXD(m_showSeasonId);
				HashSet<int> source = new HashSet<int>(peakArenaPlayerSeasonInfo?.CharInfos.Select((KeyValuePair<int, PeakArenaCharacterSeasonInfo> keyValuePair) => keyValuePair.Value.CharId) ?? Enumerable.Empty<int>());
				m_currentSeasonCharShowInfos = (from num in source
					select GameStaticVar.gamePlayer._0024qmD(num) ?? PeakArenaSeasonDataUtils.GetPeakArenaPublicBoxStaticActorWithPast(num) into staticActor
					select new CharacterShowInfo(staticActor as StaticActor)).ToList();
				m_charCurrentSeasonStatistic = peakArenaPlayerSeasonInfo?.CharInfos.ToDictionary((KeyValuePair<int, PeakArenaCharacterSeasonInfo> keyValuePair) => keyValuePair.Value.CharId, (KeyValuePair<int, PeakArenaCharacterSeasonInfo> keyValuePair) => (keyValuePair.Value._0024ZJb(PeakArenaStaticsQueryType.Statistic_BattleTotal), keyValuePair.Value._0024ZJb(PeakArenaStaticsQueryType.Statistic_WinTotal)));
			}
		}
		else if (m_allSeasonCharShowInfos == null || m_allSeasonCharShowInfos.Count == 0)
		{
			HashSet<int> source2 = new HashSet<int>(from keyValuePair in GameStaticVar.gamePlayer._0024GXD().SelectMany((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos)
				select keyValuePair.Value.CharId);
			m_allSeasonCharShowInfos = (from num in source2
				select GameStaticVar.gamePlayer._0024qmD(num) ?? PeakArenaSeasonDataUtils.GetPeakArenaPublicBoxStaticActorWithPast(num) into staticActor
				select new CharacterShowInfo(staticActor as StaticActor)).ToList();
			m_charAllSeasonStatistic = (from keyValuePair in GameStaticVar.gamePlayer._0024GXD().SelectMany((PeakArenaPlayerSeasonInfo peakArenaPlayerSeasonInfo2) => peakArenaPlayerSeasonInfo2.CharInfos)
				group keyValuePair by keyValuePair.Value.CharId).ToDictionary((IGrouping<int, KeyValuePair<int, PeakArenaCharacterSeasonInfo>> grouping) => grouping.Key, (IGrouping<int, KeyValuePair<int, PeakArenaCharacterSeasonInfo>> source4) => (source4.Sum((KeyValuePair<int, PeakArenaCharacterSeasonInfo> keyValuePair) => keyValuePair.Value._0024ZJb(PeakArenaStaticsQueryType.Statistic_BattleTotal)), source4.Sum((KeyValuePair<int, PeakArenaCharacterSeasonInfo> keyValuePair) => keyValuePair.Value._0024ZJb(PeakArenaStaticsQueryType.Statistic_WinTotal))));
		}
		List<CharacterShowInfo> source3 = (m_showCurrentSeason ? m_currentSeasonCharShowInfos : m_allSeasonCharShowInfos);
		m_filteredCharShowInfos = source3.Where((CharacterShowInfo characterShowInfo) => m_charFilter.FiltrateChar(characterShowInfo)).ToList();
	}

	private void OnSeasonButtonCb()
	{
		m_showCurrentSeason = !m_showCurrentSeason;
		m_seasonBtnText.SetTextSafely(m_showCurrentSeason ? StringTableId.StringTableId_PeakArenaCurrentSeason.GetString() : StringTableId.StringTableId_PeakArenaHistorySeason.GetString());
		ShowUI(m_showSeasonId);
	}

	private void OnFiltrateButtonCb()
	{
		List<Type> list = new List<Type>
		{
			typeof(Rarity),
			typeof(ActorSign),
			typeof(CareerType),
			typeof(BasicCultivateCharFiltrateType),
			typeof(DivineWeaponCharFiltrateType),
			typeof(InnerForceCharFiltrateType),
			typeof(ArcaneSkillCharFiltrateType),
			typeof(OtherCharFiltrateType)
		};
		CharFiltrateInfo filtrateInfo = new CharFiltrateInfo();
		filtrateInfo.Copy(m_charFilter);
		CharacterFiltrateUITask.StartUITask(null, filtrateInfo, list, () =>
		{
			List<CharacterShowInfo> source = (m_showCurrentSeason ? m_currentSeasonCharShowInfos : m_allSeasonCharShowInfos);
			m_filteredCharShowInfos = source.Where((CharacterShowInfo characterShowInfo) => filtrateInfo.FiltrateChar(characterShowInfo)).ToList();
			if (m_filteredCharShowInfos.Count == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CharacterFiltrateFailTip);
			}
			m_charFilter.Copy(filtrateInfo);
			m_filterBtnState.SetToUIStateExtra(m_charFilter.HasValue() ? "Orange" : "Normal");
			ShowUI(m_showSeasonId);
		});
	}

	private void OnSortButtonCb()
	{
		m_sortPanelCtrl.ShowUI();
	}

	private void OnChooseCharacterSortType(PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType _1, int _1)
	{
		m_characterSortType = _1;
		m_isAscend = _1;
		ShowUI(m_showSeasonId);
	}

	private void OnHeroItemClick(int _1)
	{
		SeasonHeroDataDetailUITask.StartUITask(m_showCurrentSeason ? m_showSeasonId : (-1), _1);
	}

	private void UpdateSeasonButtonRedMark(bool _1)
	{
		if (!(m_seasonBtnRedMark == null))
		{
			bool flag = _1 && m_showCurrentSeason && PeakArenaSeasonDataUtils.HasHistorySeasonHeroDataRedPoint(m_showSeasonId);
			m_seasonBtnRedMark.SetActiveSafely(flag);
		}
	}

	private int HeroListItemCompare(CharacterShowInfo _1, CharacterShowInfo _1)
	{
		int num = 0;
		int num2 = CharacterUtil.GetProessionSort(_1.m_confInfo.Career) - CharacterUtil.GetProessionSort(_1.m_confInfo.Career);
		num2 *= m_isAscend;
		int num3 = CharacterUtil.GetPropertySort(_1.m_confInfo.ActorSign) - CharacterUtil.GetPropertySort(_1.m_confInfo.ActorSign);
		num3 *= m_isAscend;
		int num4 = 0;
		int num5 = 0;
		Dictionary<int, (int, int)> dictionary = (m_showCurrentSeason ? m_charCurrentSeasonStatistic : m_charAllSeasonStatistic);
		if (dictionary.TryGetValue(_1.m_confInfo.ID, out var value) && dictionary.TryGetValue(_1.m_confInfo.ID, out var value2))
		{
			num4 = value2.Item1 - value.Item1;
			if (value.Item1 == 0 || value2.Item1 == 0)
			{
				num5 = value2.Item2 - value.Item2;
			}
			else
			{
				float num6 = ((value.Item1 > 0) ? (1f * (float)value.Item2 / (float)value.Item1) : 0f);
				float num7 = ((value2.Item1 > 0) ? (1f * (float)value2.Item2 / (float)value2.Item1) : 0f);
				num5 = ((num6 > num7) ? (-1) : ((num6 < num7) ? 1 : 0));
			}
		}
		num4 *= m_isAscend;
		num5 *= m_isAscend;
		int num8 = _1.m_confInfo.ID - _1.m_confInfo.ID;
		num8 *= m_isAscend;
		if (_1.m_info != null && _1.m_info != null)
		{
			num = _1.m_info._0024bFC() - _1.m_info._0024bFC();
			num *= m_isAscend;
		}
		switch (m_characterSortType)
		{
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.Lv:
			if (num != 0)
			{
				return num;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num5 != 0)
			{
				return num5;
			}
			if (num8 != 0)
			{
				return num8;
			}
			break;
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.Professsion:
			if (num2 != 0)
			{
				return num2;
			}
			if (num != 0)
			{
				return num;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num5 != 0)
			{
				return num5;
			}
			if (num8 != 0)
			{
				return num8;
			}
			break;
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.Property:
			if (num3 != 0)
			{
				return num3;
			}
			if (num != 0)
			{
				return num;
			}
			if (num4 != 0)
			{
				return num4;
			}
			if (num5 != 0)
			{
				return num5;
			}
			if (num8 != 0)
			{
				return num8;
			}
			break;
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.battleTimes:
			if (num4 != 0)
			{
				return num4;
			}
			if (num != 0)
			{
				return num;
			}
			if (num8 != 0)
			{
				return num8;
			}
			break;
		case PeakArenaSeasonDataHeroSortPanelUIController.SeasonDataHeroSortType.win:
			if (num5 != 0)
			{
				return num5;
			}
			if (num != 0)
			{
				return num;
			}
			if (num8 != 0)
			{
				return num8;
			}
			break;
		}
		if (num != 0)
		{
			return num;
		}
		if (num4 != 0)
		{
			return num4;
		}
		if (num5 != 0)
		{
			return num5;
		}
		return _1.m_confInfo.ID - _1.m_confInfo.ID;
	}
}
