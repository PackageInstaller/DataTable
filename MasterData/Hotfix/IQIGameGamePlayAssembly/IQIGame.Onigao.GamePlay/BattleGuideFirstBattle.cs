using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleGuideFirstBattle : BattleGuideBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowGuide_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleGuideFirstBattle _003C_003E4__this;

		private UniTask<UnitView>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			BattleGuideFirstBattle battleGuideFirstBattle = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<UnitView>.Awaiter awaiter2;
				UniTask.Awaiter awaiter;
				switch (num)
				{
				default:
					switch (battleGuideFirstBattle.curIndex++)
					{
					case 1:
						break;
					case 2:
						goto IL_0180;
					case 3:
						goto IL_01f7;
					case 4:
						goto IL_0273;
					case 5:
						goto IL_02ea;
					case 6:
						goto IL_0366;
					case 7:
						goto IL_04c7;
					case 8:
						goto IL_053f;
					case 9:
						goto IL_05bc;
					case 10:
						goto IL_06a5;
					default:
						result = false;
						goto end_IL_000e;
					}
					awaiter2 = battleGuideFirstBattle.WaitForHeroPermitCast(200101, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0101;
				case 0:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0101;
				case 1:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0174;
				case 2:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01eb;
				case 3:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0267;
				case 4:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02de;
				case 5:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_035a;
				case 6:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03d1;
				case 7:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0444;
				case 8:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04bb;
				case 9:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0533;
				case 10:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05b0;
				case 11:
					awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0628;
				case 12:
					awaiter = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_069c;
				case 13:
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0713;
					}
					IL_06a5:
					awaiter = battleGuideFirstBattle.HeroCastSkill(200101, 10101401, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 13);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0713;
					IL_035a:
					awaiter.GetResult();
					break;
					IL_0713:
					awaiter.GetResult();
					break;
					IL_05bc:
					awaiter2 = battleGuideFirstBattle.WaitForHeroPermitCast(200101, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 11);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0628;
					IL_02de:
					awaiter.GetResult();
					break;
					IL_0628:
					awaiter2.GetResult();
					awaiter = battleGuideFirstBattle.TriggerGuide(1006, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 12);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_069c;
					IL_0101:
					awaiter2.GetResult();
					awaiter = battleGuideFirstBattle.TriggerGuide(1001, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0174;
					IL_069c:
					awaiter.GetResult();
					break;
					IL_053f:
					awaiter = battleGuideFirstBattle.HeroCastSkill(200201, 10201301, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 10);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_05b0;
					IL_01f7:
					awaiter = battleGuideFirstBattle.HeroMoveToPos(200101, APIGuideBattle.Step3TargetPos, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0267;
					IL_05b0:
					awaiter.GetResult();
					break;
					IL_04c7:
					awaiter = battleGuideFirstBattle.TriggerGuide(1005, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 9);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0533;
					IL_01eb:
					awaiter.GetResult();
					break;
					IL_0533:
					awaiter.GetResult();
					break;
					IL_0366:
					awaiter2 = battleGuideFirstBattle.WaitForHeroPermitCast(200201, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_03d1;
					IL_0267:
					awaiter.GetResult();
					break;
					IL_03d1:
					awaiter2.GetResult();
					awaiter = battleGuideFirstBattle.TriggerGuide(1007, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 7);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0444;
					IL_0273:
					awaiter = battleGuideFirstBattle.TriggerGuide(1004, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_02de;
					IL_0444:
					awaiter.GetResult();
					awaiter = battleGuideFirstBattle.HeroMoveToPos(200201, APIGuideBattle.Step6TargetPos, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_04bb;
					IL_0174:
					awaiter.GetResult();
					break;
					IL_04bb:
					awaiter.GetResult();
					break;
					IL_02ea:
					awaiter = battleGuideFirstBattle.HeroCastSkill(200101, 10101101, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_035a;
					IL_0180:
					awaiter = battleGuideFirstBattle.TriggerGuide(1002, battleGuideFirstBattle.cancelSource.Token).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_01eb;
				}
				result = true;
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

	private AutoResetUniTaskCompletionSource _heroToPosTask;

	private AutoResetUniTaskCompletionSource _heroCastTask;

	private UnitView _curSelectUnit;

	private Vector3 _curTargetPos;

	private int _castSkillId;

	private int _curWaitCastCompleteUnitCid;

	protected override GuideTriggerOperationType guideType => GuideTriggerOperationType.Battle;

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (_heroToPosTask != null && Vector3.Distance(_curSelectUnit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent).position, _curTargetPos) <= 0.3f)
		{
			AutoResetUniTaskCompletionSource heroToPosTask = _heroToPosTask;
			_heroToPosTask = null;
			_curSelectUnit = null;
			_curTargetPos = Vector3.zero;
			heroToPosTask.TrySetResult();
		}
	}

	public override async UniTask StartGuide()
	{
		Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetFunctionOpen(EBattleFunction.Move | EBattleFunction.Skill | EBattleFunction.StanBy);
		curIndex = 1;
		cancelSource = new CancellationTokenSource();
		while (await ShowGuide() && cancelSource != null && !cancelSource.IsCancellationRequested)
		{
		}
	}

	public override void OnCommandStart(IBaseBattleCommandView cmd)
	{
		base.OnCommandStart(cmd);
		BattleData data = Singleton<BattleManager>.Instance.ctrl.data;
		if (_heroCastTask != null && cmd is BattleCommandView_CastSkillComplete battleCommandView_CastSkillComplete && data.GetUnit(battleCommandView_CastSkillComplete.executorID).configID == _curWaitCastCompleteUnitCid)
		{
			AutoResetUniTaskCompletionSource heroCastTask = _heroCastTask;
			_heroCastTask = null;
			heroCastTask.TrySetResult();
		}
	}

	[AsyncStateMachine(typeof(_003CShowGuide_003Ed__11))]
	private UniTask<bool> ShowGuide()
	{
		_003CShowGuide_003Ed__11 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTask HeroMoveToPos(int heroId, Vector3 pos, CancellationToken cancel)
	{
		Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetUIPartDisable(~EBattleInputPart.Joystick, 0);
		EffectInitParam rParam = new EffectInitParam("Res/03_Prefabs/Effect/Common_Effect/FX_zhiyinbiaoji_01.prefab", null, pos, Quaternion.identity, null, 1f, isLoop: true, EVFXSpace.World);
		uint effectId = Singleton<BattleEffectManager>.Instance.PlayEffect(rParam).GUID;
		UnitView unitView = await WaitForHeroPermitCast(heroId, cancel);
		if (unitView != null)
		{
			AutoResetUniTaskCompletionSource heroToPosTask = AutoResetUniTaskCompletionSource.Create();
			_heroToPosTask = heroToPosTask;
			cancel.Register(() =>
			{
				AutoResetUniTaskCompletionSource heroToPosTask2 = _heroToPosTask;
				_heroToPosTask = null;
				heroToPosTask2?.TrySetCanceled();
			});
			_curSelectUnit = unitView;
			_curTargetPos = pos;
			await _heroToPosTask.Task;
		}
		Singleton<BattleEffectManager>.Instance.EnterEndStage(effectId);
		Singleton<BattleManager>.Instance.ctrl.orderCtrl.input.ResetMoveJoystick();
		Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetUIPartDisable(EBattleInputPart.None, 0);
	}

	private async UniTask HeroCastSkill(int heroId, int skillId, CancellationToken cancel)
	{
		UnitView unitView = await WaitForHeroPermitCast(heroId, cancel);
		if (unitView != null)
		{
			Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetUIPartDisable(EBattleInputPart.All, skillId);
			AutoResetUniTaskCompletionSource heroCastTask = AutoResetUniTaskCompletionSource.Create();
			_heroCastTask = heroCastTask;
			cancel.Register(() =>
			{
				AutoResetUniTaskCompletionSource heroCastTask2 = _heroCastTask;
				_heroCastTask = null;
				heroCastTask2?.TrySetCanceled();
			});
			_curSelectUnit = unitView;
			_castSkillId = skillId;
			_curWaitCastCompleteUnitCid = heroId;
			await _heroCastTask.Task;
			Singleton<BattleManager>.Instance.ctrl.orderCtrl.SetUIPartDisable(EBattleInputPart.None, 0);
		}
	}
}
