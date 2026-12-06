using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class CharacterModel : IDataModel
{
	public static readonly int DEFAULT_FILTER_ATTACK_TYPE = 1;

	public static readonly int DEFAULT_SORT_TYPE = 2;

	public static readonly int DEFAULT_SORT_ORDER = 1;

	public static readonly bool DEFAULT_UNSORT_DISABLE_CHARACTER = true;

	private GameData_CharacterPlayer _currentBuddyData;

	private Buddy _currentBuddy;

	private CompSuitData[] _arrSuitData = new CompSuitData[GlobalConfig.SUIT_SEAT_MAX];

	public BuddyUpgradeData BuddyUpgradeDataCache = new BuddyUpgradeData();

	public int FilterAttackType = DEFAULT_FILTER_ATTACK_TYPE;

	public int SortType = DEFAULT_SORT_TYPE;

	public int SortOrder = DEFAULT_SORT_ORDER;

	public bool UnsortDisableChar = DEFAULT_UNSORT_DISABLE_CHARACTER;

	public GameData_CharacterPlayer CurrentBuddyData
	{
		get
		{
			return _currentBuddyData;
		}
		set
		{
			_currentBuddyData = value;
		}
	}

	public Buddy CurrentBuddy
	{
		get
		{
			return _currentBuddy;
		}
		set
		{
			_currentBuddy = value;
		}
	}

	public TeamAdjustCmd UsableCmd { get; set; }

	public CompSuitData[] GetSuitData()
	{
		if (_currentBuddy == null)
		{
			return _arrSuitData;
		}
		PackageSystem packageSubSystem = Singleton<PlayerManager>.Get().Master.PackageSubSystem;
		for (int i = 0; i < GlobalConfig.SUIT_SEAT_MAX; i++)
		{
			ProtoData_Item item = packageSubSystem.GetItem(_currentBuddy.EquipWear[(EnumSuitSlot)(i + 1)]);
			if (item != null)
			{
				_arrSuitData[i].Refresh(item);
			}
			else
			{
				_arrSuitData[i].Dispose();
			}
		}
		return _arrSuitData;
	}

	public void Dispose()
	{
	}

	public void Reset()
	{
	}
}
