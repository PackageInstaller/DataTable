using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameFaBaoMissionListUIController : UIControllerBase
{
	public class MissionUIData
	{
		public int sortLayer;

		public ConfigDataMissionInfo missionCfg;

		public ILBGamePlayerProcessingMissionBase mission;

		public int id
		{
			get
			{
				if (missionCfg == null)
				{
					return 0;
				}
				return missionCfg.ID;
			}
		}
	}

	private SpineActor m_fabaoSpine;

	private List<MissionUIData> m_missionDatas = new List<MissionUIData>(10);

	[AutoBind("./SpineItem/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup;

	[AutoBind("./SpineItem/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleTxt;

	[AutoBind("./SpineItem/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummy;

	[AutoBind("./SpineItem/LeftScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_missionScrollRect;

	[AutoBind("./SpineItem/LeftScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_objPool;

	[AutoBind("./SpineItem/LeftScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemPrefab;

	[AutoBind("./SpineItem/EmptyImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyImg;

	[AutoBind("./SpineItem/EmptyText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyTip;

	public ProjectUPlayerContext playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public int faBaoID { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_objPool.EventOnPoolObjectCreated += OnItemCreate;
		m_objPool.CreatePools();
		m_missionItemPrefab.SetActiveSafely(_1: false);
	}

	public override void Clear()
	{
		base.Clear();
		if (m_fabaoSpine != null)
		{
			Object.Destroy(m_fabaoSpine.gameObject);
			m_fabaoSpine = null;
		}
	}

	public void RefreshView(int _1, bool _1)
	{
		faBaoID = _1;
		UpdateMissionData();
		RefreshName();
		RefreshListView(_1);
	}

	private void RefreshName()
	{
		bool flag = faBaoID > 0;
		m_emptyImg.SetActiveSafely(!flag);
		m_titleGroup.SetActiveSafely(flag);
		m_spineDummy.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(faBaoID);
		if (configDataFaBaoInfo != null)
		{
			m_titleTxt.text = configDataFaBaoInfo.Name;
		}
		else
		{
			m_titleTxt.text = "";
		}
		if (configDataFaBaoInfo != null)
		{
			m_titleTxt.text = configDataFaBaoInfo.Name;
			if (m_fabaoSpine != null)
			{
				Object.Destroy(m_fabaoSpine.gameObject);
			}
			m_fabaoSpine = FaBaoUtility.CreateSpine(configDataFaBaoInfo.Spine, m_spineDummy);
		}
		else
		{
			m_titleTxt.text = "";
			if (m_fabaoSpine != null)
			{
				Object.Destroy(m_fabaoSpine.gameObject);
				m_fabaoSpine = null;
			}
		}
	}

	private void RefreshListView(bool _1 = true)
	{
		bool flag = faBaoID > 0;
		m_emptyTip.SetActiveSafely(!flag);
		m_missionScrollRect.SetActiveSafely(flag);
		if (flag)
		{
			m_missionScrollRect.totalCount = m_missionDatas.Count;
			m_missionScrollRect.RefillCells((!_1) ? m_missionScrollRect.StartItemIndex : 0, _1);
		}
	}

	private void OnItemCreate(string _1, GameObject _1)
	{
		FlopGameFaBaoMissionItemUIController flopGameFaBaoMissionItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameFaBaoMissionItemUIController>(_1);
		flopGameFaBaoMissionItemUIController.EventOnItemUpdate += OnItemUpdate;
		flopGameFaBaoMissionItemUIController.EventOnItemClick += OnItemClick;
	}

	private void OnItemUpdate(FlopGameFaBaoMissionItemUIController _1)
	{
		if ((bool)_1)
		{
			MissionUIData valueSafely = m_missionDatas.GetValueSafely(_1.ItemIndex);
			_1.RefreshView(valueSafely);
		}
	}

	private void OnItemClick(FlopGameFaBaoMissionItemUIController _1)
	{
		_ = _1 == null;
	}

	private void UpdateMissionData()
	{
		m_missionDatas.Clear();
		if (faBaoID <= 0)
		{
			return;
		}
		ConfigDataTearlessGateFaBaoFacultyInfo configDataTearlessGateFaBaoFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(faBaoID);
		if (configDataTearlessGateFaBaoFacultyInfo == null || configDataTearlessGateFaBaoFacultyInfo.MissionIds.Count == 0)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>(configDataTearlessGateFaBaoFacultyInfo.MissionIds);
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024lxD(MissionType.MissionType_TearlessGateFaBao))
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024RHe();
			if (configDataMissionInfo != null && (item._0024tHe() || !configDataMissionInfo.IsClientHide) && hashSet.Contains(item._0024SHe()))
			{
				MissionUIData missionUIData = new MissionUIData();
				m_missionDatas.Add(missionUIData);
				missionUIData.mission = item;
				missionUIData.missionCfg = item._0024RHe();
				missionUIData.sortLayer = ((!item._0024tHe()) ? 1 : 2);
			}
		}
		foreach (int item2 in playerContext.GamePlayer._0024LxD())
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo2 != null && hashSet.Contains(item2))
			{
				MissionUIData missionUIData2 = new MissionUIData();
				m_missionDatas.Add(missionUIData2);
				missionUIData2.missionCfg = configDataMissionInfo2;
				missionUIData2.sortLayer = 3;
			}
		}
		m_missionDatas.Sort(MissionSorter);
	}

	private void UpdateDatas()
	{
		UpdateMissionData((faBaoID == 1001) ? MissionType.MissionType_DailyMission : MissionType.MissionType_Achievements);
	}

	private void UpdateMissionData(MissionType _1)
	{
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		List<ILBGamePlayerProcessingMissionBase> list2 = new List<ILBGamePlayerProcessingMissionBase>();
		List<ConfigDataMissionInfo> list3 = new List<ConfigDataMissionInfo>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary2 = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024KxD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024RHe();
			if (configDataMissionInfo == null || configDataMissionInfo.MissionType != _1 || (!item._0024tHe() && configDataMissionInfo.IsClientHide))
			{
				continue;
			}
			if (item._0024tHe())
			{
				int groupId = configDataMissionInfo.GroupId;
				if (groupId != 0)
				{
					if (dictionary.TryGetValue(groupId, out var value))
					{
						if (value._0024SHe() > configDataMissionInfo.ID)
						{
							dictionary.set_Item(groupId, item);
						}
					}
					else
					{
						dictionary.Add(groupId, item);
					}
				}
				else
				{
					list2.Add(item);
				}
				continue;
			}
			int groupId2 = configDataMissionInfo.GroupId;
			if (groupId2 != 0)
			{
				if (dictionary2.TryGetValue(groupId2, out var value2))
				{
					if (value2._0024SHe() > configDataMissionInfo.ID)
					{
						dictionary2.Add(groupId2, item);
					}
				}
				else
				{
					dictionary2.Add(groupId2, item);
				}
			}
			else
			{
				list.Add(item);
			}
		}
		list2.AddRange(dictionary.Values);
		list2.Sort(Compare);
		list.AddRange(dictionary2.Values);
		list.Sort(Compare);
		foreach (int item2 in playerContext.GamePlayer._0024LxD())
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo2 != null && configDataMissionInfo2.MissionType == _1)
			{
				list3.Add(configDataMissionInfo2);
			}
		}
		m_missionDatas.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			MissionUIData missionUIData = new MissionUIData();
			m_missionDatas.Add(missionUIData);
			missionUIData.mission = list.get_Item(i);
			missionUIData.missionCfg = missionUIData.mission._0024RHe();
			missionUIData.sortLayer = 1;
		}
		for (int j = 0; j < list2.Count; j++)
		{
			MissionUIData missionUIData2 = new MissionUIData();
			m_missionDatas.Add(missionUIData2);
			missionUIData2.mission = list2.get_Item(j);
			missionUIData2.missionCfg = missionUIData2.mission._0024RHe();
			missionUIData2.sortLayer = 2;
		}
		for (int k = 0; k < list3.Count; k++)
		{
			MissionUIData missionUIData3 = new MissionUIData();
			m_missionDatas.Add(missionUIData3);
			missionUIData3.missionCfg = list3.get_Item(k);
			missionUIData3.sortLayer = 3;
		}
	}

	private int Compare(ILBGamePlayerProcessingMissionBase _1, ILBGamePlayerProcessingMissionBase _1)
	{
		int num = _1._0024RHe().MissionType - _1._0024RHe().MissionType;
		if (num != 0)
		{
			return num;
		}
		int num2 = _1._0024RHe().SortId - _1._0024RHe().SortId;
		if (num2 != 0)
		{
			return num2;
		}
		return _1._0024SHe() - _1._0024SHe();
	}

	private int MissionSorter(MissionUIData _1, MissionUIData _1)
	{
		if (_1 == null)
		{
			return -1;
		}
		if (_1 == null)
		{
			return 1;
		}
		if (_1.sortLayer != _1.sortLayer)
		{
			return _1.sortLayer - _1.sortLayer;
		}
		if (_1.missionCfg == null)
		{
			return -1;
		}
		if (_1.missionCfg == null)
		{
			return 1;
		}
		if (_1.missionCfg.SortId != _1.missionCfg.SortId)
		{
			return _1.missionCfg.SortId - _1.missionCfg.SortId;
		}
		return _1.missionCfg.ID - _1.missionCfg.ID;
	}
}
