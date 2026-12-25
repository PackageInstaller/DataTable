using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTransformToCharacterNew(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	private readonly List<int> _0024nj = new List<int>();

	private readonly List<int> _0024Nj = new List<int>();

	protected override void _0024FlC()
	{
		_0024ku();
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	public override void _0024jlC()
	{
		_0024Lu();
		base._0024jlC();
	}

	protected void _0024ku()
	{
		int p = _0024Nu();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		bool flag = _0024Mu();
		if (flag)
		{
			m_owner._0024khC();
		}
		m_owner._0024AI(configDataCharacterInfo.ActorSign);
		m_owner._0024bI(configDataCharacterInfo.Career);
		m_owner._0024Cj(configDataCharacterInfo.MoveType);
		bool flag2 = _0024mu();
		BtName btName = BTNameExtensions._0024wYA(configDataCharacterInfo.DefaultBtName);
		if (btName != BtName.BtName_Null)
		{
			m_owner._0024VIC(btName);
		}
		int p2 = m_owner._0024IJC();
		int p3 = CharacterInfo._0024TGb(p2, m_owner._0024xgC());
		int p4 = CharacterInfo._0024TGb(p, m_owner._0024xgC());
		_0024Ku(p3, p4);
		ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
		m_owner._0024GHC(BufSrcType.Inherent, configDataCharacterInfo2.InherentBufIds, configDataCharacterInfo.InherentBufIds);
		m_owner._0024uJC(configDataCharacterInfo.InitNormalSkillId);
		foreach (ActorSkillBase item in m_owner._0024BiC())
		{
			if (item._0024wtC() != m_owner._0024fiC())
			{
				_0024nj.Add(item._0024wtC());
			}
		}
		m_owner._0024aIC(_0024nj, configDataCharacterInfo.InitSkillIdList);
		foreach (ActorPassiveSkill item2 in m_owner._0024qIC())
		{
			_0024Nj.Add(item2._0024wtC());
		}
		m_owner._0024AIC(_0024Nj, configDataCharacterInfo.InitPassiveSkillIdList);
		m_owner._0024II(configDataCharacterInfo.PropertiesTemplateGroupIds);
		if (flag)
		{
			m_owner._0024KhC();
		}
		_0024lu(p1: false);
		int num = 1;
		m_owner._0024JGC(num);
		_0024El()._0024UAb(m_owner, num);
		ActorSign value = m_owner._0024XgC();
		m_owner._0024xAb(m_owner._0024wgC(), value);
		_0024nu();
		if (flag2)
		{
			_0024El()._0024Ngd();
		}
	}

	private void _0024Ku(int p1, int p2)
	{
		if (p1 != p2)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
			List<int> p3 = ((configDataPassiveSkillInfo == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo.BufIds);
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p2);
			List<int> p4 = ((configDataPassiveSkillInfo2 == null) ? EnumerableEmptyRefs.EmptyListInts : configDataPassiveSkillInfo2.BufIds);
			m_owner._0024GHC(BufSrcType.TalentPassiveSkill, p3, p4);
		}
	}

	private void _0024lu(bool p1)
	{
		if (m_owner._0024pjC())
		{
			return;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = m_owner._0024ojC();
		if (configDataWeaponGradeInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		if (configDataWeaponGradeInfo.ActorBuffId1 != 0)
		{
			if (p1)
			{
				list.Add(_0024ou());
				list2.Add(configDataWeaponGradeInfo.ActorBuffId1);
			}
			else
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId1);
				list2.Add(_0024ou());
			}
		}
		if (configDataWeaponGradeInfo.ActorBuffId2 != 0)
		{
			if (p1)
			{
				list.Add(_0024Ou());
				list2.Add(configDataWeaponGradeInfo.ActorBuffId2);
			}
			else
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId2);
				list2.Add(_0024Ou());
			}
		}
		if (configDataWeaponGradeInfo.ActorBuffId3 != 0)
		{
			if (p1)
			{
				list.Add(_0024pu());
				list2.Add(configDataWeaponGradeInfo.ActorBuffId3);
			}
			else
			{
				list.Add(configDataWeaponGradeInfo.ActorBuffId3);
				list2.Add(_0024pu());
			}
		}
		m_owner._0024GHC(BufSrcType.Weapon, list, list2);
	}

	protected void _0024Lu()
	{
		bool flag = _0024Mu();
		if (flag)
		{
			m_owner._0024khC();
		}
		m_owner._0024AI(null);
		m_owner._0024bI(null);
		m_owner._0024Cj(null);
		bool flag2 = _0024mu();
		m_owner._0024VIC(BtName.BtName_Null);
		int p = _0024Nu();
		int p2 = m_owner._0024IJC();
		int p3 = CharacterInfo._0024TGb(p, m_owner._0024xgC());
		int p4 = CharacterInfo._0024TGb(p2, m_owner._0024xgC());
		_0024Ku(p3, p4);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p);
		ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
		m_owner._0024GHC(BufSrcType.Inherent, configDataCharacterInfo.InherentBufIds, configDataCharacterInfo2.InherentBufIds);
		m_owner._0024uJC(configDataCharacterInfo2.InitNormalSkillId);
		m_owner._0024aIC(configDataCharacterInfo.InitSkillIdList, _0024nj);
		m_owner._0024AIC(configDataCharacterInfo.InitPassiveSkillIdList, _0024Nj);
		m_owner._0024II(null);
		if (flag)
		{
			m_owner._0024KhC();
		}
		_0024lu(p1: true);
		int num = 0;
		m_owner._0024JGC(num);
		_0024El()._0024UAb(m_owner, num);
		m_owner._0024xAb(m_owner._0024wgC(), configDataCharacterInfo2.ActorSign);
		if (flag2)
		{
			_0024El()._0024Ngd();
		}
	}

	private bool _0024mu()
	{
		BattleGrid battleGrid = m_owner._0024oGC();
		Grid2D p = m_owner._0024GGC();
		if (!m_owner._0024NI(battleGrid))
		{
			BattleGrid p2 = m_owner._0024dj(battleGrid._0024DH());
			BattlePassiveMoveHelper._0024gdb(_0024El(), m_owner, p2, p4: false, p5: false);
		}
		return Grid2D._0024HFb(m_owner._0024GGC(), p);
	}

	private bool _0024Mu()
	{
		if (!m_owner._0024Di())
		{
			return false;
		}
		BattleTeamBase battleTeamBase = m_owner._0024cGC();
		if (battleTeamBase == null)
		{
			return false;
		}
		if (!(_0024El() is BattleBase battleBase))
		{
			return false;
		}
		foreach (int item in battleBase._0024rdd(battleTeamBase._0024ciA()))
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(item);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.AssistType == BattleAssistType.BattleAssistType_ReinforceSkill)
			{
				return true;
			}
		}
		return false;
	}

	private void _0024nu()
	{
		ActorSkillBase actionInitiatorActiveSkill = _0024El()._0024Wed().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null && actionInitiatorActiveSkill._0024WtC() == m_owner)
		{
			actionInitiatorActiveSkill._0024DDA();
		}
	}

	private int _0024Nu()
	{
		if (m_confInfo.FuncParams.Count > 0)
		{
			return m_confInfo.FuncParams.get_Item(0);
		}
		return 0;
	}

	private int _0024ou()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Ou()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024pu()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
