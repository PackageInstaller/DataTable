using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class EqualityComparer
{
	public class DivineWeaponEnhanceGroupTypeComparer : IEqualityComparer<DivineWeaponEnhanceGroupType>
	{
		public bool Equals(DivineWeaponEnhanceGroupType p1, DivineWeaponEnhanceGroupType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(DivineWeaponEnhanceGroupType p1)
		{
			return (int)p1;
		}
	}

	public class PropertiesIdComparer : IEqualityComparer<PropertiesId>
	{
		public bool Equals(PropertiesId p1, PropertiesId p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(PropertiesId p1)
		{
			return (int)p1;
		}
	}

	public class BufFuncTypeComparer : IEqualityComparer<BufFuncType>
	{
		public bool Equals(BufFuncType p1, BufFuncType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(BufFuncType p1)
		{
			return (int)p1;
		}
	}

	public class CharacterEquipTypeComparer : IEqualityComparer<CharacterEquipType>
	{
		public bool Equals(CharacterEquipType p1, CharacterEquipType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(CharacterEquipType p1)
		{
			return (int)p1;
		}
	}

	public class MissionTypeComparer : IEqualityComparer<MissionType>
	{
		public bool Equals(MissionType p1, MissionType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(MissionType p1)
		{
			return (int)p1;
		}
	}

	public class MissionAcceptCondTypeComparer : IEqualityComparer<MissionAcceptCondType>
	{
		public bool Equals(MissionAcceptCondType p1, MissionAcceptCondType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(MissionAcceptCondType p1)
		{
			return (int)p1;
		}
	}

	public class HomeBuildingTypeComparer : IEqualityComparer<HomeBuildingType>
	{
		public bool Equals(HomeBuildingType p1, HomeBuildingType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(HomeBuildingType p1)
		{
			return (int)p1;
		}
	}

	public class BagTypeComparer : IEqualityComparer<BagType>
	{
		public bool Equals(BagType p1, BagType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(BagType p1)
		{
			return (int)p1;
		}
	}

	public class GameEventIdDefineComparer : IEqualityComparer<GameEventIdDefine>
	{
		public bool Equals(GameEventIdDefine p1, GameEventIdDefine p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(GameEventIdDefine p1)
		{
			return (int)p1;
		}
	}

	public class EventCategoryComparer : IEqualityComparer<EventCategory>
	{
		public bool Equals(EventCategory p1, EventCategory p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(EventCategory p1)
		{
			return (int)p1;
		}
	}

	public class GameFuncTypeComparer : IEqualityComparer<GameFunctionType>
	{
		public bool Equals(GameFunctionType p1, GameFunctionType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(GameFunctionType p1)
		{
			return (int)p1;
		}
	}

	public class SecretsCopyTypeComparer : IEqualityComparer<SecretsCopyType>
	{
		public bool Equals(SecretsCopyType p1, SecretsCopyType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(SecretsCopyType p1)
		{
			return (int)p1;
		}
	}

	public class BattleTypeComparer : IEqualityComparer<BattleType>
	{
		public bool Equals(BattleType p1, BattleType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(BattleType p1)
		{
			return (int)p1;
		}
	}

	public class FunTypeComparer : IEqualityComparer<GameFunctionType>
	{
		public bool Equals(GameFunctionType p1, GameFunctionType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(GameFunctionType p1)
		{
			return (int)p1;
		}
	}

	public class SouShenSelectCardPoolTypeComparer : IEqualityComparer<SouShenSelectCardPoolType>
	{
		public bool Equals(SouShenSelectCardPoolType p1, SouShenSelectCardPoolType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(SouShenSelectCardPoolType p1)
		{
			return (int)p1;
		}
	}

	public class EquipSeparatorTypeComparer : IEqualityComparer<EquipSeparatorType>
	{
		public bool Equals(EquipSeparatorType p1, EquipSeparatorType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(EquipSeparatorType p1)
		{
			return (int)p1;
		}
	}

	public class OperationalActivityTypeComparer : IEqualityComparer<OperationalActivityType>
	{
		public bool Equals(OperationalActivityType p1, OperationalActivityType p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(OperationalActivityType p1)
		{
			return (int)p1;
		}
	}

	public class ActorSignComparer : IEqualityComparer<ActorSign>
	{
		public bool Equals(ActorSign p1, ActorSign p2)
		{
			return p1 == p2;
		}

		public int GetHashCode(ActorSign p1)
		{
			return (int)p1;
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
