using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIMapModule : Singleton<UIMapModule>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetMapData_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MapUIData> _003C_003Et__builder;

		public int regionCid;

		public UIMapModule _003C_003E4__this;

		private UniTask<MapUIData>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIMapModule uIMapModule = _003C_003E4__this;
			MapUIData result;
			try
			{
				UniTask<MapUIData>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0107;
				}
				GameplayAreaType gameArea = (GameplayAreaType)TableCenter.regionInstance.Get(regionCid).GameArea;
				if (gameArea == GameplayAreaType.MainCity)
				{
					awaiter = uIMapModule.GetMainCityMapData(regionCid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_009c;
				}
				if (gameArea == GameplayAreaType.Level)
				{
					awaiter = uIMapModule.GetLevelMapData(regionCid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0107;
				}
				result = null;
				goto end_IL_000e;
				IL_0107:
				result = awaiter.GetResult();
				goto end_IL_000e;
				IL_009c:
				result = awaiter.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetMainCityMapData_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MapUIData> _003C_003Et__builder;

		public int regionCid;

		public UIMapModule _003C_003E4__this;

		private UniTask<MainCitySceneConfig>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIMapModule uIMapModule = _003C_003E4__this;
			MapUIData result;
			try
			{
				MainCitySceneConfig mainCitySceneConfig;
				UniTask<MainCitySceneConfig>.Awaiter awaiter;
				if (num != 0)
				{
					IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
					mainCitySceneConfig = null;
					if (curSceneArea.areaType == GameplayAreaType.MainCity && regionCid == curSceneArea.curRegionCid)
					{
						mainCitySceneConfig = Singleton<MainCityModule>.Instance.mainController.regionCtrl.sceneGameplayConfig;
						goto IL_00db;
					}
					string sceneGameplayCfg = PathConstant.GetSceneGameplayCfg(TableCenter.regionInstance.Get(regionCid).GameplayConfig);
					awaiter = Singleton<GameplayAreaModularConfigMgr>.Instance.LoadModularConfig<MainCitySceneConfig>(sceneGameplayCfg).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				mainCitySceneConfig = awaiter.GetResult();
				goto IL_00db;
				IL_00db:
				if (mainCitySceneConfig == null)
				{
					result = null;
				}
				else
				{
					MainCityRegionData value = null;
					GameDataCenter.PlayerData.mainCityData?.regions?.TryGetValue(regionCid, out value);
					Dictionary<int, (int, CfgQuest, int)> dictionary = DictionaryPool<int, (int, CfgQuest, int)>.Get();
					uIMapModule.CollectAcceptedQuestTargets(regionCid, dictionary);
					MapUIData mapUIData = MapUIData.Create();
					IEnumerator<MainCityEntityConfig> enumerator = mainCitySceneConfig.entityConfigs.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							MainCityEntityConfig current = enumerator.Current;
							MainCityNpcData value2 = null;
							value?.npcs?.TryGetValue(current.id, out value2);
							if (!(value2?.active ?? current.isActive) || !current.CheckMeetShowCondition())
							{
								continue;
							}
							List<PhasingLayerData> list = ListPool<PhasingLayerData>.Get();
							current.GetPhasingLayerData(list);
							bool flag = GameScenePlayUtil.IsEntityVisibleInLayer(list, current.GetLayerData4YieldRule());
							ListPool<PhasingLayerData>.Put(list);
							if (!flag)
							{
								continue;
							}
							List<int> list2 = ListPool<int>.Get();
							if (current.paramMap.TryGetValue(MainCityEntityDynParamType.QuestList, out var value3))
							{
								IEnumerator<int> enumerator2 = (value3 as MainCityDynParamQuest).offerQuests.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										int current2 = enumerator2.Current;
										if (Singleton<QuestModule>.Instance.IsAcceptable(current2))
										{
											list2.Add(current2);
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator2?.Dispose();
									}
								}
							}
							bool flag2 = dictionary.TryGetValue(current.id, out var value4);
							if (current.mapUIEntityCid == 0 && !flag2 && list2.Count == 0)
							{
								ListPool<int>.Put(list2);
								continue;
							}
							MapUIEntityData mapUIEntityData = MapUIData.CreateEntityData();
							mapUIEntityData.entityId = current.id;
							mapUIEntityData.entityMcid = current.id;
							int mapUIEntityCid = current.mapUIEntityCid;
							bool isMainQuestTarget = false;
							if (flag2)
							{
								(int, CfgQuest, int) tuple = value4;
								int item = tuple.Item1;
								CfgQuest item2 = tuple.Item2;
								mapUIEntityCid = uIMapModule.GetMapEntityCidByQuest(item, item2, out isMainQuestTarget);
							}
							else if (list2.Count > 0)
							{
								mapUIEntityCid = TableCenter.mapUiEntity.offerQuestCid;
							}
							mapUIEntityData.mapUIEntityCid = mapUIEntityCid;
							mapUIEntityData.isMainQuestTarget = isMainQuestTarget;
							mapUIEntityData.trackQuestAreaSize = value4.Item3;
							mapUIEntityData.position = GameMathUtil.LogicPos2UnityPos(current.position);
							mapUIEntityData.rotation = Quaternion.Euler(current.initDirEuler.x, current.initDirEuler.y, current.initDirEuler.z);
							mapUIEntityData.isObstacleActive = current.isObstacleActive;
							mapUIEntityData.quests.AddRange(list2);
							ListPool<int>.Put(list2);
							if (current.paramMap.TryGetValue(MainCityEntityDynParamType.CheckPoint, out value3))
							{
								mapUIEntityData.isCheckPoint = true;
								mapUIEntityData.isCheckPointActive = (value3 as MainCityDynParamCheckPoint).isActive;
							}
							if (current.paramMap.TryGetValue(MainCityEntityDynParamType.MapRoom, out value3))
							{
								mapUIEntityData.mapRoomId = (value3 as MainCityDynParamMapRoom).roomId;
							}
							if (value2 != null)
							{
								mapUIEntityData.position = GameMathUtil.LogicPos2UnityPos(value2.pos);
								mapUIEntityData.isCheckPointActive = value2.activeCheckPoint;
							}
							mapUIData.entities.Add(mapUIEntityData);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					DictionaryPool<int, (int, CfgQuest, int)>.Put(dictionary);
					result = mapUIData;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetLevelMapData_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MapUIData> _003C_003Et__builder;

		public int regionCid;

		public UIMapModule _003C_003E4__this;

		private LevelPlayRegionController _003CregionCtrl_003E5__2;

		private Dictionary<int, (int, CfgQuest, int)> _003CentityQuestMap_003E5__3;

		private UniTask<MapUIData>.Awaiter _003C_003Eu__1;

		private UniTask<CNetLevelLogic.GetMapEntitiesResultData>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIMapModule uIMapModule = _003C_003E4__this;
			MapUIData result;
			try
			{
				UniTask<MapUIData>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				}
				UniTask<CNetLevelLogic.GetMapEntitiesResultData>.Awaiter awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a4;
				}
				_003CregionCtrl_003E5__2 = (Singleton<LevelPlayModule>.Instance.inLevelPlay ? Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl : null);
				if (_003CregionCtrl_003E5__2 != null && _003CregionCtrl_003E5__2.levelPlayCtrl.cfgLevel.Regions.Contains(regionCid))
				{
					_003CentityQuestMap_003E5__3 = DictionaryPool<int, (int, CfgQuest, int)>.Get();
					uIMapModule.CollectAcceptedQuestTargets(regionCid, _003CentityQuestMap_003E5__3);
					List<int> extraMcids = new List<int>(_003CentityQuestMap_003E5__3.Keys);
					awaiter2 = CLevelLogicModule.NetCore.CS_GetMapEntities(regionCid, extraMcids).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_01a4;
				}
				int levelCidByRegionCid = GameScenePlayUtil.GetLevelCidByRegionCid(regionCid);
				if (levelCidByRegionCid != 0)
				{
					awaiter = uIMapModule.GetFromLevelSaveData(GameplayAreaType.Level, levelCidByRegionCid, regionCid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0102;
				}
				LogGame.LogError($"地区 {regionCid} 不属于任何关卡");
				result = null;
				goto end_IL_000e;
				IL_0102:
				result = awaiter.GetResult();
				goto end_IL_000e;
				IL_01a4:
				CNetLevelLogic.GetMapEntitiesResultData result2 = awaiter2.GetResult();
				MapUIData mapUIData = MapUIData.Create();
				if (result2.entities != null)
				{
					LevelGamePlayConfig gamePlayConfig = _003CregionCtrl_003E5__2.cfgRegionPack.gamePlayConfig;
					List<LevelEntityMapPOD>.Enumerator enumerator = result2.entities.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							LevelEntityMapPOD current = enumerator.Current;
							MapUIEntityData mapUIEntityData = MapUIData.CreateEntityData();
							mapUIEntityData.entityId = current.id;
							mapUIEntityData.entityMcid = current.mcid;
							int mapUIEntityCid = current.mapUIEntityCid;
							bool isMainQuestTarget = false;
							int trackQuestAreaSize = 0;
							if (_003CentityQuestMap_003E5__3.TryGetValue(mapUIEntityData.entityMcid, out var value))
							{
								(int, CfgQuest, int) tuple = value;
								int item = tuple.Item1;
								CfgQuest item2 = tuple.Item2;
								int item3 = tuple.Item3;
								mapUIEntityCid = uIMapModule.GetMapEntityCidByQuest(item, item2, out isMainQuestTarget);
								trackQuestAreaSize = item3;
							}
							else if (current.quests.Count > 0)
							{
								mapUIEntityCid = TableCenter.mapUiEntity.offerQuestCid;
							}
							mapUIEntityData.mapUIEntityCid = mapUIEntityCid;
							mapUIEntityData.isMainQuestTarget = isMainQuestTarget;
							mapUIEntityData.trackQuestAreaSize = trackQuestAreaSize;
							mapUIEntityData.position = GameMathUtil.LogicPos2UnityPos(current.x, current.y, current.z);
							mapUIEntityData.rotation = GameMathUtil.IntEuler2Quaternion(current.dir);
							mapUIEntityData.isObstacleActive = current.isObstacleActive;
							mapUIEntityData.isCheckPoint = current.isCheckPoint;
							mapUIEntityData.isCheckPointActive = current.isCheckPointActive;
							mapUIEntityData.quests.AddRange(current.quests);
							if (gamePlayConfig.entityMap.TryGetValue(mapUIEntityData.entityMcid, out var value2) && value2.paramMap.TryGetValue(EntityDynamicParamType.MapRoom, out var value3))
							{
								mapUIEntityData.mapRoomId = (value3 as EntityParamMapRoom).roomId;
							}
							mapUIData.entities.Add(mapUIEntityData);
							PODPool<LevelEntityMapPOD>.Put(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					result2.entities.Clear();
				}
				DictionaryPool<int, (int, CfgQuest, int)>.Put(_003CentityQuestMap_003E5__3);
				result = mapUIData;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CregionCtrl_003E5__2 = null;
				_003CentityQuestMap_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CregionCtrl_003E5__2 = null;
			_003CentityQuestMap_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetFromLevelSaveData_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MapUIData> _003C_003Et__builder;

		public int levelCid;

		public int regionCid;

		public UIMapModule _003C_003E4__this;

		private CNetLevel.GetLevelSaveDataResultData _003Cresult_003E5__2;

		private UniTask<CNetLevel.GetLevelSaveDataResultData>.Awaiter _003C_003Eu__1;

		private UniTask<LevelGamePlayConfig>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIMapModule uIMapModule = _003C_003E4__this;
			MapUIData result2;
			try
			{
				UniTask<LevelGamePlayConfig>.Awaiter awaiter;
				UniTask<CNetLevel.GetLevelSaveDataResultData>.Awaiter awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011e;
					}
					awaiter2 = LevelModule.NetCore.CS_getLevelSaveData(levelCid).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
				}
				else
				{
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				CNetLevel.GetLevelSaveDataResultData result = awaiter2.GetResult();
				_003Cresult_003E5__2 = result;
				if (_003Cresult_003E5__2.IsSuccess)
				{
					string sceneGameplayCfg = PathConstant.GetSceneGameplayCfg(TableCenter.regionInstance.Get(regionCid).GameplayConfig);
					awaiter = Singleton<GameplayAreaModularConfigMgr>.Instance.LoadModularConfig<LevelGamePlayConfig>(sceneGameplayCfg).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_011e;
				}
				result2 = null;
				goto end_IL_000e;
				IL_011e:
				LevelGamePlayConfig result3 = awaiter.GetResult();
				if (result3 == null)
				{
					result2 = null;
				}
				else
				{
					uIMapModule._tempLevelConfigLib.Clear();
					LevelEntityConfig[] entityConfigs = result3.entityConfigs;
					foreach (LevelEntityConfig levelEntityConfig in entityConfigs)
					{
						uIMapModule._tempLevelConfigLib.Add(levelEntityConfig.id, levelEntityConfig);
					}
					List<LevelEntityPOD> list = ListPool<LevelEntityPOD>.Get();
					List<LevelEntityPOD>.Enumerator enumerator;
					if (_003Cresult_003E5__2.saveData?.saveData is LevelSavePOD levelSavePOD && levelSavePOD.regionSaves.TryGetValue(regionCid, out var value))
					{
						enumerator = value.modifiedEntities.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								LevelEntityPOD current = enumerator.Current;
								list.Add(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
					}
					Dictionary<int, (int, CfgQuest, int)> dictionary = DictionaryPool<int, (int, CfgQuest, int)>.Get();
					uIMapModule.CollectAcceptedQuestTargets(regionCid, dictionary);
					MapUIData mapUIData = MapUIData.Create();
					enumerator = list.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							LevelEntityPOD current2 = enumerator.Current;
							if (current2.normal != null)
							{
								result3.entityMap.TryGetValue(current2.normal.mcid, out var value2);
								if (value2 == null)
								{
									LogGame.LogError($"存档中的mcid：{current2.normal.mcid} 在关卡配置里找不到，是否删了实体配置。");
									continue;
								}
								uIMapModule.FillMapDataFromOtherLevel(mapUIData, dictionary, regionCid, value2, current2);
								uIMapModule._tempLevelConfigLib.Remove(value2.id);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					Dictionary<int, LevelEntityConfig>.Enumerator enumerator2 = uIMapModule._tempLevelConfigLib.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<int, LevelEntityConfig> current3 = enumerator2.Current;
							uIMapModule.FillMapDataFromOtherLevel(mapUIData, dictionary, regionCid, current3.Value, null);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					DictionaryPool<int, (int, CfgQuest, int)>.Put(dictionary);
					ListPool<LevelEntityPOD>.Put(list);
					uIMapModule._tempLevelConfigLib.Clear();
					result2 = mapUIData;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresult_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresult_003E5__2 = default;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private Dictionary<int, LevelEntityConfig> _tempLevelConfigLib = new Dictionary<int, LevelEntityConfig>();

	private int _debugIgnoreHideFlag;

	public bool debugIgnoreHideFlag
	{
		get
		{
			if (_debugIgnoreHideFlag == 0)
			{
				_debugIgnoreHideFlag = (Singleton<DevelopSettingModule>.Instance.GetIsOn(DevelopSettingModule.DevelopSettingType.UIMapAllActive) ? 1 : (-1));
			}
			return _debugIgnoreHideFlag == 1;
		}
	}

	private UIMapModule()
	{
	}

	[AsyncStateMachine(typeof(_003CGetMapData_003Ed__5))]
	public UniTask<MapUIData> GetMapData(int regionCid)
	{
		_003CGetMapData_003Ed__5 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<MapUIData>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.regionCid = regionCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetMainCityMapData_003Ed__6))]
	private UniTask<MapUIData> GetMainCityMapData(int regionCid)
	{
		_003CGetMainCityMapData_003Ed__6 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<MapUIData>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.regionCid = regionCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetLevelMapData_003Ed__7))]
	private UniTask<MapUIData> GetLevelMapData(int regionCid)
	{
		_003CGetLevelMapData_003Ed__7 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<MapUIData>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.regionCid = regionCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetFromLevelSaveData_003Ed__8))]
	private UniTask<MapUIData> GetFromLevelSaveData(GameplayAreaType gameArea, int levelCid, int regionCid)
	{
		_003CGetFromLevelSaveData_003Ed__8 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<MapUIData>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.levelCid = levelCid;
		stateMachine.regionCid = regionCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void FillMapDataFromOtherLevel(MapUIData mapData, Dictionary<int, (int, CfgQuest, int)> entityQuestMap, int regionCid, LevelEntityConfig config, LevelEntityPOD savePOD)
	{
		if ((savePOD != null && !savePOD.isActive) || (savePOD == null && !config.isActive) || !config.CheckMeetShowCondition())
		{
			return;
		}
		bool flag = entityQuestMap.TryGetValue(config.id, out var value);
		List<int> list = ListPool<int>.Get();
		if (config.paramMap.TryGetValue(EntityDynamicParamType.QuestList, out var value2))
		{
			foreach (int offerQuest in (value2 as EntityParamQuest).offerQuests)
			{
				if (Singleton<QuestModule>.Instance.IsAcceptable(offerQuest))
				{
					list.Add(offerQuest);
				}
			}
		}
		int num = (((savePOD?.normal.customMapUIEntityCid ?? (-1)) != -1) ? savePOD.normal.customMapUIEntityCid : config.mapUIEntityCid);
		if (num == 0 && !flag && list.Count == 0)
		{
			ListPool<int>.Put(list);
			return;
		}
		MapUIEntityData mapUIEntityData = MapUIData.CreateEntityData();
		mapUIEntityData.entityId = savePOD?.id ?? config.id;
		mapUIEntityData.entityMcid = config.id;
		int mapUIEntityCid = num;
		bool isMainQuestTarget = false;
		if (flag)
		{
			(int, CfgQuest, int) tuple = value;
			int item = tuple.Item1;
			CfgQuest item2 = tuple.Item2;
			mapUIEntityCid = GetMapEntityCidByQuest(item, item2, out isMainQuestTarget);
		}
		else if (list.Count > 0)
		{
			mapUIEntityCid = TableCenter.mapUiEntity.offerQuestCid;
		}
		mapUIEntityData.mapUIEntityCid = mapUIEntityCid;
		mapUIEntityData.isMainQuestTarget = isMainQuestTarget;
		mapUIEntityData.trackQuestAreaSize = value.Item3;
		mapUIEntityData.position = GameMathUtil.LogicPos2UnityPos(config.position);
		mapUIEntityData.rotation = Quaternion.Euler(config.initDirEuler.x, config.initDirEuler.y, config.initDirEuler.z);
		mapUIEntityData.isObstacleActive = config.isObstacleActive;
		mapUIEntityData.quests.AddRange(list);
		ListPool<int>.Put(list);
		if (config.paramMap.TryGetValue(EntityDynamicParamType.CheckPoint, out value2))
		{
			mapUIEntityData.isCheckPoint = true;
			mapUIEntityData.isCheckPointActive = (value2 as EntityParamCheckPoint).isActive;
		}
		if (config.paramMap.TryGetValue(EntityDynamicParamType.MapRoom, out value2))
		{
			mapUIEntityData.mapRoomId = (value2 as EntityParamMapRoom).roomId;
		}
		if (savePOD != null)
		{
			mapUIEntityData.position = GameMathUtil.LogicPos2UnityPos(savePOD.x, savePOD.y, savePOD.z);
			mapUIEntityData.rotation = GameMathUtil.IntEuler2Quaternion(savePOD.dirEuler);
			mapUIEntityData.isObstacleActive = savePOD.normal.isObstacleActive;
			mapUIEntityData.isCheckPointActive = savePOD.normal.isCheckPointActive;
		}
		mapData.entities.Add(mapUIEntityData);
	}

	public int GetMapEntityCidByQuest(int mainQuestCid, CfgQuest cfgQuest, out bool isMainQuestTarget)
	{
		CfgQuest cfgQuest2 = TableCenter.quest.Get(mainQuestCid);
		isMainQuestTarget = cfgQuest2.Type == QuestType.Main;
		if (cfgQuest.TargetRangeSize.Count > 0)
		{
			return TableCenter.mapUiEntity.QuestAreaCid;
		}
		if (!isMainQuestTarget)
		{
			return TableCenter.mapUiEntity.SideQuestTargetCid;
		}
		return TableCenter.mapUiEntity.MainQuestTargetCid;
	}

	public void CollectAcceptedQuestTargets(int regionCid, Dictionary<int, (int, CfgQuest, int)> result, bool includeBackup = false)
	{
		result.Clear();
		foreach (QuestData currentQuest in GameDataCenter.PlayerData.quest.currentQuests)
		{
			if (currentQuest.status != QuestStatus.Accepted)
			{
				continue;
			}
			CfgQuest cfgQuest = TableCenter.quest.Get(currentQuest.cid);
			IReadOnlyList<int> readOnlyList;
			IReadOnlyList<int> readOnlyList2;
			if (cfgQuest.TargetRegion == regionCid)
			{
				readOnlyList = cfgQuest.TargetShowEntity;
				readOnlyList2 = cfgQuest.TargetRangeSize;
			}
			else
			{
				if (!includeBackup || cfgQuest.BackupTargetRegion != regionCid)
				{
					continue;
				}
				readOnlyList = cfgQuest.BackupTargetShowEntity;
				readOnlyList2 = cfgQuest.BackupTargetRangeSize;
			}
			int num = Singleton<QuestModule>.Instance.GetParent(currentQuest.cid);
			if (num == 0)
			{
				num = currentQuest.cid;
			}
			bool flag = TableCenter.quest.Get(num).Type == QuestType.Main;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				if (result.TryGetValue(readOnlyList.get_Item(i), out var value))
				{
					bool flag2 = TableCenter.quest.Get(value.Item1).Type == QuestType.Main;
					if ((flag2 != flag) ? flag2 : (value.Item2.Id <= cfgQuest.Id))
					{
						continue;
					}
				}
				result.set_Item(readOnlyList.get_Item(i), (num, cfgQuest, (readOnlyList2.Count != 0) ? readOnlyList2.get_Item(i) : 0));
			}
		}
	}
}
