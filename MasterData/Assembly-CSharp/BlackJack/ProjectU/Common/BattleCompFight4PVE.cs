using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4PVE : BattleCompFightBase, IBattleCompFight4PVE, IBattleCompFightBase, IBattleCompBase, IBattleFightBase, IBattleEventProcessor
{
	[CompilerGenerated]
	private sealed class _003COnBattleCampActionStartingEnd_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _0024vS;

		private object _0024VS;

		public BattleCompFight4PVE _003C_003E4__this;

		private object _0024a
		{
			[DebuggerHidden]
			get
			{
				return _0024VS;
			}
		}

		private object _0024A
		{
			[DebuggerHidden]
			get
			{
				return _0024VS;
			}
		}

		[DebuggerHidden]
		public _003COnBattleCampActionStartingEnd_003Ed__4(int _1)
		{
			_0024vS = _1;
		}

		[DebuggerHidden]
		private void _0024yTC()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $yTC
			this._0024yTC();
		}

		private bool MoveNext()
		{
			int num = _0024vS;
			BattleCompFight4PVE battleCompFight4PVE = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_0024vS = -1;
				battleCompFight4PVE.m_state = BattleFightState.InCampAction;
				_0024VS = null;
				_0024vS = 1;
				return true;
			case 1:
				_0024vS = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private void _0024zTC()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $zTC
			this._0024zTC();
		}
	}

	public BattleCompFight4PVE(IBattleCompOwner _1, uint _1)
		: base(_1, _1)
	{
	}

	protected override void _0024rTC(uint _1)
	{
		switch (m_state)
		{
		case BattleFightState.Starting:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleStartingEnd_003Ed__144))] () =>
			{
				_0024qvC();
				_0024NQA();
				yield return null;
				yield return _0024PvC(_1: true);
			});
			break;
		case BattleFightState.BattleTurnStarting:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleTurnStartingEnd_003Ed__150))] () =>
			{
				_0024oQA(m_battleTurnCount);
				yield return null;
			});
			break;
		case BattleFightState.CampActionStarting:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(_003COnBattleCampActionStartingEnd_003Ed__4))] () =>
			{
				m_state = BattleFightState.InCampAction;
				yield return null;
			});
			break;
		case BattleFightState.InCampAction:
			if (m_battleCompReferee._0024jVC())
			{
				m_state = BattleFightState.BattleEnding;
			}
			else if (_0024FUC())
			{
				if (m_fightCmdQueue.Count > 0)
				{
					if (!_0024HQA())
					{
						DebugUtility._0024Pdb("BattleCompFight4PVE::TickFightCmd fail");
					}
				}
				else if (m_currInTurnTeam != null && m_currInTurnTeam is BattleTeamPlayer)
				{
					m_playerTeamInputDuration += _1;
					if (_0024eOA())
					{
						_0024sTC(_1);
					}
				}
			}
			else
			{
				m_corutineHelper.StartCorutine(_0024DOA(_1));
			}
			break;
		case BattleFightState.BattleTurnEnding:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleTurnEndingEnd_003Ed__153))] () =>
			{
				_0024oUC().CurStage = BattleActionStage.BattleTurnEnd;
				_0024mQA((BattleTeamBase battleTeamBase) =>
				{
					battleTeamBase._0024biA();
				});
				yield return null;
				BattleActorEnclosureBuf battleActorEnclosureBuf = _0024qUC();
				if (battleActorEnclosureBuf != null)
				{
					battleActorEnclosureBuf._0024OBA();
					yield return null;
				}
				DebugUtility._0024Odb("OnBattleTurnEndingEnd, turn count:{0}, sessionId:{1}, randomSeed:{2}, lastResult:{3}", _0024gUC(), _0024UqA(), m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
				_0024OQA(m_battleTurnCount);
				yield return null;
				if (m_battleCompReferee._0024jVC())
				{
					m_state = BattleFightState.BattleEnding;
				}
				else
				{
					yield return _0024PvC();
				}
			});
			break;
		case BattleFightState.BattleEnding:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleEndingEnd_003Ed__156))] () =>
			{
				m_isWaitForViewProcessEnd = true;
				BattleRecord battleRecord = m_compRecord._0024VwC();
				battleRecord.m_winTeam = m_battleCompReferee._0024JVC();
				_0024hQA();
				battleRecord.m_star = m_starCount;
				battleRecord.m_battleTurnCount = m_battleTurnCount;
				if (base._0024KT != null)
				{
					base._0024KT(m_compRecord._0024VwC(), m_isWaitForViewProcessEnd);
				}
				yield return null;
				_0024EuC(m_battleCompReferee._0024JVC());
				yield return null;
			});
			break;
		case BattleFightState.Inited:
		case BattleFightState.CampActionEnd:
		case BattleFightState.TeamActiving:
		case BattleFightState.TeamTurnStarting:
		case BattleFightState.InTeamTurn:
		case BattleFightState.TeamTurnEnding:
		case BattleFightState.BattleEnd:
			break;
		}
	}

	protected override IEnumerator _0024RTC()
	{
		_0024oQA(m_battleTurnCount);
		yield return _0024COA();
	}

	private IEnumerator _0024COA()
	{
		m_state = BattleFightState.CampActionStarting;
		yield return null;
	}

	private IEnumerator _0024dOA()
	{
		m_state = BattleFightState.InCampAction;
		yield return null;
	}

	private IEnumerator _0024DOA(uint _1)
	{
		BattleActorChar curActionActor = m_curActionActor;
		if (curActionActor != null && curActionActor._0024PEC())
		{
			yield return _0024EOA(curActionActor);
			m_curActionActor = null;
		}
		yield return m_compRule._0024QVC();
	}

	protected bool _0024eOA()
	{
		if (m_playerTeamInputTimeout == 0)
		{
			return false;
		}
		return true;
	}

	protected virtual void _0024sTC(uint _1)
	{
		if (m_playerTeamInputDuration > _0024STC() && EventOnTeamInputTimeOut != null)
		{
			EventOnTeamInputTimeOut(m_currInTurnTeam as BattleTeamPlayer);
		}
	}

	protected virtual uint _0024STC()
	{
		return m_playerTeamInputTimeout + m_playerTeamInputDelayTime;
	}

	private IEnumerator _0024EOA(BattleActorChar _1)
	{
		_0024fOA(_1);
		yield break;
	}

	protected void _0024fOA(BattleActorChar _1)
	{
		m_compProcessQueue._0024bab();
		m_compProcessQueue._0024YZA(_1);
		m_compProcessQueue._0024bab();
		m_compProcessQueue._0024AZc();
	}

	protected override void _0024tTC(BattleTeamBase _1)
	{
		_1._0024TPC(_1._0024LHA());
	}

	public override void _0024TTC()
	{
		if (m_battleCompReferee._0024JVC() == BattleTeamType.TeamA)
		{
			_0024pQA();
		}
		else
		{
			_0024PQA();
		}
	}

	public override bool _0024QTC(ControllerId _1, GiveUpType _1, out int _1)
	{
		if (!ControllerIdHelper._0024beb(BattleCamp.Attack).Contains(_1))
		{
			_1 = 1047;
			return false;
		}
		bool flag = m_state == BattleFightState.Inited;
		m_battleCompReferee._0024lVC(_1, _1, flag);
		_1 = 0;
		return true;
	}
}
