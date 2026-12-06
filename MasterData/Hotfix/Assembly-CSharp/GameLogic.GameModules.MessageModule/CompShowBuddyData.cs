using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public struct CompShowBuddyData : IDynamicData
{
	public int ID;

	public int level;

	public int awake;

	private GameData_Character _character;

	private GameData_CharacterPlayer _buddy;

	public GameData_Character Character => _character;

	public GameData_CharacterPlayer Buddy => _buddy;

	public CompShowBuddyData(ProtoData_Friend_BuddyInfo info)
	{
		ID = info.id;
		level = info.lvl;
		awake = info.awaken;
		_character = Singleton<DataHub>.Get().GetData<GameData_Character>(ID);
		_buddy = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(ID);
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.SuitGroup;
	}

	public bool Valid()
	{
		if (_character != null)
		{
			return _buddy != null;
		}
		return false;
	}

	public void Dispose()
	{
		_character = null;
		_buddy = null;
		ID = 0;
		level = 0;
		awake = 0;
	}
}
