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
		m_missionItemPrefab.SetActiveSafely(p2: false);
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

	public void RefreshView(int p1, bool p2)
	{
		faBaoID = p1;
		UpdateMissionData();
		RefreshName();
		RefreshListView(p2);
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

	private void RefreshListView(bool p1 = true)
	{
		bool flag = faBaoID > 0;
		m_emptyTip.SetActiveSafely(!flag);
		m_missionScrollRect.SetActiveSafely(flag);
		if (flag)
		{
			m_missionScrollRect.totalCount = m_missionDatas.Count;
			m_missionScrollRect.RefillCells((!p1) ? m_missionScrollRect.StartItemIndex : 0, p1);
		}
	}

	private void OnItemCreate(string p1, GameObject p2)
	{
		FlopGameFaBaoMissionItemUIController flopGameFaBaoMissionItemUIController = GameObjectUtility.AddControllerToGameObject<FlopGameFaBaoMissionItemUIController>(p2);
		flopGameFaBaoMissionItemUIController.EventOnItemUpdate += OnItemUpdate;
		flopGameFaBaoMissionItemUIController.EventOnItemClick += OnItemClick;
	}

	private void OnItemUpdate(FlopGameFaBaoMissionItemUIController p1)
	{
		if ((bool)p1)
		{
			MissionUIData valueSafely = m_missionDatas.GetValueSafely(p1.ItemIndex);
			p1.RefreshView(valueSafely);
		}
	}

	private void OnItemClick(FlopGameFaBaoMissionItemUIController p1)
	{
		_ = p1 == null;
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
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024nyD(MissionType.MissionType_TearlessGateFaBao))
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo != null && (item._0024ije() || !configDataMissionInfo.IsClientHide) && hashSet.Contains(item._0024Hje()))
			{
				MissionUIData missionUIData = new MissionUIData();
				m_missionDatas.Add(missionUIData);
				missionUIData.mission = item;
				missionUIData.missionCfg = item._0024Gje();
				missionUIData.sortLayer = ((!item._0024ije()) ? 1 : 2);
			}
		}
		foreach (int item2 in playerContext.GamePlayer._0024NyD())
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

	private void UpdateMissionData(MissionType p1)
	{
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		List<ILBGamePlayerProcessingMissionBase> list2 = new List<ILBGamePlayerProcessingMissionBase>();
		List<ConfigDataMissionInfo> list3 = new List<ConfigDataMissionInfo>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary2 = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		foreach (ILBGamePlayerProcessingMissionBase item in playerContext.GamePlayer._0024MyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo == null || configDataMissionInfo.MissionType != p1 || (!item._0024ije() && configDataMissionInfo.IsClientHide))
			{
				continue;
			}
			if (item._0024ije())
			{
				int groupId = configDataMissionInfo.GroupId;
				if (groupId != 0)
				{
					if (dictionary.TryGetValue(groupId, out var value))
					{
						if (value._0024Hje() > configDataMissionInfo.ID)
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
					if (value2._0024Hje() > configDataMissionInfo.ID)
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
		foreach (int item2 in playerContext.GamePlayer._0024NyD())
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item2);
			if (configDataMissionInfo2 != null && configDataMissionInfo2.MissionType == p1)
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
			missionUIData.missionCfg = missionUIData.mission._0024Gje();
			missionUIData.sortLayer = 1;
		}
		for (int j = 0; j < list2.Count; j++)
		{
			MissionUIData missionUIData2 = new MissionUIData();
			m_missionDatas.Add(missionUIData2);
			missionUIData2.mission = list2.get_Item(j);
			missionUIData2.missionCfg = missionUIData2.mission._0024Gje();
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

	private int Compare(ILBGamePlayerProcessingMissionBase p1, ILBGamePlayerProcessingMissionBase p2)
	{
		int num = p2._0024Gje().MissionType - p1._0024Gje().MissionType;
		if (num != 0)
		{
			return num;
		}
		int num2 = p1._0024Gje().SortId - p2._0024Gje().SortId;
		if (num2 != 0)
		{
			return num2;
		}
		return p1._0024Hje() - p2._0024Hje();
	}

	private int MissionSorter(MissionUIData p1, MissionUIData p2)
	{
		if (p2 == null)
		{
			return -1;
		}
		if (p1 == null)
		{
			return 1;
		}
		if (p1.sortLayer != p2.sortLayer)
		{
			return p1.sortLayer - p2.sortLayer;
		}
		if (p2.missionCfg == null)
		{
			return -1;
		}
		if (p1.missionCfg == null)
		{
			return 1;
		}
		if (p1.missionCfg.SortId != p2.missionCfg.SortId)
		{
			return p1.missionCfg.SortId - p2.missionCfg.SortId;
		}
		return p1.missionCfg.ID - p2.missionCfg.ID;
	}
}
