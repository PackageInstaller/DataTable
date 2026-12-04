using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class UIMapUtil
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTeleportToPlayerSelectedRegionInMap_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public List<MapUIEntityData> entityDataList;

		public MapUIEntityData entityData;

		public int regionCid;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0106;
				}
				float num2 = float.MaxValue;
				MapUIEntityData mapUIEntityData = null;
				List<MapUIEntityData>.Enumerator enumerator = entityDataList.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						MapUIEntityData current = enumerator.Current;
						if (current.isCheckPoint && current.isCheckPointActive)
						{
							float sqrMagnitude = (current.position - entityData.position).sqrMagnitude;
							if (sqrMagnitude < num2)
							{
								num2 = sqrMagnitude;
								mapUIEntityData = current;
							}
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
				if (mapUIEntityData != null)
				{
					awaiter = GameScenePlayUtil.TeleportInGame(regionCid, mapUIEntityData.entityMcid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0106;
				}
				NoticeModule.ShowNotice(20134).Forget();
				result = false;
				goto end_IL_0007;
				IL_0106:
				result = awaiter.GetResult();
				end_IL_0007:;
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

	public static async UniTask Track(MapUIEntityData entityData, int regionCid, List<MapUIEntityData> entityDataList)
	{
		IGameplaySceneArea curArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		if (regionCid == curArea.curRegionCid)
		{
			await curArea.MarkTrackingEntity(entityData.entityId);
			Vector3 position = curArea.GetPlayerAvatarEntity().transform.position;
			if (!((entityData.position - position).sqrMagnitude <= 25f) && await NoticeModule.ShowNotice(500015) == NoticeResultType.Confirm)
			{
				await TeleportToPlayerSelectedRegionInMap(entityData, regionCid, entityDataList);
			}
		}
		else if (await NoticeModule.ShowNotice(500016) == NoticeResultType.Confirm)
		{
			await TeleportToOtherRegionAndTrack(entityData, regionCid, entityDataList);
		}
	}

	[AsyncStateMachine(typeof(_003CTeleportToPlayerSelectedRegionInMap_003Ed__1))]
	private static UniTask<bool> TeleportToPlayerSelectedRegionInMap(MapUIEntityData entityData, int regionCid, List<MapUIEntityData> entityDataList)
	{
		_003CTeleportToPlayerSelectedRegionInMap_003Ed__1 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.entityData = entityData;
		stateMachine.regionCid = regionCid;
		stateMachine.entityDataList = entityDataList;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static async UniTask TeleportToOtherRegionAndTrack(MapUIEntityData entityData, int regionCid, List<MapUIEntityData> entityDataList)
	{
		if (await TeleportToPlayerSelectedRegionInMap(entityData, regionCid, entityDataList))
		{
			Singleton<GameplayAreaManager>.Instance.curSceneArea.MarkTrackingEntity(entityData.entityId).Forget();
		}
	}

	public static void OpenMapByQuest(int questCid)
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpenAndTip(10019))
		{
			return;
		}
		List<int> list = ListPool<int>.Get();
		Singleton<QuestModule>.Instance.GetProcessingChildQuest(questCid, list, out var _);
		int num = 0;
		int targetEntityMcid = 0;
		foreach (int item2 in list)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(item2);
			if (cfgQuest.TargetRegion != 0)
			{
				num = cfgQuest.TargetRegion;
				targetEntityMcid = ((cfgQuest.TargetShowEntity.Count != 0) ? cfgQuest.TargetShowEntity.get_Item(0) : 0);
			}
		}
		bool flag = false;
		foreach (CfgRegionInstance data in TableCenter.regionInstance.DataList)
		{
			if (data.Id == num)
			{
				if (!data.IsHide)
				{
					bool item = ConditionSystemUtil.Check(data.ShowCondition).Item1;
					flag = item;
				}
				break;
			}
		}
		if (!flag && !Singleton<UIMapModule>.Instance.debugIgnoreHideFlag)
		{
			ListPool<int>.Put(list);
			LogGame.LogError($"任务 {questCid} 的TargetRegion {num} 不存在或未开放。");
		}
		else
		{
			OpenMap(num, targetEntityMcid, playQuestTrackHint: true);
			ListPool<int>.Put(list);
		}
	}

	public static void OpenMap(int targetRegionCid, int targetEntityMcid = 0, bool playQuestTrackHint = false)
	{
		MsgDispatcher.Broadcast(MsgEventType.BeforeShowUIMap);
		UD_Map data = UD_Map.Create(targetRegionCid, targetEntityMcid, playQuestTrackHint);
		ManagerCenter.UI.ShowWindow<UIMap>(data);
	}
}
