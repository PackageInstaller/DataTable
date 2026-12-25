using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class EqualityComparerConfigData
{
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

	public static PropertiesIdComparer m_propertiesIdComparer = new PropertiesIdComparer();

	public static BufFuncTypeComparer m_bufFuncTypeComparer = new BufFuncTypeComparer();

	public static BagTypeComparer m_bagTypeComparer = new BagTypeComparer();

	public static MissionTypeComparer m_missionTypeComparer = new MissionTypeComparer();

	public static HomeBuildingTypeComparer m_homeBuildingTypeComparer = new HomeBuildingTypeComparer();

	public static SecretsCopyTypeComparer m_secretsCopyTypeComparer = new SecretsCopyTypeComparer();

	public static CharacterEquipTypeComparer m_characterEquipTypeComparer = new CharacterEquipTypeComparer();
}
