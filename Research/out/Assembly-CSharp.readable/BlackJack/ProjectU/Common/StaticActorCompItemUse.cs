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

	public StaticActorCompItemUse(IStaticActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compBasic = m_owner._0024tOd();
		m_commonCompBasic = m_owner._0024UHd();
		m_compInnerPower = m_owner._0024VOd();
		m_compEquip = m_owner._0024wOd();
		m_compWeapon = m_owner._0024UOd();
		m_compStargazing = m_owner._0024ROd();
		m_commonCompWeapon = m_owner._0024uHd();
		m_commonCompStargazing = m_owner._0024zFC();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	public void _0024nnd(ConfigDataShenlinjindanInfo p1)
	{
		_0024esb("UseShenlinjindan, itemId={0}", p1.ID);
		m_compBasic._0024Smd(p1);
		m_compInnerPower._0024Mnd(p1);
		m_compWeapon._0024LNd(p1);
		m_compEquip._0024mMd(p1);
		m_compStargazing._0024Dmd(p1);
	}

	public bool _0024Nnd(ConfigDataShenlinjindanInfo p1, out int p2)
	{
		p2 = 0;
		if (m_env._0024iOd() < p1.NeedPlayerLevel)
		{
			p2 = 3024;
			return false;
		}
		if (p1.UseConditions.Count != 0)
		{
			foreach (ShenlinjindanUseCondInfo useCondition in p1.UseConditions)
			{
				switch (useCondition.CondType)
				{
				case ShenlinjindanUseCondType.ShenlinjindanUseCondType_Character:
					if (m_compBasic._0024Rmd().CharId != useCondition.P1)
					{
						p2 = 3026;
						return false;
					}
					break;
				case ShenlinjindanUseCondType.ShenlinjindanUseCondType_ActorSign:
					if (m_compBasic._0024Qmd().ActorSign != (ActorSign)useCondition.P1)
					{
						p2 = 3028;
						return false;
					}
					break;
				}
			}
		}
		return true;
	}

	public bool _0024ond(ConfigDataShenlinjindanInfo p1)
	{
		if (m_commonCompBasic._0024WgC() < p1.CharLevel)
		{
			return true;
		}
		bool flag = false;
		List<CharacterStargazingStepInfo> list = m_commonCompStargazing._0024cOC().ToList();
		for (int i = 0; i < Enumerable.Count(list) && i < Enumerable.Count(p1.StargazingStarLevel); i++)
		{
			if (list.get_Item(i).Level < p1.StargazingStarLevel.get_Item(i))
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
		List<CharacterStargazingStepInfo> list2 = m_commonCompStargazing._0024dOC().ToList();
		for (int j = 0; j < Enumerable.Count(list2) && j < Enumerable.Count(p1.StargazingBigStarLevel); j++)
		{
			if (list2.get_Item(j).Level < p1.StargazingBigStarLevel.get_Item(j))
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			return true;
		}
		if (m_compInnerPower._0024XMd(InnerPowerBranch.InnerPowerBranch_Main) < p1.InnerPowerMainLevel)
		{
			return true;
		}
		if (m_commonCompWeapon._0024MjC() < p1.WeaponEnhanceLevel)
		{
			return true;
		}
		if ((from characterEquipInfo in m_compEquip._0024gMd()
			where characterEquipInfo.Section < p1.EquipEnhanceLevel
			select characterEquipInfo).Any())
		{
			return true;
		}
		return false;
	}
}
