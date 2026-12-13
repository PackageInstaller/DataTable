using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnchartedManager : Singleton<UnchartedManager>
{
	private List<KeyValuePair<int, List<UnchartedGroupInfo>>> m_groupInfoListMap = new List<KeyValuePair<int, List<UnchartedGroupInfo>>>();

	private List<EntrustInfo> m_entrustList = new List<EntrustInfo>();

	private List<EntrustInfo> m_openedEntrustList = new List<EntrustInfo>();

	public bool hasEntrust => m_entrustList.Count > 0;

	public bool hasOpenedEntrust => m_openedEntrustList.Count > 0;

	public IEnumerable<KeyValuePair<int, List<UnchartedGroupInfo>>> GetGroupMapEnumerator()
	{
		return m_groupInfoListMap;
	}

	public IEnumerable<EntrustInfo> GetEntrustListEnumerator()
	{
		return m_entrustList;
	}

	public IEnumerable<EntrustInfo> GetOpenedEntrustListEnumerator()
	{
		return m_openedEntrustList;
	}

	protected override void Init()
	{
		InitOldRegion();
		InitSpiritLight();
		InitCreateLife();
		InitArrestWarrant();
		InitCaveRaid();
		InitExpInstance();
		InitEntrust();
		InitSoulAbyss();
	}

	private void InitEntrust()
	{
		foreach (KeyValuePair<int, ConfigDataCliqueMission> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueMission())
		{
			if (item.Value.MissionType.Count > 0)
			{
				CliqueMissionType condType = item.Value.MissionType.get_Item(0).CondType;
				if (condType == CliqueMissionType.CliqueMissionType_CreateLife || condType == CliqueMissionType.CliqueMissionType_SpiritLight)
				{
					EntrustInfo entrustInfo = new EntrustInfo();
					entrustInfo.Init(item.Value);
					m_entrustList.Add(entrustInfo);
				}
			}
		}
	}

	private void InitCreateLife()
	{
		List<UnchartedGroupInfo> list = new List<UnchartedGroupInfo>();
		foreach (KeyValuePair<int, ConfigDataCreateLifeInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCreateLifeInfo())
		{
			CreateLifeGroupInfo createLifeGroupInfo = new CreateLifeGroupInfo();
			createLifeGroupInfo.Init(item.Value);
			list.Add(createLifeGroupInfo);
		}
		m_groupInfoListMap.Add(new KeyValuePair<int, List<UnchartedGroupInfo>>(71, list));
	}

	private void InitSpiritLight()
	{
		List<UnchartedGroupInfo> list = new List<UnchartedGroupInfo>();
		foreach (KeyValuePair<int, ConfigDataSpiritLightInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightInfo())
		{
			SpiritLightGroupInfo spiritLightGroupInfo = new SpiritLightGroupInfo();
			spiritLightGroupInfo.Init(item.Value);
			list.Add(spiritLightGroupInfo);
		}
		m_groupInfoListMap.Add(new KeyValuePair<int, List<UnchartedGroupInfo>>(69, list));
	}

	private void InitArrestWarrant()
	{
		List<UnchartedGroupInfo> list = new List<UnchartedGroupInfo>();
		ArrestWarrantGroupInfo arrestWarrantGroupInfo = new ArrestWarrantGroupInfo();
		arrestWarrantGroupInfo.Init();
		list.Add(arrestWarrantGroupInfo);
		m_groupInfoListMap.Add(new KeyValuePair<int, List<UnchartedGroupInfo>>(70, list));
	}

	private void InitCaveRaid()
	{
		List<UnchartedGroupInfo> list = new List<UnchartedGroupInfo>();
		CaveRaidGroupInfo caveRaidGroupInfo = new CaveRaidGroupInfo();
		caveRaidGroupInfo.Init();
		list.Add(caveRaidGroupInfo);
		m_groupInfoListMap.Add(new KeyValuePair<int, List<UnchartedGroupInfo>>(121, list));
	}

	private void InitExpInstance()
	{
		List<UnchartedGroupInfo> list = new List<UnchartedGroupInfo>();
		ExpInstanceGroupInfo expInstanceGroupInfo = new ExpInstanceGroupInfo();
		expInstanceGroupInfo.Init();
		list.Add(expInstanceGroupInfo);
		m_groupInfoListMap.Add(new KeyValuePair<int, List<UnchartedGroupInfo>>(156, list));
	}

	private void InitOldRegion()
	{
		List<UnchartedGroupInfo> list = new List<UnchartedGroupInfo>();
		foreach (KeyValuePair<int, ConfigDataOldRegionCopyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOldRegionCopyInfo())
		{
			if (item.Value.CopyType == OldRegionCopyType.OldRegionCopyType_Team)
			{
				OldRegionGroupInfo oldRegionGroupInfo = new OldRegionGroupInfo();
				oldRegionGroupInfo.Init(item.Value);
				list.Add(oldRegionGroupInfo);
			}
		}
		m_groupInfoListMap.Add(new KeyValuePair<int, List<UnchartedGroupInfo>>(186, list));
	}

	private void InitSoulAbyss()
	{
		List<UnchartedGroupInfo> list = new List<UnchartedGroupInfo>();
		foreach (KeyValuePair<int, ConfigDataAbysslChallengeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataAbysslChallengeLevelInfo())
		{
			SoulAbyssGroupInfo soulAbyssGroupInfo = new SoulAbyssGroupInfo();
			soulAbyssGroupInfo.Init(item.Value);
			list.Add(soulAbyssGroupInfo);
		}
		m_groupInfoListMap.Add(new KeyValuePair<int, List<UnchartedGroupInfo>>(288, list));
	}

	public void UpdateAllState()
	{
		foreach (KeyValuePair<int, List<UnchartedGroupInfo>> item in m_groupInfoListMap)
		{
			UpdateState((GameFunctionType)item.Key);
		}
	}

	public void UpdateOpenedEntrustList()
	{
		UpdateAllState();
		m_openedEntrustList.Clear();
		IEnumerable<int> enumerable = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Wqd();
		if (enumerable == null)
		{
			return;
		}
		foreach (int item in enumerable)
		{
			foreach (EntrustInfo entrust in m_entrustList)
			{
				if (entrust.id == item)
				{
					if (entrust.groupItemInfo != null && entrust.groupItemInfo.isOpened && entrust.groupItemInfo.isUnlocked)
					{
						m_openedEntrustList.Add(entrust);
					}
					break;
				}
			}
		}
	}

	public void UpdateState(GameFunctionType _1)
	{
		List<int> list = null;
		SecretsCopyType secretsCopyType = UnchartedUIUtility.AdaptSecretsCopyType(_1);
		if (secretsCopyType != SecretsCopyType.SecretsCopyType_None)
		{
			list = GameStaticVar.gamePlayer._0024ESD(secretsCopyType);
		}
		List<UnchartedGroupInfo> groupList = GetGroupList(_1);
		if (groupList == null)
		{
			return;
		}
		foreach (UnchartedGroupInfo item in groupList)
		{
			item.UpdateState(list);
		}
	}

	public List<UnchartedGroupInfo> GetGroupList(GameFunctionType _1)
	{
		foreach (KeyValuePair<int, List<UnchartedGroupInfo>> item in m_groupInfoListMap)
		{
			if (item.Key == (int)_1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public UnchartedGroupInfo GetGroupInfo(GameFunctionType _1)
	{
		return GetGroupInfo(_1, 0);
	}

	public UnchartedGroupInfo GetGroupInfo(GameFunctionType _1, int _1)
	{
		List<UnchartedGroupInfo> groupList = GetGroupList(_1);
		if (groupList != null)
		{
			foreach (UnchartedGroupInfo item in groupList)
			{
				if (item.id == _1)
				{
					return item;
				}
			}
		}
		return null;
	}

	public UnchartedGroupItemInfo GetGroupItem(GameFunctionType _1, int _1, int _1)
	{
		UnchartedGroupInfo groupInfo = GetGroupInfo(_1, _1);
		if (groupInfo != null)
		{
			foreach (UnchartedGroupItemInfo itemInfo in groupInfo.itemInfoList)
			{
				if (itemInfo.id == _1)
				{
					return itemInfo;
				}
			}
		}
		return null;
	}

	public UnchartedGroupItemInfo GetGroupItem(GameFunctionType _1, int _1)
	{
		foreach (UnchartedGroupInfo group in GetGroupList(_1))
		{
			foreach (UnchartedGroupItemInfo itemInfo in group.itemInfoList)
			{
				if (itemInfo.id == _1)
				{
					return itemInfo;
				}
			}
		}
		return null;
	}

	public UnchartedGroupItemInfo GetRandomGroupItem()
	{
		List<object> list = new List<object>();
		foreach (KeyValuePair<int, List<UnchartedGroupInfo>> item in m_groupInfoListMap)
		{
			UpdateState((GameFunctionType)item.Key);
			foreach (UnchartedGroupInfo item2 in item.Value)
			{
				list.Add(item2);
			}
		}
		UnchartedGroupItemInfo unchartedGroupItemInfo;
		while (true)
		{
			if (list.get_Item(Random.Range(0, list.Count)) is UnchartedGroupInfo { isOpened: not false } unchartedGroupInfo)
			{
				unchartedGroupItemInfo = unchartedGroupInfo.itemInfoList.get_Item(Random.Range(0, unchartedGroupInfo.itemInfoList.Count));
				if (unchartedGroupItemInfo.isOpened)
				{
					break;
				}
			}
		}
		return unchartedGroupItemInfo;
	}

	public EntrustInfo GetEntrustInfoById(int _1)
	{
		foreach (EntrustInfo entrust in m_entrustList)
		{
			if (entrust.id == _1)
			{
				return entrust;
			}
		}
		return null;
	}

	public EntrustInfo GetEntrustInfoByUnchartedItem(UnchartedGroupItemInfo _1)
	{
		foreach (EntrustInfo entrust in m_entrustList)
		{
			if (entrust.groupItemInfo == _1)
			{
				return entrust;
			}
		}
		return null;
	}

	public EntrustInfo GetOpenedEntrustInfoByUnchartedItem(UnchartedGroupItemInfo _1)
	{
		foreach (EntrustInfo openedEntrust in m_openedEntrustList)
		{
			if (openedEntrust.groupItemInfo == _1)
			{
				return openedEntrust;
			}
		}
		return null;
	}

	public int GetArrestWarrantMaxCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataSecretsDailyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSecretsDailyInfo())
		{
			if (item.Value.Type == SecretsCopyType.SecretsCopyType_ArrestWarrant)
			{
				num = item.Value.TicketItemId;
			}
		}
		if (num > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
			if (configDataItemInfo != null)
			{
				return configDataItemInfo.BagMaxCount;
			}
		}
		return 0;
	}
}
