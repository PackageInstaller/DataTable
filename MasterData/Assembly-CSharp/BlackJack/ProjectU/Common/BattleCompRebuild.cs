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

	private readonly BattleRecord _0024tU;

	private readonly bool _0024TU;

	private bool _0024uU;

	private int _0024UU;

	private readonly bool _0024vU;

	private readonly bool _0024VU;

	private int _0024wU;

	private bool _0024WU;

	private bool _0024xU;

	private bool _0024XU;

	protected int m_aiFightCmdCheckFrequency = 10;

	private int _0024yU;

	private bool _0024YU;

	public bool NeedWaitView
	{
		get
		{
			return _0024XU;
		}
		set
		{
			_0024XU = value;
		}
	}

	public BattleCompRebuild(IBattleCompOwner p1, BattleRecord p2, bool p3, bool p4, bool p5, bool p6)
		: base(p1)
	{
		_0024tU = p2;
		_0024TU = p3;
		_0024vU = p4;
		_0024VU = p5;
		_0024YU = p6;
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compFormationSetup = m_owner._0024TDd() as BattleCompFormationSetupBase;
		m_compProcessQueue = m_owner._0024sDd() as BattleCompProcessQueue;
		m_compFight = m_owner._0024VDd() as BattleCompFightBase;
		m_compSceneActionHandler = m_owner._0024XDd() as BattleCompSceneActionHandler;
		m_compChoose = m_owner._0024aed();
		_0024IvA();
		return true;
	}

	public override void _0024JVC()
	{
		base._0024JVC();
		_0024jvA();
	}

	public override void _0024XeC(uint p1)
	{
		if (_0024TU)
		{
			if (_0024uU)
			{
				if (_0024UU++ >= 1000)
				{
					_0024xU = true;
					throw new Exception("BattleRebuildFail");
				}
				if (m_compBasicCtx._0024zeC())
				{
					_0024SvA();
					_0024uU = false;
				}
			}
			else if (m_compBasicCtx._0024zeC())
			{
				_0024SvA();
			}
		}
		else if (m_compBasicCtx._0024zeC())
		{
			_0024SvA();
		}
	}

	private void _0024IvA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene p1) =>
		{
			if (_0024vU)
			{
				p1._0024Ydd();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
		};
		m_compProcessQueue.EventOnActorAction += (List<ActionProcess> p1) =>
		{
			if (_0024XU)
			{
				return;
			}
			foreach (ActionProcess item in p1)
			{
				m_compProcessQueue._0024TEC(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart += (List<BattleCompFormationSetupBase.PlayerAndTeam> p1) =>
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += (BattleTeamPlayer p1) =>
		{
			if (_0024tU.m_battleState != 4)
			{
				m_compFormationSetup._0024tYC(p1._0024CiA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
		};
		m_compFormationSetup.EventOnFormationSetupAllTeamStarted += () =>
		{
		};
		m_compFight.EventOnBattleStarting += (bool p1) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting += (bool p1) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)((BattleCamp p1, bool p2) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleCampActionStarting);
			}
		}));
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamActiving);
			}
		}));
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)((BattleTeamBase p1, BattleTeamType p2, bool p3) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamTurnStarting);
			}
		}));
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamTurnEnding);
			}
		}));
		m_compFight.EventOnBattleTurnEnding += (bool p1) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding += (BattleRecord p1, bool p2) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd += (BattleRecord p1) =>
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase p1) =>
		{
			if (!_0024yCd())
			{
				if (p1._0024QvC() && !p1._0024biA())
				{
					if (_0024RvA() == null)
					{
						BattleActorChar p2 = p1._0024YHA() as BattleActorChar;
						FightCmd fightCmd = m_compFight._0024zZC(p1._0024CiA(), p2);
						fightCmd.m_extraInfo.m_battleTeamType = p1._0024VHA();
						fightCmd.m_extraInfo.m_curTurn = m_compFight._0024jad();
						m_compFight._0024JAd(fightCmd);
						if (_0024TU && !m_compFight._0024Had())
						{
							_0024uU = true;
						}
						else
						{
							_0024SvA();
						}
						return;
					}
					if (_0024cdd())
					{
						BattleActorChar p3 = p1._0024YHA() as BattleActorChar;
						FightCmd fightCmd2 = m_compFight._0024zZC(p1._0024CiA(), p3);
						if (fightCmd2 != null)
						{
							FightCmd fightCmd3 = _0024RvA();
							if (fightCmd3 != null && !fightCmd2.Equals(fightCmd3))
							{
								DebugUtility._0024wDb("BattleCompRebuild::OnWaitInput expectFightCmd:{0} != fightCmd:{1}", fightCmd2, fightCmd3);
							}
						}
					}
				}
				_0024svA();
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm += () =>
		{
			if (!_0024yCd())
			{
				FightCmd fightCmd = _0024bdd();
				if (fightCmd != null)
				{
					if (fightCmd.m_cmdType == FightCmdType.Choose)
					{
						m_compChoose._0024hGd(0, fightCmd.m_param1, fightCmd.m_param2);
					}
					else
					{
						if (fightCmd.m_cmdType == FightCmdType.GiveUp)
						{
							m_compFight._0024FrA(fightCmd);
							m_compChoose._0024HGd();
						}
						DebugUtility._0024wDb("BattleCompRebuild.OnWait4ChooseConfirm, cmd:{0}", fightCmd.ToString());
					}
				}
				else
				{
					_0024SvA();
				}
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene p1) =>
		{
			if (_0024VU)
			{
				p1._0024Ydd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
		};
	}

	private void _0024jvA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart -= (Battle4CutScene p1) =>
		{
			if (_0024vU)
			{
				p1._0024Ydd();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd -= () =>
		{
		};
		m_compProcessQueue.EventOnActorAction -= (List<ActionProcess> p1) =>
		{
			if (_0024XU)
			{
				return;
			}
			foreach (ActionProcess item in p1)
			{
				m_compProcessQueue._0024TEC(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart -= (List<BattleCompFormationSetupBase.PlayerAndTeam> p1) =>
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart -= (BattleTeamPlayer p1) =>
		{
			if (_0024tU.m_battleState != 4)
			{
				m_compFormationSetup._0024tYC(p1._0024CiA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd -= () =>
		{
		};
		m_compFormationSetup.EventOnFormationSetupAllTeamStarted -= () =>
		{
		};
		m_compFight.EventOnBattleStarting -= (bool p1) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting -= (bool p1) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Remove(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)((BattleCamp p1, bool p2) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleCampActionStarting);
			}
		}));
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamActiving);
			}
		}));
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Remove(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)((BattleTeamBase p1, BattleTeamType p2, bool p3) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamTurnStarting);
			}
		}));
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamTurnEnding);
			}
		}));
		m_compFight.EventOnBattleTurnEnding -= (bool p1) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding -= (BattleRecord p1, bool p2) =>
		{
			if (!_0024XU)
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd -= (BattleRecord p1) =>
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase p1) =>
		{
			if (!_0024yCd())
			{
				if (p1._0024QvC() && !p1._0024biA())
				{
					if (_0024RvA() == null)
					{
						BattleActorChar p2 = p1._0024YHA() as BattleActorChar;
						FightCmd fightCmd = m_compFight._0024zZC(p1._0024CiA(), p2);
						fightCmd.m_extraInfo.m_battleTeamType = p1._0024VHA();
						fightCmd.m_extraInfo.m_curTurn = m_compFight._0024jad();
						m_compFight._0024JAd(fightCmd);
						if (_0024TU && !m_compFight._0024Had())
						{
							_0024uU = true;
						}
						else
						{
							_0024SvA();
						}
						return;
					}
					if (_0024cdd())
					{
						BattleActorChar p3 = p1._0024YHA() as BattleActorChar;
						FightCmd fightCmd2 = m_compFight._0024zZC(p1._0024CiA(), p3);
						if (fightCmd2 != null)
						{
							FightCmd fightCmd3 = _0024RvA();
							if (fightCmd3 != null && !fightCmd2.Equals(fightCmd3))
							{
								DebugUtility._0024wDb("BattleCompRebuild::OnWaitInput expectFightCmd:{0} != fightCmd:{1}", fightCmd2, fightCmd3);
							}
						}
					}
				}
				_0024svA();
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm -= () =>
		{
			if (!_0024yCd())
			{
				FightCmd fightCmd = _0024bdd();
				if (fightCmd != null)
				{
					if (fightCmd.m_cmdType == FightCmdType.Choose)
					{
						m_compChoose._0024hGd(0, fightCmd.m_param1, fightCmd.m_param2);
					}
					else
					{
						if (fightCmd.m_cmdType == FightCmdType.GiveUp)
						{
							m_compFight._0024FrA(fightCmd);
							m_compChoose._0024HGd();
						}
						DebugUtility._0024wDb("BattleCompRebuild.OnWait4ChooseConfirm, cmd:{0}", fightCmd.ToString());
					}
				}
				else
				{
					_0024SvA();
				}
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart -= (Battle4CutScene p1) =>
		{
			if (_0024VU)
			{
				p1._0024Ydd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd -= () =>
		{
		};
	}

	private void _0024JvA(Battle4CutScene p1)
	{
		if (_0024vU)
		{
			p1._0024Ydd();
		}
	}

	private void _0024kvA()
	{
	}

	private void _0024KvA(List<BattleCompFormationSetupBase.PlayerAndTeam> p1)
	{
	}

	protected virtual void _0024WCd(BattleTeamPlayer p1)
	{
		if (_0024tU.m_battleState != 4)
		{
			m_compFormationSetup._0024tYC(p1._0024CiA(), out var _);
		}
	}

	private void _0024lvA()
	{
	}

	protected virtual void _0024xCd()
	{
	}

	protected virtual void _0024XCd(bool p1)
	{
		if (!_0024XU)
		{
			m_compFight._0024jAd(BattleViewProcessType.Starting);
		}
	}

	private void _0024LvA(bool p1)
	{
		if (!_0024XU)
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleTurnStarting);
		}
	}

	private void _0024mvA(BattleCamp p1, bool p2)
	{
		if (!_0024XU)
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleCampActionStarting);
		}
	}

	private void _0024MvA(BattleTeamBase p1, bool p2)
	{
		if (!_0024XU)
		{
			m_compFight._0024jAd(BattleViewProcessType.TeamActiving);
		}
	}

	private void _0024nvA(BattleTeamBase p1, BattleTeamType p2, bool p3)
	{
		if (!_0024XU)
		{
			m_compFight._0024jAd(BattleViewProcessType.TeamTurnStarting);
		}
	}

	private void _0024NvA(bool p1)
	{
		if (!_0024XU)
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleTurnEnding);
		}
	}

	private void _0024ovA(BattleTeamBase p1)
	{
	}

	private void _0024OvA(BattleTeamBase p1, bool p2)
	{
		if (!_0024XU)
		{
			m_compFight._0024jAd(BattleViewProcessType.TeamTurnEnding);
		}
	}

	private void _0024pvA(List<ActionProcess> p1)
	{
		if (_0024XU)
		{
			return;
		}
		foreach (ActionProcess item in p1)
		{
			m_compProcessQueue._0024TEC(item);
		}
	}

	private void _0024PvA(BattleRecord p1, bool p2)
	{
		if (!_0024XU)
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleEnding);
		}
	}

	private void _0024qvA(BattleRecord p1)
	{
	}

	private void _0024QvA(Battle4CutScene p1)
	{
		if (_0024VU)
		{
			p1._0024Ydd();
		}
	}

	private void _0024rvA()
	{
	}

	public bool _0024yCd()
	{
		return _0024WU;
	}

	public bool _0024YCd()
	{
		return _0024xU;
	}

	public bool _0024zCd()
	{
		return _0024vU;
	}

	public bool _0024ZCd()
	{
		return _0024VU;
	}

	public BattleRecord _0024add()
	{
		return _0024tU;
	}

	public int _0024Add()
	{
		return _0024wU;
	}

	public FightCmd _0024bdd()
	{
		FightCmd result = null;
		if (_0024wU < _0024tU._0024gfb())
		{
			result = _0024tU._0024Ffb(_0024wU++);
		}
		return result;
	}

	private FightCmd _0024RvA()
	{
		FightCmd result = null;
		if (_0024wU < _0024tU._0024gfb())
		{
			result = _0024tU._0024Ffb(_0024wU);
		}
		return result;
	}

	protected virtual void _0024Bdd(BattleTeamBase p1)
	{
		if (_0024yCd())
		{
			return;
		}
		if (p1._0024QvC() && !p1._0024biA())
		{
			if (_0024RvA() == null)
			{
				BattleActorChar p2 = p1._0024YHA() as BattleActorChar;
				FightCmd fightCmd = m_compFight._0024zZC(p1._0024CiA(), p2);
				fightCmd.m_extraInfo.m_battleTeamType = p1._0024VHA();
				fightCmd.m_extraInfo.m_curTurn = m_compFight._0024jad();
				m_compFight._0024JAd(fightCmd);
				if (_0024TU && !m_compFight._0024Had())
				{
					_0024uU = true;
				}
				else
				{
					_0024SvA();
				}
				return;
			}
			if (_0024cdd())
			{
				BattleActorChar p3 = p1._0024YHA() as BattleActorChar;
				FightCmd fightCmd2 = m_compFight._0024zZC(p1._0024CiA(), p3);
				if (fightCmd2 != null)
				{
					FightCmd fightCmd3 = _0024RvA();
					if (fightCmd3 != null && !fightCmd2.Equals(fightCmd3))
					{
						DebugUtility._0024wDb("BattleCompRebuild::OnWaitInput expectFightCmd:{0} != fightCmd:{1}", fightCmd2, fightCmd3);
					}
				}
			}
		}
		_0024svA();
	}

	protected virtual bool _0024cdd()
	{
		if (_0024TU)
		{
			return _0024yU++ % m_aiFightCmdCheckFrequency == 0;
		}
		return false;
	}

	protected void _0024svA()
	{
		FightCmd fightCmd = _0024bdd();
		if (fightCmd != null)
		{
			if (fightCmd.m_cmdType == FightCmdType.GMCmd && !_0024YU)
			{
				DebugUtility._0024WDb("TryExecFightCmdFromRecord m_enableFightGMCmd is false, cmd:{0}", fightCmd);
				_0024SvA();
			}
			else
			{
				m_compFight._0024JAd(fightCmd);
			}
		}
		else if (_0024TU && !m_compFight._0024Had())
		{
			_0024uU = true;
		}
		else
		{
			_0024SvA();
		}
	}

	private void _0024SvA()
	{
		if (!_0024WU)
		{
			_0024WU = true;
			_0024Cdd();
		}
	}

	protected virtual void _0024Cdd()
	{
		_0024jvA();
	}

	protected virtual void _0024ddd()
	{
		_0024IvA();
	}

	private void _0024tvA()
	{
		if (_0024yCd())
		{
			return;
		}
		FightCmd fightCmd = _0024bdd();
		if (fightCmd != null)
		{
			if (fightCmd.m_cmdType == FightCmdType.Choose)
			{
				m_compChoose._0024hGd(0, fightCmd.m_param1, fightCmd.m_param2);
				return;
			}
			if (fightCmd.m_cmdType == FightCmdType.GiveUp)
			{
				m_compFight._0024FrA(fightCmd);
				m_compChoose._0024HGd();
			}
			DebugUtility._0024wDb("BattleCompRebuild.OnWait4ChooseConfirm, cmd:{0}", fightCmd.ToString());
		}
		else
		{
			_0024SvA();
		}
	}

	public void _0024Ddd()
	{
		_0024WU = false;
		_0024xU = false;
		_0024svA();
		m_compBasicCtx._0024mh();
		_0024ddd();
	}
}
