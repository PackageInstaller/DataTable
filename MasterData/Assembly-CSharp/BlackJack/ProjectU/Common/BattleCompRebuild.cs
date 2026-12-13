using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompRebuild : BattleCompBase, IBattleCompRebuild, IBattleCompBase
{
	protected BattleCompFormationSetupBase m_compFormationSetup;

	protected BattleCompProcessQueue m_compProcessQueue;

	protected BattleCompFightBase m_compFight;

	protected BattleCompSceneActionHandler m_compSceneActionHandler;

	protected IBattleCompChoose m_compChoose;

	private readonly BattleRecord _0024HU;

	private readonly bool _0024iU;

	private bool _0024IU;

	private int _0024jU;

	private readonly bool _0024JU;

	private readonly bool _0024kU;

	private int _0024KU;

	private bool _0024lU;

	private bool _0024LU;

	private bool _0024mU;

	protected int m_aiFightCmdCheckFrequency = 10;

	private int _0024MU;

	private bool _0024nU;

	public bool NeedWaitView
	{
		get
		{
			return _0024mU;
		}
		set
		{
			_0024mU = value;
		}
	}

	public BattleCompRebuild(IBattleCompOwner _1, BattleRecord _1, bool _1, bool _1, bool _1, bool _1)
		: base(_1)
	{
		_0024HU = _1;
		_0024iU = _1;
		_0024JU = _1;
		_0024kU = _1;
		_0024nU = _1;
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compFormationSetup = m_owner._0024RCd() as BattleCompFormationSetupBase;
		m_compProcessQueue = m_owner._0024qCd() as BattleCompProcessQueue;
		m_compFight = m_owner._0024TCd() as BattleCompFightBase;
		m_compSceneActionHandler = m_owner._0024VCd() as BattleCompSceneActionHandler;
		m_compChoose = m_owner._0024yCd();
		_0024OUA();
		return true;
	}

	public override void _0024jUC()
	{
		base._0024jUC();
		_0024pUA();
	}

	public override void _0024CDC(uint _1)
	{
		if (_0024iU)
		{
			if (_0024IU)
			{
				if (_0024jU++ >= 1000)
				{
					_0024LU = true;
					throw new Exception("BattleRebuildFail");
				}
				if (m_compBasicCtx._0024eDC())
				{
					_0024YUA();
					_0024IU = false;
				}
			}
			else if (m_compBasicCtx._0024eDC())
			{
				_0024YUA();
			}
		}
		else if (m_compBasicCtx._0024eDC())
		{
			_0024YUA();
		}
	}

	private void _0024OUA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			if (_0024JU)
			{
				battle4CutScene._0024Wcd();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
		};
		m_compProcessQueue.EventOnActorAction += (List<ActionProcess> list) =>
		{
			if (_0024mU)
			{
				return;
			}
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024yDC(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart += delegate
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += (BattleTeamPlayer battleTeamPlayer) =>
		{
			if (_0024HU.m_battleState != 4)
			{
				m_compFormationSetup._0024SXC(battleTeamPlayer._0024oHA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
		};
		m_compFormationSetup.EventOnFormationSetupAllTeamStarted += () =>
		{
		};
		m_compFight.EventOnBattleStarting += delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting += delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleCampActionStarting);
			}
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamActiving);
			}
		});
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamTurnStarting);
			}
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamTurnEnding);
			}
		});
		m_compFight.EventOnBattleTurnEnding += delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding += delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd += delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			if (!_0024xBd())
			{
				if (battleTeamBase._0024quC() && !battleTeamBase._0024MHA())
				{
					if (_0024XUA() == null)
					{
						BattleActorChar battleActorChar = battleTeamBase._0024kHA() as BattleActorChar;
						FightCmd fightCmd = m_compFight._0024yYC(battleTeamBase._0024oHA(), battleActorChar);
						fightCmd.m_extraInfo.m_battleTeamType = battleTeamBase._0024hHA();
						fightCmd.m_extraInfo.m_curTurn = m_compFight._0024izC();
						m_compFight._0024IZC(fightCmd);
						if (_0024iU && !m_compFight._0024GzC())
						{
							_0024IU = true;
						}
						else
						{
							_0024YUA();
						}
						return;
					}
					if (_0024bcd())
					{
						BattleActorChar battleActorChar2 = battleTeamBase._0024kHA() as BattleActorChar;
						FightCmd fightCmd2 = m_compFight._0024yYC(battleTeamBase._0024oHA(), battleActorChar2);
						if (fightCmd2 != null)
						{
							FightCmd fightCmd3 = _0024XUA();
							if (fightCmd3 != null && !fightCmd2.Equals(fightCmd3))
							{
								DebugUtility._0024Qdb("BattleCompRebuild::OnWaitInput expectFightCmd:{0} != fightCmd:{1}", fightCmd2, fightCmd3);
							}
						}
					}
				}
				_0024yUA();
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm += () =>
		{
			if (!_0024xBd())
			{
				FightCmd fightCmd = _0024acd();
				if (fightCmd != null)
				{
					if (fightCmd.m_cmdType == FightCmdType.Choose)
					{
						m_compChoose._0024fFd(0, fightCmd.m_param1, fightCmd.m_param2);
					}
					else
					{
						if (fightCmd.m_cmdType == FightCmdType.GiveUp)
						{
							m_compFight._0024MQA(fightCmd);
							m_compChoose._0024FFd();
						}
						DebugUtility._0024Qdb("BattleCompRebuild.OnWait4ChooseConfirm, cmd:{0}", fightCmd.ToString());
					}
				}
				else
				{
					_0024YUA();
				}
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			if (_0024kU)
			{
				battle4CutScene._0024Wcd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
		};
	}

	private void _0024pUA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart -= (Battle4CutScene battle4CutScene) =>
		{
			if (_0024JU)
			{
				battle4CutScene._0024Wcd();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd -= () =>
		{
		};
		m_compProcessQueue.EventOnActorAction -= (List<ActionProcess> list) =>
		{
			if (_0024mU)
			{
				return;
			}
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024yDC(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart -= delegate
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart -= (BattleTeamPlayer battleTeamPlayer) =>
		{
			if (_0024HU.m_battleState != 4)
			{
				m_compFormationSetup._0024SXC(battleTeamPlayer._0024oHA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd -= () =>
		{
		};
		m_compFormationSetup.EventOnFormationSetupAllTeamStarted -= () =>
		{
		};
		m_compFight.EventOnBattleStarting -= delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting -= delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Remove(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleCampActionStarting);
			}
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamActiving);
			}
		});
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Remove(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamTurnStarting);
			}
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamTurnEnding);
			}
		});
		m_compFight.EventOnBattleTurnEnding -= delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding -= delegate
		{
			if (!_0024mU)
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd -= delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			if (!_0024xBd())
			{
				if (battleTeamBase._0024quC() && !battleTeamBase._0024MHA())
				{
					if (_0024XUA() == null)
					{
						BattleActorChar battleActorChar = battleTeamBase._0024kHA() as BattleActorChar;
						FightCmd fightCmd = m_compFight._0024yYC(battleTeamBase._0024oHA(), battleActorChar);
						fightCmd.m_extraInfo.m_battleTeamType = battleTeamBase._0024hHA();
						fightCmd.m_extraInfo.m_curTurn = m_compFight._0024izC();
						m_compFight._0024IZC(fightCmd);
						if (_0024iU && !m_compFight._0024GzC())
						{
							_0024IU = true;
						}
						else
						{
							_0024YUA();
						}
						return;
					}
					if (_0024bcd())
					{
						BattleActorChar battleActorChar2 = battleTeamBase._0024kHA() as BattleActorChar;
						FightCmd fightCmd2 = m_compFight._0024yYC(battleTeamBase._0024oHA(), battleActorChar2);
						if (fightCmd2 != null)
						{
							FightCmd fightCmd3 = _0024XUA();
							if (fightCmd3 != null && !fightCmd2.Equals(fightCmd3))
							{
								DebugUtility._0024Qdb("BattleCompRebuild::OnWaitInput expectFightCmd:{0} != fightCmd:{1}", fightCmd2, fightCmd3);
							}
						}
					}
				}
				_0024yUA();
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm -= () =>
		{
			if (!_0024xBd())
			{
				FightCmd fightCmd = _0024acd();
				if (fightCmd != null)
				{
					if (fightCmd.m_cmdType == FightCmdType.Choose)
					{
						m_compChoose._0024fFd(0, fightCmd.m_param1, fightCmd.m_param2);
					}
					else
					{
						if (fightCmd.m_cmdType == FightCmdType.GiveUp)
						{
							m_compFight._0024MQA(fightCmd);
							m_compChoose._0024FFd();
						}
						DebugUtility._0024Qdb("BattleCompRebuild.OnWait4ChooseConfirm, cmd:{0}", fightCmd.ToString());
					}
				}
				else
				{
					_0024YUA();
				}
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart -= (Battle4CutScene battle4CutScene) =>
		{
			if (_0024kU)
			{
				battle4CutScene._0024Wcd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd -= () =>
		{
		};
	}

	private void _0024PUA(Battle4CutScene _1)
	{
		if (_0024JU)
		{
			_1._0024Wcd();
		}
	}

	private void _0024qUA()
	{
	}

	private void _0024QUA(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
	}

	protected virtual void _0024VBd(BattleTeamPlayer _1)
	{
		if (_0024HU.m_battleState != 4)
		{
			m_compFormationSetup._0024SXC(_1._0024oHA(), out var _);
		}
	}

	private void _0024rUA()
	{
	}

	protected virtual void _0024wBd()
	{
	}

	protected virtual void _0024WBd(bool _1)
	{
		if (!_0024mU)
		{
			m_compFight._0024iZC(BattleViewProcessType.Starting);
		}
	}

	private void _0024RUA(bool _1)
	{
		if (!_0024mU)
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleTurnStarting);
		}
	}

	private void _0024sUA(BattleCamp _1, bool _1)
	{
		if (!_0024mU)
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleCampActionStarting);
		}
	}

	private void _0024SUA(BattleTeamBase _1, bool _1)
	{
		if (!_0024mU)
		{
			m_compFight._0024iZC(BattleViewProcessType.TeamActiving);
		}
	}

	private void _0024tUA(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		if (!_0024mU)
		{
			m_compFight._0024iZC(BattleViewProcessType.TeamTurnStarting);
		}
	}

	private void _0024TUA(bool _1)
	{
		if (!_0024mU)
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleTurnEnding);
		}
	}

	private void _0024uUA(BattleTeamBase _1)
	{
	}

	private void _0024UUA(BattleTeamBase _1, bool _1)
	{
		if (!_0024mU)
		{
			m_compFight._0024iZC(BattleViewProcessType.TeamTurnEnding);
		}
	}

	private void _0024vUA(List<ActionProcess> _1)
	{
		if (_0024mU)
		{
			return;
		}
		foreach (ActionProcess item in _1)
		{
			m_compProcessQueue._0024yDC(item);
		}
	}

	private void _0024VUA(BattleRecord _1, bool _1)
	{
		if (!_0024mU)
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleEnding);
		}
	}

	private void _0024wUA(BattleRecord _1)
	{
	}

	private void _0024WUA(Battle4CutScene _1)
	{
		if (_0024kU)
		{
			_1._0024Wcd();
		}
	}

	private void _0024xUA()
	{
	}

	public bool _0024xBd()
	{
		return _0024lU;
	}

	public bool _0024XBd()
	{
		return _0024LU;
	}

	public bool _0024yBd()
	{
		return _0024JU;
	}

	public bool _0024YBd()
	{
		return _0024kU;
	}

	public BattleRecord _0024zBd()
	{
		return _0024HU;
	}

	public int _0024ZBd()
	{
		return _0024KU;
	}

	public FightCmd _0024acd()
	{
		FightCmd result = null;
		if (_0024KU < _0024HU._0024aEb())
		{
			result = _0024HU._0024Zeb(_0024KU++);
		}
		return result;
	}

	private FightCmd _0024XUA()
	{
		FightCmd result = null;
		if (_0024KU < _0024HU._0024aEb())
		{
			result = _0024HU._0024Zeb(_0024KU);
		}
		return result;
	}

	protected virtual void _0024Acd(BattleTeamBase _1)
	{
		if (_0024xBd())
		{
			return;
		}
		if (_1._0024quC() && !_1._0024MHA())
		{
			if (_0024XUA() == null)
			{
				BattleActorChar battleActorChar = _1._0024kHA() as BattleActorChar;
				FightCmd fightCmd = m_compFight._0024yYC(_1._0024oHA(), battleActorChar);
				fightCmd.m_extraInfo.m_battleTeamType = _1._0024hHA();
				fightCmd.m_extraInfo.m_curTurn = m_compFight._0024izC();
				m_compFight._0024IZC(fightCmd);
				if (_0024iU && !m_compFight._0024GzC())
				{
					_0024IU = true;
				}
				else
				{
					_0024YUA();
				}
				return;
			}
			if (_0024bcd())
			{
				BattleActorChar battleActorChar2 = _1._0024kHA() as BattleActorChar;
				FightCmd fightCmd2 = m_compFight._0024yYC(_1._0024oHA(), battleActorChar2);
				if (fightCmd2 != null)
				{
					FightCmd fightCmd3 = _0024XUA();
					if (fightCmd3 != null && !fightCmd2.Equals(fightCmd3))
					{
						DebugUtility._0024Qdb("BattleCompRebuild::OnWaitInput expectFightCmd:{0} != fightCmd:{1}", fightCmd2, fightCmd3);
					}
				}
			}
		}
		_0024yUA();
	}

	protected virtual bool _0024bcd()
	{
		if (_0024iU)
		{
			return _0024MU++ % m_aiFightCmdCheckFrequency == 0;
		}
		return false;
	}

	protected void _0024yUA()
	{
		FightCmd fightCmd = _0024acd();
		if (fightCmd != null)
		{
			if (fightCmd.m_cmdType == FightCmdType.GMCmd && !_0024nU)
			{
				DebugUtility._0024rdb("TryExecFightCmdFromRecord m_enableFightGMCmd is false, cmd:{0}", fightCmd);
				_0024YUA();
			}
			else
			{
				m_compFight._0024IZC(fightCmd);
			}
		}
		else if (_0024iU && !m_compFight._0024GzC())
		{
			_0024IU = true;
		}
		else
		{
			_0024YUA();
		}
	}

	private void _0024YUA()
	{
		if (!_0024lU)
		{
			_0024lU = true;
			_0024Bcd();
		}
	}

	protected virtual void _0024Bcd()
	{
		_0024pUA();
	}

	protected virtual void _0024ccd()
	{
		_0024OUA();
	}

	private void _0024zUA()
	{
		if (_0024xBd())
		{
			return;
		}
		FightCmd fightCmd = _0024acd();
		if (fightCmd != null)
		{
			if (fightCmd.m_cmdType == FightCmdType.Choose)
			{
				m_compChoose._0024fFd(0, fightCmd.m_param1, fightCmd.m_param2);
				return;
			}
			if (fightCmd.m_cmdType == FightCmdType.GiveUp)
			{
				m_compFight._0024MQA(fightCmd);
				m_compChoose._0024FFd();
			}
			DebugUtility._0024Qdb("BattleCompRebuild.OnWait4ChooseConfirm, cmd:{0}", fightCmd.ToString());
		}
		else
		{
			_0024YUA();
		}
	}

	public void _0024Ccd()
	{
		_0024lU = false;
		_0024LU = false;
		_0024yUA();
		m_compBasicCtx._0024mh();
		_0024ccd();
	}
}
