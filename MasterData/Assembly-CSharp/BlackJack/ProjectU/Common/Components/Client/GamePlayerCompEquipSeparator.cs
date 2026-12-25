using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompEquipSeparator : GamePlayerCompEquipSeparatorBase, IGamePlayerCompEquipSeparator, IGamePlayerCompEquipSeparatorBase, IGamePlayerComp, IGamePlayerEquipSeparatorBase, IGamePlayerEquipSeparator
{
	private IEquipSeparatorDataContainer _0024jDb;

	private IGamePlayerCompCharacter _0024JDb;

	public GamePlayerCompEquipSeparator(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024jDb = _0024NrB()._0024lRd() as IEquipSeparatorDataContainer;
		_0024JDb = _0024NrB()._0024aQD<IGamePlayerCompCharacter>("Character");
		return true;
	}

	public bool _0024HWd(EquipSeparatorType p1)
	{
		return _0024zSB(p1) != null;
	}

	public void _0024iWd(EquipSeparatorType p1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			EquipSeparatorEntityInfo p2 = new EquipSeparatorEntityInfo(p1);
			_0024ySB(p2)?._0024PsD();
		}
		else
		{
			equipSeparatorEntity._0024rsD();
		}
	}

	public void _0024IWd(EquipSeparatorType p1)
	{
		_0024zSB(p1)._0024PsD();
	}

	public void _0024jWd(EquipSeparatorType p1, int p2, bool p3)
	{
		_0024zSB(p1)._0024QsD(p2, p3);
	}

	public void _0024JWd(EquipSeparatorType p1, int p2, int p3, bool p4, bool p5)
	{
		_0024zSB(p1)._0024TsD(p2, p3, p4, p5);
	}

	public void _0024kWd(EquipSeparatorType p1, int p2, int p3, long p4, bool p5, out List<int> p6)
	{
		_0024zSB(p1)._0024wsD(p2, p3, p4, p5, out p6);
	}

	public void _0024KWd(EquipSeparatorType p1, int p2, long p3, int p4, bool p5, out List<int> p6)
	{
		_0024zSB(p1)._0024xsD(p2, p3, p4, p5, out p6);
	}

	public void _0024lWd(EquipSeparatorType p1, int p2, int p3, int p4, bool p5)
	{
		_0024zSB(p1)._0024ysD(p2, p3, p4, p5);
	}

	public void _0024LWd(EquipSeparatorType p1, int p2, int p3)
	{
		_0024zSB(p1)._0024zsD(p2, p3);
	}

	public void _0024mWd(EquipSeparatorType p1, int p2, int p3, out List<int> p4)
	{
		_0024zSB(p1)._0024aSD(p2, p3, out p4);
	}

	public void _0024MWd(EquipSeparatorType p1, int p2, int p3, out List<int> p4)
	{
		_0024zSB(p1)._0024BSD(p2, p3, out p4);
	}

	public void _0024nWd(EquipSeparatorType p1, int p2, bool p3, int p4, int p5, out int p6)
	{
		_0024zSB(p1)._0024CSD(p2, p3, p4, p5, out p6);
	}

	public IEnumerable<IStaticActor> _0024NWd(EquipSeparatorType p1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		foreach (int item in equipSeparatorEntity._0024gSD())
		{
			IStaticActor staticActor = null;
			if (equipSeparatorEntity._0024hSD(item))
			{
				staticActor = equipSeparatorEntity._0024DSD(item);
			}
			if (staticActor == null)
			{
				staticActor = m_compCharacterBase._0024snD(item);
			}
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public IEnumerable<IStaticActor> _0024oWd(EquipSeparatorType p1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			return new List<IStaticActor>();
		}
		return equipSeparatorEntity._0024jSD();
	}

	public int _0024OWd(EquipSeparatorType p1, long p2)
	{
		return _0024zSB(p1)?._0024eSD(p2) ?? 0;
	}

	public int _0024pWd(EquipSeparatorType p1, long p2)
	{
		return _0024zSB(p1)?._0024ESD(p2) ?? 0;
	}

	public int _0024PWd(EquipSeparatorType p1, int p2, int p3)
	{
		return _0024zSB(p1)?._0024fSD(p2, p3) ?? 0;
	}

	public int _0024qWd(EquipSeparatorType p1, int p2, out int p3)
	{
		p3 = 0;
		return _0024zSB(p1)?._0024FSD(p2, out p3) ?? 0;
	}

	public bool _0024QWd(EquipSeparatorType p1)
	{
		return _0024zSB(p1)?._0024GSD() ?? false;
	}

	public IEnumerable<int> _0024rWd(EquipSeparatorType p1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			return new List<int>();
		}
		return equipSeparatorEntity._0024HSD();
	}

	public SoulPlanInfo _0024RWd(EquipSeparatorType p1, int p2)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			return null;
		}
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = equipSeparatorEntity._0024RsD(p2);
		if (equipSeparatorCharacterInfo == null)
		{
			return null;
		}
		foreach (SoulPlanInfo item in m_compSoulPlanBase._0024tbe())
		{
			if (item.m_soulInstanceIds.Equal(equipSeparatorCharacterInfo.SoulInstanceIds, p3: true))
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024sWd(EquipSeparatorType p1, int p2, out int p3, out int p4, out int p5)
	{
		p3 = 0;
		p4 = 0;
		p5 = 0;
		return _0024zSB(p1)?._0024ISD(p2, out p3, out p4, out p5) ?? false;
	}

	public bool _0024SWd(EquipSeparatorType p1, IStaticActor p2, int p3, bool p4, bool p5, out int p6)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			p6 = 14620;
			return false;
		}
		return equipSeparatorEntity._0024tsD(p2, p3, p4, p5, out p6);
	}

	public bool _0024tWd(EquipSeparatorType p1, int p2, int p3, List<int> p4, out int p5)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			p5 = 14620;
			return false;
		}
		return equipSeparatorEntity._0024SsD(p2, p3, p4, out p5);
	}

	public void _0024TWd(EquipSeparatorType p1, int p2, int p3, int p4)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity != null)
		{
			IStaticActor staticActor = equipSeparatorEntity._0024mSD(p2, p3, p4);
			if (staticActor != null)
			{
				_0024JDb._0024Uvd(staticActor);
			}
		}
	}
}
