using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTransformToCharacterNew(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<int> _0024Mj = new List<int>();

	private readonly List<int> _0024nj = new List<int>();

	protected override void _0024LFC()
	{
		_0024ju();
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	public override void _0024pFC()
	{
		_0024Ku();
		base._0024pFC();
	}

	protected void _0024ju()
	{
		int num = _0024Mu();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		bool flag = _0024Lu();
		if (flag)
		{
			m_owner._0024SBC();
		}
		m_owner._0024AI(configDataCharacterInfo.ActorSign);
		m_owner._0024bI(configDataCharacterInfo.Career);
		m_owner._0024Cj(configDataCharacterInfo.MoveType);
		_0024lu();
		BtName btName = BTNameExtensions._0024AYA(configDataCharacterInfo.DefaultBtName);
		if (btName != BtName.BtName_Null)
		{
			m_owner._0024eDC(btName);
		}
		int num2 = m_owner._0024QeC();
		int num3 = CharacterInfo._0024lgb(num2, m_owner._0024FbC());
		int num4 = CharacterInfo._0024lgb(num, m_owner._0024FbC());
		_0024Ju(num3, num4);
		ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
		m_owner._0024pcC(BufSrcType.Inherent, configDataCharacterInfo2.InherentBufIds, configDataCharacterInfo.InherentBufIds);
		m_owner._0024cEC(configDataCharacterInfo.InitNormalSkillId);
		foreach (ActorSkillBase item in m_owner._0024kCC())
		{
			if (item._0024AoC() != m_owner._0024NCC())
			{
				_0024Mj.Add(item._0024AoC());
			}
		}
		m_owner._0024IdC(_0024Mj, configDataCharacterInfo.InitSkillIdList);
		foreach (ActorPassiveSkill item2 in m_owner._0024YdC())
		{
			_0024nj.Add(item2._0024AoC());
		}
		m_owner._0024jdC(_0024nj, configDataCharacterInfo.InitPassiveSkillIdList);
		m_owner._0024II(configDataCharacterInfo.PropertiesTemplateGroupIds);
		if (flag)
		{
			m_owner._0024tBC();
		}
		_0024ku(_1: false);
		int num5 = 1;
		m_owner._0024sbC(num5);
		_0024El()._0024Oab(m_owner, num5);
		ActorSign value = m_owner._0024gbC();
		m_owner._0024rab(m_owner._0024EbC(), value);
		_0024mu();
	}

	private void _0024Ju(int _1, int _1)
	{
		if (_1 != _1)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			List<int> list = ((configDataPassiveSkillInfo == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo.BufIds);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			List<int> list2 = ((configDataPassiveSkillInfo2 == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo2.BufIds);
			m_owner._0024pcC(BufSrcType.TalentPassiveSkill, list, list2);
		}
	}

	private void _0024ku(bool _1)
	{
		if (m_owner._0024XDC())
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = m_owner._0024WDC();
		if (configDataWeaponGradeInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (configDataWeaponGradeInfo.ActorBuffId1 != 0)
		{
			if (_1)
			{
				list.Add(_0024nu());
				list2.Add(configDataWeaponGradeInfo.ActorBuffId1);
			}
			else
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId1);
				list2.Add(_0024nu());
			}
		}
		if (configDataWeaponGradeInfo.ActorBuffId2 != 0)
		{
			if (_1)
			{
				list.Add(_0024Nu());
				list2.Add(configDataWeaponGradeInfo.ActorBuffId2);
			}
			else
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId2);
				list2.Add(_0024Nu());
			}
		}
		if (configDataWeaponGradeInfo.ActorBuffId3 != 0)
		{
			if (_1)
			{
				list.Add(_0024ou());
				list2.Add(configDataWeaponGradeInfo.ActorBuffId3);
			}
			else
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId3);
				list2.Add(_0024ou());
			}
		}
		m_owner._0024pcC(BufSrcType.Weapon, list, list2);
	}

	protected void _0024Ku()
	{
		bool flag = _0024Lu();
		if (flag)
		{
			m_owner._0024SBC();
		}
		m_owner._0024AI(null);
		m_owner._0024bI(null);
		m_owner._0024Cj(null);
		_0024lu();
		m_owner._0024eDC(BtName.BtName_Null);
		int num = _0024Mu();
		int num2 = m_owner._0024QeC();
		int num3 = CharacterInfo._0024lgb(num, m_owner._0024FbC());
		int num4 = CharacterInfo._0024lgb(num2, m_owner._0024FbC());
		_0024Ju(num3, num4);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
		m_owner._0024pcC(BufSrcType.Inherent, configDataCharacterInfo.InherentBufIds, configDataCharacterInfo2.InherentBufIds);
		m_owner._0024cEC(configDataCharacterInfo2.InitNormalSkillId);
		m_owner._0024IdC(configDataCharacterInfo.InitSkillIdList, _0024Mj);
		m_owner._0024jdC(configDataCharacterInfo.InitPassiveSkillIdList, _0024nj);
		m_owner._0024II(null);
		if (flag)
		{
			m_owner._0024tBC();
		}
		_0024ku(_1: true);
		int num5 = 0;
		m_owner._0024sbC(num5);
		_0024El()._0024Oab(m_owner, num5);
		m_owner._0024rab(m_owner._0024EbC(), configDataCharacterInfo2.ActorSign);
	}

	private void _0024lu()
	{
		BattleGrid battleGrid = m_owner._0024WbC();
		if (!m_owner._0024NI(battleGrid))
		{
			BattleGrid battleGrid2 = m_owner._0024dj(battleGrid._0024dH());
			BattlePassiveMoveHelper._0024Zcb(_0024El(), m_owner, battleGrid2, false, false);
		}
	}

	private bool _0024Lu()
	{
		if (!m_owner._0024di())
		{
			return false;
		}
		BattleTeamBase battleTeamBase = m_owner._0024KbC();
		if (battleTeamBase == null)
		{
			return false;
		}
		if (!(_0024El() is BattleBase battleBase))
		{
			return false;
		}
		foreach (int item in battleBase._0024oXC(battleTeamBase._0024QHA()))
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_ReinforceSkill)
			{
				return true;
			}
		}
		return false;
	}

	private void _0024mu()
	{
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024SYC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null && actionInitiatorActiveSkill._0024boC() == m_owner)
		{
			actionInitiatorActiveSkill._0024bDA();
		}
	}

	private int _0024Mu()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	private int _0024nu()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Nu()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024ou()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
