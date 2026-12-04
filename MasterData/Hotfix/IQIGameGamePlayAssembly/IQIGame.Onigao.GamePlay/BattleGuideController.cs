using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CfgTable;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleGuideController : BattleRenderBaseController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForHeroPermitCast_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UnitView> _003C_003Et__builder;

		public BattleGuideController _003C_003E4__this;

		public int heroId;

		public CancellationToken cancel;

		private CancellationTokenRegistration _003CrCancelRegister_003E5__2;

		private UniTask<UnitView>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleGuideController CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			UnitView result;
			try
			{
				if (num == 0)
				{
					goto IL_00c8;
				}
				CS_0024_003C_003E8__locals8._curHeroCid = heroId;
				if (!(Singleton<BattleManager>.Instance.ctrl.queueCtrl.curCmd is BattleCommandView_PermitCast battleCommandView_PermitCast))
				{
					goto IL_0070;
				}
				UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(battleCommandView_PermitCast.executorID);
				if (unit.configID != CS_0024_003C_003E8__locals8._curHeroCid)
				{
					goto IL_0070;
				}
				result = unit;
				goto end_IL_000e;
				IL_0070:
				if (CS_0024_003C_003E8__locals8._waitHeroPermitCastTask != null)
				{
					AutoResetUniTaskCompletionSource<UnitView> waitHeroPermitCastTask = CS_0024_003C_003E8__locals8._waitHeroPermitCastTask;
					CS_0024_003C_003E8__locals8._waitHeroPermitCastTask = null;
					waitHeroPermitCastTask?.TrySetCanceled();
				}
				AutoResetUniTaskCompletionSource<UnitView> autoResetUniTaskCompletionSource = (CS_0024_003C_003E8__locals8._waitHeroPermitCastTask = AutoResetUniTaskCompletionSource<UnitView>.Create());
				_003CrCancelRegister_003E5__2 = cancel.Register(() =>
				{
					AutoResetUniTaskCompletionSource<UnitView> waitHeroPermitCastTask2 = CS_0024_003C_003E8__locals8._waitHeroPermitCastTask;
					CS_0024_003C_003E8__locals8._waitHeroPermitCastTask = null;
					waitHeroPermitCastTask2?.TrySetCanceled();
				});
				goto IL_00c8;
				IL_00c8:
				try
				{
					UniTask<UnitView>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = autoResetUniTaskCompletionSource.Task.GetAwaiter();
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
					result = awaiter.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003CrCancelRegister_003E5__2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrCancelRegister_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrCancelRegister_003E5__2 = default;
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
	private struct _003CWaitForMonsterWeaknessBreak_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UnitView> _003C_003Et__builder;

		public BattleGuideController _003C_003E4__this;

		public CancellationToken cancel;

		private CancellationTokenRegistration _003CrCancelRegister_003E5__2;

		private UniTask<UnitView>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleGuideController CS_0024_003C_003E8__locals6 = _003C_003E4__this;
			UnitView result;
			try
			{
				if (num == 0)
				{
					goto IL_00b7;
				}
				AutoResetUniTaskCompletionSource<UnitView> autoResetUniTaskCompletionSource = default;
				if (!(Singleton<BattleManager>.Instance.ctrl.queueCtrl.curCmd is BattleCommandView_WeaknessPoint battleCommandView_WeaknessPoint) || battleCommandView_WeaknessPoint.command.point > 0)
				{
					if (CS_0024_003C_003E8__locals6._waitWeaknessBreakTask != null)
					{
						AutoResetUniTaskCompletionSource<UnitView> waitWeaknessBreakTask = CS_0024_003C_003E8__locals6._waitWeaknessBreakTask;
						CS_0024_003C_003E8__locals6._waitWeaknessBreakTask = null;
						waitWeaknessBreakTask?.TrySetCanceled();
					}
					autoResetUniTaskCompletionSource = (CS_0024_003C_003E8__locals6._waitWeaknessBreakTask = AutoResetUniTaskCompletionSource<UnitView>.Create());
					_003CrCancelRegister_003E5__2 = cancel.Register(() =>
					{
						AutoResetUniTaskCompletionSource<UnitView> waitWeaknessBreakTask2 = CS_0024_003C_003E8__locals6._waitWeaknessBreakTask;
						CS_0024_003C_003E8__locals6._waitWeaknessBreakTask = null;
						waitWeaknessBreakTask2?.TrySetCanceled();
					});
					goto IL_00b7;
				}
				result = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(battleCommandView_WeaknessPoint.executorID);
				goto end_IL_000e;
				IL_00b7:
				try
				{
					UniTask<UnitView>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = autoResetUniTaskCompletionSource.Task.GetAwaiter();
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
					result = awaiter.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003CrCancelRegister_003E5__2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CrCancelRegister_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CrCancelRegister_003E5__2 = default;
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

	private int _curGuideId;

	private int _restartVersion;

	private CancellationTokenSource _cancelSource;

	private int _curHeroCid;

	private UnitView _curSelectUnit;

	private Vector3 _curTargetPos;

	private int _castSkillId;

	private int _curWaitCastCompleteUnitCid;

	private UnitView _targetUnit;

	private int _unitHp;

	private AutoResetUniTaskCompletionSource<UnitView> _waitHeroPermitCastTask;

	private AutoResetUniTaskCompletionSource _guideModuleTask;

	private AutoResetUniTaskCompletionSource _heroToPosTask;

	private AutoResetUniTaskCompletionSource _heroCastTask;

	private AutoResetUniTaskCompletionSource _waitUnitHpLow;

	private AutoResetUniTaskCompletionSource<UnitView> _waitWeaknessBreakTask;

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_guideModuleTask != null && !Singleton<GuideModule>.Instance.isGuidePanelOpen)
		{
			AutoResetUniTaskCompletionSource guideModuleTask = _guideModuleTask;
			_guideModuleTask = null;
			guideModuleTask?.TrySetResult();
		}
		if (_heroToPosTask != null && Vector3.Distance(_curSelectUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).position, _curTargetPos) <= 0.3f)
		{
			AutoResetUniTaskCompletionSource heroToPosTask = _heroToPosTask;
			_heroToPosTask = null;
			_curSelectUnit = null;
			_curTargetPos = Vector3.zero;
			heroToPosTask.TrySetResult();
		}
		if (_waitUnitHpLow != null && _targetUnit != null && _targetUnit.GetComponent<AttributeViewComponent>(ETComponentType.AttributeViewComponent).Get(EAttributeType.Hp).ToInt() <= _unitHp)
		{
			AutoResetUniTaskCompletionSource waitUnitHpLow = _waitUnitHpLow;
			_waitUnitHpLow = null;
			_targetUnit = null;
			_unitHp = 0;
			waitUnitHpLow.TrySetResult();
		}
	}

	public void CreateGuide()
	{
		List<int> list = ListPool<int>.Get();
		TbCfgGuideBattle guideBattle = TableCenter.guideBattle;
		foreach (CfgGuideBattle data in guideBattle.DataList)
		{
			if (data.CreateRoleStep > 0 || data.LocalBattleId > 0)
			{
				list.Add(data.Id);
			}
		}
		foreach (int item in list)
		{
			CfgGuideBattle cfgGuideBattle = guideBattle.Get(item);
			if ((cfgGuideBattle.LocalBattleId <= 0 || Singleton<BattleManager>.Instance.localBattleId == cfgGuideBattle.LocalBattleId) && (cfgGuideBattle.CreateRoleStep <= 0 || (!Singleton<CreateRoleModule>.Instance.IsCompleteCreateRole() && !Singleton<CreateRoleModule>.Instance.IsJumpCreateRole() && !Singleton<CreateRoleModule>.Instance.IsCompleteStep(cfgGuideBattle.CreateRoleStep))))
			{
				_curGuideId = item;
				break;
			}
		}
		ListPool<int>.Put(list);
	}

	public async UniTaskVoid StartGuide()
	{
		int curGuideId = _curGuideId;
		int restartVersion = _restartVersion;
		StopRunningGuide();
		if (curGuideId <= 0)
		{
			return;
		}
		BattleRenderQueueController battleRenderQueueController = ctrl?.queueCtrl;
		if (battleRenderQueueController == null)
		{
			return;
		}
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		CancellationToken rCancel = cancellationTokenSource.Token;
		_cancelSource = cancellationTokenSource;
		try
		{
			battleRenderQueueController.RegisterCmdStart(OnCommandStart);
			CfgGuideBattle rConfig = TableCenter.guideBattle.Get(curGuideId);
			while (rConfig != null && IsGuideRunValid(restartVersion, rCancel))
			{
				if (rConfig.Function != null && rConfig.Function.Count > 0)
				{
					Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetFunctionOpen(ParseFunctionOpen(rConfig.Function));
				}
				switch (rConfig.Type)
				{
				case 1:
					if (rConfig.HeroId > 0)
					{
						await WaitForHeroPermitCast(rConfig.HeroId, rCancel);
					}
					if (!IsGuideRunValid(restartVersion, rCancel))
					{
						return;
					}
					if (rConfig.StoryId > 0)
					{
						await Singleton<StoryManager>.Instance.StartPlayStoryById(rConfig.StoryId);
					}
					break;
				case 2:
					if (rConfig.HeroId > 0)
					{
						await WaitForHeroPermitCast(rConfig.HeroId, rCancel);
					}
					if (!IsGuideRunValid(restartVersion, rCancel))
					{
						return;
					}
					if (rConfig.TriggerGuideId > 0)
					{
						await TriggerGuide(rConfig.TriggerGuideId, rCancel);
					}
					break;
				case 3:
					if (rConfig.HeroId > 0 && rConfig.Pos != null && rConfig.Pos.Count == 2)
					{
						await HeroMoveToPos(rConfig.HeroId, new Vector3(rConfig.Pos.get_Item(0), 0f, rConfig.Pos.get_Item(1)), rCancel);
					}
					break;
				case 4:
					if (rConfig.HeroId > 0 && rConfig.SkillId > 0)
					{
						await HeroCastSkill(rConfig.HeroId, rConfig.SkillId, rCancel);
					}
					break;
				case 5:
					if (rConfig.UnitCid > 0 && rConfig.UnitHp > 0)
					{
						await UnitHpLow(rConfig.UnitCid, rConfig.UnitHp, rCancel);
					}
					if (!IsGuideRunValid(restartVersion, rCancel))
					{
						return;
					}
					if (rConfig.HeroId > 0)
					{
						await WaitForHeroPermitCast(rConfig.HeroId, rCancel);
					}
					break;
				case 6:
					CBattleLogicModule.NetCore.CS_RequestGuideBattle(rConfig.Id);
					break;
				}
				rConfig = ((rConfig.NextStep <= 0) ? null : TableCenter.guideBattle.Get(rConfig.NextStep));
			}
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			if (restartVersion == _restartVersion)
			{
				StopRunningGuide();
				_curGuideId = 0;
			}
		}
	}

	private void StopRunningGuide()
	{
		ctrl?.queueCtrl?.UnRegisterCmdStart(OnCommandStart);
		Cancel();
		_curHeroCid = 0;
		_curSelectUnit = null;
		_curTargetPos = Vector3.zero;
		_castSkillId = 0;
		_curWaitCastCompleteUnitCid = 0;
		_targetUnit = null;
		_unitHp = 0;
		_waitHeroPermitCastTask = null;
		_guideModuleTask = null;
		_heroToPosTask = null;
		_heroCastTask = null;
		_waitUnitHpLow = null;
		_waitWeaknessBreakTask = null;
	}

	private bool IsGuideRunValid(int restartVersion, CancellationToken cancel)
	{
		if (restartVersion == _restartVersion)
		{
			return !cancel.IsCancellationRequested;
		}
		return false;
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		_restartVersion++;
		StopRunningGuide();
		_curGuideId = 0;
	}

	private static EBattleFunction ParseFunctionOpen(IReadOnlyList<int> function)
	{
		EBattleFunction eBattleFunction = EBattleFunction.None;
		if (function.Count > 0 && function.get_Item(0) > 0)
		{
			eBattleFunction |= EBattleFunction.Move;
		}
		if (function.Count > 1 && function.get_Item(1) > 0)
		{
			eBattleFunction |= EBattleFunction.Skill;
		}
		if (function.Count > 2 && function.get_Item(2) > 0)
		{
			eBattleFunction |= EBattleFunction.StanBy;
		}
		if (function.Count > 3 && function.get_Item(3) > 0)
		{
			eBattleFunction |= EBattleFunction.Skip;
		}
		if (function.Count > 4 && function.get_Item(4) > 0)
		{
			eBattleFunction |= EBattleFunction.Accelerate;
		}
		if (function.Count > 5 && function.get_Item(5) > 0)
		{
			eBattleFunction |= EBattleFunction.Auto;
		}
		if (function.Count > 6 && function.get_Item(6) > 0)
		{
			eBattleFunction |= EBattleFunction.Detail;
		}
		if (function.Count > 7 && function.get_Item(7) > 0)
		{
			eBattleFunction |= EBattleFunction.Setting;
		}
		return eBattleFunction;
	}

	private void OnCommandStart(IBaseBattleCommandView cmd)
	{
		BattleData data = Singleton<BattleManager>.Instance.ctrl.data;
		if (_waitHeroPermitCastTask != null && cmd is BattleCommandView_PermitCast battleCommandView_PermitCast)
		{
			UnitView unit = data.GetUnit(battleCommandView_PermitCast.executorID);
			if (_curHeroCid == 0 || unit.configID == _curHeroCid)
			{
				AutoResetUniTaskCompletionSource<UnitView> waitHeroPermitCastTask = _waitHeroPermitCastTask;
				_waitHeroPermitCastTask = null;
				waitHeroPermitCastTask?.TrySetResult(unit);
			}
		}
		if (_heroCastTask != null && cmd is BattleCommandView_CastSkillComplete battleCommandView_CastSkillComplete && data.GetUnit(battleCommandView_CastSkillComplete.executorID).configID == _curWaitCastCompleteUnitCid)
		{
			AutoResetUniTaskCompletionSource heroCastTask = _heroCastTask;
			_heroCastTask = null;
			heroCastTask.TrySetResult();
		}
		if (_waitWeaknessBreakTask != null && _waitWeaknessBreakTask != null && cmd is BattleCommandView_WeaknessPoint battleCommandView_WeaknessPoint && battleCommandView_WeaknessPoint.command.point <= 0)
		{
			AutoResetUniTaskCompletionSource<UnitView> waitWeaknessBreakTask = _waitWeaknessBreakTask;
			_waitWeaknessBreakTask = null;
			UnitView unit2 = data.GetUnit(battleCommandView_WeaknessPoint.executorID);
			waitWeaknessBreakTask?.TrySetResult(unit2);
		}
	}

	private void Cancel()
	{
		try
		{
			CancellationTokenSource cancelSource = _cancelSource;
			_cancelSource = null;
			cancelSource?.Cancel();
			cancelSource?.Dispose();
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}

	protected override void OnDispose()
	{
		StopRunningGuide();
		_curGuideId = 0;
		base.OnDispose();
	}

	private async UniTask TriggerGuide(int guidId, CancellationToken cancel)
	{
		CustomGuideTriggerParam customGuideTriggerParam = ClassPool.Get<CustomGuideTriggerParam>();
		customGuideTriggerParam.Init(GuideTriggerOperationType.Battle, guidId);
		Singleton<GuideModule>.Instance.TryTrigger(customGuideTriggerParam);
		int nTimeoutCount = 0;
		while (!Singleton<GuideModule>.Instance.isGuidePanelOpen && nTimeoutCount++ < 500)
		{
			await UniTask.Yield();
			if (cancel.IsCancellationRequested)
			{
				return;
			}
		}
		AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = (_guideModuleTask = AutoResetUniTaskCompletionSource.Create());
		using (cancel.Register(() =>
		{
			AutoResetUniTaskCompletionSource guideModuleTask = _guideModuleTask;
			_guideModuleTask = null;
			guideModuleTask?.TrySetCanceled();
		}))
		{
			await autoResetUniTaskCompletionSource.Task;
		}
	}

	private async UniTask TriggerGuideWithPause(int guidId, CancellationToken cancel)
	{
		Singleton<BattleManager>.Instance.Pause();
		try
		{
			CustomGuideTriggerParam customGuideTriggerParam = ClassPool.Get<CustomGuideTriggerParam>();
			customGuideTriggerParam.Init(GuideTriggerOperationType.Battle, guidId);
			Singleton<GuideModule>.Instance.TryTrigger(customGuideTriggerParam);
			int nTimeoutCount = 0;
			while (!Singleton<GuideModule>.Instance.isGuidePanelOpen && nTimeoutCount++ < 500)
			{
				await UniTask.Yield();
				if (cancel.IsCancellationRequested)
				{
					return;
				}
			}
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = (_guideModuleTask = AutoResetUniTaskCompletionSource.Create());
			using (cancel.Register(() =>
			{
				AutoResetUniTaskCompletionSource guideModuleTask = _guideModuleTask;
				_guideModuleTask = null;
				guideModuleTask?.TrySetCanceled();
			}))
			{
				await autoResetUniTaskCompletionSource.Task;
			}
		}
		finally
		{
			Singleton<BattleManager>.Instance.Resume();
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForHeroPermitCast_003Ed__28))]
	private UniTask<UnitView> WaitForHeroPermitCast(int heroId, CancellationToken cancel)
	{
		_003CWaitForHeroPermitCast_003Ed__28 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<UnitView>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.heroId = heroId;
		stateMachine.cancel = cancel;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTask HeroMoveToPos(int heroId, Vector3 pos, CancellationToken cancel)
	{
		uint effectId = 0u;
		try
		{
			UnitView unitView = await WaitForHeroPermitCast(heroId, cancel);
			Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetUIPartDisable(~EBattleInputPart.Joystick, 0);
			EffectInitParam rParam = new EffectInitParam("Res/03_Prefabs/Effect/Common_Effect/FX_zhiyinbiaoji_01.prefab", null, pos, Quaternion.identity, null, 1f, isLoop: true, EVFXSpace.World);
			effectId = Singleton<BattleEffectManager>.Instance.PlayEffect(rParam).GUID;
			if (unitView != null)
			{
				AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = (_heroToPosTask = AutoResetUniTaskCompletionSource.Create());
				using (cancel.Register(() =>
				{
					AutoResetUniTaskCompletionSource heroToPosTask = _heroToPosTask;
					_heroToPosTask = null;
					heroToPosTask?.TrySetCanceled();
				}))
				{
					_curSelectUnit = unitView;
					_curTargetPos = pos;
					await autoResetUniTaskCompletionSource.Task;
				}
			}
		}
		finally
		{
			_heroToPosTask = null;
			_curSelectUnit = null;
			_curTargetPos = Vector3.zero;
			if (effectId != 0)
			{
				Singleton<BattleEffectManager>.Instance.EnterEndStage(effectId);
			}
			Singleton<BattleManager>.Instance.ctrl.orderCtrl.input.ResetMoveJoystick();
			Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetUIPartDisable(EBattleInputPart.None, 0);
		}
	}

	private async UniTask HeroCastSkill(int heroId, int skillId, CancellationToken cancel)
	{
		UnitView unitView = await WaitForHeroPermitCast(heroId, cancel);
		if (unitView == null)
		{
			return;
		}
		Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetUIPartDisable(EBattleInputPart.All, skillId);
		try
		{
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = (_heroCastTask = AutoResetUniTaskCompletionSource.Create());
			using (cancel.Register(() =>
			{
				AutoResetUniTaskCompletionSource heroCastTask = _heroCastTask;
				_heroCastTask = null;
				heroCastTask?.TrySetCanceled();
			}))
			{
				_curSelectUnit = unitView;
				_castSkillId = skillId;
				_curWaitCastCompleteUnitCid = heroId;
				await autoResetUniTaskCompletionSource.Task;
			}
		}
		finally
		{
			_heroCastTask = null;
			_curSelectUnit = null;
			_castSkillId = 0;
			_curWaitCastCompleteUnitCid = 0;
			Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetUIPartDisable(EBattleInputPart.None, 0);
		}
	}

	private async UniTask UnitHpLow(int unitCid, int hp, CancellationToken cancel)
	{
		UnitView unitView = null;
		foreach (UnitView unit in Singleton<BattleManager>.Instance.ctrl.data.units)
		{
			if (unit.configID == unitCid)
			{
				unitView = unit;
				break;
			}
		}
		if (unitView == null)
		{
			LogGame.LogError($"战斗引导{_curGuideId} 找不到单位[{unitCid}]");
			return;
		}
		try
		{
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = (_waitUnitHpLow = AutoResetUniTaskCompletionSource.Create());
			using (cancel.Register(() =>
			{
				AutoResetUniTaskCompletionSource waitUnitHpLow = _waitUnitHpLow;
				_waitUnitHpLow = null;
				waitUnitHpLow?.TrySetCanceled();
			}))
			{
				_targetUnit = unitView;
				_unitHp = hp;
				await autoResetUniTaskCompletionSource.Task;
			}
		}
		finally
		{
			_targetUnit = null;
			_unitHp = 0;
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForMonsterWeaknessBreak_003Ed__32))]
	private UniTask<UnitView> WaitForMonsterWeaknessBreak(CancellationToken cancel)
	{
		_003CWaitForMonsterWeaknessBreak_003Ed__32 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<UnitView>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cancel = cancel;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}
}
