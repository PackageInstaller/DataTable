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
		private int _0024zS;

		private object _0024ZS;

		public BattleCompFight4PVE _003C_003E4__this;

		private object _0024a
		{
			[DebuggerHidden]
			get
			{
				return _0024ZS;
			}
		}

		private object _0024A
		{
			[DebuggerHidden]
			get
			{
				return _0024ZS;
			}
		}

		[DebuggerHidden]
		public _003COnBattleCampActionStartingEnd_003Ed__4(int _1)
		{
			_0024zS = _1;
		}

		[DebuggerHidden]
		private void _0024aYC()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $aYC
			this._0024aYC();
		}

		private bool MoveNext()
		{
			int num = _0024zS;
			BattleCompFight4PVE battleCompFight4PVE = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_0024zS = -1;
				battleCompFight4PVE.m_state = BattleFightState.InCampAction;
				_0024ZS = null;
				_0024zS = 1;
				return true;
			case 1:
				_0024zS = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private void _0024bYC()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $bYC
			this._0024bYC();
		}
	}

	public BattleCompFight4PVE(IBattleCompOwner _1, uint _1)
		: base(_1, _1)
	{
	}

	protected override void _0024tyC(uint _1)
	{
		switch (m_state)
		{
		case BattleFightState.Starting:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleStartingEnd_003Ed__144))] () =>
			{
				_0024sZC();
				_0024qQA();
				yield return null;
				yield return _0024RZC(_1: true);
			});
			break;
		case BattleFightState.BattleTurnStarting:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleTurnStartingEnd_003Ed__150))] () =>
			{
				_0024QQA(m_battleTurnCount);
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
			if (m_battleCompReferee._0024lad())
			{
				m_state = BattleFightState.BattleEnding;
			}
			else if (_0024HzC())
			{
				if (m_fightCmdQueue.Count > 0)
				{
					if (!_0024kQA())
					{
						DebugUtility._0024rdb("BattleCompFight4PVE::TickFightCmd fail");
					}
				}
				else if (m_currInTurnTeam != null && m_currInTurnTeam is BattleTeamPlayer)
				{
					m_playerTeamInputDuration += _1;
					if (_0024GOA())
					{
						_0024uyC(_1);
					}
				}
			}
			else
			{
				m_corutineHelper.StartCorutine(_0024gOA(_1));
			}
			break;
		case BattleFightState.BattleTurnEnding:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleTurnEndingEnd_003Ed__153))] () =>
			{
				_0024qzC().CurStage = BattleActionStage.BattleTurnEnd;
				_0024OQA((BattleTeamBase battleTeamBase) =>
				{
					battleTeamBase._0024yHA();
				});
				yield return null;
				BattleActorEnclosureBuf battleActorEnclosureBuf = _0024szC();
				if (battleActorEnclosureBuf != null)
				{
					battleActorEnclosureBuf._0024AFA();
					yield return null;
				}
				DebugUtility._0024qdb("OnBattleTurnEndingEnd, turn count:{0}, sessionId:{1}, randomSeed:{2}, lastResult:{3}", _0024izC(), _0024xqA(), m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
				_0024rQA(m_battleTurnCount);
				yield return null;
				if (m_battleCompReferee._0024lad())
				{
					m_state = BattleFightState.BattleEnding;
				}
				else
				{
					yield return _0024RZC();
				}
			});
			break;
		case BattleFightState.BattleEnding:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleEndingEnd_003Ed__156))] () =>
			{
				m_isWaitForViewProcessEnd = true;
				BattleRecord battleRecord = m_compRecord._0024XAd();
				battleRecord.m_winTeam = m_battleCompReferee._0024Lad();
				_0024JQA();
				battleRecord.m_star = m_starCount;
				battleRecord.m_battleTurnCount = m_battleTurnCount;
				if (base._0024OT != null)
				{
					base._0024OT(m_compRecord._0024XAd(), m_isWaitForViewProcessEnd);
				}
				yield return null;
				_0024GYC(m_battleCompReferee._0024Lad());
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

	protected override IEnumerator _0024TyC()
	{
		_0024QQA(m_battleTurnCount);
		yield return _0024fOA();
	}

	private IEnumerator _0024fOA()
	{
		m_state = BattleFightState.CampActionStarting;
		yield return null;
	}

	private IEnumerator _0024FOA()
	{
		m_state = BattleFightState.InCampAction;
		yield return null;
	}

	private IEnumerator _0024gOA(uint _1)
	{
		BattleActorChar curActionActor = m_curActionActor;
		if (curActionActor != null && curActionActor._0024LjC())
		{
			yield return _0024hOA(curActionActor);
			m_curActionActor = null;
		}
		yield return m_compRule._0024Sad();
	}

	protected bool _0024GOA()
	{
		if (m_playerTeamInputTimeout == 0)
		{
			return false;
		}
		return true;
	}

	protected virtual void _0024uyC(uint _1)
	{
		if (m_playerTeamInputDuration > _0024UyC() && EventOnTeamInputTimeOut != null)
		{
			EventOnTeamInputTimeOut(m_currInTurnTeam as BattleTeamPlayer);
		}
	}

	protected virtual uint _0024UyC()
	{
		return m_playerTeamInputTimeout + m_playerTeamInputDelayTime;
	}

	private IEnumerator _0024hOA(BattleActorChar _1)
	{
		_0024HOA(_1);
		yield break;
	}

	protected void _0024HOA(BattleActorChar _1)
	{
		m_compProcessQueue._0024Cab();
		m_compProcessQueue._0024aab(_1);
		m_compProcessQueue._0024Cab();
		m_compProcessQueue._0024WDC();
	}

	protected override void _0024vyC(BattleTeamBase _1)
	{
		_1._0024ruC(_1._0024IHA());
	}

	public override void _0024VyC()
	{
		if (m_battleCompReferee._0024Lad() == BattleTeamType.TeamA)
		{
			_0024RQA();
		}
		else
		{
			_0024sQA();
		}
	}

	public override bool _0024SyC(ControllerId _1, GiveUpType _1, out int _1)
	{
		if (!ControllerIdHelper._0024Ceb(BattleCamp.Attack).Contains(_1))
		{
			_1 = 1047;
			return false;
		}
		bool flag = m_state == BattleFightState.Inited;
		m_battleCompReferee._0024nad(_1, _1, flag);
		_1 = 0;
		return true;
	}
}
