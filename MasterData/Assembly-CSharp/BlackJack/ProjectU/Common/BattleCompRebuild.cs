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

	private readonly BattleRecord _0024eU;

	private readonly bool _0024EU;

	private bool _0024fU;

	private int _0024FU;

	private readonly bool _0024gU;

	private readonly bool _0024GU;

	private int _0024hU;

	private bool _0024HU;

	private bool _0024iU;

	private bool _0024IU;

	protected int m_aiFightCmdCheckFrequency = 10;

	private int _0024jU;

	private bool _0024JU;

	public bool NeedWaitView
	{
		get
		{
			return _0024IU;
		}
		set
		{
			_0024IU = value;
		}
	}

	public BattleCompRebuild(IBattleCompOwner _1, BattleRecord _1, bool _1, bool _1, bool _1, bool _1)
		: base(_1)
	{
		_0024eU = _1;
		_0024EU = _1;
		_0024gU = _1;
		_0024GU = _1;
		_0024JU = _1;
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compFormationSetup = m_owner._0024PyC() as BattleCompFormationSetupBase;
		m_compProcessQueue = m_owner._0024oyC() as BattleCompProcessQueue;
		m_compFight = m_owner._0024RyC() as BattleCompFightBase;
		m_compSceneActionHandler = m_owner._0024TyC() as BattleCompSceneActionHandler;
		m_compChoose = m_owner._0024wyC();
		_0024nUA();
		return true;
	}

	public override void _0024GqC()
	{
		base._0024GqC();
		_0024NUA();
	}

	public override void _0024Gzc(uint _1)
	{
		if (_0024EU)
		{
			if (_0024fU)
			{
				if (_0024FU++ >= 1000)
				{
					_0024iU = true;
					throw new Exception("BattleRebuildFail");
				}
				if (m_compBasicCtx._0024izc())
				{
					_0024xUA();
					_0024fU = false;
				}
			}
			else if (m_compBasicCtx._0024izc())
			{
				_0024xUA();
			}
		}
		else if (m_compBasicCtx._0024izc())
		{
			_0024xUA();
		}
	}

	private void _0024nUA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			if (_0024gU)
			{
				battle4CutScene._0024UXC();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
		};
		m_compProcessQueue.EventOnActorAction += (List<ActionProcess> list) =>
		{
			if (_0024IU)
			{
				return;
			}
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024CZc(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart += delegate
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += (BattleTeamPlayer battleTeamPlayer) =>
		{
			if (_0024eU.m_battleState != 4)
			{
				m_compFormationSetup._0024qtC(battleTeamPlayer._0024rHA(), out var _);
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
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting += delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleCampActionStarting);
			}
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamActiving);
			}
		});
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamTurnStarting);
			}
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamTurnEnding);
			}
		});
		m_compFight.EventOnBattleTurnEnding += delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding += delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd += delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			if (!_0024vxC())
			{
				if (battleTeamBase._0024SPC() && !battleTeamBase._0024PHA())
				{
					if (_0024wUA() == null)
					{
						BattleActorChar battleActorChar = battleTeamBase._0024nHA() as BattleActorChar;
						FightCmd fightCmd = m_compFight._0024wuC(battleTeamBase._0024rHA(), battleActorChar);
						fightCmd.m_extraInfo.m_battleTeamType = battleTeamBase._0024kHA();
						fightCmd.m_extraInfo.m_curTurn = m_compFight._0024gUC();
						m_compFight._0024GvC(fightCmd);
						if (_0024EU && !m_compFight._0024EUC())
						{
							_0024fU = true;
						}
						else
						{
							_0024xUA();
						}
						return;
					}
					if (_0024zxC())
					{
						BattleActorChar battleActorChar2 = battleTeamBase._0024nHA() as BattleActorChar;
						FightCmd fightCmd2 = m_compFight._0024wuC(battleTeamBase._0024rHA(), battleActorChar2);
						if (fightCmd2 != null)
						{
							FightCmd fightCmd3 = _0024wUA();
							if (fightCmd3 != null && !fightCmd2.Equals(fightCmd3))
							{
								DebugUtility._0024pdb("BattleCompRebuild::OnWaitInput expectFightCmd:{0} != fightCmd:{1}", fightCmd2, fightCmd3);
							}
						}
					}
				}
				_0024WUA();
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm += () =>
		{
			if (!_0024vxC())
			{
				FightCmd fightCmd = _0024yxC();
				if (fightCmd != null)
				{
					if (fightCmd.m_cmdType == FightCmdType.Choose)
					{
						m_compChoose._0024dbd(0, fightCmd.m_param1, fightCmd.m_param2);
					}
					else
					{
						if (fightCmd.m_cmdType == FightCmdType.GiveUp)
						{
							m_compFight._0024kQA(fightCmd);
							m_compChoose._0024Dbd();
						}
						DebugUtility._0024pdb("BattleCompRebuild.OnWait4ChooseConfirm, cmd:{0}", fightCmd.ToString());
					}
				}
				else
				{
					_0024xUA();
				}
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			if (_0024GU)
			{
				battle4CutScene._0024UXC();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
		};
	}

	private void _0024NUA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart -= (Battle4CutScene battle4CutScene) =>
		{
			if (_0024gU)
			{
				battle4CutScene._0024UXC();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd -= () =>
		{
		};
		m_compProcessQueue.EventOnActorAction -= (List<ActionProcess> list) =>
		{
			if (_0024IU)
			{
				return;
			}
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024CZc(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart -= delegate
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart -= (BattleTeamPlayer battleTeamPlayer) =>
		{
			if (_0024eU.m_battleState != 4)
			{
				m_compFormationSetup._0024qtC(battleTeamPlayer._0024rHA(), out var _);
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
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting -= delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Remove(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleCampActionStarting);
			}
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamActiving);
			}
		});
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Remove(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamTurnStarting);
			}
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamTurnEnding);
			}
		});
		m_compFight.EventOnBattleTurnEnding -= delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding -= delegate
		{
			if (!_0024IU)
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd -= delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			if (!_0024vxC())
			{
				if (battleTeamBase._0024SPC() && !battleTeamBase._0024PHA())
				{
					if (_0024wUA() == null)
					{
						BattleActorChar battleActorChar = battleTeamBase._0024nHA() as BattleActorChar;
						FightCmd fightCmd = m_compFight._0024wuC(battleTeamBase._0024rHA(), battleActorChar);
						fightCmd.m_extraInfo.m_battleTeamType = battleTeamBase._0024kHA();
						fightCmd.m_extraInfo.m_curTurn = m_compFight._0024gUC();
						m_compFight._0024GvC(fightCmd);
						if (_0024EU && !m_compFight._0024EUC())
						{
							_0024fU = true;
						}
						else
						{
							_0024xUA();
						}
						return;
					}
					if (_0024zxC())
					{
						BattleActorChar battleActorChar2 = battleTeamBase._0024nHA() as BattleActorChar;
						FightCmd fightCmd2 = m_compFight._0024wuC(battleTeamBase._0024rHA(), battleActorChar2);
						if (fightCmd2 != null)
						{
							FightCmd fightCmd3 = _0024wUA();
							if (fightCmd3 != null && !fightCmd2.Equals(fightCmd3))
							{
								DebugUtility._0024pdb("BattleCompRebuild::OnWaitInput expectFightCmd:{0} != fightCmd:{1}", fightCmd2, fightCmd3);
							}
						}
					}
				}
				_0024WUA();
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm -= () =>
		{
			if (!_0024vxC())
			{
				FightCmd fightCmd = _0024yxC();
				if (fightCmd != null)
				{
					if (fightCmd.m_cmdType == FightCmdType.Choose)
					{
						m_compChoose._0024dbd(0, fightCmd.m_param1, fightCmd.m_param2);
					}
					else
					{
						if (fightCmd.m_cmdType == FightCmdType.GiveUp)
						{
							m_compFight._0024kQA(fightCmd);
							m_compChoose._0024Dbd();
						}
						DebugUtility._0024pdb("BattleCompRebuild.OnWait4ChooseConfirm, cmd:{0}", fightCmd.ToString());
					}
				}
				else
				{
					_0024xUA();
				}
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart -= (Battle4CutScene battle4CutScene) =>
		{
			if (_0024GU)
			{
				battle4CutScene._0024UXC();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd -= () =>
		{
		};
	}

	private void _0024oUA(Battle4CutScene _1)
	{
		if (_0024gU)
		{
			_1._0024UXC();
		}
	}

	private void _0024OUA()
	{
	}

	private void _0024pUA(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
	}

	protected virtual void _0024TxC(BattleTeamPlayer _1)
	{
		if (_0024eU.m_battleState != 4)
		{
			m_compFormationSetup._0024qtC(_1._0024rHA(), out var _);
		}
	}

	private void _0024PUA()
	{
	}

	protected virtual void _0024uxC()
	{
	}

	protected virtual void _0024UxC(bool _1)
	{
		if (!_0024IU)
		{
			m_compFight._0024gvC(BattleViewProcessType.Starting);
		}
	}

	private void _0024qUA(bool _1)
	{
		if (!_0024IU)
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleTurnStarting);
		}
	}

	private void _0024QUA(BattleCamp _1, bool _1)
	{
		if (!_0024IU)
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleCampActionStarting);
		}
	}

	private void _0024rUA(BattleTeamBase _1, bool _1)
	{
		if (!_0024IU)
		{
			m_compFight._0024gvC(BattleViewProcessType.TeamActiving);
		}
	}

	private void _0024RUA(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		if (!_0024IU)
		{
			m_compFight._0024gvC(BattleViewProcessType.TeamTurnStarting);
		}
	}

	private void _0024sUA(bool _1)
	{
		if (!_0024IU)
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleTurnEnding);
		}
	}

	private void _0024SUA(BattleTeamBase _1)
	{
	}

	private void _0024tUA(BattleTeamBase _1, bool _1)
	{
		if (!_0024IU)
		{
			m_compFight._0024gvC(BattleViewProcessType.TeamTurnEnding);
		}
	}

	private void _0024TUA(List<ActionProcess> _1)
	{
		if (_0024IU)
		{
			return;
		}
		foreach (ActionProcess item in _1)
		{
			m_compProcessQueue._0024CZc(item);
		}
	}

	private void _0024uUA(BattleRecord _1, bool _1)
	{
		if (!_0024IU)
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleEnding);
		}
	}

	private void _0024UUA(BattleRecord _1)
	{
	}

	private void _0024vUA(Battle4CutScene _1)
	{
		if (_0024GU)
		{
			_1._0024UXC();
		}
	}

	private void _0024VUA()
	{
	}

	public bool _0024vxC()
	{
		return _0024HU;
	}

	public bool _0024VxC()
	{
		return _0024iU;
	}

	public bool _0024wxC()
	{
		return _0024gU;
	}

	public bool _0024WxC()
	{
		return _0024GU;
	}

	public BattleRecord _0024xxC()
	{
		return _0024eU;
	}

	public int _0024XxC()
	{
		return _0024hU;
	}

	public FightCmd _0024yxC()
	{
		FightCmd result = null;
		if (_0024hU < _0024eU._0024Yeb())
		{
			result = _0024eU._0024yeb(_0024hU++);
		}
		return result;
	}

	private FightCmd _0024wUA()
	{
		FightCmd result = null;
		if (_0024hU < _0024eU._0024Yeb())
		{
			result = _0024eU._0024yeb(_0024hU);
		}
		return result;
	}

	protected virtual void _0024YxC(BattleTeamBase _1)
	{
		if (_0024vxC())
		{
			return;
		}
		if (_1._0024SPC() && !_1._0024PHA())
		{
			if (_0024wUA() == null)
			{
				BattleActorChar battleActorChar = _1._0024nHA() as BattleActorChar;
				FightCmd fightCmd = m_compFight._0024wuC(_1._0024rHA(), battleActorChar);
				fightCmd.m_extraInfo.m_battleTeamType = _1._0024kHA();
				fightCmd.m_extraInfo.m_curTurn = m_compFight._0024gUC();
				m_compFight._0024GvC(fightCmd);
				if (_0024EU && !m_compFight._0024EUC())
				{
					_0024fU = true;
				}
				else
				{
					_0024xUA();
				}
				return;
			}
			if (_0024zxC())
			{
				BattleActorChar battleActorChar2 = _1._0024nHA() as BattleActorChar;
				FightCmd fightCmd2 = m_compFight._0024wuC(_1._0024rHA(), battleActorChar2);
				if (fightCmd2 != null)
				{
					FightCmd fightCmd3 = _0024wUA();
					if (fightCmd3 != null && !fightCmd2.Equals(fightCmd3))
					{
						DebugUtility._0024pdb("BattleCompRebuild::OnWaitInput expectFightCmd:{0} != fightCmd:{1}", fightCmd2, fightCmd3);
					}
				}
			}
		}
		_0024WUA();
	}

	protected virtual bool _0024zxC()
	{
		if (_0024EU)
		{
			return _0024jU++ % m_aiFightCmdCheckFrequency == 0;
		}
		return false;
	}

	protected void _0024WUA()
	{
		FightCmd fightCmd = _0024yxC();
		if (fightCmd != null)
		{
			if (fightCmd.m_cmdType == FightCmdType.GMCmd && !_0024JU)
			{
				DebugUtility._0024Pdb("TryExecFightCmdFromRecord m_enableFightGMCmd is false, cmd:{0}", fightCmd);
				_0024xUA();
			}
			else
			{
				m_compFight._0024GvC(fightCmd);
			}
		}
		else if (_0024EU && !m_compFight._0024EUC())
		{
			_0024fU = true;
		}
		else
		{
			_0024xUA();
		}
	}

	private void _0024xUA()
	{
		if (!_0024HU)
		{
			_0024HU = true;
			_0024ZxC();
		}
	}

	protected virtual void _0024ZxC()
	{
		_0024NUA();
	}

	protected virtual void _0024aXC()
	{
		_0024nUA();
	}

	private void _0024XUA()
	{
		if (_0024vxC())
		{
			return;
		}
		FightCmd fightCmd = _0024yxC();
		if (fightCmd != null)
		{
			if (fightCmd.m_cmdType == FightCmdType.Choose)
			{
				m_compChoose._0024dbd(0, fightCmd.m_param1, fightCmd.m_param2);
				return;
			}
			if (fightCmd.m_cmdType == FightCmdType.GiveUp)
			{
				m_compFight._0024kQA(fightCmd);
				m_compChoose._0024Dbd();
			}
			DebugUtility._0024pdb("BattleCompRebuild.OnWait4ChooseConfirm, cmd:{0}", fightCmd.ToString());
		}
		else
		{
			_0024xUA();
		}
	}

	public void _0024AXC()
	{
		_0024HU = false;
		_0024iU = false;
		_0024WUA();
		m_compBasicCtx._0024Lh();
		_0024aXC();
	}
}
