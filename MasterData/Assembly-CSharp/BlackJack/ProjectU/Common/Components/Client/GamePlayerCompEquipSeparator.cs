using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompEquipSeparator : GamePlayerCompEquipSeparatorBase, IGamePlayerCompEquipSeparator, IGamePlayerCompEquipSeparatorBase, IGamePlayerComp, IGamePlayerEquipSeparatorBase, IGamePlayerEquipSeparator
{
	private IEquipSeparatorDataContainer _0024qbb;

	private IGamePlayerCompCharacter _0024Qbb;

	public GamePlayerCompEquipSeparator(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024qbb = _0024kPB()._0024gmd() as IEquipSeparatorDataContainer;
		_0024Qbb = _0024kPB()._0024ikD<IGamePlayerCompCharacter>("Character");
		return true;
	}

	public bool _0024Brd(EquipSeparatorType _1)
	{
		return _0024VrB(_1) != null;
	}

	public void _0024crd(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			EquipSeparatorEntityInfo equipSeparatorEntityInfo = new EquipSeparatorEntityInfo(_1);
			_0024UrB(equipSeparatorEntityInfo)?._0024XLD();
		}
		else
		{
			equipSeparatorEntity._0024zLD();
		}
	}

	public void _0024Crd(EquipSeparatorType _1)
	{
		_0024VrB(_1)._0024XLD();
	}

	public void _0024drd(EquipSeparatorType _1, int _1, bool _1)
	{
		_0024VrB(_1)._0024YLD(_1, _1);
	}

	public void _0024Drd(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1)
	{
		_0024VrB(_1)._0024BmD(_1, _1, _1, _1);
	}

	public void _0024erd(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out List<int> _1)
	{
		_0024VrB(_1)._0024emD(_1, _1, _1, _1, out _1);
	}

	public void _0024Erd(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out List<int> _1)
	{
		_0024VrB(_1)._0024fmD(_1, _1, _1, _1, out _1);
	}

	public void _0024frd(EquipSeparatorType _1, int _1, int _1, int _1, bool _1)
	{
		_0024VrB(_1)._0024gmD(_1, _1, _1, _1);
	}

	public void _0024Frd(EquipSeparatorType _1, int _1, int _1)
	{
		_0024VrB(_1)._0024hmD(_1, _1);
	}

	public void _0024grd(EquipSeparatorType _1, int _1, int _1, out List<int> _1)
	{
		_0024VrB(_1)._0024imD(_1, _1, out _1);
	}

	public void _0024Grd(EquipSeparatorType _1, int _1, int _1, out List<int> _1)
	{
		_0024VrB(_1)._0024JmD(_1, _1, out _1);
	}

	public void _0024hrd(EquipSeparatorType _1, int _1, bool _1, int _1, int _1, out int _1)
	{
		_0024VrB(_1)._0024KmD(_1, _1, _1, _1, out _1);
	}

	public IEnumerable<IStaticActor> _0024Hrd(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		foreach (int item in equipSeparatorEntity._0024omD())
		{
			IStaticActor staticActor = null;
			if (equipSeparatorEntity._0024pmD(item))
			{
				staticActor = equipSeparatorEntity._0024LmD(item);
			}
			if (staticActor == null)
			{
				staticActor = m_compCharacterBase._0024ahD(item);
			}
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public IEnumerable<IStaticActor> _0024ird(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			return new List<IStaticActor>();
		}
		return equipSeparatorEntity._0024rmD();
	}

	public int _0024Ird(EquipSeparatorType _1, long _1)
	{
		return _0024VrB(_1)?._0024mmD(_1) ?? 0;
	}

	public int _0024jrd(EquipSeparatorType _1, long _1)
	{
		return _0024VrB(_1)?._0024MmD(_1) ?? 0;
	}

	public int _0024Jrd(EquipSeparatorType _1, int _1, int _1)
	{
		return _0024VrB(_1)?._0024nmD(_1, _1) ?? 0;
	}

	public int _0024krd(EquipSeparatorType _1, int _1, out int _1)
	{
		_1 = 0;
		return _0024VrB(_1)?._0024NmD(_1, out _1) ?? 0;
	}

	public bool _0024Krd(EquipSeparatorType _1)
	{
		return _0024VrB(_1)?._0024OmD() ?? false;
	}

	public IEnumerable<int> _0024lrd(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			return new List<int>();
		}
		return equipSeparatorEntity._0024PmD();
	}

	public SoulPlanInfo _0024Lrd(EquipSeparatorType _1, int _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			return null;
		}
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = equipSeparatorEntity._0024ZLD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return null;
		}
		foreach (SoulPlanInfo item in m_compSoulPlanBase._0024ZUD())
		{
			if (item.m_soulInstanceIds.Equal(equipSeparatorCharacterInfo.SoulInstanceIds, _1: true))
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024mrd(EquipSeparatorType _1, int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		return _0024VrB(_1)?._0024QmD(_1, out _1, out _1, out _1) ?? false;
	}

	public bool _0024Mrd(EquipSeparatorType _1, IStaticActor _1, int _1, bool _1, bool _1, out int _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			_1 = 14620;
			return false;
		}
		return equipSeparatorEntity._0024bmD(_1, _1, _1, _1, out _1);
	}

	public bool _0024nrd(EquipSeparatorType _1, int _1, int _1, List<int> _1, out int _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			_1 = 14620;
			return false;
		}
		return equipSeparatorEntity._0024AmD(_1, _1, _1, out _1);
	}

	public void _0024Nrd(EquipSeparatorType _1, int _1, int _1, int _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity != null)
		{
			IStaticActor staticActor = equipSeparatorEntity._0024umD(_1, _1, _1);
			if (staticActor != null)
			{
				_0024Qbb._0024OPd(staticActor);
			}
		}
	}
}
