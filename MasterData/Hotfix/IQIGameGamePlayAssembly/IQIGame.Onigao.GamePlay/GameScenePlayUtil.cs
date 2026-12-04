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

public static class GameScenePlayUtil
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInteractWithEntity_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityInteractResult> _003C_003Et__builder;

		public CfgEntityInteractType interactCfg;

		public TViewEntity interactEntity;

		public IReadOnlyList<int> quests;

		public IReadOnlyList<DialogReference> dialogs;

		private List<int> _003CvalidQuests_003E5__2;

		private List<int> _003CvalidDialogs_003E5__3;

		private EntityInteractResult _003Cresult_003E5__4;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<UIInteractOption.Result>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			EntityInteractResult result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c2;
				}
				UniTask<UIInteractOption.Result>.Awaiter awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_027d;
				}
				if (interactCfg == null)
				{
					LogGame.LogError("和实体交互失败：实体交互类型配置为空。请注意：实体交互类型为0时，不要调用该接口。");
					result = default;
				}
				else
				{
					if (interactEntity is IConditionEntityPropTypeFetcher)
					{
						_003CvalidQuests_003E5__2 = ListPool<int>.Get();
						if (quests != null)
						{
							IEnumerator<int> enumerator = quests.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									int current = enumerator.Current;
									if (Singleton<QuestModule>.Instance.IsAcceptable(current, interactEntity))
									{
										_003CvalidQuests_003E5__2.Add(current);
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator?.Dispose();
								}
							}
						}
						_003CvalidDialogs_003E5__3 = ListPool<int>.Get();
						if (dialogs != null)
						{
							IEnumerator<DialogReference> enumerator2 = dialogs.GetEnumerator();
							try
							{
								while (enumerator2.MoveNext())
								{
									DialogReference current2 = enumerator2.Current;
									if (Singleton<GameplayAreaManager>.Instance.curSceneArea.CheckCondition(current2.activeCondition, interactEntity).Item1)
									{
										_003CvalidDialogs_003E5__3.Add(current2.dialog);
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
						_003Cresult_003E5__4 = EntityInteractResult.Empty;
						if (_003CvalidQuests_003E5__2.Count > 0 || _003CvalidDialogs_003E5__3.Count > 0)
						{
							awaiter = ManagerCenter.UI.ShowWindowAsync<UIInteractOption>().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_01c2;
						}
						_003Cresult_003E5__4.type = EntityInteractOptionResultType.Default;
						goto IL_033a;
					}
					LogGame.LogError("和实体交互失败：实体不支持条件检查（实现IConditionEntityPropTypeFetcher接口）。");
					result = default;
				}
				goto end_IL_0007;
				IL_01c2:
				awaiter.GetResult();
				UIInteractOption entityUI = ManagerCenter.UI.GetEntityUI<UIInteractOption>();
				Transform bindPoint = interactEntity.GetComponent<EntityBindPointComponent>(ETComponentType.EntityBindPoint).GetBindPoint(EntityBindPointCommonType.Top);
				awaiter2 = entityUI.ShowOptions(_003CvalidQuests_003E5__2, _003CvalidDialogs_003E5__3, interactCfg, (bindPoint == null) ? Vector3.zero : bindPoint.position, interactEntity.hasBuildinInteract, interactEntity).GetAwaiter();
				if (!awaiter2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = awaiter2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
					return;
				}
				goto IL_027d;
				IL_033a:
				ListPool<int>.Put(_003CvalidQuests_003E5__2);
				ListPool<int>.Put(_003CvalidDialogs_003E5__3);
				result = _003Cresult_003E5__4;
				goto end_IL_0007;
				IL_027d:
				UIInteractOption.Result result2 = awaiter2.GetResult();
				if (!result2.isCanceled)
				{
					if (result2.type == UIInteractOption.ResultType.DefaultInteract)
					{
						_003Cresult_003E5__4.type = EntityInteractOptionResultType.Default;
					}
					else if (result2.type == UIInteractOption.ResultType.Quest)
					{
						_003Cresult_003E5__4.type = EntityInteractOptionResultType.Quest;
						int value = _003CvalidQuests_003E5__2.get_Item(result2.index);
						_003Cresult_003E5__4.value = value;
					}
					else if (result2.type == UIInteractOption.ResultType.StoryDialog)
					{
						_003Cresult_003E5__4.type = EntityInteractOptionResultType.StoryDialog;
						int value2 = _003CvalidDialogs_003E5__3.get_Item(result2.index);
						_003Cresult_003E5__4.value = value2;
					}
				}
				else
				{
					_003Cresult_003E5__4.type = EntityInteractOptionResultType.Cancel;
				}
				goto IL_033a;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CvalidQuests_003E5__2 = null;
				_003CvalidDialogs_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CvalidQuests_003E5__2 = null;
			_003CvalidDialogs_003E5__3 = null;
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
	private struct _003CTeleportInGame_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool igNoreConfirm;

		public int targetRegionCid;

		public int targetPortalMcid;

		private UniTask<NoticeResultType>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private UniTask<bool>.Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask<NoticeResultType>.Awaiter awaiter3;
				UniTask.Awaiter awaiter2;
				UniTask<bool>.Awaiter awaiter;
				int levelCidByRegionCid;
				int num2;
				switch (num)
				{
				default:
					if (!igNoreConfirm && Singleton<QuestModule>.Instance.IsAnyCanFailQuestProcessingNormally())
					{
						awaiter3 = NoticeModule.ShowNotice(20144).GetAwaiter();
						if (!awaiter3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
							return;
						}
						goto IL_0090;
					}
					goto IL_00a1;
				case 0:
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0090;
				case 1:
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014d;
				case 2:
					awaiter = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c5;
				case 3:
					{
						awaiter = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_014d:
					awaiter2.GetResult();
					result = true;
					goto end_IL_0007;
					IL_00a1:
					levelCidByRegionCid = GetLevelCidByRegionCid(targetRegionCid);
					num2 = 0;
					if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level)
					{
						num2 = Singleton<LevelPlayModule>.Instance.levelPlay.cfgLevel.Id;
					}
					if (levelCidByRegionCid == num2)
					{
						UIHome();
						awaiter2 = Singleton<GameplayAreaManager>.Instance.curSceneArea.TeleportToRegion(targetRegionCid, targetPortalMcid).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_014d;
					}
					if (num2 == 0)
					{
						awaiter = EnterLevel(levelCidByRegionCid, targetRegionCid, targetPortalMcid).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01c5;
					}
					awaiter = LeaveLevel(targetRegionCid, targetPortalMcid, levelCidByRegionCid).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__3 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					break;
					IL_01c5:
					result = awaiter.GetResult();
					goto end_IL_0007;
					IL_0090:
					if (awaiter3.GetResult() == NoticeResultType.Confirm)
					{
						goto IL_00a1;
					}
					result = false;
					goto end_IL_0007;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLeaveLevel_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int regionAfterLeave;

		public int portalMcidAfterLeave;

		public int anotherLevelCid;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask uniTask = default;
				if (num != 0)
				{
					uniTask = Singleton<LevelPlayModule>.Instance.NewLevelSwitchTask();
					HandleLeaveLevelRequest(regionAfterLeave, portalMcidAfterLeave, anotherLevelCid).Forget();
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = uniTask.GetAwaiter();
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
					awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
					result = false;
					goto end_IL_0007;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					result = false;
					goto end_IL_0007;
				}
				result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterLevel_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int levelCid;

		public int regionCid;

		public int portalMcid;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			bool result;
			try
			{
				UniTask uniTask = default;
				if (num != 0)
				{
					uniTask = Singleton<LevelPlayModule>.Instance.NewLevelSwitchTask();
					HandleEnterLevelRequest(levelCid, regionCid, portalMcid).Forget();
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = uniTask.GetAwaiter();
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
					awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
					result = false;
					goto end_IL_0007;
				}
				catch (Exception e)
				{
					LogGame.LogException(e);
					result = false;
					goto end_IL_0007;
				}
				result = true;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTempVideo_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IQIGame.Onigao.Game.UIInteractResultType> _003C_003Et__builder;

		public string path;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask<IQIGame.Onigao.Game.UIInteractResult<int>>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			IQIGame.Onigao.Game.UIInteractResultType result;
			try
			{
				UniTask<IQIGame.Onigao.Game.UIInteractResult<int>>.Awaiter awaiter;
				UniTask<bool>.Awaiter awaiter2;
				if (num != 0)
				{
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0100;
					}
					awaiter2 = ManagerCenter.UI.ShowWindowAsync<UITempVideo>(UD_TempVideo.Create(path)).GetAwaiter();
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
				if (!awaiter2.GetResult())
				{
					result = IQIGame.Onigao.Game.UIInteractResultType.BreakCancel;
				}
				else
				{
					UITempVideo interactTaskUI = ManagerCenter.UI.GetInteractTaskUI<UITempVideo>();
					if (interactTaskUI != null)
					{
						awaiter = interactTaskUI.AwaitOperation().GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_0100;
					}
					LogGame.LogError("Video UI is null?");
					result = IQIGame.Onigao.Game.UIInteractResultType.BreakCancel;
				}
				goto end_IL_0007;
				IL_0100:
				result = awaiter.GetResult().type;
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

	public const float DefaultRaycastEntityHeight = 1f;

	public const float DefaultRayLength = 2f;

	private static int RefreshEntityTrackSeq;

	private static UIBusinessType[] UIBusinessTypeCache;

	public static bool TryGroundRaycast(float x, float y, float z, out RaycastHit hitInfo)
	{
		return TryGroundRaycast(x, y, z, 1f, out hitInfo);
	}

	public static bool TryGroundRaycast(Vector3 position, out RaycastHit hitInfo)
	{
		return TryGroundRaycast(position.x, position.y, position.z, 1f, out hitInfo);
	}

	public static bool TryGroundRaycast(Vector3 position, float entityHeight, out RaycastHit hitInfo)
	{
		return TryGroundRaycast(position.x, position.y, position.z, entityHeight, out hitInfo);
	}

	public static bool TryGroundRaycast(float x, float y, float z, float entityHeight, out RaycastHit hitInfo)
	{
		return TryGroundRaycast(x, y, z, entityHeight, 2f, out hitInfo);
	}

	public static bool TryGroundRaycast(Vector3 position, float entityHeight, float rayLength, out RaycastHit hitInfo)
	{
		return TryGroundRaycast(position.x, position.y, position.z, entityHeight, rayLength, out hitInfo);
	}

	public static bool TryGroundRaycast(float x, float y, float z, float entityHeight, float rayLength, out RaycastHit hitInfo)
	{
		if (Physics.Raycast(new Vector3(x, y + entityHeight, z), Vector3.down, out hitInfo, rayLength, LayerMaskConsts.Layer_Ground))
		{
			return true;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CInteractWithEntity_003Ed__10))]
	public static UniTask<EntityInteractResult> InteractWithEntity(IReadOnlyList<int> quests, IReadOnlyList<DialogReference> dialogs, CfgEntityInteractType interactCfg, TViewEntity interactEntity, bool showDefaultOption)
	{
		_003CInteractWithEntity_003Ed__10 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<EntityInteractResult>.Create();
		stateMachine.quests = quests;
		stateMachine.dialogs = dialogs;
		stateMachine.interactCfg = interactCfg;
		stateMachine.interactEntity = interactEntity;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static float GetEntityInteractPriority(float heroInteractExtendRange, Vector3 heroUnityPos, Vector3 heroForward, int entityInteractTypeCid, Vector3 entityUnityPos, ObstacleInfo entityObstacle, float entityExtraInteractDis = 0f)
	{
		if (entityInteractTypeCid == 0)
		{
			return float.MaxValue;
		}
		float num = ((entityObstacle != null && !entityObstacle.invalid) ? GameMathUtil.LogicValue2Float(entityObstacle.maxDisToCenter) : 0f);
		float num2 = Vector3.Distance(heroUnityPos, entityUnityPos);
		float val = num + 0.3f + 0.1f;
		float num3 = Math.Max(1f, val);
		CfgEntityInteractType cfgEntityInteractType = TableCenter.entityInteractType.Get(entityInteractTypeCid);
		if (cfgEntityInteractType.IsExtendRange)
		{
			num3 += GameMathUtil.LogicValue2Float(heroInteractExtendRange);
		}
		num3 += entityExtraInteractDis;
		num3 = Math.Max(num3, 0.21000001f);
		if (num2 > num3)
		{
			return float.MaxValue;
		}
		if (num2 <= 0.2f)
		{
			return num2 * cfgEntityInteractType.TypeWeight;
		}
		Vector3 to = entityUnityPos - heroUnityPos;
		to.y = 0f;
		float num4 = Vector3.Angle(heroForward, to);
		float num5 = float.MaxValue;
		if (cfgEntityInteractType != null)
		{
			foreach (KeyValuePair<int, float> item in cfgEntityInteractType.Weight)
			{
				if (num4 >= (float)item.Key)
				{
					num5 = num4 * item.Value;
				}
			}
		}
		if (num5 == float.MaxValue)
		{
			return float.MaxValue;
		}
		float num6 = (num2 - num) * 20f;
		return (num5 + num6) * cfgEntityInteractType.TypeWeight;
	}

	public static async UniTask RefreshEntityTrack()
	{
		int awaitSeq = ++RefreshEntityTrackSeq;
		IGameplaySceneArea sceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		if (sceneArea == null || sceneArea.isEntityUIHidden)
		{
			return;
		}
		UIQuestTrack uiTrack = ManagerCenter.UI.GetEntityUI<UIQuestTrack>();
		if (uiTrack == null)
		{
			if (!(await ManagerCenter.UI.ShowWindowAsync<UIQuestTrack>()))
			{
				return;
			}
			uiTrack = ManagerCenter.UI.GetEntityUI<UIQuestTrack>();
		}
		else if (!uiTrack.isActive)
		{
			await UniTask.WaitUntil(() => uiTrack.isActive || uiTrack.isDisposed || awaitSeq != RefreshEntityTrackSeq || Singleton<GameplayAreaManager>.Instance.curSceneArea != sceneArea || sceneArea.isEntityUIHidden || ManagerCenter.UI.GetEntityUI<UIQuestTrack>() != uiTrack);
		}
		if (awaitSeq != RefreshEntityTrackSeq || Singleton<GameplayAreaManager>.Instance.curSceneArea != sceneArea || sceneArea.isEntityUIHidden || uiTrack == null || uiTrack.isDisposed || !uiTrack.isActive || ManagerCenter.UI.GetEntityUI<UIQuestTrack>() != uiTrack)
		{
			return;
		}
		uiTrack.ClearAllMark();
		List<int> trackQuestCids = GameDataCenter.PlayerData.quest.trackQuestCids;
		TViewEntity trackingEntity = Singleton<GameplayAreaManager>.Instance.curSceneArea.GetTrackingEntity();
		if (trackQuestCids.Count == 0 && trackingEntity == null)
		{
			return;
		}
		List<QuestEntityForMap> list = ListPool<QuestEntityForMap>.Get();
		try
		{
			GetQuestTrackEntitiesInCurRegion(list, includeArea: false);
			if (trackingEntity != null)
			{
				bool flag = false;
				foreach (QuestEntityForMap item in list)
				{
					if (item.entity.id == trackingEntity.id)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					QuestEntityForMap questEntityForMap = ClassPool<QuestEntityForMap>.Get();
					questEntityForMap.entity = trackingEntity;
					questEntityForMap.mainQuestCid = 0;
					list.Add(questEntityForMap);
				}
			}
			for (int num = 0; num < list.Count; num++)
			{
				QuestEntityForMap questEntityForMap2 = list.get_Item(num);
				uiTrack.AddMark(questEntityForMap2.entity, questEntityForMap2.mainQuestCid);
			}
		}
		finally
		{
			foreach (QuestEntityForMap item2 in list)
			{
				ClassPool<QuestEntityForMap>.Put(item2);
			}
			ListPool<QuestEntityForMap>.Put(list);
		}
	}

	public static void GetQuestTrackEntitiesInCurRegion(List<QuestEntityForMap> results, bool includeArea = true)
	{
		if (GameDataCenter.PlayerData.quest.trackQuestCids.Count == 0)
		{
			return;
		}
		List<(int, CfgQuest)> list = ListPool<(int, CfgQuest)>.Get();
		Singleton<QuestModule>.Instance.GetDisplayTrackingQuestsIncludeChildren(list);
		foreach (var item3 in list)
		{
			int item = item3.Item1;
			CfgQuest item2 = item3.Item2;
			IReadOnlyList<int> readOnlyList = null;
			IReadOnlyList<int> readOnlyList2 = null;
			IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
			if (curSceneArea != null)
			{
				if (item2.TargetRegion == curSceneArea.curRegionCid)
				{
					readOnlyList = item2.TargetShowEntity;
					readOnlyList2 = item2.TargetRangeSize;
				}
				else if (item2.BackupTargetRegion == curSceneArea.curRegionCid)
				{
					readOnlyList = item2.BackupTargetShowEntity;
					readOnlyList2 = item2.BackupTargetRangeSize;
				}
			}
			if (readOnlyList == null || (!includeArea && readOnlyList2.Count != 0))
			{
				continue;
			}
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				int id = readOnlyList.get_Item(i);
				int questTargetAreaSize = ((readOnlyList2.Count != 0) ? readOnlyList2.get_Item(i) : 0);
				TViewEntity entityByMcid = curSceneArea.GetEntityByMcid(id);
				if (entityByMcid != null)
				{
					QuestEntityForMap questEntityForMap = ClassPool<QuestEntityForMap>.Get();
					questEntityForMap.mainQuestCid = item;
					questEntityForMap.cfgQuest = item2;
					questEntityForMap.entity = entityByMcid;
					questEntityForMap.questTargetAreaSize = questTargetAreaSize;
					results.Add(questEntityForMap);
				}
			}
		}
		ListPool<(int, CfgQuest)>.Put(list);
	}

	public static void HideQuestTrack()
	{
		RefreshEntityTrackSeq++;
		ManagerCenter.UI.CloseWindow<UIQuestTrack>();
	}

	public static void GetRandomPointInCircleOnGround(Vector3 center, float radius, int count, List<Vector3> points)
	{
		for (int i = 0; i < count; i++)
		{
			float f = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
			float num = Mathf.Sqrt(UnityEngine.Random.Range(0f, 1f)) * radius;
			float x = center.x + num * Mathf.Cos(f);
			float z = center.z + num * Mathf.Sin(f);
			Vector3 vector = new Vector3(x, center.y, z);
			if (Physics.Raycast(vector, Vector3.down, out var hitInfo, 3f, LayerMaskConsts.Layer_Ground))
			{
				vector.y = hitInfo.point.y;
			}
			points.Add(vector);
		}
	}

	public static string GetDropEffectPathByItem(int itemCid, bool isLightBeam)
	{
		int num = 0;
		switch (itemCid)
		{
		case 1:
			num = (isLightBeam ? 100015 : 100014);
			break;
		case 2:
			num = (isLightBeam ? 100017 : 100016);
			break;
		default:
		{
			CfgItem cfgItem = TableCenter.item.Get(itemCid);
			switch (cfgItem.Quality)
			{
			case 1:
				num = (isLightBeam ? 100019 : 100018);
				break;
			case 2:
				num = (isLightBeam ? 100021 : 100020);
				break;
			case 3:
				num = (isLightBeam ? 100023 : 100022);
				break;
			case 4:
				num = (isLightBeam ? 100025 : 100024);
				break;
			case 5:
				num = (isLightBeam ? 100027 : 100026);
				break;
			default:
				LogGame.LogError($"获取掉落特效失败，itemCid: {itemCid}, itemQuality: {cfgItem.Quality}");
				break;
			}
			break;
		}
		}
		if (num == 0)
		{
			return null;
		}
		return TableCenter.resource.Get(num).Url;
	}

	[AsyncStateMachine(typeof(_003CTeleportInGame_003Ed__17))]
	public static UniTask<bool> TeleportInGame(int targetRegionCid, int targetPortalMcid, bool igNoreConfirm = false)
	{
		_003CTeleportInGame_003Ed__17 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.targetRegionCid = targetRegionCid;
		stateMachine.targetPortalMcid = targetPortalMcid;
		stateMachine.igNoreConfirm = igNoreConfirm;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLeaveLevel_003Ed__18))]
	public static UniTask<bool> LeaveLevel(int regionAfterLeave, int portalMcidAfterLeave, int anotherLevelCid)
	{
		_003CLeaveLevel_003Ed__18 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.regionAfterLeave = regionAfterLeave;
		stateMachine.portalMcidAfterLeave = portalMcidAfterLeave;
		stateMachine.anotherLevelCid = anotherLevelCid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static async UniTask HandleLeaveLevelRequest(int regionAfterLeave, int portalMcidAfterLeave, int anotherLevelCid)
	{
		CNetLevelLogic.LeaveResultData leaveResultData = await CLevelLogicModule.NetCore.CS_Leave(regionAfterLeave, portalMcidAfterLeave, anotherLevelCid);
		if (leaveResultData.IsFail || leaveResultData.IsCanceled)
		{
			LogGame.LogWarning("<color=#FF8040>离开关卡失败</color>");
			Singleton<LevelPlayModule>.Instance.CancelLevelSwitchTask();
		}
		else
		{
			BuglyAgent.SetScene(0);
		}
	}

	[AsyncStateMachine(typeof(_003CEnterLevel_003Ed__20))]
	public static UniTask<bool> EnterLevel(int levelCid, int regionCid, int portalMcid)
	{
		_003CEnterLevel_003Ed__20 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine.levelCid = levelCid;
		stateMachine.regionCid = regionCid;
		stateMachine.portalMcid = portalMcid;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void EnterLevelAfterLeftPreviousLevel(int levelCid, int regionCid, int portalMcid)
	{
		HandleEnterLevelRequest(levelCid, regionCid, portalMcid).Forget();
	}

	private static async UniTask HandleEnterLevelRequest(int levelCid, int regionCid, int portalMcid)
	{
		if (regionCid != 0)
		{
			CfgLevel cfgLevel = TableCenter.level.Get(levelCid);
			bool flag = false;
			for (int i = 0; i < cfgLevel.Regions.Count; i++)
			{
				if (cfgLevel.Regions.get_Item(i) == regionCid)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				regionCid = 0;
				LogGame.LogError($"请求进入关卡错误：指定的RegionCid: {regionCid} 在关卡: {levelCid} 内找不到。");
			}
		}
		RequestEnterLevelPOD requestPOD = new RequestEnterLevelPOD
		{
			levelCid = levelCid,
			local = (!ProcedureGame.forceLogicServer && DeviceInfoUtil.GetClientType() == ClientType.Editor),
			regionCid = regionCid,
			portalId = portalMcid
		};
		CNetLevel.RequestEnterResultData requestEnterResultData = await LevelModule.NetCore.CS_requestEnter(requestPOD);
		if (requestEnterResultData.IsFail || requestEnterResultData.IsCanceled)
		{
			if (requestEnterResultData.IsFail)
			{
				LogGame.LogError($"进入关卡失败 code = {requestEnterResultData.code}");
			}
			Singleton<LevelPlayModule>.Instance.CancelLevelSwitchTask();
		}
		else
		{
			BuglyAgent.SetScene(levelCid);
		}
	}

	public static int GetLevelCidByRegionCid(int regionCid)
	{
		foreach (CfgLevel data in TableCenter.level.DataList)
		{
			if (data.Regions.Contains(regionCid))
			{
				return data.Id;
			}
		}
		return 0;
	}

	public static bool CheckEntityShow(IReadOnlyList<EntityShowConditionData> showConditions)
	{
		if (showConditions == null)
		{
			return true;
		}
		foreach (EntityShowConditionData showCondition in showConditions)
		{
			int questCid = showCondition.questCid;
			EntityShowCondQuestState questState = showCondition.questState;
			QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(questCid);
			if ((questStatus == QuestStatusAll.Accepted && questState == EntityShowCondQuestState.Accepted) || (questStatus == QuestStatusAll.NotYetAccepted && questState == EntityShowCondQuestState.NotAcceptYet) || (questStatus == QuestStatusAll.GivenUp && questState == EntityShowCondQuestState.GivenUp) || (questStatus == QuestStatusAll.Committed && questState == EntityShowCondQuestState.Committed))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNight(int hour = -1)
	{
		if (Singleton<GameplayAreaManager>.Instance.curSceneArea == null)
		{
			return false;
		}
		IReadOnlyList<int> dayHourRange = TableCenter.global.DayHourRange;
		int num = dayHourRange.get_Item(0);
		int num2 = dayHourRange.get_Item(1);
		int num3 = ((hour == -1) ? Singleton<GameplayAreaManager>.Instance.curSceneArea.curDisplayTimeHour : hour);
		if (num3 >= num)
		{
			return num3 > num2;
		}
		return true;
	}

	public static bool IsQuestControllingTime()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.MainCity)
		{
			return Singleton<QuestDisplayModule>.Instance.GetRequiredHourOfClockTime() != -1;
		}
		return false;
	}

	public static bool IsVisuallyCoverScreenSysFuncRunning()
	{
		if (Singleton<LotterySceneModule>.Instance.isInScene)
		{
			return true;
		}
		return ManagerCenter.UI.IsFullScreenShowing();
	}

	public static bool CheckSpeUIOperation()
	{
		if (Singleton<GameplayAreaManager>.Instance.curAreaType == GameplayAreaType.Level && Singleton<LevelPlayModule>.Instance.levelPlay.occupationAffectUI != LevelOccupationAffectUI.None)
		{
			NoticeModule.ShowNoticeNoCall(500020);
			return false;
		}
		return true;
	}

	public static int GetBubbleLifeTimeMilliSec(CfgEntityBubbleGroup cfgEntityBubbleGroup, List<int> outValidBubbleCids, TViewEntity triggerEntity)
	{
		List<int> list = ListPool<int>.Get();
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		try
		{
			for (int i = 0; i < cfgEntityBubbleGroup.BubbleList.Count; i++)
			{
				int num = cfgEntityBubbleGroup.BubbleList.get_Item(i);
				CfgEntityBubble cfgEntityBubble = TableCenter.entityBubble.Get(num);
				if (curSceneArea.CheckCondition(cfgEntityBubble.DisplayCondition, triggerEntity).Item1)
				{
					outValidBubbleCids.Add(num);
					int num2 = CalcTotalTime(cfgEntityBubble);
					if (num2 == -1)
					{
						return 0;
					}
					list.Add(num2);
				}
			}
			if (outValidBubbleCids.Count == 0)
			{
				return 0;
			}
			int num3 = list.get_Item(0);
			for (int j = 1; j < list.Count; j++)
			{
				if (list.get_Item(j) != num3)
				{
					return 0;
				}
			}
			if (cfgEntityBubbleGroup.IsItFaceTo)
			{
				int num4 = Math.Max(0.2f.SecToMillisec(), cfgEntityBubbleGroup.FaceBackDuration);
				num3 += num4;
			}
			return num3;
		}
		finally
		{
			ListPool<int>.Put(list);
		}
	}

	private static int CalcTotalTime(CfgEntityBubble cfgEntityBubble)
	{
		int num = cfgEntityBubble.BubbleLifeTime;
		CfgEntityBubble cfgEntityBubble2 = cfgEntityBubble;
		int num2 = 0;
		while (cfgEntityBubble2.JumpId > 0)
		{
			cfgEntityBubble2 = TableCenter.entityBubble.Get(cfgEntityBubble2.JumpId);
			num += cfgEntityBubble2.BubbleLifeTime;
			num2++;
			if (num2 > 10000)
			{
				LogGame.LogError($"计算气泡总时长出错：气泡跳转序列数量过多，检查是否死循环。EntityBubble.Id：{cfgEntityBubble.Id}");
				return -1;
			}
		}
		return num;
	}

	private static bool IsYield2QuestEntity(HashSet<PhasingLayerData> playerPhasingLayers, PhasingLayerData testData)
	{
		if (testData == PhasingLayerData.Default)
		{
			return false;
		}
		foreach (PhasingLayerData playerPhasingLayer in playerPhasingLayers)
		{
			if (testData.layer == playerPhasingLayer.layer && testData.priority > playerPhasingLayer.priority)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsEntityVisibleInLayer(List<PhasingLayerData> entityLayers, PhasingLayerData layerData4YieldRule)
	{
		bool num = entityLayers == null || entityLayers.Count == 0 || entityLayers.get_Item(0) == PhasingLayerData.Default;
		HashSet<PhasingLayerData> belongPhasingLayers = GameDataCenter.PlayerData.phasingLayer.belongPhasingLayers;
		if (num)
		{
			if (IsYield2QuestEntity(belongPhasingLayers, layerData4YieldRule))
			{
				return false;
			}
			return true;
		}
		foreach (PhasingLayerData entityLayer in entityLayers)
		{
			if (!belongPhasingLayers.Contains(entityLayer))
			{
				return false;
			}
		}
		return true;
	}

	public static void SetTime(SceneTime type)
	{
		DateTime clientDisplayTime = GameDataCenter.ClientDisplayTime;
		int num = Singleton<GameplayAreaManager>.Instance.curSceneArea?.curDisplayTimeHour ?? clientDisplayTime.Hour;
		if ((IsNight(num) ? 1 : 0) != (int)type)
		{
			IReadOnlyList<int> dayHourRange = TableCenter.global.DayHourRange;
			int num2 = dayHourRange.get_Item(0);
			int num3 = dayHourRange.get_Item(1);
			int num4 = ((type == SceneTime.Day) ? num2 : (num3 + 1));
			MainCityModule.NetCore.CS_uploadMainCityHour(num4).Forget();
			GameDataCenter.SetClientTime(clientDisplayTime.AddHours(num4 - clientDisplayTime.Hour));
			PlayTempVideo((type == SceneTime.Day) ? "ChangeTIme/Day" : "ChangeTIme/Night").Forget();
			Singleton<GameplayAreaManager>.Instance.curSceneArea?.ChangeDisplayTime(num, num4).Forget();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTempVideo_003Ed__34))]
	public static UniTask<IQIGame.Onigao.Game.UIInteractResultType> PlayTempVideo(string path)
	{
		_003CPlayTempVideo_003Ed__34 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<IQIGame.Onigao.Game.UIInteractResultType>.Create();
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static void UIHome()
	{
		if (UIBusinessTypeCache == null)
		{
			UIBusinessTypeCache = (UIBusinessType[])Enum.GetValues(typeof(UIBusinessType));
		}
		List<UIBaseWindow> list = ListPool<UIBaseWindow>.Get();
		UIBusinessType[] uIBusinessTypeCache = UIBusinessTypeCache;
		foreach (UIBusinessType uIBusinessType in uIBusinessTypeCache)
		{
			if (APICommon.RemainWindowTypeOnHome.Contains(uIBusinessType))
			{
				continue;
			}
			ManagerCenter.UI.GetWindowByBusinessType((int)uIBusinessType, list);
			foreach (UIBaseWindow item in list)
			{
				ManagerCenter.UI.CloseWindow(item);
			}
			list.Clear();
		}
		ListPool<UIBaseWindow>.Put(list);
	}
}
