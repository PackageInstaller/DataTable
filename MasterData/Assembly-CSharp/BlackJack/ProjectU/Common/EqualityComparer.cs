using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class EqualityComparer
{
	public class DivineWeaponEnhanceGroupTypeComparer : IEqualityComparer<DivineWeaponEnhanceGroupType>
	{
		public bool Equals(DivineWeaponEnhanceGroupType _1, DivineWeaponEnhanceGroupType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(DivineWeaponEnhanceGroupType _1)
		{
			return (int)_1;
		}
	}

	public class PropertiesIdComparer : IEqualityComparer<PropertiesId>
	{
		public bool Equals(PropertiesId _1, PropertiesId _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(PropertiesId _1)
		{
			return (int)_1;
		}
	}

	public class BufFuncTypeComparer : IEqualityComparer<BufFuncType>
	{
		public bool Equals(BufFuncType _1, BufFuncType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(BufFuncType _1)
		{
			return (int)_1;
		}
	}

	public class CharacterEquipTypeComparer : IEqualityComparer<CharacterEquipType>
	{
		public bool Equals(CharacterEquipType _1, CharacterEquipType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(CharacterEquipType _1)
		{
			return (int)_1;
		}
	}

	public class MissionTypeComparer : IEqualityComparer<MissionType>
	{
		public bool Equals(MissionType _1, MissionType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(MissionType _1)
		{
			return (int)_1;
		}
	}

	public class MissionAcceptCondTypeComparer : IEqualityComparer<MissionAcceptCondType>
	{
		public bool Equals(MissionAcceptCondType _1, MissionAcceptCondType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(MissionAcceptCondType _1)
		{
			return (int)_1;
		}
	}

	public class HomeBuildingTypeComparer : IEqualityComparer<HomeBuildingType>
	{
		public bool Equals(HomeBuildingType _1, HomeBuildingType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(HomeBuildingType _1)
		{
			return (int)_1;
		}
	}

	public class BagTypeComparer : IEqualityComparer<BagType>
	{
		public bool Equals(BagType _1, BagType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(BagType _1)
		{
			return (int)_1;
		}
	}

	public class GameEventIdDefineComparer : IEqualityComparer<GameEventIdDefine>
	{
		public bool Equals(GameEventIdDefine _1, GameEventIdDefine _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(GameEventIdDefine _1)
		{
			return (int)_1;
		}
	}

	public class EventCategoryComparer : IEqualityComparer<EventCategory>
	{
		public bool Equals(EventCategory _1, EventCategory _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(EventCategory _1)
		{
			return (int)_1;
		}
	}

	public class GameFuncTypeComparer : IEqualityComparer<GameFunctionType>
	{
		public bool Equals(GameFunctionType _1, GameFunctionType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(GameFunctionType _1)
		{
			return (int)_1;
		}
	}

	public class SecretsCopyTypeComparer : IEqualityComparer<SecretsCopyType>
	{
		public bool Equals(SecretsCopyType _1, SecretsCopyType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(SecretsCopyType _1)
		{
			return (int)_1;
		}
	}

	public class BattleTypeComparer : IEqualityComparer<BattleType>
	{
		public bool Equals(BattleType _1, BattleType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(BattleType _1)
		{
			return (int)_1;
		}
	}

	public class FunTypeComparer : IEqualityComparer<GameFunctionType>
	{
		public bool Equals(GameFunctionType _1, GameFunctionType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(GameFunctionType _1)
		{
			return (int)_1;
		}
	}

	public class SouShenSelectCardPoolTypeComparer : IEqualityComparer<SouShenSelectCardPoolType>
	{
		public bool Equals(SouShenSelectCardPoolType _1, SouShenSelectCardPoolType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(SouShenSelectCardPoolType _1)
		{
			return (int)_1;
		}
	}

	public class EquipSeparatorTypeComparer : IEqualityComparer<EquipSeparatorType>
	{
		public bool Equals(EquipSeparatorType _1, EquipSeparatorType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(EquipSeparatorType _1)
		{
			return (int)_1;
		}
	}

	public class OperationalActivityTypeComparer : IEqualityComparer<OperationalActivityType>
	{
		public bool Equals(OperationalActivityType _1, OperationalActivityType _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(OperationalActivityType _1)
		{
			return (int)_1;
		}
	}

	public class ActorSignComparer : IEqualityComparer<ActorSign>
	{
		public bool Equals(ActorSign _1, ActorSign _1)
		{
			return _1 == _1;
		}

		public int GetHashCode(ActorSign _1)
		{
			return (int)_1;
		}
	}

	public static PropertiesIdComparer m_propertiesIdComparer = new PropertiesIdComparer();

	public static BufFuncTypeComparer m_bufFuncTypeComparer = new BufFuncTypeComparer();

	public static CharacterEquipTypeComparer m_characterEquipTypeComparer = new CharacterEquipTypeComparer();

	public static MissionTypeComparer m_missionTypeComparer = new MissionTypeComparer();

	public static MissionAcceptCondTypeComparer m_missionAcceptCondTypeComparer = new MissionAcceptCondTypeComparer();

	public static HomeBuildingTypeComparer m_homeBuildingTypeComparer = new HomeBuildingTypeComparer();

	public static BagTypeComparer m_bagTypeComparer = new BagTypeComparer();

	public static GameEventIdDefineComparer m_gameEventIdDefineComparer = new GameEventIdDefineComparer();

	public static EventCategoryComparer m_eventCategoryComparer = new EventCategoryComparer();

	public static GameFuncTypeComparer m_gameFuncTypeComparer = new GameFuncTypeComparer();

	public static SecretsCopyTypeComparer m_secretsCopyTypeComparer = new SecretsCopyTypeComparer();

	public static BattleTypeComparer s_battleTypeComparer = new BattleTypeComparer();

	public static FunTypeComparer s_funTypeComparer = new FunTypeComparer();

	public static DivineWeaponEnhanceGroupTypeComparer s_divineWeaponEnhanceGroupTypeComparer = new DivineWeaponEnhanceGroupTypeComparer();

	public static SouShenSelectCardPoolTypeComparer s_souShenSelectCardPoolTypeComparer = new SouShenSelectCardPoolTypeComparer();

	public static EquipSeparatorTypeComparer s_equipSeparatorTypeComparer = new EquipSeparatorTypeComparer();

	public static OperationalActivityTypeComparer s_operationalActivityTypeComparer = new OperationalActivityTypeComparer();

	public static ActorSignComparer s_actorSignComparer = new ActorSignComparer();
}
