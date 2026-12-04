using System.Collections.Generic;
using System.Linq;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.AI;
using cfg.common;

namespace CSnap.Client;

public class TowerInfoPanelController : APanelController
{
	private enum TabType
	{
		None = -1,
		ScoreReward = 0,
		BossReward = 1,
		MapInfo = 3,
		BossInfo = 2
	}

	private MonoTowerInfoPanelController monoData;

	private ModelTower _modelTower;

	private int _curMode;

	private int _curType;

	private TabType _curTopTab;

	private List<InfinityModeMain> _infinityModeMains;

	protected override void OnOpen()
	{
		InitData();
		monoData.ComReturnBtnItem.GetComponent<ComReturnBtnItem>().Refresh(onButtonCloseClick, 0uL);
	}

	protected override void OnReset()
	{
		base.OnReset();
		InitTab();
		if (_curTopTab != TabType.None)
		{
			RefreshContent();
		}
	}

	private void onButtonCloseClick()
	{
		_curTopTab = TabType.None;
		CloseUI();
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void InitData()
	{
		if (_modelTower == null)
		{
			_modelTower = ModelFacade4Lobby.GetModel<ModelTower>();
		}
	}

	private void InitTab()
	{
		_infinityModeMains = _modelTower.GetInfinityModeMainListWithoutGuide();
		_curMode = _modelTower.GetDefaultInfinityModeMain();
		int num = _infinityModeMains.FindIndex((InfinityModeMain mode) => mode.Id == _curMode);
		num = ((num != -1) ? num : 0);
		monoData.scrollLeftTab.ClearSelect();
		monoData.scrollLeftTab.SetSelectChangeCallback(OnLeftTabSelectCallback);
		List<CommonTabData> list = new List<CommonTabData>();
		for (int num2 = 0; num2 < _infinityModeMains.Count; num2++)
		{
			list.Add(new CommonTabData(num2, (ulong)_infinityModeMains.get_Item(num2).Name));
		}
		monoData.scrollLeftTab.UpdateScrollView(list, num);
		UIUtils.SetActive(monoData.goGradeReward, flag: false);
		UIUtils.SetActive(monoData.goBossReward, flag: false);
		UIUtils.SetActive(monoData.goMapInfo, flag: false);
		UIUtils.SetActive(monoData.goMonsterInfo, flag: false);
	}

	private void RefreshTopTab()
	{
		List<CommonTabData> list = new List<CommonTabData>();
		if (_curType == 0)
		{
			list.Add(new CommonTabData(0, 42008uL));
			list.Add(new CommonTabData(1, 42009uL));
		}
		else
		{
			list.Add(new CommonTabData(0, 42011uL));
		}
		monoData.scrollTopTab.ClearSelect();
		monoData.scrollTopTab.SetSelectChangeCallback(OnTopTabSelectCallback);
		monoData.scrollTopTab.UpdateScrollView(list, 0);
	}

	private void RefreshContent()
	{
		UIUtils.SetActive(monoData.goGradeReward, _curTopTab == TabType.ScoreReward);
		UIUtils.SetActive(monoData.goBossReward, _curTopTab == TabType.BossReward);
		UIUtils.SetActive(monoData.goMapInfo, _curTopTab == TabType.MapInfo);
		UIUtils.SetActive(monoData.goMonsterInfo, _curTopTab == TabType.BossInfo);
		switch (_curTopTab)
		{
		case TabType.None:
			break;
		case TabType.ScoreReward:
			RefreshScoreReward();
			break;
		case TabType.BossReward:
			RefreshBossReward();
			break;
		case TabType.MapInfo:
			RefreshMapInfo();
			break;
		case TabType.BossInfo:
			RefreshBossInfo();
			break;
		}
	}

	private void OnTypeChanged(int type)
	{
		_curType = type;
		monoData.txtTitle.SetTBText((type == 0) ? 42006 : 42005);
		RefreshTopTab();
	}

	private void OnLeftTabSelectCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && oldIndex != newIndex)
		{
			OnLeftTabChanged(_infinityModeMains.get_Item(newIndex).Id);
		}
	}

	private void OnLeftTabChanged(int mode)
	{
		_curMode = mode;
		RefreshContent();
	}

	private void OnTopTabSelectCallback(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && oldIndex != newIndex)
		{
			OnTopTabChanged(newIndex);
		}
	}

	private void OnTopTabChanged(int newIndex)
	{
		_curTopTab = (TabType)(_curType * 2 + newIndex);
		RefreshContent();
	}

	private void RefreshScoreReward()
	{
		InfinityModeMain infinityModeMain = PbConfigManager.GetTables().TbInfinityModeMain.Get(_curMode);
		if (infinityModeMain != null)
		{
			int min = infinityModeMain.ScoreRange.get_Item(0);
			int max = infinityModeMain.ScoreRange.get_Item(1);
			List<InfinityModeRewardPool> dataList = PbConfigManager.GetTables().TbInfinityModeRewardPool.DataList.Where((InfinityModeRewardPool cfg) => cfg.IsShow == 0 && cfg.ScoreRange.get_Item(0) <= max && cfg.ScoreRange.get_Item(1) >= min).ToList();
			monoData.scrollScoreRewardInfo.Clear();
			monoData.scrollScoreRewardInfo.UpdateScrollView(dataList);
		}
	}

	private void RefreshBossReward()
	{
		List<InfinityModeLevel> dataList = PbConfigManager.GetTables().TbInfinityModeLevel.DataList.Where((InfinityModeLevel cfg) => cfg.Tower == _curMode).ToList();
		monoData.scrollBossReward.Clear();
		monoData.scrollBossReward.UpdateScrollView(dataList);
	}

	private void RefreshMapInfo()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, InfinityModeLevel> item in PbConfigManager.GetTables().TbInfinityModeLevel.DataMap)
		{
			if (item.Value.Tower == _curMode)
			{
				int[][] mapGroup = item.Value.MapGroup;
				foreach (int[] array in mapGroup)
				{
					hashSet.Add(array[0]);
				}
			}
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (int item2 in hashSet)
		{
			PVEPOIStageGroupConfig pVEPOIStageGroupConfig = PbConfigManager.GetTables().TbPVEPOIStageGroupConfig.Get(item2);
			if (pVEPOIStageGroupConfig == null)
			{
				continue;
			}
			int num = 1;
			for (int j = 0; j < pVEPOIStageGroupConfig.StageGroupsPOI.Length; j++)
			{
				int[] array2 = pVEPOIStageGroupConfig.StageGroupsPOI[j];
				int[] array3 = ((j + 1 < pVEPOIStageGroupConfig.StageGroupsPOI.Length) ? pVEPOIStageGroupConfig.StageGroupsPOI[j + 1] : null);
				if (array3 == null || array3[0] != num)
				{
					num = ((array3 == null) ? 1 : array3[0]);
				}
				else
				{
					hashSet2.Add(array2[1]);
				}
			}
		}
		List<int> list = hashSet2.ToList();
		list.Sort();
		monoData.scrollMapInfo.Clear();
		monoData.scrollMapInfo.UpdateScrollView(list);
	}

	private void RefreshBossInfo()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, InfinityModeLevel> item in PbConfigManager.GetTables().TbInfinityModeLevel.DataMap)
		{
			if (item.Value.Tower == _curMode)
			{
				int[][] mapGroup = item.Value.MapGroup;
				foreach (int[] array in mapGroup)
				{
					hashSet.Add(array[0]);
				}
			}
		}
		HashSet<int> hashSet2 = new HashSet<int>();
		foreach (int item2 in hashSet)
		{
			PVEPOIStageGroupConfig pVEPOIStageGroupConfig = PbConfigManager.GetTables().TbPVEPOIStageGroupConfig.Get(item2);
			if (pVEPOIStageGroupConfig == null)
			{
				continue;
			}
			foreach (List<int> item3 in pVEPOIStageGroupConfig.DegreeDifficultyPOI)
			{
				foreach (int item4 in item3)
				{
					hashSet2.Add(item4);
				}
			}
		}
		HashSet<int> hashSet3 = new HashSet<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int item5 in hashSet2)
		{
			PVEPOIStageConfig pVEPOIStageConfig = PbConfigManager.GetTables().TbPVEPOIStageConfig.Get(item5);
			if (pVEPOIStageConfig == null)
			{
				continue;
			}
			foreach (KeyValuePair<LevelType, List<int>> item6 in pVEPOIStageConfig.CommonMonsterConfig)
			{
				if (item6.Key == LevelType.Boss)
				{
					for (int j = 0; j < item6.Value.Count; j++)
					{
						MonsterGroupData monsterGroupData = PbConfigManager.GetTables().TbMonsterGroupData.Get(item6.Value.get_Item(j));
						if (monsterGroupData != null)
						{
							for (int k = 0; k < monsterGroupData.MonsterID.Count; k++)
							{
								hashSet3.Add(monsterGroupData.MonsterID.get_Item(k));
							}
						}
					}
					continue;
				}
				for (int l = 0; l < item6.Value.Count; l++)
				{
					MonsterGroupData monsterGroupData2 = PbConfigManager.GetTables().TbMonsterGroupData.Get(item6.Value.get_Item(l));
					if (monsterGroupData2 != null)
					{
						for (int m = 0; m < monsterGroupData2.MonsterID.Count; m++)
						{
							dictionary.set_Item(monsterGroupData2.MonsterID.get_Item(m), (int)item6.Key);
						}
					}
				}
			}
		}
		List<int> list = hashSet3.ToList();
		list.Sort();
		List<int> monsterIdList = (from monsterDic in dictionary
			orderby monsterDic.Value descending, monsterDic.Key
			select monsterDic.Key).ToList();
		RefreshEnemyList(monoData.listBoss, list);
		RefreshEnemyList(monoData.listMonster, monsterIdList);
		LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.goMonsterInfo.transform.GetChild(0).transform as RectTransform);
	}

	private void RefreshEnemyList(UIList_New monoList, List<int> monsterIdList)
	{
		monoList.Clear();
		for (int i = 0; i < monsterIdList.Count; i++)
		{
			BaseEnemyView component = monoList.AddListItem().GetComponent<BaseEnemyView>();
			if (component != null)
			{
				component.InitEnemy(monsterIdList.get_Item(i));
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTowerInfoPanelController>();
		}
	}

	protected override void AddListeners()
	{
		Signals.Get<TowerUIInfoType>().AddListener(OnTypeChanged);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<TowerUIInfoType>().RemoveListener(OnTypeChanged);
	}
}
