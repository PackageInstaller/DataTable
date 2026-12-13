using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class PlayerInfoHeadSuitUIUtility
{
	public static bool TryGetSuitByHeadPortrait(int _1, bool _1, out ConfigDataHeadFrameNameplateSuitInfo _1)
	{
		_1 = null;
		if (_1 == 0)
		{
			return false;
		}
		return TryFindSuitConfig((ConfigDataHeadFrameNameplateSuitInfo configDataHeadFrameNameplateSuitInfo) => (!_1) ? (configDataHeadFrameNameplateSuitInfo.CharId == _1) : (configDataHeadFrameNameplateSuitInfo.CustomCharId == _1), out _1);
	}

	public static bool TryGetSuitByHeadFrame(int _1, out ConfigDataHeadFrameNameplateSuitInfo _1)
	{
		_1 = null;
		if (_1 == 0)
		{
			return false;
		}
		return TryFindSuitConfig((ConfigDataHeadFrameNameplateSuitInfo configDataHeadFrameNameplateSuitInfo) => configDataHeadFrameNameplateSuitInfo.HeadFrameId == _1, out _1);
	}

	public static bool TryGetSuitByNameplate(int _1, out ConfigDataHeadFrameNameplateSuitInfo _1)
	{
		_1 = null;
		if (_1 == 0)
		{
			return false;
		}
		return TryFindSuitConfig((ConfigDataHeadFrameNameplateSuitInfo configDataHeadFrameNameplateSuitInfo) => configDataHeadFrameNameplateSuitInfo.NameplateId == _1, out _1);
	}

	public static bool TryGetSuitHeadPortraitId(ConfigDataHeadFrameNameplateSuitInfo _1, out int _1, out bool _1)
	{
		_1 = 0;
		_1 = false;
		if (_1 == null || (_1.CharId == 0 && _1.CustomCharId == 0) || (_1.CharId != 0 && _1.CustomCharId != 0))
		{
			return false;
		}
		if (_1.CustomCharId != 0)
		{
			_1 = _1.CustomCharId;
			_1 = true;
			return true;
		}
		_1 = _1.CharId;
		return true;
	}

	public static bool IsSuitConfigValid(ConfigDataHeadFrameNameplateSuitInfo _1)
	{
		if (_1 != null && (_1.CharId != 0 || _1.CustomCharId != 0) && (_1.CharId == 0 || _1.CustomCharId == 0))
		{
			if (_1.HeadFrameId == 0)
			{
				return _1.NameplateId != 0;
			}
			return true;
		}
		return false;
	}

	public static bool IsHeadPortraitAvailable(int _1, bool _1, ProjectUPlayerContext _1)
	{
		int _2;
		return IsHeadPortraitAvailable(_1, _1, _1, out _2);
	}

	public static bool IsHeadPortraitAvailable(int _1, bool _1, ProjectUPlayerContext _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1.GamePlayer == null || _1 == 0)
		{
			return false;
		}
		if (_1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1) != null)
			{
				return _1.GamePlayer._0024eED().Contains(_1);
			}
			return false;
		}
		return _1.GamePlayer._0024ahD(_1) != null;
	}

	public static bool IsHeadFrameAvailable(int _1, ProjectUPlayerContext _1)
	{
		int _2;
		return IsHeadFrameAvailable(_1, _1, out _2);
	}

	public static bool IsHeadFrameAvailable(int _1, ProjectUPlayerContext _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1.GamePlayer == null || _1 == 0)
		{
			return false;
		}
		if (_1.GamePlayer._0024DED().Contains(_1))
		{
			return true;
		}
		_1 = -13;
		return false;
	}

	public static bool IsNameplateAvailable(int _1, ProjectUPlayerContext _1)
	{
		int _2;
		return IsNameplateAvailable(_1, _1, out _2);
	}

	public static bool IsNameplateAvailable(int _1, ProjectUPlayerContext _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1.GamePlayer == null || _1 == 0)
		{
			return false;
		}
		if (_1.GamePlayer._0024OSD().EquipTitleId != _1)
		{
			return _1.GamePlayer._0024ICD(_1, out _1);
		}
		return true;
	}

	public static string GetHeadPortraitName(int _1)
	{
		if (_1 == 0)
		{
			return string.Empty;
		}
		ConfigDataCustomizedHeadInfo configDataCustomizedHeadInfo = ConfigDataLoader.Instance.GetConfigDataCustomizedHeadInfo(_1);
		if (configDataCustomizedHeadInfo != null)
		{
			return configDataCustomizedHeadInfo.Name;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			return configDataCharacterInfo.Name;
		}
		return string.Empty;
	}

	public static string GetHeadFrameName(int _1)
	{
		ConfigDataHeadFrameInfo configDataHeadFrameInfo = ConfigDataLoader.Instance.GetConfigDataHeadFrameInfo(_1);
		if (configDataHeadFrameInfo != null)
		{
			return configDataHeadFrameInfo.Name;
		}
		return string.Empty;
	}

	public static string GetNameplateName(int _1)
	{
		ConfigDataNameplateInfo configDataNameplateInfo = ConfigDataLoader.Instance.GetConfigDataNameplateInfo(_1);
		if (configDataNameplateInfo != null)
		{
			return configDataNameplateInfo.Name;
		}
		return string.Empty;
	}

	public static void ShowUnavailableTip(int _1, StringTableId _1)
	{
		if (_1 != 0 && _1 != 3002)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_PlayerInfoHeadSuitNotOwnedTip.GetString(), _1.GetString()));
		}
	}

	private static bool TryFindSuitConfig(Func<ConfigDataHeadFrameNameplateSuitInfo, bool> _1, out ConfigDataHeadFrameNameplateSuitInfo _1)
	{
		_1 = null;
		Dictionary<int, ConfigDataHeadFrameNameplateSuitInfo> allConfigDataHeadFrameNameplateSuitInfo = ConfigDataLoader.Instance.GetAllConfigDataHeadFrameNameplateSuitInfo();
		if (_1 == null || allConfigDataHeadFrameNameplateSuitInfo == null)
		{
			return false;
		}
		foreach (KeyValuePair<int, ConfigDataHeadFrameNameplateSuitInfo> item in allConfigDataHeadFrameNameplateSuitInfo)
		{
			if (IsSuitConfigValid(item.Value) && _1(item.Value))
			{
				_1 = item.Value;
				return true;
			}
		}
		return false;
	}
}
