using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RedPointCharSetUpInfo
{
	[CompilerGenerated]
	private bool _0024zoA;

	[CompilerGenerated]
	private Dictionary<int, bool> _0024ZoA;

	[CompilerGenerated]
	private Dictionary<int, Dictionary<int, bool>> _0024aOA;

	public static readonly List<GameFunctionType> s_supportedRedPoint = new List<GameFunctionType>
	{
		GameFunctionType.GameFunctionType_CharacterGrowSetUp,
		GameFunctionType.GameFunctionType_CharacterCompose,
		GameFunctionType.GameFunctionType_InnerPower,
		GameFunctionType.GameFunctionType_WeaponEnhance,
		GameFunctionType.GameFunctionType_SoulStarUp,
		GameFunctionType.GameFunctionType_DivineWeapon,
		GameFunctionType.GameFunctionType_EquipEnhance,
		GameFunctionType.GameFunctionType_EquipEnhantment
	};

	public bool CloseAllCharsRedPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024zoA;
		}
		[CompilerGenerated]
		set
		{
			_0024zoA = value;
		}
	}

	public Dictionary<int, bool> SpecialCharsRedPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024ZoA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZoA = value;
		}
	}

	public Dictionary<int, Dictionary<int, bool>> CharSetupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024aOA;
		}
		[CompilerGenerated]
		private set
		{
			_0024aOA = value;
		}
	}

	public RedPointCharSetUpInfo()
	{
		CloseAllCharsRedPoint = false;
		SpecialCharsRedPoint = new Dictionary<int, bool>();
		CharSetupInfo = new Dictionary<int, Dictionary<int, bool>>();
	}

	public RedPointCharSetUpInfo _0024HKb()
	{
		RedPointCharSetUpInfo redPointCharSetUpInfo = new RedPointCharSetUpInfo();
		redPointCharSetUpInfo.CloseAllCharsRedPoint = CloseAllCharsRedPoint;
		foreach (KeyValuePair<int, bool> item in SpecialCharsRedPoint)
		{
			redPointCharSetUpInfo.SpecialCharsRedPoint.set_Item(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, Dictionary<int, bool>> item2 in CharSetupInfo)
		{
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			foreach (KeyValuePair<int, bool> item3 in item2.Value)
			{
				dictionary.set_Item(item3.Key, item3.Value);
			}
			redPointCharSetUpInfo.CharSetupInfo.set_Item(item2.Key, dictionary);
		}
		return redPointCharSetUpInfo;
	}
}
