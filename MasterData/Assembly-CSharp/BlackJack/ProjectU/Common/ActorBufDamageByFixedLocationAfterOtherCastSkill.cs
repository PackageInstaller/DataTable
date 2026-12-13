using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamageByFixedLocationAfterOtherCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufDamageByTargetLocationAfterOtherCastSkill(_1, _1, _1, _1), IBattleMapChangeObserver, IActorBuf4Stash, IActorBufTriggerBySkill
{
	protected BattleGrid m_fixedGrid;

	protected int m_lastTurn;

	protected int m_extendRange;

	protected SkillFormType? m_targetRangeFormType;

	protected SkillFormType? m_triggerRangeFormType;

	protected List<BattleGrid> m_occupiedGridList = new List<BattleGrid>();

	protected int m_effectId;

	protected int m_effectIndex;

	protected int m_effectInstanceId;

	protected override void _0024LFC()
	{
		List<BattleActorBase> list = _0024nFC();
		List<BattleActorBase> list2 = new List<BattleActorBase>();
		List<BattleActorBase> list3 = new List<BattleActorBase>();
		foreach (BattleActorBase item2 in list)
		{
			if (item2 is BattleActorChar battleActorChar)
			{
				if (battleActorChar._0024LI())
				{
					list3.Add(item2);
				}
				else
				{
					list2.Add(item2);
				}
			}
		}
		if (list2.Count > 0)
		{
			_0024qM(list2, _1: false);
		}
		if (list3.Count > 0)
		{
			m_owner._0024Uab(_1: true);
			foreach (BattleGrid occupiedGrid in m_occupiedGridList)
			{
				BattleActorChar item = occupiedGrid._0024jH();
				if (list3.Contains(item))
				{
					list2.Clear();
					list2.Add(item);
					m_centerGridForSeveralAoeSkill = occupiedGrid._0024dH();
					_0024qM(list2, _1: false);
				}
			}
			m_owner._0024Uab(_1: false);
		}
		m_owner._0024Uab(_1: true);
		foreach (BattleActorBase item3 in list)
		{
			_0024dN(item3);
		}
		m_owner._0024Uab(_1: false);
	}

	protected override bool _0024MFC()
	{
		if (m_fixedGrid == null)
		{
			return false;
		}
		return base._0024MFC();
	}

	protected override SkillFormType? _0024HGC()
	{
		return m_targetRangeFormType;
	}

	protected override BattleGrid _0024iGC()
	{
		return m_fixedGrid;
	}

	protected override bool _0024IGC(BattleActorBase _1, SkillFormType _1)
	{
		foreach (BattleGrid occupiedGrid in m_occupiedGridList)
		{
			if (occupiedGrid != null && _1._0024CI(occupiedGrid))
			{
				return true;
			}
		}
		return false;
	}

	protected override bool _0024jGC()
	{
		return false;
	}

	public override bool _0024JGC()
	{
		return true;
	}

	protected override void _0024kGC(BattleActorBase _1, BattleActorBase _1)
	{
		if (m_bufEffectTargetsCollector == null)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByFixedLocation(this, m_fixedGrid, m_triggerRangeFormType, _0024xn(), _0024Xn());
		}
		else
		{
			((ActorBufEffectTargetsCollectorByFixedLocation)m_bufEffectTargetsCollector)._0024GO(m_triggerRangeFormType);
		}
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024SYC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return;
		}
		m_fixedGrid = actionInitiatorActiveSkill._0024aEA();
		m_lastTurn = _0024SM();
		_0024vM();
		_0024VM();
		_0024wM();
		_0024El()._0024sad(this);
		m_owner.EventOnActorRetreat += (BattleActorBase battleActorBase) =>
		{
			if (battleActorBase == m_owner && m_effectInstanceId != 0)
			{
				_0024El()._0024jAb(m_fixedGrid._0024dH(), 0, m_effectInstanceId);
			}
		};
	}

	public override void _0024pFC()
	{
		base._0024pFC();
		_0024El()._0024Sad(this);
		m_owner.EventOnActorRetreat -= (BattleActorBase battleActorBase) =>
		{
			if (battleActorBase == m_owner && m_effectInstanceId != 0)
			{
				_0024El()._0024jAb(m_fixedGrid._0024dH(), 0, m_effectInstanceId);
			}
		};
		if (m_effectInstanceId != 0)
		{
			_0024El()._0024jAb(m_fixedGrid._0024dH(), 0, m_effectInstanceId);
		}
	}

	protected void _0024sM(BattleActorBase _1)
	{
		if (_1 == m_owner && m_effectInstanceId != 0)
		{
			_0024El()._0024jAb(m_fixedGrid._0024dH(), 0, m_effectInstanceId);
		}
	}

	protected int _0024SM()
	{
		if (m_confInfo.FuncParams.Count > 22)
		{
			return m_confInfo.FuncParams.get_Item(22);
		}
		return -1;
	}

	protected int _0024tM()
	{
		if (m_confInfo.FuncParams.Count > 23)
		{
			return m_confInfo.FuncParams.get_Item(23);
		}
		return 0;
	}

	public void _0024TM()
	{
		if (_0024uM())
		{
			_0024VM();
			if (_0024UM())
			{
				_0024wM();
			}
		}
	}

	protected bool _0024uM()
	{
		if (m_lastTurn < 0)
		{
			return true;
		}
		if (m_lastTurn > 0)
		{
			m_lastTurn--;
		}
		if (m_lastTurn == 0)
		{
			m_owner._0024JcC(this);
			return false;
		}
		return true;
	}

	protected bool _0024UM()
	{
		int num = _0024tM();
		if (num == 0)
		{
			return false;
		}
		if (num > 0)
		{
			m_extendRange++;
		}
		else
		{
			m_extendRange--;
		}
		_0024vM();
		return true;
	}

	protected void _0024vM()
	{
		int num = _0024Yn();
		ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(num);
		if (configDataBufRangeToForm == null)
		{
			m_targetRangeFormType = null;
		}
		else
		{
			m_targetRangeFormType = SkillRangeInfoHelper.GetUnCommonSkillSelectFormByAdditionalRange(configDataBufRangeToForm.FormType, m_extendRange);
		}
		num = _0024Wn();
		configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(num);
		if (configDataBufRangeToForm == null)
		{
			m_triggerRangeFormType = null;
		}
		else
		{
			m_triggerRangeFormType = SkillRangeInfoHelper.GetUnCommonSkillSelectFormByAdditionalRange(configDataBufRangeToForm.FormType, m_extendRange);
		}
	}

	protected void _0024VM()
	{
		if (m_effectIndex == 0)
		{
			m_effectId = 0;
			m_effectIndex = 24;
		}
		else
		{
			m_effectIndex++;
		}
		if (m_confInfo.FuncParams.Count > m_effectIndex)
		{
			m_effectId = m_confInfo.FuncParams.get_Item(m_effectIndex);
		}
	}

	protected void _0024wM()
	{
		if (m_fixedGrid == null || !m_targetRangeFormType.HasValue)
		{
			return;
		}
		m_occupiedGridList.Clear();
		ListUsePool<BattleGrid> listUsePool = ((IBattleActorCharCompOwner)m_owner)._0024qNC()._0024EPC(m_fixedGrid, m_targetRangeFormType.Value, null);
		foreach (BattleGrid item in listUsePool)
		{
			if (item != null)
			{
				m_occupiedGridList.Add(item);
			}
		}
		listUsePool._0024Hf();
		if (m_effectId > 0)
		{
			if (m_effectInstanceId == 0)
			{
				m_effectInstanceId = (m_effectId << 16) | m_owner._0024EbC();
			}
			_0024El()._0024jAb(m_fixedGrid._0024dH(), m_effectId, m_effectInstanceId);
		}
	}

	public bool _0024WM(List<BattleGrid> _1)
	{
		foreach (BattleGrid item in _1)
		{
			if (m_occupiedGridList.Contains(item))
			{
				return true;
			}
		}
		return false;
	}

	public BattleActorChar _0024xM(List<BattleGrid> _1, bool _1)
	{
		bool flag = false;
		foreach (BattleGrid occupiedGrid in m_occupiedGridList)
		{
			if (_1.Contains(occupiedGrid))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			foreach (BattleGrid occupiedGrid2 in m_occupiedGridList)
			{
				BattleActorChar battleActorChar = occupiedGrid2._0024jH();
				if (battleActorChar != null && _0024cN(battleActorChar, _1))
				{
					return battleActorChar;
				}
			}
		}
		return null;
	}

	public void _0024HaC(int _1)
	{
		m_owner._0024JcC(this);
	}

	public void _0024KGC()
	{
		if (m_effectId > 0 && m_effectInstanceId != 0)
		{
			_0024El()._0024jAb(m_fixedGrid._0024dH(), m_effectId, m_effectInstanceId);
		}
	}

	public bool _0024lGC(ActorSkillBase _1)
	{
		BattleActorChar battleActorChar = _0024xM(_1._0024cEA(), _1._0024SCA(SkillGroup.SkillGroup_Show));
		if (battleActorChar != null && _0024CN(battleActorChar, battleActorChar, _1._0024boC()))
		{
			return true;
		}
		return false;
	}
}
