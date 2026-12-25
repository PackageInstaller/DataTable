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
		private int _0024Jt;

		private object _0024kt;

		public BattleCompFight4PVE _003C_003E4__this;

		private object _0024a
		{
			[DebuggerHidden]
			get
			{
				return _0024kt;
			}
		}

		private object _0024A
		{
			[DebuggerHidden]
			get
			{
				return _0024kt;
			}
		}

		[DebuggerHidden]
		public _003COnBattleCampActionStartingEnd_003Ed__4(int p1)
		{
			_0024Jt = p1;
		}

		[DebuggerHidden]
		private void _0024bZC()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $bZC
			this._0024bZC();
		}

		private bool MoveNext()
		{
			int num = _0024Jt;
			BattleCompFight4PVE battleCompFight4PVE = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_0024Jt = -1;
				battleCompFight4PVE.m_state = BattleFightState.InCampAction;
				_0024kt = null;
				_0024Jt = 1;
				return true;
			case 1:
				_0024Jt = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private void _0024cZC()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in $cZC
			this._0024cZC();
		}
	}

	public BattleCompFight4PVE(IBattleCompOwner p1, uint p2)
		: base(p1, p2)
	{
	}

	protected override void _0024uzC(uint p1)
	{
		switch (m_state)
		{
		case BattleFightState.Starting:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleStartingEnd_003Ed__146))] () =>
			{
				_0024tAd();
				_0024jrA();
				yield return null;
				yield return _0024SAd(p1: true);
			});
			break;
		case BattleFightState.BattleTurnStarting:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleTurnStartingEnd_003Ed__152))] () =>
			{
				_0024JrA(m_battleTurnCount);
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
			if (m_battleCompReferee._0024mbd())
			{
				m_state = BattleFightState.BattleEnding;
			}
			else if (_0024Iad())
			{
				if (m_fightCmdQueue.Count > 0)
				{
					if (!_0024drA())
					{
						DebugUtility._0024WDb("BattleCompFight4PVE::TickFightCmd fail");
					}
				}
				else if (m_currInTurnTeam != null && m_currInTurnTeam is BattleTeamPlayer)
				{
					m_playerTeamInputDuration += p1;
					if (_0024YOA())
					{
						_0024vzC(p1);
					}
				}
			}
			else
			{
				m_corutineHelper.StartCorutine(_0024yOA(p1));
			}
			break;
		case BattleFightState.BattleTurnEnding:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleTurnEndingEnd_003Ed__155))] () =>
			{
				_0024rad().CurStage = BattleActionStage.BattleTurnEnd;
				_0024HrA((BattleTeamBase battleTeamBase) =>
				{
					battleTeamBase._0024MiA();
				});
				yield return null;
				BattleActorEnclosureBuf battleActorEnclosureBuf = _0024tad();
				if (battleActorEnclosureBuf != null)
				{
					battleActorEnclosureBuf._0024rBA();
					yield return null;
				}
				DebugUtility._0024VDb("OnBattleTurnEndingEnd, turn count:{0}, sessionId:{1}, randomSeed:{2}, lastResult:{3}", _0024jad(), _0024qQA(), m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
				_0024krA(m_battleTurnCount);
				yield return null;
				if (m_battleCompReferee._0024mbd())
				{
					m_state = BattleFightState.BattleEnding;
				}
				else
				{
					yield return _0024SAd();
				}
			});
			break;
		case BattleFightState.BattleEnding:
			m_corutineHelper.StartCorutine([IteratorStateMachine(typeof(BattleCompFightBase._003COnBattleEndingEnd_003Ed__158))] () =>
			{
				m_isWaitForViewProcessEnd = true;
				BattleRecord battleRecord = m_compRecord._0024YBd();
				battleRecord.m_winTeam = m_battleCompReferee._0024Mbd();
				_0024CrA();
				battleRecord.m_star = m_starCount;
				battleRecord.m_battleTurnCount = m_battleTurnCount;
				if (base._0024ZT != null)
				{
					base._0024ZT(m_compRecord._0024YBd(), m_isWaitForViewProcessEnd);
				}
				yield return null;
				_0024HZC(m_battleCompReferee._0024Mbd());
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

	protected override IEnumerator _0024UzC()
	{
		_0024JrA(m_battleTurnCount);
		yield return _0024xOA();
	}

	private IEnumerator _0024xOA()
	{
		m_state = BattleFightState.CampActionStarting;
		yield return null;
	}

	private IEnumerator _0024XOA()
	{
		m_state = BattleFightState.InCampAction;
		yield return null;
	}

	private IEnumerator _0024yOA(uint p1)
	{
		BattleActorChar curActionActor = m_curActionActor;
		if (curActionActor != null && curActionActor._0024HkC())
		{
			yield return _0024zOA(curActionActor);
			m_curActionActor = null;
		}
		yield return m_compRule._0024Tbd();
	}

	protected bool _0024YOA()
	{
		if (m_playerTeamInputTimeout == 0)
		{
			return false;
		}
		return true;
	}

	protected virtual void _0024vzC(uint p1)
	{
		if (m_playerTeamInputDuration > _0024VzC() && EventOnTeamInputTimeOut != null)
		{
			EventOnTeamInputTimeOut(m_currInTurnTeam as BattleTeamPlayer);
		}
	}

	protected virtual uint _0024VzC()
	{
		return m_playerTeamInputTimeout + m_playerTeamInputDelayTime;
	}

	private IEnumerator _0024zOA(BattleActorChar p1)
	{
		_0024ZOA(p1);
		yield break;
	}

	protected void _0024ZOA(BattleActorChar p1)
	{
		m_compProcessQueue._0024hAb();
		m_compProcessQueue._0024EAb(p1);
		m_compProcessQueue._0024hAb();
		m_compProcessQueue._0024REC();
	}

	protected override void _0024wzC(BattleTeamBase p1)
	{
		p1._0024RvC(p1._0024xHA());
	}

	public override void _0024WzC()
	{
		if (m_battleCompReferee._0024Mbd() == BattleTeamType.TeamA)
		{
			_0024KrA();
		}
		else
		{
			_0024lrA();
		}
	}

	public override bool _0024TzC(ControllerId p1, GiveUpType p2, out int p3)
	{
		if (!ControllerIdHelper._0024iEb(BattleCamp.Attack).Contains(p1))
		{
			p3 = 1047;
			return false;
		}
		bool p4 = m_state == BattleFightState.Inited;
		m_battleCompReferee._0024obd(p1, p2, p4);
		p3 = 0;
		return true;
	}
}
