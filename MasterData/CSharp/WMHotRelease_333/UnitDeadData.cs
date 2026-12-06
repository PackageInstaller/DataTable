using System.Collections.Generic;

public class UnitDeadData : BattlePerformData
{
	private BaseUnitCtrl _unit;

	private List<string> _oldDXEffects = new List<string>();

	private List<string> _oldDXEffectsParams = new List<string>();

	private bool _forceStopTimeline;

	private bool _showDeadSign;

	public void Init(BaseUnitCtrl unit, bool forceStopTimeline)
	{
		_unit = unit;
		_forceStopTimeline = forceStopTimeline;
	}

	public override void PreExcute()
	{
		if (_unit.model.isBlock)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_unit.model.pos);
			_oldDXEffects.AddRange(byPos.data.effects);
			_oldDXEffectsParams.AddRange(byPos.data.effectsParams);
			byPos.RefreshDxEffectOnBroken((_unit as BlockUnitCtrl).blockModel);
		}
		else if (RoundManager.inst.CurCorpsTurn.CanOperate)
		{
			_showDeadSign = true;
			_unit.view.bottomBar?.ShowDeadSign(show: true);
		}
	}

	public override void OnPerform()
	{
		MapLightCtrl.inst.LightOffForRole(quickly: true);
		BattleUI.inst.UpdateShowEnemyCount();
		if (UnitForcesManager.Inst.IsPlayerFriend(_unit.model.unitForce))
		{
			GameAudioManger.Inst.PlayVoice(_unit.model.cardId, "29", null, _unit.model.skinId);
		}
		if (_forceStopTimeline)
		{
			_unit.view.ForceTimelineAllFinish();
		}
		if (_unit.view != null)
		{
			_unit.view.OnDead();
		}
		if (_unit.model.deadFinishType != DeadFinishType.None)
		{
			BattleCompleteEventParam battleCompleteEventParam = null;
			battleCompleteEventParam = ((_unit.model.deadFinishType != DeadFinishType.SelfLose) ? GameCtrl.inst.GetBattleCompleteEventParam(isVictory: true, 1f, 3) : GameCtrl.inst.GetBattleCompleteEventParam(isVictory: false));
			GameCtrl.inst.SetBattleFinish(battleCompleteEventParam);
		}
	}

	public override void Undo()
	{
		base.Undo();
		if (_unit.model.isBlock)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_unit.model.pos);
			byPos.data.ClearEffect(clearDestroyEffects: false);
			for (int i = 0; i < _oldDXEffects.Count; i++)
			{
				byPos.data.AddEffect(_oldDXEffects.get_Item(i), _oldDXEffectsParams.get_Item(i));
			}
		}
		else if (_showDeadSign)
		{
			_showDeadSign = false;
			_unit.view.bottomBar?.ShowDeadSign(show: false);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_oldDXEffects.Clear();
		_oldDXEffectsParams.Clear();
		_forceStopTimeline = false;
		_showDeadSign = false;
	}
}
