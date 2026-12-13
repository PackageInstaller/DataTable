using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompItemUse : StaticActorCompBase, IStaticActorCompItemUse, ICommonActorComp, IStaticActorItemUse
{
	protected IStaticActorCompBasic m_compBasic;

	protected ICommonActorCompBasic m_commonCompBasic;

	protected IStaticActorCompStargazing m_compStargazing;

	protected ICommonActorCompStargazing m_commonCompStargazing;

	protected IStaticActorCompEquip m_compEquip;

	protected IStaticActorCompWeapon m_compWeapon;

	protected ICommonActorCompWeapon m_commonCompWeapon;

	protected IStaticActorCompInnerPower m_compInnerPower;

	public StaticActorCompItemUse(IStaticActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_compBasic = m_owner._0024rNd();
		m_commonCompBasic = m_owner._0024SGd();
		m_compInnerPower = m_owner._0024TNd();
		m_compEquip = m_owner._0024uNd();
		m_compWeapon = m_owner._0024SNd();
		m_compStargazing = m_owner._0024PNd();
		m_commonCompWeapon = m_owner._0024sGd();
		m_commonCompStargazing = m_owner._0024DfC();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		return true;
	}

	public void _0024lmd(ConfigDataShenlinjindanInfo _1)
	{
		_0024Wrb("UseShenlinjindan, itemId={0}", _1.ID);
		m_compBasic._0024Qld(_1);
		m_compInnerPower._0024Kmd(_1);
		m_compWeapon._0024JMd(_1);
		m_compEquip._0024kLd(_1);
		m_compStargazing._0024Bld(_1);
	}

	public bool _0024Lmd(ConfigDataShenlinjindanInfo _1, out int _1)
	{
		_1 = 0;
		if (m_env._0024gNd() < _1.NeedPlayerLevel)
		{
			_1 = 3024;
			return false;
		}
		if (_1.UseConditions.Count != 0)
		{
			foreach (ShenlinjindanUseCondInfo useCondition in _1.UseConditions)
			{
				switch (useCondition.CondType)
				{
				case ShenlinjindanUseCondType.ShenlinjindanUseCondType_Character:
					if (m_compBasic._0024Pld().CharId != useCondition.P1)
					{
						_1 = 3026;
						return false;
					}
					break;
				case ShenlinjindanUseCondType.ShenlinjindanUseCondType_ActorSign:
					if (m_compBasic._0024Old().ActorSign != (ActorSign)useCondition.P1)
					{
						_1 = 3028;
						return false;
					}
					break;
				}
			}
		}
		return true;
	}

	public bool _0024mmd(ConfigDataShenlinjindanInfo _1)
	{
		if (m_commonCompBasic._0024bFC() < _1.CharLevel)
		{
			return true;
		}
		bool flag = false;
		List<CharacterStargazingStepInfo> list = m_commonCompStargazing._0024DNC().ToList();
		for (int i = 0; i < Enumerable.Count(list) && i < Enumerable.Count(_1.StargazingStarLevel); i++)
		{
			if (list.get_Item(i).Level < _1.StargazingStarLevel.get_Item(i))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			return true;
		}
		bool flag2 = false;
		List<CharacterStargazingStepInfo> list2 = m_commonCompStargazing._0024ENC().ToList();
		for (int j = 0; j < Enumerable.Count(list2) && j < Enumerable.Count(_1.StargazingBigStarLevel); j++)
		{
			if (list2.get_Item(j).Level < _1.StargazingBigStarLevel.get_Item(j))
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			return true;
		}
		if (m_compInnerPower._0024VLd(InnerPowerBranch.InnerPowerBranch_Main) < _1.InnerPowerMainLevel)
		{
			return true;
		}
		if (m_commonCompWeapon._0024QiC() < _1.WeaponEnhanceLevel)
		{
			return true;
		}
		if ((from characterEquipInfo in m_compEquip._0024eLd()
			where characterEquipInfo.Section < _1.EquipEnhanceLevel
			select characterEquipInfo).Any())
		{
			return true;
		}
		return false;
	}
}
