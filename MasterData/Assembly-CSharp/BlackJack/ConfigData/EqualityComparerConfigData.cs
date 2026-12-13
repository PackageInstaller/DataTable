using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class EqualityComparerConfigData
{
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

	public static PropertiesIdComparer m_propertiesIdComparer = new PropertiesIdComparer();

	public static BufFuncTypeComparer m_bufFuncTypeComparer = new BufFuncTypeComparer();

	public static BagTypeComparer m_bagTypeComparer = new BagTypeComparer();

	public static MissionTypeComparer m_missionTypeComparer = new MissionTypeComparer();

	public static HomeBuildingTypeComparer m_homeBuildingTypeComparer = new HomeBuildingTypeComparer();

	public static SecretsCopyTypeComparer m_secretsCopyTypeComparer = new SecretsCopyTypeComparer();

	public static CharacterEquipTypeComparer m_characterEquipTypeComparer = new CharacterEquipTypeComparer();
}
