using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTransformToCharacterNew(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<int> _0024Mj = new List<int>();

	private readonly List<int> _0024nj = new List<int>();

	protected override void _0024ikC()
	{
		_0024Iu();
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	public override void _0024LkC()
	{
		_0024ku();
		base._0024LkC();
	}

	protected void _0024Iu()
	{
		int num = _0024mu();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		bool flag = _0024lu();
		if (flag)
		{
			m_owner._0024ogC();
		}
		m_owner._0024AI(configDataCharacterInfo.ActorSign);
		m_owner._0024bI(configDataCharacterInfo.Career);
		m_owner._0024Cj(configDataCharacterInfo.MoveType);
		_0024Ku();
		BtName btName = BTNameExtensions._0024cYA(configDataCharacterInfo.DefaultBtName);
		if (btName != BtName.BtName_Null)
		{
			m_owner._0024ZHC(btName);
		}
		int num2 = m_owner._0024MIC();
		int num3 = CharacterInfo._0024Ngb(num2, m_owner._0024BFC());
		int num4 = CharacterInfo._0024Ngb(num, m_owner._0024BFC());
		_0024ju(num3, num4);
		ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
		m_owner._0024KGC(BufSrcType.Inherent, configDataCharacterInfo2.InherentBufIds, configDataCharacterInfo.InherentBufIds);
		m_owner._0024yIC(configDataCharacterInfo.InitNormalSkillId);
		foreach (ActorSkillBase item in m_owner._0024FhC())
		{
			if (item._0024XsC() != m_owner._0024jhC())
			{
				_0024Mj.Add(item._0024XsC());
			}
		}
		m_owner._0024eHC(_0024Mj, configDataCharacterInfo.InitSkillIdList);
		foreach (ActorPassiveSkill item2 in m_owner._0024uHC())
		{
			_0024nj.Add(item2._0024XsC());
		}
		m_owner._0024EHC(_0024nj, configDataCharacterInfo.InitPassiveSkillIdList);
		m_owner._0024II(configDataCharacterInfo.PropertiesTemplateGroupIds);
		if (flag)
		{
			m_owner._0024OgC();
		}
		_0024Ju(_1: false);
		int num5 = 1;
		m_owner._0024oFC(num5);
		_0024El()._0024qab(m_owner, num5);
		ActorSign value = m_owner._0024cFC();
		m_owner._0024Sab(m_owner._0024AFC(), value);
		_0024Lu();
	}

	private void _0024ju(int _1, int _1)
	{
		if (_1 != _1)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			List<int> list = ((configDataPassiveSkillInfo == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo.BufIds);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			List<int> list2 = ((configDataPassiveSkillInfo2 == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo2.BufIds);
			m_owner._0024KGC(BufSrcType.TalentPassiveSkill, list, list2);
		}
	}

	private void _0024Ju(bool _1)
	{
		if (m_owner._0024tiC())
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = m_owner._0024siC();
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
				list.Add(_0024Mu());
				list2.Add(configDataWeaponGradeInfo.ActorBuffId1);
			}
			else
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId1);
				list2.Add(_0024Mu());
			}
		}
		if (configDataWeaponGradeInfo.ActorBuffId2 != 0)
		{
			if (_1)
			{
				list.Add(_0024nu());
				list2.Add(configDataWeaponGradeInfo.ActorBuffId2);
			}
			else
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId2);
				list2.Add(_0024nu());
			}
		}
		if (configDataWeaponGradeInfo.ActorBuffId3 != 0)
		{
			if (_1)
			{
				list.Add(_0024Nu());
				list2.Add(configDataWeaponGradeInfo.ActorBuffId3);
			}
			else
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId3);
				list2.Add(_0024Nu());
			}
		}
		m_owner._0024KGC(BufSrcType.Weapon, list, list2);
	}

	protected void _0024ku()
	{
		bool flag = _0024lu();
		if (flag)
		{
			m_owner._0024ogC();
		}
		m_owner._0024AI(null);
		m_owner._0024bI(null);
		m_owner._0024Cj(null);
		_0024Ku();
		m_owner._0024ZHC(BtName.BtName_Null);
		int num = _0024mu();
		int num2 = m_owner._0024MIC();
		int num3 = CharacterInfo._0024Ngb(num, m_owner._0024BFC());
		int num4 = CharacterInfo._0024Ngb(num2, m_owner._0024BFC());
		_0024ju(num3, num4);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
		m_owner._0024KGC(BufSrcType.Inherent, configDataCharacterInfo.InherentBufIds, configDataCharacterInfo2.InherentBufIds);
		m_owner._0024yIC(configDataCharacterInfo2.InitNormalSkillId);
		m_owner._0024eHC(configDataCharacterInfo.InitSkillIdList, _0024Mj);
		m_owner._0024EHC(configDataCharacterInfo.InitPassiveSkillIdList, _0024nj);
		m_owner._0024II(null);
		if (flag)
		{
			m_owner._0024OgC();
		}
		_0024Ju(_1: true);
		int num5 = 0;
		m_owner._0024oFC(num5);
		_0024El()._0024qab(m_owner, num5);
		m_owner._0024Sab(m_owner._0024AFC(), configDataCharacterInfo2.ActorSign);
	}

	private void _0024Ku()
	{
		BattleGrid battleGrid = m_owner._0024SFC();
		if (!m_owner._0024NI(battleGrid))
		{
			BattleGrid battleGrid2 = m_owner._0024dj(battleGrid._0024DH());
			BattlePassiveMoveHelper._0024bCb(_0024El(), m_owner, battleGrid2, false, false);
		}
	}

	private bool _0024lu()
	{
		if (!m_owner._0024Di())
		{
			return false;
		}
		BattleTeamBase battleTeamBase = m_owner._0024GFC();
		if (battleTeamBase == null)
		{
			return false;
		}
		if (!(_0024El() is BattleBase battleBase))
		{
			return false;
		}
		foreach (int item in battleBase._0024qcd(battleTeamBase._0024NHA()))
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_ReinforceSkill)
			{
				return true;
			}
		}
		return false;
	}

	private void _0024Lu()
	{
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Udd().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null && actionInitiatorActiveSkill._0024ysC() == m_owner)
		{
			actionInitiatorActiveSkill._0024YdA();
		}
	}

	private int _0024mu()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	private int _0024Mu()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024nu()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Nu()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
