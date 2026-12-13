using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompEquipSeparator : GamePlayerCompEquipSeparatorBase, IGamePlayerCompEquipSeparator, IGamePlayerCompEquipSeparatorBase, IGamePlayerComp, IGamePlayerEquipSeparatorBase, IGamePlayerEquipSeparator
{
	private IEquipSeparatorDataContainer _0024Ldb;

	private IGamePlayerCompCharacter _0024mdb;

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
		_0024Ldb = _0024fQB()._0024jQd() as IEquipSeparatorDataContainer;
		_0024mdb = _0024fQB()._0024ypD<IGamePlayerCompCharacter>("Character");
		return true;
	}

	public bool _0024FVd(EquipSeparatorType _1)
	{
		return _0024QsB(_1) != null;
	}

	public void _0024gVd(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			EquipSeparatorEntityInfo equipSeparatorEntityInfo = new EquipSeparatorEntityInfo(_1);
			_0024PsB(equipSeparatorEntityInfo)?._0024NrD();
		}
		else
		{
			equipSeparatorEntity._0024prD();
		}
	}

	public void _0024GVd(EquipSeparatorType _1)
	{
		_0024QsB(_1)._0024NrD();
	}

	public void _0024hVd(EquipSeparatorType _1, int _1, bool _1)
	{
		_0024QsB(_1)._0024OrD(_1, _1);
	}

	public void _0024HVd(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1)
	{
		_0024QsB(_1)._0024RrD(_1, _1, _1, _1);
	}

	public void _0024iVd(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out List<int> _1)
	{
		_0024QsB(_1)._0024urD(_1, _1, _1, _1, out _1);
	}

	public void _0024IVd(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out List<int> _1)
	{
		_0024QsB(_1)._0024vrD(_1, _1, _1, _1, out _1);
	}

	public void _0024jVd(EquipSeparatorType _1, int _1, int _1, int _1, bool _1)
	{
		_0024QsB(_1)._0024wrD(_1, _1, _1, _1);
	}

	public void _0024JVd(EquipSeparatorType _1, int _1, int _1)
	{
		_0024QsB(_1)._0024xrD(_1, _1);
	}

	public void _0024kVd(EquipSeparatorType _1, int _1, int _1, out List<int> _1)
	{
		_0024QsB(_1)._0024yrD(_1, _1, out _1);
	}

	public void _0024KVd(EquipSeparatorType _1, int _1, int _1, out List<int> _1)
	{
		_0024QsB(_1)._0024ZrD(_1, _1, out _1);
	}

	public void _0024lVd(EquipSeparatorType _1, int _1, bool _1, int _1, int _1, out int _1)
	{
		_0024QsB(_1)._0024ARD(_1, _1, _1, _1, out _1);
	}

	public IEnumerable<IStaticActor> _0024LVd(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		foreach (int item in equipSeparatorEntity._0024eRD())
		{
			IStaticActor staticActor = null;
			if (equipSeparatorEntity._0024fRD(item))
			{
				staticActor = equipSeparatorEntity._0024BRD(item);
			}
			if (staticActor == null)
			{
				staticActor = m_compCharacterBase._0024qmD(item);
			}
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public IEnumerable<IStaticActor> _0024mVd(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			return new List<IStaticActor>();
		}
		return equipSeparatorEntity._0024hRD();
	}

	public int _0024MVd(EquipSeparatorType _1, long _1)
	{
		return _0024QsB(_1)?._0024cRD(_1) ?? 0;
	}

	public int _0024nVd(EquipSeparatorType _1, long _1)
	{
		return _0024QsB(_1)?._0024CRD(_1) ?? 0;
	}

	public int _0024NVd(EquipSeparatorType _1, int _1, int _1)
	{
		return _0024QsB(_1)?._0024dRD(_1, _1) ?? 0;
	}

	public int _0024oVd(EquipSeparatorType _1, int _1, out int _1)
	{
		_1 = 0;
		return _0024QsB(_1)?._0024DRD(_1, out _1) ?? 0;
	}

	public bool _0024OVd(EquipSeparatorType _1)
	{
		return _0024QsB(_1)?._0024ERD() ?? false;
	}

	public IEnumerable<int> _0024pVd(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			return new List<int>();
		}
		return equipSeparatorEntity._0024FRD();
	}

	public SoulPlanInfo _0024PVd(EquipSeparatorType _1, int _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			return null;
		}
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = equipSeparatorEntity._0024PrD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return null;
		}
		foreach (SoulPlanInfo item in m_compSoulPlanBase._0024rae())
		{
			if (item.m_soulInstanceIds.Equal(equipSeparatorCharacterInfo.SoulInstanceIds, _1: true))
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024qVd(EquipSeparatorType _1, int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		return _0024QsB(_1)?._0024GRD(_1, out _1, out _1, out _1) ?? false;
	}

	public bool _0024QVd(EquipSeparatorType _1, IStaticActor _1, int _1, bool _1, bool _1, out int _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			_1 = 14620;
			return false;
		}
		return equipSeparatorEntity._0024rrD(_1, _1, _1, _1, out _1);
	}

	public bool _0024rVd(EquipSeparatorType _1, int _1, int _1, List<int> _1, out int _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			_1 = 14620;
			return false;
		}
		return equipSeparatorEntity._0024QrD(_1, _1, _1, out _1);
	}

	public void _0024RVd(EquipSeparatorType _1, int _1, int _1, int _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity != null)
		{
			IStaticActor staticActor = equipSeparatorEntity._0024kRD(_1, _1, _1);
			if (staticActor != null)
			{
				_0024mdb._0024Sud(staticActor);
			}
		}
	}
}
