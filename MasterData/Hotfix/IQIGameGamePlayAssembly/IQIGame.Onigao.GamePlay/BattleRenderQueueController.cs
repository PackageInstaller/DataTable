using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderQueueController : BattleRenderBaseController
{
	private class WaitingItem : IReusableClassWithFree, IReusableClass
	{
		public int guid;

		public List<IBaseBattleCommandView> cmds = new List<IBaseBattleCommandView>();

		public bool addComplete;

		public bool ready;

		public uint MaxStore => 10u;

		public void OnReset()
		{
			guid = 0;
			for (int i = 0; i < cmds.Count; i++)
			{
				cmds.get_Item(i).Free();
			}
			cmds.Clear();
			addComplete = false;
			ready = false;
		}

		public void Free()
		{
			ClassPool.Put(this);
		}
	}

	private Queue<IBaseBattleCommandView> updateQueue = new Queue<IBaseBattleCommandView>();

	private List<WaitingItem> _waitingCommand = new List<WaitingItem>();

	private Dictionary<int, int> _unitDialog = new Dictionary<int, int>();

	private CancellationTokenSource _cancel;

	private Action<IBaseBattleCommandView> _onCmdStart;

	private IBaseBattleCommandView _curCmd;

	private WaitingItem _curPlayWaitingItem;

	private bool pause;

	private bool end;

	public IBaseBattleCommandView curCmd => _curCmd;

	protected override UniTask OnInitialize(CancellationToken cancel)
	{
		Start();
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeRestart(BattleEnterPOD result)
	{
		Stop();
	}

	protected override UniTask OnAfterRestart(BattleEnterPOD result, CancellationToken cancel)
	{
		Start();
		return UniTask.CompletedTask;
	}

	public void Start()
	{
		_cancel = new CancellationTokenSource();
		_curCmd = null;
		Do().Forget();
		DoWaiting().Forget();
		end = false;
	}

	public void Stop()
	{
		end = true;
		Clear();
		ClearWaitingCommands();
		_curCmd = null;
		_unitDialog.Clear();
		_onCmdStart = null;
		pause = false;
		CancellationTokenSource cancel = _cancel;
		_cancel = null;
		cancel?.Cancel();
	}

	private void Clear()
	{
		int count = updateQueue.Count;
		IBaseBattleCommandView baseBattleCommandView = default;
		while (updateQueue.TryDequeue(ref baseBattleCommandView) && count-- > 0)
		{
			baseBattleCommandView.Free();
		}
		updateQueue.Clear();
	}

	private void ClearWaitingCommands()
	{
		WaitingItem curPlayWaitingItem = _curPlayWaitingItem;
		_curPlayWaitingItem = null;
		for (int i = 0; i < _waitingCommand.Count; i++)
		{
			WaitingItem waitingItem = _waitingCommand.get_Item(i);
			if (waitingItem != curPlayWaitingItem)
			{
				waitingItem.Free();
			}
		}
		_waitingCommand.Clear();
	}

	private async UniTaskVoid Do()
	{
		CancellationTokenSource rCancel = _cancel;
		try
		{
			IBaseBattleCommandView rView = default;
			while (!rCancel.Token.IsCancellationRequested)
			{
				if (pause || _curCmd != null || !updateQueue.TryDequeue(ref rView))
				{
					await UniTask.Yield();
				}
				else
				{
					_curCmd = rView;
					_onCmdStart?.Invoke(rView);
					if (await rView.PlayUpdate(bExecuteNow: false))
					{
						rView.Free();
					}
					if (_curCmd == rView)
					{
						_curCmd = null;
					}
				}
				if (end || rCancel.Token.IsCancellationRequested)
				{
					break;
				}
				rView = null;
			}
		}
		finally
		{
			if (!rCancel.Token.IsCancellationRequested)
			{
				rCancel.Cancel();
			}
		}
	}

	private async UniTaskVoid DoWaiting()
	{
		CancellationTokenSource rCancel = _cancel;
		while (!rCancel.Token.IsCancellationRequested)
		{
			if (pause || _waitingCommand.Count <= 0 || !_waitingCommand.get_Item(0).ready || !_waitingCommand.get_Item(0).addComplete)
			{
				await UniTask.Yield();
			}
			else
			{
				WaitingItem rItem = (_curPlayWaitingItem = _waitingCommand.get_Item(0));
				List<IBaseBattleCommandView> rCmds = rItem.cmds;
				try
				{
					for (int i = 0; i < rCmds.Count; i++)
					{
						await rCmds.get_Item(i).PlayUpdateByWait();
						if (end || rCancel.IsCancellationRequested)
						{
							return;
						}
					}
				}
				finally
				{
					_waitingCommand.Remove(rItem);
					if (_curPlayWaitingItem == rItem)
					{
						_curPlayWaitingItem = null;
					}
					rItem.Free();
				}
			}
			if (end || rCancel.Token.IsCancellationRequested)
			{
				break;
			}
		}
	}

	public void EnQueue(BattleUpdatesPOD pod)
	{
		List<IBaseBattleCommandView> list = ListPool<IBaseBattleCommandView>.Get();
		List<BattleUpdatePOD> unsafe_updates = pod.unsafe_updates;
		BattleCommandView_UniPosChange battleCommandView_UniPosChange = null;
		for (int i = 0; i < unsafe_updates.Count; i++)
		{
			BattleUpdatePOD battleUpdatePOD = unsafe_updates.get_Item(i);
			IBaseBattleCommandView rCommandView;
			if (battleUpdatePOD.data is BattleCommand_PosChange { uniGuid: not 0 } battleCommand_PosChange)
			{
				if (battleCommandView_UniPosChange == null || battleCommandView_UniPosChange.uniGuid != battleCommand_PosChange.uniGuid)
				{
					battleCommandView_UniPosChange = ClassPool.Get<BattleCommandView_UniPosChange>();
					battleCommandView_UniPosChange.Initialize(null, 0, _cancel);
					battleCommandView_UniPosChange.uniGuid = battleCommand_PosChange.uniGuid;
					list.Add(battleCommandView_UniPosChange);
				}
				UnitView unit = Singleton<BattleManager>.Instance.ctrl.data.GetUnit(battleUpdatePOD.executerId);
				battleCommandView_UniPosChange.posChanges.set_Item(unit, battleCommand_PosChange);
			}
			else if (TryParseUpdate(battleUpdatePOD, out rCommandView))
			{
				if (list.Count > 0 && battleUpdatePOD.type == 1 && battleUpdatePOD.data is BattleCommand_StartPart battleCommand_StartPart && list.get_Item(0) is BattleCommandView_CastSkill battleCommandView_CastSkill && battleCommand_StartPart.skillID == battleCommandView_CastSkill.skillID && battleCommand_StartPart.aiMoveType != 0)
				{
					battleCommandView_CastSkill.aiMoveType = battleCommand_StartPart.aiMoveType;
				}
				list.Add(rCommandView);
			}
			else
			{
				LogGame.LogError("解析失败");
			}
		}
		if (pod.prepareEnd)
		{
			MarkFinalBlowCommand(list);
		}
		for (int j = 0; j < list.Count; j++)
		{
			IBaseBattleCommandView rCommand = list.get_Item(j);
			EnQueue(rCommand);
		}
		ListPool<IBaseBattleCommandView>.Put(list);
	}

	private void MarkFinalBlowCommand(List<IBaseBattleCommandView> commandViews)
	{
		for (int num = commandViews.Count - 1; num >= 0; num--)
		{
			if (ContainsEffectiveDamage(commandViews.get_Item(num)))
			{
				commandViews.get_Item(num).finalBlow = true;
				break;
			}
		}
	}

	private bool ContainsEffectiveDamage(IBaseBattleCommandView commandView)
	{
		if (!(commandView is BattleCommandView_SkillEffectiveResponseEnd battleCommandView_SkillEffectiveResponseEnd))
		{
			if (!(commandView is BattleCommandView_Catapult battleCommandView_Catapult))
			{
				if (commandView is BattleCommandView_BuffDamage battleCommandView_BuffDamage)
				{
					return IsEffectiveDamage(battleCommandView_BuffDamage.command.damage);
				}
			}
			else if (!battleCommandView_Catapult.isStart)
			{
				return ContainsEffectiveDamage(battleCommandView_Catapult.command.resp);
			}
			return false;
		}
		return ContainsEffectiveDamage(battleCommandView_SkillEffectiveResponseEnd.command.data?.pod);
	}

	private static bool ContainsEffectiveDamage(ISerializeCustomPOD response)
	{
		if (!(response is DamageResponse damage))
		{
			if (!(response is TotemResponse totemResponse))
			{
				if (!(response is SkillEffectivePackageResponse package))
				{
					if (response is ImpactResponse impactResponse)
					{
						return ContainsEffectiveDamage(impactResponse.packageResp);
					}
					return false;
				}
				return ContainsEffectiveDamage(package);
			}
			if (totemResponse.packageResp != null)
			{
				for (int i = 0; i < totemResponse.packageResp.Count; i++)
				{
					if (ContainsEffectiveDamage(totemResponse.packageResp.get_Item(i)))
					{
						return true;
					}
				}
			}
			return false;
		}
		return IsEffectiveDamage(damage);
	}

	private static bool ContainsEffectiveDamage(SkillEffectivePackageResponse package)
	{
		if (package?.packageResps == null)
		{
			return false;
		}
		for (int i = 0; i < package.packageResps.Count; i++)
		{
			if (ContainsEffectiveDamage(package.packageResps.get_Item(i)?.resp?.pod))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsEffectiveDamage(DamageResponse damage)
	{
		if (damage != null && !damage.dodge)
		{
			return damage.realDamage > 0;
		}
		return false;
	}

	public void EnQueue(IBaseBattleCommandView rCommand)
	{
		updateQueue.Enqueue(rCommand);
	}

	public void InterruptAndPlayEnd(BattleEndPOD endPod)
	{
		Stop();
		Singleton<LoadingModule>.Instance.EndLoading();
		Start();
		EnQueue(CreateEndCommandView(endPod));
	}

	public bool TryPeek(out IBaseBattleCommandView rCmd)
	{
		return updateQueue.TryPeek(ref rCmd);
	}

	public bool InWaitCastSkill(out BattleCommandView_PermitCast rPermit, UnitView rUnit = null)
	{
		rPermit = _curCmd as BattleCommandView_PermitCast;
		if (rPermit != null)
		{
			if (rUnit != null)
			{
				return rUnit.guid == rPermit.executorID;
			}
			return true;
		}
		return false;
	}

	public void Pause(bool pause)
	{
		this.pause = pause;
	}

	public bool InWaitingQueue()
	{
		return _waitingCommand.Count > 0;
	}

	public bool AddWaitingAction(IBaseBattleCommandView rCommand)
	{
		if (rCommand == null)
		{
			return false;
		}
		for (int i = 0; i < _waitingCommand.Count; i++)
		{
			WaitingItem waitingItem = _waitingCommand.get_Item(_waitingCommand.Count - 1 - i);
			if (!waitingItem.addComplete)
			{
				waitingItem.cmds.Add(rCommand);
				TrySealByEndCommand(rCommand);
				return true;
			}
		}
		return false;
	}

	public void TrySealRemainingWaitingQueues()
	{
		if (pause || updateQueue.Count > 0)
		{
			return;
		}
		for (int i = 0; i < _waitingCommand.Count; i++)
		{
			WaitingItem waitingItem = _waitingCommand.get_Item(i);
			if (!waitingItem.addComplete)
			{
				waitingItem.addComplete = true;
				LogGame.LogWarning($"主Command队列已耗尽，Wait队列[{waitingItem.guid}]兜底封口。");
			}
		}
	}

	public void TrySealByEndCommand(IBaseBattleCommandView command)
	{
		if (TryGetCompletionGuid(command, out var responseGUID))
		{
			SealWaitingQueue(responseGUID);
		}
	}

	private bool TryGetCompletionGuid(IBaseBattleCommandView command, out int responseGUID)
	{
		responseGUID = 0;
		if (command is BattleCommandView_SkillEffectiveEnd battleCommandView_SkillEffectiveEnd)
		{
			responseGUID = battleCommandView_SkillEffectiveEnd.command.responseGUID;
			return true;
		}
		if (!(command is BattleCommandView_SkillEffectiveResponseEnd battleCommandView_SkillEffectiveResponseEnd))
		{
			if (command is BattleCommandView_Catapult { isStart: false } battleCommandView_Catapult)
			{
				return (responseGUID = CatapultResponse.GetRespGuid(battleCommandView_Catapult.respGuid, battleCommandView_Catapult.index)) > 0;
			}
			return false;
		}
		return (responseGUID = battleCommandView_SkillEffectiveResponseEnd.command.responseGuid) > 0;
	}

	public void RegisterWaitingQueue(int guid)
	{
		WaitingItem waitingItem = ClassPool.Get<WaitingItem>();
		waitingItem.guid = guid;
		_waitingCommand.Add(waitingItem);
	}

	private void SealWaitingQueue(int guid)
	{
		for (int i = 0; i < _waitingCommand.Count; i++)
		{
			WaitingItem waitingItem = _waitingCommand.get_Item(_waitingCommand.Count - 1 - i);
			if (waitingItem.guid == guid)
			{
				waitingItem.addComplete = true;
				break;
			}
		}
	}

	public void OnWaitComplete(int responseGuid)
	{
		CancellationTokenSource cancel = _cancel;
		if (end || cancel == null || cancel.IsCancellationRequested)
		{
			return;
		}
		int count = _waitingCommand.Count;
		for (int i = 0; i < count; i++)
		{
			int index = count - 1 - i;
			if (_waitingCommand.get_Item(index).guid == responseGuid)
			{
				_waitingCommand.get_Item(index).ready = true;
				break;
			}
		}
	}

	public void AddDialog(int unitGUID, int dialogType)
	{
		_unitDialog.TryAdd(unitGUID, dialogType);
	}

	public bool TryGetDialog(int unitGUID, int dialogType)
	{
		if (_unitDialog.TryGetValue(unitGUID, out var value) && value == dialogType)
		{
			_unitDialog.Remove(unitGUID);
			return true;
		}
		return false;
	}

	protected override void OnDispose()
	{
		end = true;
		Clear();
		ClearWaitingCommands();
		_curCmd = null;
		if (_cancel != null)
		{
			CancellationTokenSource cancel = _cancel;
			_cancel = null;
			cancel.Cancel();
		}
		_unitDialog.Clear();
		_onCmdStart = null;
		base.OnDispose();
	}

	public BattleCommandView_Start CreateStartCommandView()
	{
		BattleCommandView_Start battleCommandView_Start = ClassPool.Get<BattleCommandView_Start>();
		battleCommandView_Start.Initialize(null, 0, _cancel);
		return battleCommandView_Start;
	}

	public BattleCommandView_End CreateEndCommandView(BattleEndPOD rEndPOD)
	{
		BattleCommandView_End battleCommandView_End = ClassPool.Get<BattleCommandView_End>();
		battleCommandView_End.Initialize(null, 0, _cancel);
		battleCommandView_End.battleEndPod = rEndPOD;
		return battleCommandView_End;
	}

	public BattleCommandView_WaitCastSkill CreateWaitCommandView()
	{
		BattleCommandView_WaitCastSkill battleCommandView_WaitCastSkill = ClassPool.Get<BattleCommandView_WaitCastSkill>();
		battleCommandView_WaitCastSkill.Initialize(null, 0, _cancel);
		return battleCommandView_WaitCastSkill;
	}

	public void RegisterCmdStart(Action<IBaseBattleCommandView> onCmdEnd)
	{
		_onCmdStart = (Action<IBaseBattleCommandView>)Delegate.Combine(_onCmdStart, onCmdEnd);
	}

	public void UnRegisterCmdStart(Action<IBaseBattleCommandView> onCmdEnd)
	{
		_onCmdStart = (Action<IBaseBattleCommandView>)Delegate.Remove(_onCmdStart, onCmdEnd);
	}

	private bool TryParseUpdate(BattleUpdatePOD rPOD, out IBaseBattleCommandView rCommandView)
	{
		rCommandView = null;
		if (rPOD == null)
		{
			return false;
		}
		switch ((EBattleUpdateType)rPOD.type)
		{
		case EBattleUpdateType.StartPart:
		{
			BattleCommand_StartPart command38 = rPOD.data as BattleCommand_StartPart;
			BattleCommandView_StartPart battleCommandView_StartPart = ClassPool.Get<BattleCommandView_StartPart>();
			battleCommandView_StartPart.Initialize(command38, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_StartPart;
			break;
		}
		case EBattleUpdateType.SkillEffectiveStart:
		{
			BattleCommand_SkillEffectiveStart command37 = rPOD.data as BattleCommand_SkillEffectiveStart;
			BattleCommandView_SkillEffectiveStart battleCommandView_SkillEffectiveStart = ClassPool.Get<BattleCommandView_SkillEffectiveStart>();
			battleCommandView_SkillEffectiveStart.Initialize(command37, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_SkillEffectiveStart;
			break;
		}
		case EBattleUpdateType.BuffChange:
		{
			BattleCommand_BuffChange command36 = rPOD.data as BattleCommand_BuffChange;
			BattleCommandView_BuffChange battleCommandView_BuffChange = ClassPool.Get<BattleCommandView_BuffChange>();
			battleCommandView_BuffChange.Initialize(command36, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_BuffChange;
			break;
		}
		case EBattleUpdateType.AttrChange:
		{
			BattleCommand_AttrChange command35 = rPOD.data as BattleCommand_AttrChange;
			BattleCommandView_AttrChange battleCommandView_AttrChange = ClassPool.Get<BattleCommandView_AttrChange>();
			battleCommandView_AttrChange.Initialize(command35, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_AttrChange;
			break;
		}
		case EBattleUpdateType.PosChange:
		{
			BattleCommand_PosChange command34 = rPOD.data as BattleCommand_PosChange;
			BattleCommandView_PosChange battleCommandView_PosChange = ClassPool.Get<BattleCommandView_PosChange>();
			battleCommandView_PosChange.Initialize(command34, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_PosChange;
			break;
		}
		case EBattleUpdateType.Dead:
		{
			BattleCommand_Dead command33 = rPOD.data as BattleCommand_Dead;
			BattleCommandView_Dead battleCommandView_Dead = ClassPool.Get<BattleCommandView_Dead>();
			battleCommandView_Dead.Initialize(command33, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Dead;
			break;
		}
		case EBattleUpdateType.BuffDamage:
		{
			BattleCommand_BuffDamage command32 = rPOD.data as BattleCommand_BuffDamage;
			BattleCommandView_BuffDamage battleCommandView_BuffDamage = ClassPool.Get<BattleCommandView_BuffDamage>();
			battleCommandView_BuffDamage.Initialize(command32, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_BuffDamage;
			break;
		}
		case EBattleUpdateType.Shield:
		{
			BattleCommand_Shield command31 = rPOD.data as BattleCommand_Shield;
			BattleCommandView_Shield battleCommandView_Shield = ClassPool.Get<BattleCommandView_Shield>();
			battleCommandView_Shield.Initialize(command31, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Shield;
			break;
		}
		case EBattleUpdateType.CustomProperty:
		{
			BattleCommand_CustomProperty command30 = rPOD.data as BattleCommand_CustomProperty;
			BattleCommandView_CustomProperty battleCommandView_CustomProperty = ClassPool.Get<BattleCommandView_CustomProperty>();
			battleCommandView_CustomProperty.Initialize(command30, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_CustomProperty;
			break;
		}
		case EBattleUpdateType.BuffCure:
		{
			BattleCommand_BuffCure command29 = rPOD.data as BattleCommand_BuffCure;
			BattleCommandView_BuffCure battleCommandView_BuffCure = ClassPool.Get<BattleCommandView_BuffCure>();
			battleCommandView_BuffCure.Initialize(command29, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_BuffCure;
			break;
		}
		case EBattleUpdateType.AddSkill:
		{
			BattleCommand_AddSkill command28 = rPOD.data as BattleCommand_AddSkill;
			BattleCommandView_AddSkill battleCommandView_AddSkill = ClassPool.Get<BattleCommandView_AddSkill>();
			battleCommandView_AddSkill.Initialize(command28, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_AddSkill;
			break;
		}
		case EBattleUpdateType.Dispel:
		{
			BattleCommand_Dispel command27 = rPOD.data as BattleCommand_Dispel;
			BattleCommandView_Dispel battleCommandView_Dispel = ClassPool.Get<BattleCommandView_Dispel>();
			battleCommandView_Dispel.Initialize(command27, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Dispel;
			break;
		}
		case EBattleUpdateType.WeaknessPoint:
		{
			BattleCommand_WeaknessPoint command26 = rPOD.data as BattleCommand_WeaknessPoint;
			BattleCommandView_WeaknessPoint battleCommandView_WeaknessPoint = ClassPool.Get<BattleCommandView_WeaknessPoint>();
			battleCommandView_WeaknessPoint.Initialize(command26, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_WeaknessPoint;
			break;
		}
		case EBattleUpdateType.SkillEffectiveResponseStart:
		{
			BattleCommand_SkillEffectiveResponseStart command25 = rPOD.data as BattleCommand_SkillEffectiveResponseStart;
			BattleCommandView_SkillEffectiveResponseStart battleCommandView_SkillEffectiveResponseStart = ClassPool.Get<BattleCommandView_SkillEffectiveResponseStart>();
			battleCommandView_SkillEffectiveResponseStart.Initialize(command25, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_SkillEffectiveResponseStart;
			break;
		}
		case EBattleUpdateType.SkillEffectiveResponseEnd:
		{
			BattleCommand_SkillEffectiveResponseEnd command24 = rPOD.data as BattleCommand_SkillEffectiveResponseEnd;
			BattleCommandView_SkillEffectiveResponseEnd battleCommandView_SkillEffectiveResponseEnd = ClassPool.Get<BattleCommandView_SkillEffectiveResponseEnd>();
			battleCommandView_SkillEffectiveResponseEnd.Initialize(command24, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_SkillEffectiveResponseEnd;
			break;
		}
		case EBattleUpdateType.Charge:
		{
			BattleCommand_Charge command23 = rPOD.data as BattleCommand_Charge;
			BattleCommandView_Charge battleCommandView_Charge = ClassPool.Get<BattleCommandView_Charge>();
			battleCommandView_Charge.Initialize(command23, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Charge;
			break;
		}
		case EBattleUpdateType.ChargeStop:
		{
			BattleCommand_ChargeStop command22 = rPOD.data as BattleCommand_ChargeStop;
			BattleCommandView_ChargeStop battleCommandView_ChargeStop = ClassPool.Get<BattleCommandView_ChargeStop>();
			battleCommandView_ChargeStop.Initialize(command22, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_ChargeStop;
			break;
		}
		case EBattleUpdateType.Morph:
		{
			BattleCommand_Morph command21 = rPOD.data as BattleCommand_Morph;
			BattleCommandView_Morph battleCommandView_Morph = ClassPool.Get<BattleCommandView_Morph>();
			battleCommandView_Morph.Initialize(command21, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Morph;
			break;
		}
		case EBattleUpdateType.Round:
		{
			BattleCommand_Round command20 = rPOD.data as BattleCommand_Round;
			BattleCommandView_Round battleCommandView_Round = ClassPool.Get<BattleCommandView_Round>();
			battleCommandView_Round.Initialize(command20, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Round;
			break;
		}
		case EBattleUpdateType.Turn:
		{
			BattleCommand_Turn command19 = rPOD.data as BattleCommand_Turn;
			BattleCommandView_Turn battleCommandView_Turn = ClassPool.Get<BattleCommandView_Turn>();
			battleCommandView_Turn.Initialize(command19, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Turn;
			break;
		}
		case EBattleUpdateType.PermitCast:
		{
			BattleCommand_PermitCast command18 = rPOD.data as BattleCommand_PermitCast;
			BattleCommandView_PermitCast battleCommandView_PermitCast = ClassPool.Get<BattleCommandView_PermitCast>();
			battleCommandView_PermitCast.Initialize(command18, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_PermitCast;
			break;
		}
		case EBattleUpdateType.CastSkill:
		{
			BattleCommand_CastSkill command17 = rPOD.data as BattleCommand_CastSkill;
			BattleCommandView_CastSkill battleCommandView_CastSkill = ClassPool.Get<BattleCommandView_CastSkill>();
			battleCommandView_CastSkill.Initialize(command17, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_CastSkill;
			break;
		}
		case EBattleUpdateType.CastSkillComplete:
		{
			BattleCommand_CastSkillComplete command16 = rPOD.data as BattleCommand_CastSkillComplete;
			BattleCommandView_CastSkillComplete battleCommandView_CastSkillComplete = ClassPool.Get<BattleCommandView_CastSkillComplete>();
			battleCommandView_CastSkillComplete.Initialize(command16, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_CastSkillComplete;
			break;
		}
		case EBattleUpdateType.Substitute:
		{
			BattleCommand_Substitute command15 = rPOD.data as BattleCommand_Substitute;
			BattleCommandView_Substitute battleCommandView_Substitute = ClassPool.Get<BattleCommandView_Substitute>();
			battleCommandView_Substitute.Initialize(command15, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Substitute;
			break;
		}
		case EBattleUpdateType.NextWave:
		{
			BattleCommand_NextWave command14 = rPOD.data as BattleCommand_NextWave;
			BattleCommandView_NextWave battleCommandView_NextWave = ClassPool.Get<BattleCommandView_NextWave>();
			battleCommandView_NextWave.Initialize(command14, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_NextWave;
			break;
		}
		case EBattleUpdateType.SkillEffectiveEnd:
		{
			BattleCommand_SkillEffectiveEnd command13 = rPOD.data as BattleCommand_SkillEffectiveEnd;
			BattleCommandView_SkillEffectiveEnd battleCommandView_SkillEffectiveEnd = ClassPool.Get<BattleCommandView_SkillEffectiveEnd>();
			battleCommandView_SkillEffectiveEnd.Initialize(command13, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_SkillEffectiveEnd;
			break;
		}
		case EBattleUpdateType.RemoveUnit:
		{
			BattleCommand_RemoveUnit command12 = rPOD.data as BattleCommand_RemoveUnit;
			BattleCommandView_RemoveUnit battleCommandView_RemoveUnit = ClassPool.Get<BattleCommandView_RemoveUnit>();
			battleCommandView_RemoveUnit.Initialize(command12, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_RemoveUnit;
			break;
		}
		case EBattleUpdateType.Catapult:
		{
			BattleCommand_Catapult command11 = rPOD.data as BattleCommand_Catapult;
			BattleCommandView_Catapult battleCommandView_Catapult = ClassPool.Get<BattleCommandView_Catapult>();
			battleCommandView_Catapult.Initialize(command11, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Catapult;
			break;
		}
		case EBattleUpdateType.TriggerCombo:
		{
			BattleCommand_TriggerCombo command10 = rPOD.data as BattleCommand_TriggerCombo;
			BattleCommandView_TriggerCombo battleCommandView_TriggerCombo = ClassPool.Get<BattleCommandView_TriggerCombo>();
			battleCommandView_TriggerCombo.Initialize(command10, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_TriggerCombo;
			break;
		}
		case EBattleUpdateType.NextStage:
		{
			BattleCommand_NextStage command9 = rPOD.data as BattleCommand_NextStage;
			BattleCommandView_NextStage battleCommandView_NextStage = ClassPool.Get<BattleCommandView_NextStage>();
			battleCommandView_NextStage.Initialize(command9, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_NextStage;
			break;
		}
		case EBattleUpdateType.Bubble:
		{
			BattleCommand_Bubble command8 = rPOD.data as BattleCommand_Bubble;
			BattleCommandView_Bubble battleCommandView_Bubble = ClassPool.Get<BattleCommandView_Bubble>();
			battleCommandView_Bubble.Initialize(command8, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Bubble;
			break;
		}
		case EBattleUpdateType.ObstructEnable:
		{
			BattleCommand_ObstructEnable command7 = rPOD.data as BattleCommand_ObstructEnable;
			BattleCommandView_ObstructEnable battleCommandView_ObstructEnable = ClassPool.Get<BattleCommandView_ObstructEnable>();
			battleCommandView_ObstructEnable.Initialize(command7, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_ObstructEnable;
			break;
		}
		case EBattleUpdateType.SkillExecute:
		{
			BattleCommand_SkillExecute command6 = rPOD.data as BattleCommand_SkillExecute;
			BattleCommandView_SkillExecute battleCommandView_SkillExecute = ClassPool.Get<BattleCommandView_SkillExecute>();
			battleCommandView_SkillExecute.Initialize(command6, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_SkillExecute;
			break;
		}
		case EBattleUpdateType.SkillOrder:
		{
			BattleCommand_SkillOrder command5 = rPOD.data as BattleCommand_SkillOrder;
			BattleCommandView_SkillOrder battleCommandView_SkillOrder = ClassPool.Get<BattleCommandView_SkillOrder>();
			battleCommandView_SkillOrder.Initialize(command5, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_SkillOrder;
			break;
		}
		case EBattleUpdateType.Halo:
		{
			BattleCommand_Halo command4 = rPOD.data as BattleCommand_Halo;
			BattleCommandView_Halo battleCommandView_Halo = ClassPool.Get<BattleCommandView_Halo>();
			battleCommandView_Halo.Initialize(command4, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_Halo;
			break;
		}
		case EBattleUpdateType.HaloStop:
		{
			BattleCommand_HaloStop command3 = rPOD.data as BattleCommand_HaloStop;
			BattleCommandView_HaloStop battleCommandView_HaloStop = ClassPool.Get<BattleCommandView_HaloStop>();
			battleCommandView_HaloStop.Initialize(command3, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_HaloStop;
			break;
		}
		case EBattleUpdateType.HaloRotate:
		{
			BattleCommand_HaloRotate command2 = rPOD.data as BattleCommand_HaloRotate;
			BattleCommandView_HaloRotate battleCommandView_HaloRotate = ClassPool.Get<BattleCommandView_HaloRotate>();
			battleCommandView_HaloRotate.Initialize(command2, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_HaloRotate;
			break;
		}
		case EBattleUpdateType.PlayEffect:
		{
			BattleCommand_PlayEffect command = rPOD.data as BattleCommand_PlayEffect;
			BattleCommandView_PlayEffect battleCommandView_PlayEffect = ClassPool.Get<BattleCommandView_PlayEffect>();
			battleCommandView_PlayEffect.Initialize(command, rPOD.executerId, _cancel);
			rCommandView = battleCommandView_PlayEffect;
			break;
		}
		default:
			throw new Exception($"在尝试解析未指定的BattleCommand:{(EBattleUpdateType)rPOD.type}");
		}
		return rCommandView != null;
	}
}
