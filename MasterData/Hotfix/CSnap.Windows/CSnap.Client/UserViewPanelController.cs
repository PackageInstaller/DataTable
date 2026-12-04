#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class UserViewPanelController : APanelController
{
	private MonoUserViewPanelController monoData;

	private uint _userId;

	private int _seasonId;

	private int _selectRoleIndex;

	private ModelBattleSeason _modelBattleSeason;

	private ModelConfig _modelConfig;

	private List<int> _listSeasonId;

	private Dictionary<int, UserSeasonStatistic> _dicdUserSeasonStatistic;

	private List<int> _listRoleSort;

	private UIRadarChart _imgRadarChar;

	protected override void OnOpen()
	{
		if (Data is UIUserViewPanelParamData uIUserViewPanelParamData)
		{
			_userId = uIUserViewPanelParamData.userId;
		}
		else
		{
			_userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		}
		_dicdUserSeasonStatistic = CollectionPool<Dictionary<int, UserSeasonStatistic>, KeyValuePair<int, UserSeasonStatistic>>.Get();
		_listSeasonId = CollectionPool<List<int>, int>.Get();
		_listRoleSort = CollectionPool<List<int>, int>.Get();
		_modelBattleSeason = ModelFacade4All.GetModel<ModelBattleSeason>();
		_modelConfig = ModelFacade4All.GetModel<ModelConfig>();
		_imgRadarChar = monoData.imgRader.GetComponent<UIRadarChart>();
		Signals.Get<QueryTargetSeasonStatisticSignal>().AddListener(OnQueryTargetSeasonStatisticSignal);
		Refresh();
	}

	protected override void OnClose()
	{
		Signals.Get<QueryTargetSeasonStatisticSignal>().RemoveListener(OnQueryTargetSeasonStatisticSignal);
		if (_listSeasonId != null)
		{
			CollectionPool<List<int>, int>.Release(_listSeasonId);
			_listSeasonId = null;
		}
		if (_dicdUserSeasonStatistic != null)
		{
			CollectionPool<Dictionary<int, UserSeasonStatistic>, KeyValuePair<int, UserSeasonStatistic>>.Release(_dicdUserSeasonStatistic);
			_dicdUserSeasonStatistic = null;
		}
		if (_listRoleSort != null)
		{
			CollectionPool<List<int>, int>.Release(_listRoleSort);
			_listRoleSort = null;
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		if (_listSeasonId.Count != 0)
		{
			return;
		}
		List<string> list = CollectionPool<List<string>, string>.Get();
		foreach (LadderTime data in PbConfigManager.GetTables().TbLadderTime.DataList)
		{
			if (LocalizationManager.Instance.TryGetLanguage((ulong)data.SeasonName, out var value))
			{
				list.Add(value);
				_listSeasonId.Add(data.ID);
			}
		}
		int num = _listSeasonId.IndexOf(_modelBattleSeason.CurSeasonId);
		monoData.dropdownSeason.ClearOptions();
		monoData.dropdownSeason.AddOptions(list);
		monoData.dropdownSeason.onValueChanged.AddListener(OnSeasonChange);
		if (num != -1 && monoData.dropdownSeason.value != num)
		{
			monoData.dropdownSeason.value = num;
		}
		else
		{
			OnSeasonChange(num);
		}
	}

	private void OnQueryTargetSeasonStatisticSignal(UserSeasonStatistic userSeasonStatistic)
	{
		_dicdUserSeasonStatistic.set_Item(userSeasonStatistic.seasonId, userSeasonStatistic);
		RefreshSeasonStatistic(userSeasonStatistic);
	}

	private void OnSeasonChange(int index)
	{
		if (index >= 0 && index < _listSeasonId.Count)
		{
			_seasonId = _listSeasonId.get_Item(index);
			if (_dicdUserSeasonStatistic.TryGetValue(_seasonId, out var value))
			{
				RefreshSeasonStatistic(value);
			}
			else
			{
				_modelBattleSeason.CS_QueryTargetSeasonStatistic(_userId, _seasonId, _modelConfig.LobbyRankModeId);
			}
		}
	}

	private void RefreshSeasonStatistic(UserSeasonStatistic userSeasonStatistic)
	{
		_listRoleSort.Clear();
		_listRoleSort.Add(0);
		foreach (KeyValuePair<int, SeasonStatisticsInfo> item in userSeasonStatistic.mapRoleSeasonInfo)
		{
			_listRoleSort.Add(item.Key);
		}
		_listRoleSort.Sort();
		_selectRoleIndex = 0;
		monoData.scrollSort.ClearSelect();
		monoData.scrollSort.Clear();
		monoData.scrollSort.SetUpdateFunc(UpdateRoleCell);
		monoData.scrollSort.SetSelectChangeCallback(OnRoleSelectChange);
		monoData.scrollSort.UpdateScrollView(_listRoleSort, _selectRoleIndex);
	}

	private void UpdateRoleCell(int index, AUILoopCell cell)
	{
		if (index < 0 || index >= _listRoleSort.Count)
		{
			return;
		}
		UserViewItemView userViewItemView = cell as UserViewItemView;
		userViewItemView.button.interactable = index != _selectRoleIndex;
		userViewItemView.goSelect.SetActive(index == _selectRoleIndex);
		int num = _listRoleSort.get_Item(index);
		if (num == 0)
		{
			userViewItemView.goRole.SetActive(value: false);
			userViewItemView.goAll.SetActive(value: true);
			userViewItemView.txtName.SetText(12070uL);
			return;
		}
		userViewItemView.goRole.SetActive(value: true);
		userViewItemView.goAll.SetActive(value: false);
		Tables tables = PbConfigManager.GetTables();
		RoleBaseConfig roleBaseConfig = tables.TbRoleBase.Get(num);
		if (roleBaseConfig != null)
		{
			userViewItemView.txtName.SetTBText(roleBaseConfig.Name);
			RoleAvatarConfig roleAvatarConfig = tables.TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			if (roleAvatarConfig != null)
			{
				UIUtils.SetImageAsync(roleAvatarConfig.SIcon, userViewItemView.imgRoleHead);
			}
		}
	}

	private void OnRoleSelectChange(int oldIndex, int newIndex)
	{
		if (newIndex < 0 || newIndex >= _listRoleSort.Count)
		{
			return;
		}
		int num = _listRoleSort.get_Item(newIndex);
		SeasonStatisticsInfo value = null;
		if (_dicdUserSeasonStatistic.TryGetValue(_seasonId, out var value2))
		{
			if (num == 0)
			{
				value = value2.seasonStatisticsInfo;
				monoData.txtSelectName.SetText(string.Empty);
			}
			else
			{
				value2.mapRoleSeasonInfo.TryGetValue(num, out value);
				RoleBaseConfig roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(num);
				monoData.txtSelectName.SetTBText(roleBaseConfig?.Name);
			}
		}
		if (value != null)
		{
			monoData.txtSession.SetText(IntToStringCache.ToStringCached(value.TotalCount));
			float num2 = ((value.TotalCount == 0) ? 0f : ((float)(value.WinCount * 100 / value.TotalCount) * 0.01f));
			monoData.txtWinRate.SetText(num2.ToString("F1"));
			monoData.txtMvp.SetText(IntToStringCache.ToStringCached(value.MvpCount));
			monoData.txtScore.SetText(((float)value.TotGradeScoreRate * 0.001f).ToString("F1"));
			monoData.listRectData.IdleAll();
			value.BattleStatistics.TryGetValue(21, out var value3);
			AddBattleDataItem(18032uL, LongToStringCache.ToStringCached(value3));
			value.BattleStatistics.TryGetValue(22, out var value4);
			AddBattleDataItem(18033uL, LongToStringCache.ToStringCached(value4));
			value.BattleStatistics.TryGetValue(23, out var value5);
			AddBattleDataItem(18087uL, LongToStringCache.ToStringCached(value5));
			value.BattleStatistics.TryGetValue(24, out var value6);
			AddBattleDataItem(18088uL, LongToStringCache.ToStringCached(value6));
			AddBattleDataItem(734uL, "");
			AddBattleDataItem(32003uL, LongToStringCache.ToStringCached(value.TotKillRoleNumRate));
			AddBattleDataItem(32010uL, LongToStringCache.ToStringCached(value.MaxGold));
			AddBattleDataItem(32006uL, LongToStringCache.ToStringCached(value.TotBearDamageRate));
			AddBattleDataItem(110076uL, LongToStringCache.ToStringCached(value.TotDamageRate));
			if (_imgRadarChar != null && _imgRadarChar.aryData.Length >= 5)
			{
				_imgRadarChar.aryData[0].value = (float)value.TotAssistNumRate * 0.001f;
				_imgRadarChar.aryData[1].value = (float)value.TotDamageRate * 0.001f;
				_imgRadarChar.aryData[2].value = (float)value.TotBearDamageRate * 0.001f;
				_imgRadarChar.aryData[3].value = (float)value.TotKillRoleNumRate * 0.001f;
				_imgRadarChar.aryData[4].value = value.MaxGold;
				_imgRadarChar.SetAllDirty();
			}
		}
		else
		{
			CSnapLogInstance.ErrorAdditional($"SeasonStatistic Null SeasonId : {_seasonId} \t Index : {newIndex}");
		}
	}

	private void AddBattleDataItem(ulong language, string text)
	{
		UserViewBattleDataItemView component = monoData.listRectData.AddListItem().GetComponent<UserViewBattleDataItemView>();
		component.txtDataTitle.SetText(language);
		component.txtDataNum.SetText(text);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoUserViewPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
