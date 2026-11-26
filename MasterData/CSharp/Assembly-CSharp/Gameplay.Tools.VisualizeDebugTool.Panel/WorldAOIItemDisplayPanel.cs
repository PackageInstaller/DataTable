using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class WorldAOIItemDisplayPanel : MonoBehaviour
{
	public class AoiItemInfo : IClass
	{
		public static readonly Dictionary<EItemType, string> itemTypeLabelDic = new Dictionary<EItemType, string>
		{
			{
				EItemType.None,
				"无"
			},
			{
				EItemType.Monster,
				"怪物"
			},
			{
				EItemType.Npc,
				"NPC"
			},
			{
				EItemType.WorldItem,
				"世界物件"
			},
			{
				EItemType.CollectableItem,
				"采集物"
			},
			{
				EItemType.Unknown,
				"未知类型"
			}
		};

		public EItemType itemType;

		public EWorldObjectType worldObjectType;

		public int aoiItemId;

		public int entityId;

		public int worldMapId;

		public int spawnerId;

		public int enemyPackId;

		public int enemyGroupId;

		public int belongPlayableId;

		public string gameObjectName;

		public bool createdByPlayable;

		public int setPassCall;

		public float distance;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			itemType = EItemType.None;
			worldObjectType = EWorldObjectType.None;
			aoiItemId = 0;
			entityId = 0;
			worldMapId = 0;
			spawnerId = 0;
			enemyPackId = 0;
			enemyGroupId = 0;
			belongPlayableId = 0;
			gameObjectName = null;
			createdByPlayable = false;
			setPassCall = 0;
			distance = 0f;
		}
	}

	public enum EItemType
	{
		None,
		Monster,
		Npc,
		WorldItem,
		CollectableItem,
		Unknown
	}

	public enum ETittleReferenceField
	{
		None,
		AoiItemId,
		ItemType,
		WorldObjectType,
		EntityId,
		WorldMapId,
		SpawnerId,
		EnemyPackId,
		EnemyGroupId,
		BelongPlayableId,
		GameObjectName,
		CreatedByPlayable,
		SetPassCall
	}

	public enum ESortOrder
	{
		Ascending,
		Descending
	}

	private static string m_PersistentPath;

	private Dictionary<ETittleReferenceField, UnityAction> m_SortActionDic;

	public GameObject rowPref;

	public RectTransform viewPortContent;

	public ScrollRect scrollRect;

	public TMP_Dropdown filterDropDown;

	public InputField updateInterval;

	public LToggle fullRefreshPauseToggle;

	public TextMeshProUGUI filteredItemTotalSetPass;

	public LButton exportInfoCSVButton;

	public List<Button> tittleButtons;

	public Button sortByDistanceBtn;

	public TextMeshProUGUI sortByDistanceText;

	private int m_FilteredItemTotalSetPass;

	private List<AOIItemDebugRowView> m_RowPool;

	private List<AoiItemInfo> m_AoiItemInfos;

	private List<AoiItemInfo> m_DisplayInfos;

	private ETittleReferenceField m_SortTittleReference;

	private bool m_SortByDistance;

	private ESortOrder m_SortOrder;

	private EItemType m_FilterItemType;

	private float m_RowHeight;

	private float m_FullRefreshTimer;

	private float m_FullRefreshInterval = 0.2f;

	private bool m_FullRefreshPaused;

	private static string PersistentPath
	{
		get
		{
			if (string.IsNullOrEmpty(m_PersistentPath))
			{
				m_PersistentPath = Path.Combine(Application.dataPath, "../PersistentDataPath");
				if (!Directory.Exists(m_PersistentPath))
				{
					Directory.CreateDirectory(m_PersistentPath);
				}
			}
			return m_PersistentPath;
		}
	}

	public void Awake()
	{
		m_RowPool = new List<AOIItemDebugRowView>();
		m_AoiItemInfos = new List<AoiItemInfo>();
		m_DisplayInfos = new List<AoiItemInfo>();
		m_SortActionDic = new Dictionary<ETittleReferenceField, UnityAction>();
		foreach (object value in Enum.GetValues(typeof(ETittleReferenceField)))
		{
			ETittleReferenceField fieldEnum = (ETittleReferenceField)value;
			if (fieldEnum != ETittleReferenceField.None)
			{
				m_SortActionDic.set_Item(fieldEnum, (UnityAction)(() =>
				{
					SortByReferenceField(fieldEnum);
				}));
			}
		}
		InitScrollRect();
		InitTittleButtons();
		InitSortByDistanceButton();
		InitFilterDropdown();
		InitRefreshPauseToggle();
		InitExportCSVButton();
	}

	public void OnDestroy()
	{
		m_RowPool = null;
		RecycleAllItemInfos();
		m_AoiItemInfos = null;
		m_DisplayInfos.Clear();
		m_DisplayInfos = null;
		m_SortActionDic.Clear();
	}

	public void OnEnable()
	{
		if (rowPref != null)
		{
			m_RowHeight = rowPref.GetComponent<RectTransform>().rect.height;
		}
		FullRefresh();
	}

	public void OnDisable()
	{
	}

	public void Update()
	{
		if (!m_FullRefreshPaused)
		{
			m_FullRefreshTimer += Time.deltaTime;
			if (m_FullRefreshTimer >= m_FullRefreshInterval)
			{
				FullRefresh();
			}
		}
	}

	public void FullRefresh()
	{
		UpdateItemInfos();
		FilterDisplayInfo();
		SortByCurrentSetting();
		RefreshSetPassCallUI();
		RefreshSortByDistanceBtnUI();
		RefreshUIDisplay();
		m_FullRefreshTimer = 0f;
	}

	private void InitRefreshPauseToggle()
	{
		if (fullRefreshPauseToggle == null)
		{
			MJLog.LogError("Aoi范围内物件debug panel暂停更新toggle未设置", ELogModule.GM);
			return;
		}
		fullRefreshPauseToggle.onValueChanged.RemoveAllListeners();
		fullRefreshPauseToggle.isOn = m_FullRefreshPaused;
		fullRefreshPauseToggle.onValueChanged.AddListener(SetRefreshPaused);
	}

	private void SetRefreshPaused(bool newValue)
	{
		m_FullRefreshPaused = newValue;
	}

	private void InitScrollRect()
	{
		if (scrollRect == null)
		{
			MJLog.LogError("Aoi范围内物件debug panel信息显示区域scrollRect未配置", ELogModule.GM);
			return;
		}
		scrollRect.onValueChanged.RemoveAllListeners();
		scrollRect.onValueChanged.AddListener(OnScrollRectValueChanged);
	}

	private void EnsureHaveEnoughRow(int rowCount)
	{
		if (m_RowPool.Count >= rowCount)
		{
			return;
		}
		if (rowPref == null)
		{
			MJLog.LogError("行UI prefab引用为空!增加行数量失败！", ELogModule.World);
			return;
		}
		if (rowPref.GetComponent<AOIItemDebugRowView>() == null)
		{
			MJLog.LogError("行UI prefab不含DebugRowView组件!增加行数量失败！", ELogModule.World);
			return;
		}
		for (int i = m_RowPool.Count; i < rowCount; i++)
		{
			AOIItemDebugRowView component = UnityEngine.Object.Instantiate(rowPref, viewPortContent).GetComponent<AOIItemDebugRowView>();
			m_RowPool.Add(component);
		}
	}

	private void SetItemInfoWithInstanceCreateData(AoiItemInfo info, ref WorldInstanceCreationData baseData)
	{
		info.spawnerId = baseData.spawnerId;
		info.worldObjectType = baseData.objectType;
		info.setPassCall = TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>.GetInstance().GetDataWithInstanceId(TDWorldInstanceDebugTable.EInstanceIdType.SpawnerId, baseData.spawnerId).lOD2SetPassCall;
		ulong worldUnitId = baseData.worldUnitId;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(worldUnitId);
		if (worldUnit != null)
		{
			info.worldMapId = worldUnit.WorldMapId;
		}
	}

	private void UpdateItemInfos()
	{
		RecycleAllItemInfos();
		IReadOnlyDictionary<int, AOIItemBase> readOnlyDictionary = AzurWorld.AOI?.GetRangeCheckDict();
		if (readOnlyDictionary == null || readOnlyDictionary.Count == 0)
		{
			return;
		}
		AliveData data = EntityManager.ControllingEntity.GetData<AliveData>();
		foreach (AOIItemBase value in readOnlyDictionary.Values)
		{
			EAOILogicType logicType = value.GetLogicType();
			if (logicType == EAOILogicType.BriefItem || logicType == EAOILogicType.EEP || logicType == EAOILogicType.EMP || logicType == EAOILogicType.PlayableUnit || logicType == EAOILogicType.RangeCheck || logicType == EAOILogicType.STP || logicType == EAOILogicType.GameObject || logicType == EAOILogicType.SimplifiedNpc || !value.IsEntityCreated())
			{
				continue;
			}
			AoiItemInfo aoiItemInfo = ClassManager.Get<AoiItemInfo>();
			aoiItemInfo.aoiItemId = value.GetSID();
			aoiItemInfo.createdByPlayable = value.GetCreateSource() == EAOIItemCreateSource.Playable;
			aoiItemInfo.entityId = value.GetEntityID();
			AliveData aliveData = EntityManager.GetAliveEntity(aoiItemInfo.entityId)?.GetData<AliveData>();
			if (aliveData != null)
			{
				aoiItemInfo.gameObjectName = aliveData.transform.name;
				if (data != null)
				{
					aoiItemInfo.distance = Vector3.Distance(data.transform.position, aliveData.transform.position);
				}
			}
			switch (logicType)
			{
			case EAOILogicType.Item:
			{
				if (!(value is AOIItemEntityItem aOIItemEntityItem))
				{
					ClassManager.Free(aoiItemInfo);
					continue;
				}
				WorldInstanceCreationData baseData2 = aOIItemEntityItem.GetUserData();
				SetItemInfoWithInstanceCreateData(aoiItemInfo, ref baseData2);
				if (aoiItemInfo.worldObjectType == EWorldObjectType.BreakableItem)
				{
					aoiItemInfo.itemType = EItemType.CollectableItem;
				}
				else
				{
					aoiItemInfo.itemType = EItemType.WorldItem;
				}
				break;
			}
			case EAOILogicType.Npc:
			{
				if (!(value is AOIItemNPC aOIItemNPC))
				{
					ClassManager.Free(aoiItemInfo);
					continue;
				}
				WorldInstanceCreationData baseData3 = aOIItemNPC.GetUserData();
				SetItemInfoWithInstanceCreateData(aoiItemInfo, ref baseData3);
				aoiItemInfo.itemType = EItemType.Npc;
				break;
			}
			case EAOILogicType.Enemy:
			{
				if (!(value is AOIItemEnemy aOIItemEnemy))
				{
					ClassManager.Free(aoiItemInfo);
					continue;
				}
				EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(aOIItemEnemy.GetEnemyUnitKey());
				if (enemyUnit?.BelongGroup == null)
				{
					continue;
				}
				WorldEntity worldEntity = enemyUnit.Entity?.GetEntity<WorldEntity>();
				if (worldEntity == null)
				{
					continue;
				}
				TDEnemyPack data2 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(enemyUnit.EnemyPackId);
				aoiItemInfo.setPassCall = TDBaseTable<TDWorldInstanceDebugTable, TDWorldInstanceDebug, int>.GetInstance().GetDataWithInstanceId(TDWorldInstanceDebugTable.EInstanceIdType.EnemyId, data2.enemyId).lOD2SetPassCall;
				aoiItemInfo.gameObjectName = worldEntity.data.transform.name;
				aoiItemInfo.worldObjectType = worldEntity.worldData.worldType;
				aoiItemInfo.spawnerId = enemyUnit.BelongGroup.SpawnerId;
				aoiItemInfo.enemyPackId = enemyUnit.EnemyPackId;
				aoiItemInfo.enemyGroupId = enemyUnit.BelongGroup.GroupID;
				aoiItemInfo.itemType = EItemType.Monster;
				break;
			}
			case EAOILogicType.PlayableObject:
			{
				if (!(value is AOIItem_PlayableObject aOIItem_PlayableObject))
				{
					ClassManager.Free(aoiItemInfo);
					continue;
				}
				PlayableObjectEntityCreateData playableObjectCreateData = aOIItem_PlayableObject.GetPlayableObjectCreateData();
				int unitId = playableObjectCreateData.unitId;
				if (AzurWorld.PlayableUnitMgr.GetUnit(unitId) == null)
				{
					continue;
				}
				WorldInstanceCreationData baseData = playableObjectCreateData.worldInstanceCreationData;
				SetItemInfoWithInstanceCreateData(aoiItemInfo, ref baseData);
				aoiItemInfo.belongPlayableId = unitId;
				if (aoiItemInfo.worldObjectType == EWorldObjectType.BreakableItem)
				{
					aoiItemInfo.itemType = EItemType.CollectableItem;
				}
				else if (aoiItemInfo.worldObjectType == EWorldObjectType.Npc || aoiItemInfo.worldObjectType == EWorldObjectType.NpcKiBo)
				{
					aoiItemInfo.itemType = EItemType.Npc;
				}
				else
				{
					aoiItemInfo.itemType = EItemType.WorldItem;
				}
				break;
			}
			}
			m_AoiItemInfos.Add(aoiItemInfo);
		}
	}

	private void RecycleAllItemInfos()
	{
		foreach (AoiItemInfo aoiItemInfo in m_AoiItemInfos)
		{
			ClassManager.Free(aoiItemInfo);
		}
		m_AoiItemInfos.Clear();
	}

	private void OnScrollRectValueChanged(Vector2 normalizedPos)
	{
		RefreshUIDisplay();
	}

	private void RefreshSetPassCallUI()
	{
		filteredItemTotalSetPass.SetText("{0}", m_FilteredItemTotalSetPass);
	}

	private void RefreshScrollRectUI()
	{
		float y = (float)m_DisplayInfos.Count * m_RowHeight;
		viewPortContent.sizeDelta = new Vector2(viewPortContent.sizeDelta.x, y);
		int rowCount = Mathf.CeilToInt(scrollRect.viewport.rect.height / m_RowHeight) + 2;
		EnsureHaveEnoughRow(rowCount);
	}

	private void RefreshSortByDistanceBtnUI()
	{
		if (m_SortByDistance)
		{
			if (m_SortOrder == ESortOrder.Ascending)
			{
				sortByDistanceText.SetText("距离排序(近)");
			}
			else
			{
				sortByDistanceText.SetText("距离排序(远)");
			}
		}
		else
		{
			sortByDistanceText.SetText("距离排序");
		}
	}

	private void RefreshRowUI()
	{
		int value = Mathf.FloorToInt(viewPortContent.anchoredPosition.y / m_RowHeight);
		value = Mathf.Clamp(value, 0, m_DisplayInfos.Count - 1);
		for (int i = 0; i < m_RowPool.Count; i++)
		{
			int num = value + i;
			if (num >= m_DisplayInfos.Count)
			{
				m_RowPool.get_Item(i).gameObject.SetActive(value: false);
				continue;
			}
			m_RowPool.get_Item(i).Populate(m_DisplayInfos.get_Item(num));
			m_RowPool.get_Item(i).SetPositionY((float)num * m_RowHeight);
			m_RowPool.get_Item(i).gameObject.SetActive(value: true);
		}
	}

	private void RefreshUIDisplay()
	{
		Canvas.ForceUpdateCanvases();
		RefreshScrollRectUI();
		RefreshRowUI();
	}

	private void InitTittleButtons()
	{
		if (tittleButtons == null || tittleButtons.Count == 0)
		{
			MJLog.LogError("Aoi范围内物件debug panel标题行未配置", ELogModule.GM);
			return;
		}
		for (int i = 0; i < tittleButtons.Count; i++)
		{
			Button button = tittleButtons.get_Item(i);
			if (button == null)
			{
				MJLog.LogError("Aoi范围内物件debug panel标题行第{0}个按键未配置", i + 1, ELogModule.GM);
				continue;
			}
			ETittleReferenceField key = (ETittleReferenceField)(i + 1);
			if (m_SortActionDic.TryGetValue(key, out var value))
			{
				button.onClick.RemoveAllListeners();
				button.onClick.AddListener(value);
			}
		}
	}

	private void InitSortByDistanceButton()
	{
		if (sortByDistanceBtn == null)
		{
			MJLog.LogError("Aoi范围内物件debug panel距离排序按键未配置", ELogModule.GM);
			return;
		}
		sortByDistanceBtn.onClick.RemoveAllListeners();
		sortByDistanceBtn.onClick.AddListener(SortByDistance);
	}

	private void SortByReferenceField(ETittleReferenceField field)
	{
		if (field != ETittleReferenceField.None)
		{
			m_SortByDistance = false;
			if (m_SortTittleReference == field)
			{
				m_SortOrder = ((m_SortOrder == ESortOrder.Ascending) ? ESortOrder.Descending : ESortOrder.Ascending);
			}
			else
			{
				m_SortTittleReference = field;
				m_SortOrder = ESortOrder.Ascending;
			}
			SortByCurrentSetting();
			RefreshSortByDistanceBtnUI();
			RefreshUIDisplay();
		}
	}

	private void SortByDistance()
	{
		m_SortTittleReference = ETittleReferenceField.None;
		if (!m_SortByDistance)
		{
			m_SortOrder = ESortOrder.Ascending;
		}
		else
		{
			m_SortOrder = ((m_SortOrder == ESortOrder.Ascending) ? ESortOrder.Descending : ESortOrder.Ascending);
		}
		m_SortByDistance = true;
		SortByCurrentSetting();
		RefreshSortByDistanceBtnUI();
		RefreshUIDisplay();
	}

	private void SortByCurrentSetting()
	{
		switch (m_SortTittleReference)
		{
		case ETittleReferenceField.ItemType:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.itemType.CompareTo(y.itemType))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.itemType.CompareTo(x.itemType))));
			break;
		case ETittleReferenceField.WorldObjectType:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.worldObjectType.CompareTo(y.worldObjectType))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.worldObjectType.CompareTo(x.worldObjectType))));
			break;
		case ETittleReferenceField.AoiItemId:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.aoiItemId.CompareTo(y.aoiItemId))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.aoiItemId.CompareTo(x.aoiItemId))));
			break;
		case ETittleReferenceField.EntityId:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.entityId.CompareTo(y.entityId))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.entityId.CompareTo(x.entityId))));
			break;
		case ETittleReferenceField.WorldMapId:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.worldMapId.CompareTo(y.worldMapId))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.worldMapId.CompareTo(x.worldMapId))));
			break;
		case ETittleReferenceField.SpawnerId:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.spawnerId.CompareTo(y.spawnerId))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.spawnerId.CompareTo(x.spawnerId))));
			break;
		case ETittleReferenceField.EnemyPackId:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.enemyPackId.CompareTo(y.enemyPackId))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.enemyPackId.CompareTo(x.enemyPackId))));
			break;
		case ETittleReferenceField.EnemyGroupId:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.enemyGroupId.CompareTo(y.enemyGroupId))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.enemyGroupId.CompareTo(x.enemyGroupId))));
			break;
		case ETittleReferenceField.BelongPlayableId:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.belongPlayableId.CompareTo(y.belongPlayableId))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.belongPlayableId.CompareTo(x.belongPlayableId))));
			break;
		case ETittleReferenceField.GameObjectName:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => string.Compare(x.gameObjectName, y.gameObjectName, StringComparison.Ordinal))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => string.Compare(y.gameObjectName, x.gameObjectName, StringComparison.Ordinal))));
			break;
		case ETittleReferenceField.CreatedByPlayable:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.createdByPlayable.CompareTo(y.createdByPlayable))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.createdByPlayable.CompareTo(x.createdByPlayable))));
			break;
		case ETittleReferenceField.SetPassCall:
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.setPassCall.CompareTo(y.setPassCall))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.setPassCall.CompareTo(x.setPassCall))));
			break;
		}
		if (m_SortByDistance)
		{
			m_DisplayInfos.Sort((m_SortOrder == ESortOrder.Ascending) ? ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => x.distance.CompareTo(y.distance))) : ((Comparison<AoiItemInfo>)((AoiItemInfo x, AoiItemInfo y) => y.distance.CompareTo(x.distance))));
		}
	}

	private void InitFilterDropdown()
	{
		if (filterDropDown == null)
		{
			MJLog.LogError("Aoi范围内物件debug panel过滤下拉框未配置", ELogModule.GM);
			return;
		}
		filterDropDown.ClearOptions();
		filterDropDown.AddOptions(Enum.GetNames(typeof(EItemType)).ToList());
		filterDropDown.value = (int)m_FilterItemType;
		filterDropDown.RefreshShownValue();
		filterDropDown.onValueChanged.RemoveAllListeners();
		filterDropDown.onValueChanged.AddListener(OnFilterDropdownChanged);
	}

	private void OnFilterDropdownChanged(int dropdownIndex)
	{
		m_FilterItemType = (EItemType)dropdownIndex;
		FilterDisplayInfo();
		SortByCurrentSetting();
		RefreshSetPassCallUI();
		RefreshUIDisplay();
	}

	private void FilterDisplayInfo()
	{
		m_DisplayInfos.Clear();
		m_FilteredItemTotalSetPass = 0;
		if (m_FilterItemType == EItemType.None)
		{
			foreach (AoiItemInfo aoiItemInfo in m_AoiItemInfos)
			{
				m_DisplayInfos.Add(aoiItemInfo);
				m_FilteredItemTotalSetPass += aoiItemInfo.setPassCall;
			}
			return;
		}
		foreach (AoiItemInfo aoiItemInfo2 in m_AoiItemInfos)
		{
			if (m_FilterItemType == aoiItemInfo2.itemType)
			{
				m_DisplayInfos.Add(aoiItemInfo2);
				m_FilteredItemTotalSetPass += aoiItemInfo2.setPassCall;
			}
		}
	}

	private void InitExportCSVButton()
	{
		if (exportInfoCSVButton == null)
		{
			MJLog.LogError("Aoi范围内物件debug panel导出CSV button未设置", ELogModule.GM);
			return;
		}
		exportInfoCSVButton.onClick.RemoveAllListeners();
		exportInfoCSVButton.onClick.AddListener(ExportToCsv);
	}

	private void ExportToCsv()
	{
		if (m_AoiItemInfos.Count == 0)
		{
			return;
		}
		string path = string.Format($"{PersistentPath}/AoiInfo/MJAoiItemInfo_{DateTime.Now:yyyy_MMdd_HHmm_ss}.csv");
		string directoryName = Path.GetDirectoryName(path);
		if (string.IsNullOrEmpty(directoryName))
		{
			return;
		}
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using StreamWriter streamWriter = new StreamWriter(path);
		int num = 0;
		int num2 = 0;
		Dictionary<EItemType, List<AoiItemInfo>> dictionary = CollectionPool<Dictionary<EItemType, List<AoiItemInfo>>, KeyValuePair<EItemType, List<AoiItemInfo>>>.Get();
		dictionary.Clear();
		foreach (EItemType value4 in Enum.GetValues(typeof(EItemType)))
		{
			if (value4 != EItemType.None)
			{
				List<AoiItemInfo> list = CollectionPool<List<AoiItemInfo>, AoiItemInfo>.Get();
				list.Clear();
				dictionary.Add(value4, list);
			}
		}
		foreach (AoiItemInfo aoiItemInfo in m_AoiItemInfos)
		{
			if (dictionary.TryGetValue(aoiItemInfo.itemType, out var value))
			{
				value.Add(aoiItemInfo);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Clear();
		stringBuilder.Append("Index");
		string[] names = Enum.GetNames(typeof(ETittleReferenceField));
		for (int i = 1; i < names.Length; i++)
		{
			string value2 = names[i];
			stringBuilder.Append(',');
			stringBuilder.Append(value2);
		}
		streamWriter.WriteLine(stringBuilder);
		streamWriter.WriteLine();
		int num3 = 1;
		foreach (KeyValuePair<EItemType, List<AoiItemInfo>> item in dictionary)
		{
			List<AoiItemInfo> value3 = item.Value;
			if (value3 == null || value3.Count == 0)
			{
				streamWriter.WriteLine(",物件种类为{0}没有创建出的AOI item", item.Key);
				continue;
			}
			num2 = 0;
			value3.Sort((AoiItemInfo x, AoiItemInfo y) => x.itemType.CompareTo(y.itemType));
			foreach (AoiItemInfo item2 in value3)
			{
				num2 += item2.setPassCall;
				stringBuilder.Clear();
				stringBuilder.Append(num3);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.aoiItemId);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.itemType);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.worldObjectType);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.entityId);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.worldMapId);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.spawnerId);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.enemyPackId);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.enemyGroupId);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.belongPlayableId);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.gameObjectName);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.createdByPlayable);
				stringBuilder.Append(',');
				stringBuilder.Append(item2.setPassCall);
				streamWriter.WriteLine(stringBuilder);
				num3++;
			}
			num += num2;
			streamWriter.WriteLine(",物件种类:,{0},总setPassCall:,{1}", item.Key, num2);
		}
		streamWriter.WriteLine(",全物件总setPassCall:,{0}", num);
		foreach (List<AoiItemInfo> value5 in dictionary.Values)
		{
			value5.Clear();
			CollectionPool<List<AoiItemInfo>, AoiItemInfo>.Release(value5);
		}
		CollectionPool<Dictionary<EItemType, List<AoiItemInfo>>, KeyValuePair<EItemType, List<AoiItemInfo>>>.Release(dictionary);
	}
}
