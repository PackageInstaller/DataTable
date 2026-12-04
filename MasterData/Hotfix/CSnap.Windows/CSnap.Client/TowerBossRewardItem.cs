using System.Collections;
using System.Collections.Generic;
using Model;
using cfg.common;

namespace CSnap.Client;

public class TowerBossRewardItem : AUILoopCell
{
	private MonoTowerBossRewardItem monoData;

	private ModelTower _modelTower;

	private MonoEnemyHeadItem _monoEnemyData;

	private InfinityModeLevel _data;

	public override void OnInitCell()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTowerBossRewardItem>();
		}
		if (_modelTower == null)
		{
			_modelTower = ModelFacade4Lobby.GetModel<ModelTower>();
		}
		if (_monoEnemyData == null)
		{
			_monoEnemyData = monoData?.transEnemyHeadItem.GetComponent<MonoEnemyHeadItem>();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		if (index < 0 || index >= dataList.Count)
		{
			return;
		}
		_data = (InfinityModeLevel)dataList.get_Item(index);
		int bossID = _data.BossID;
		monoData.listReward.Clear();
		for (int i = 0; i < _data.BossRewardShow.Length; i++)
		{
			ComItem component = monoData.listReward.AddListItem().transform.GetChild(0).GetComponent<ComItem>();
			int num = _data.BossRewardShow[i][1];
			component.ShowItemView(_data.BossRewardShow[i][0], (num > 1) ? num : 0, hideName: true);
		}
		MonsterInstance monsterInstance = PbConfigManager.GetTables().TbMonsterInstance.Get(bossID);
		if (monsterInstance == null)
		{
			return;
		}
		monoData.txtBossName.SetTBText(monsterInstance.MonsterName);
		UIUtils.SetActive(_monoEnemyData.transTag.gameObject, flag: false);
		using Dictionary<int, int>.Enumerator enumerator = ((monsterInstance.MonsterIcon.Count >= 2) ? monsterInstance.MonsterIcon.get_Item(1) : monsterInstance.MonsterIcon.get_Item(0)).GetEnumerator();
		if (enumerator.MoveNext())
		{
			KeyValuePair<int, int> current = enumerator.Current;
			if (PbConfigManager.GetTables().TBIcon.Get(current.Key) != null)
			{
				bool small = current.Value == 1;
				UIUtils.SetImageAsync(current.Key, _monoEnemyData.imgHead, small);
			}
		}
	}
}
