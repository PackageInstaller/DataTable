using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleIndicator : UIModule
{
	private struct IndicatorShowData
	{
		public CellIndicatorPoint script;

		public bool isLoading;

		public uint instanceId;
	}

	private TimerComponent _timer;

	private LuaTable _settingStore = LuaShitManager.GetTable("L_SettingStore");

	private bool _settingShow;

	private bool _isDestroy;

	private RectTransform _showRect;

	private RectTransform _recycleRect;

	private const int MaxRecyclePoolSize = 32;

	private List<CellIndicatorPoint> _recycleList = new List<CellIndicatorPoint>();

	private List<CellIndicatorPoint> _showDataList = new List<CellIndicatorPoint>();

	private List<uint> _instanceList = new List<uint>();

	private List<int> _removeIdList = new List<int>();

	private Dictionary<int, IndicatorShowData> _showData = new Dictionary<int, IndicatorShowData>();

	private string _indicatorPrefabPath = "UI/Pages/BattlePage/cellIndicatorPoint.prefab";

	public static bool IndicatorLeakFixEnabled { get; set; }

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		_showRect = bind.GetComponent<RectTransform>("showRect");
		_recycleRect = bind.GetComponent<RectTransform>("recycleRect");
		_isDestroy = false;
	}

	public override void OnOpen()
	{
		RegisterListeners();
		_timer.AddTimer("ModuleIndicator", SetTime);
	}

	public override void OnShow()
	{
		_settingShow = GameSettingManager.GetSettingValue(SettingType.IndicatorHud, defaultValue: false);
		if (!_settingShow)
		{
			RecycleAll();
		}
	}

	private void SetTime(float deltaTime)
	{
		if (!_settingShow)
		{
			return;
		}
		Dictionary<int, EntityHandle> monsterEntityDict = AzurWorld.UIBattleDataMgr.GetMonsterEntityDict();
		bool indicatorLeakFixEnabled = IndicatorLeakFixEnabled;
		foreach (EntityHandle value in monsterEntityDict.Values)
		{
			if (value == null)
			{
				continue;
			}
			MonsterEntity entity = value.GetEntity<MonsterEntity>();
			AliveEntity entity2 = value.GetEntity<AliveEntity>();
			if (!indicatorLeakFixEnabled)
			{
				if (entity != null && entity.data.campType == ECampType.Monster && entity.data.controlProperty.show && entity2 != null && entity2.isAlive)
				{
					RefreshMonsterIndicator(entity.data.entityId, entity.GetIndicatorInfo(), entity.data.controlProperty.show);
				}
			}
			else if (entity != null && entity.data.campType == ECampType.Monster)
			{
				if (!entity.data.controlProperty.show || entity2 == null || !entity2.isAlive)
				{
					RecycleCell(entity.data.entityId);
				}
				else
				{
					RefreshMonsterIndicator(entity.data.entityId, entity.GetIndicatorInfo(), isControlShow: true);
				}
			}
		}
		if (indicatorLeakFixEnabled)
		{
			RecycleMissingCells(monsterEntityDict);
		}
		SortShowData();
	}

	private void RecycleMissingCells(Dictionary<int, EntityHandle> monsterEntityInfo)
	{
		if (_showData.Count == 0)
		{
			return;
		}
		_removeIdList.Clear();
		foreach (int key in _showData.Keys)
		{
			if (!monsterEntityInfo.ContainsKey(key))
			{
				_removeIdList.Add(key);
			}
		}
		for (int i = 0; i < _removeIdList.Count; i++)
		{
			RecycleCell(_removeIdList.get_Item(i));
		}
		_removeIdList.Clear();
	}

	private void RefreshMonsterIndicator(int id, MonsterEntity.IndicatorInfo info, bool isControlShow)
	{
		if (!info.isShow || !isControlShow)
		{
			RecycleCell(id);
		}
		else if (_showData.ContainsKey(id) && (_showData.get_Item(id).isLoading || _showData.get_Item(id).script != null))
		{
			if (_showData.get_Item(id).script != null)
			{
				_showData.get_Item(id).script.RefreshView(info, _showRect);
			}
		}
		else
		{
			GetCell(id, info);
		}
	}

	private void SortShowData()
	{
		_showDataList.Clear();
		foreach (IndicatorShowData value2 in _showData.Values)
		{
			if (value2.script != null && !_showDataList.Contains(value2.script))
			{
				_showDataList.Add(value2.script);
			}
		}
		_showDataList.Sort((CellIndicatorPoint a, CellIndicatorPoint b) =>
		{
			float value = (float)(a.indicatorInfo.state * 1000000) - a.indicatorInfo.distance;
			return ((float)(b.indicatorInfo.state * 1000000) - b.indicatorInfo.distance).CompareTo(value);
		});
		for (int num = 0; num < _showDataList.Count; num++)
		{
			if (_showDataList.get_Item(num).gameObject.transform.GetSiblingIndex() != num)
			{
				_showDataList.get_Item(num).gameObject.transform.SetSiblingIndex(num);
			}
		}
	}

	private void GetCell(int id, MonsterEntity.IndicatorInfo info)
	{
		bool enableLeakFix = IndicatorLeakFixEnabled;
		if (enableLeakFix && _showData.ContainsKey(id))
		{
			return;
		}
		if (_recycleList.Count > 0)
		{
			CellIndicatorPoint cellIndicatorPoint = _recycleList.get_Item(0);
			_recycleList.RemoveAt(0);
			cellIndicatorPoint.gameObject.transform.SetParent(_showRect, worldPositionStays: false);
			cellIndicatorPoint.gameObject.ActiveTrans(isActive: true);
			cellIndicatorPoint.RefreshView(info, _showRect);
			_showData.TryAdd(id, new IndicatorShowData
			{
				script = cellIndicatorPoint
			});
		}
		else
		{
			if (_showData.ContainsKey(id))
			{
				return;
			}
			_showData.TryAdd(id, new IndicatorShowData
			{
				isLoading = true
			});
			uint instanceId = PrefabManager.Instance.InstantiateAsync(_indicatorPrefabPath, EAssetOperationModule.UI, (uint num, GameObject go) =>
			{
				if (go == null || !_showData.ContainsKey(id))
				{
					PrefabManager.Instance.Destroy(num);
					if (enableLeakFix && go == null)
					{
						_showData.Remove(id);
					}
				}
				else if (_isDestroy)
				{
					PrefabManager.Instance.Destroy(num);
					if (_showData.ContainsKey(id))
					{
						_showData.Remove(id);
					}
				}
				else
				{
					Dictionary<int, EntityHandle> monsterEntityDict = AzurWorld.UIBattleDataMgr.GetMonsterEntityDict();
					if (!monsterEntityDict.TryGetValue(id, out var value3) || value3 == null || value3.GetEntity<MonsterEntity>() == null || !value3.GetEntity<MonsterEntity>().GetIndicatorInfo().isShow || !value3.GetEntity<MonsterEntity>().data.controlProperty.show)
					{
						PrefabManager.Instance.Destroy(num);
						if (_showData.ContainsKey(id))
						{
							_showData.Remove(id);
						}
					}
					else
					{
						if (!_instanceList.Contains(num))
						{
							_instanceList.Add(num);
						}
						UIModule uIModule = UIEntityRegistry.CreateAndAddEntity(typeof(CellIndicatorPoint), go, (IUIEntity)this) as UIModule;
						if (enableLeakFix)
						{
							if (_showData.TryGetValue(id, out var value4))
							{
								value4.script = uIModule as CellIndicatorPoint;
								value4.isLoading = false;
								_showData.set_Item(id, value4);
							}
							else
							{
								_showData.set_Item(id, new IndicatorShowData
								{
									script = (uIModule as CellIndicatorPoint)
								});
							}
						}
						else if (_showData.ContainsKey(id))
						{
							IndicatorShowData value5 = _showData.get_Item(id);
							value5.script = uIModule as CellIndicatorPoint;
							_showData.set_Item(id, value5);
						}
						else
						{
							_showData.TryAdd(id, new IndicatorShowData
							{
								script = (uIModule as CellIndicatorPoint)
							});
						}
						_showData.get_Item(id).script.RefreshView(monsterEntityDict.get_Item(id).GetEntity<MonsterEntity>().GetIndicatorInfo(), _showRect);
					}
				}
			}, _showRect);
			if (enableLeakFix)
			{
				if (_showData.TryGetValue(id, out var value))
				{
					value.instanceId = instanceId;
					_showData.set_Item(id, value);
				}
			}
			else
			{
				IndicatorShowData value2 = _showData.get_Item(id);
				value2.instanceId = instanceId;
				_showData.set_Item(id, value2);
			}
		}
	}

	private void RecycleCell(int id)
	{
		if (!_showData.ContainsKey(id))
		{
			return;
		}
		if (_showData.get_Item(id).script != null)
		{
			if (Macro.BATTLEMEMORY_OPT_VALUE)
			{
				RturnCellToPool(_showData.get_Item(id).script);
			}
			else
			{
				_showData.get_Item(id).script.gameObject.transform.SetParent(_recycleRect, worldPositionStays: false);
				_showData.get_Item(id).script.Reset();
				if (!_recycleList.Contains(_showData.get_Item(id).script))
				{
					_recycleList.Add(_showData.get_Item(id).script);
				}
			}
		}
		else
		{
			PrefabManager.Instance.Destroy(_showData.get_Item(id).instanceId);
		}
		_showData.Remove(id);
	}

	private void RturnCellToPool(CellIndicatorPoint cell)
	{
		if (cell != null && !_recycleList.Contains(cell))
		{
			if (_recycleList.Count < 32)
			{
				cell.gameObject.transform.SetParent(_recycleRect, worldPositionStays: false);
				cell.Reset();
				_recycleList.Add(cell);
			}
			else
			{
				UIEntityRegistry.ReleaseAndRemoveEntity(cell);
			}
		}
	}

	private void RecycleAll()
	{
		if (_showData == null || _showData.Count == 0)
		{
			return;
		}
		foreach (IndicatorShowData value in _showData.Values)
		{
			if (value.script != null)
			{
				if (Macro.BATTLEMEMORY_OPT_VALUE)
				{
					RturnCellToPool(value.script);
					continue;
				}
				value.script.gameObject.transform.SetParent(_recycleRect, worldPositionStays: false);
				value.script.Reset();
				if (!_recycleList.Contains(value.script))
				{
					_recycleList.Add(value.script);
				}
			}
			else
			{
				PrefabManager.Instance.Destroy(value.instanceId);
			}
		}
		_showData.Clear();
	}

	private void OnBattleMonsterEntityInfoChange(bool isAdd, int entityId)
	{
		if (!isAdd)
		{
			RecycleCell(entityId);
		}
	}

	private void RegisterListeners()
	{
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<bool, int>("battleMonsterEntityInfoChange", OnBattleMonsterEntityInfoChange);
	}

	private void RemoveListeners()
	{
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<bool, int>("battleMonsterEntityInfoChange", OnBattleMonsterEntityInfoChange);
	}

	public override void OnClose()
	{
		RecycleAll();
		RemoveListeners();
		_timer.RemoveTimer("ModuleIndicator");
	}

	public override void Destroy()
	{
		_isDestroy = true;
		if (_showData != null)
		{
			foreach (IndicatorShowData value in _showData.Values)
			{
				if (value.script != null)
				{
					UIEntityRegistry.ReleaseAndRemoveEntity(value.script);
				}
				else
				{
					PrefabManager.Instance.Destroy(value.instanceId);
				}
			}
			_showData.Clear();
		}
		if (_recycleList != null)
		{
			foreach (CellIndicatorPoint recycle in _recycleList)
			{
				UIEntityRegistry.ReleaseAndRemoveEntity(recycle);
			}
			_recycleList.Clear();
		}
		if (_instanceList != null)
		{
			foreach (uint instance in _instanceList)
			{
				PrefabManager.Instance.Destroy(instance);
			}
			_instanceList.Clear();
		}
		base.Destroy();
	}
}
