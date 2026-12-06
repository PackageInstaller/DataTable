using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.Model;

public class CustomKeyModel : IDataModel
{
	private Rect _border = Rect.zero;

	private int _handMode;

	private Vector2[] _config;

	public int Current { get; set; }

	public bool Overlap { get; set; }

	public Rect Border => _border;

	public int Hand => _handMode;

	public Vector2[] Config => _config;

	public void SetMode(HandMode mode)
	{
		_handMode = (int)mode;
	}

	public void SaveConfig()
	{
		if (_config == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < _config.Length; i++)
		{
			_ = ref _config[i];
			stringBuilder.Append(_config[i].x);
			stringBuilder.Append(';');
			stringBuilder.Append(_config[i].y);
			if (i < _config.Length - 1)
			{
				stringBuilder.Append(';');
			}
		}
		CSV_keyPos cSV_keyPos = new CSV_keyPos();
		cSV_keyPos.model = _handMode;
		cSV_keyPos.config = stringBuilder.ToString();
		Singleton<PlayerDataCacheManager>.Get().Save(cSV_keyPos);
	}

	public void SetConfig(KeyPosType type, Vector2 pos)
	{
		if (type >= KeyPosType.CombatRank && (int)type < _config.Length)
		{
			_config[(int)type] = pos;
		}
	}

	public void ResetConfig()
	{
		if (_config == null)
		{
			_config = new Vector2[7];
		}
		List<CSV_keyPos> list = Singleton<PlayerDataCacheManager>.Get().Load<CSV_keyPos>();
		if (list != null && list.Count > 0)
		{
			CSV_keyPos cSV_keyPos = list.get_Item(0);
			_handMode = cSV_keyPos.model;
			string[] array = cSV_keyPos.config.Split(';');
			Vector2 vector = default;
			for (int i = 0; i < _config.Length; i++)
			{
				if (i < array.Length / 2)
				{
					float.TryParse(array[i * 2], out vector.x);
					float.TryParse(array[i * 2 + 1], out vector.y);
					_config[i] = vector;
					continue;
				}
				_config[i] = Vector2.zero;
				switch (i)
				{
				case 1:
					_config[i] = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH;
					break;
				case 5:
					_config[i] = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH2;
					break;
				case 2:
					_config[i] = GameSettingManager.RIGHTHAND_KEYPOS_OUGI;
					break;
				case 3:
					_config[i] = GameSettingManager.RIGHTHAND_KEYPOS_SKILL;
					break;
				case 4:
					_config[i] = GameSettingManager.RIGHTHAND_KEYPOS_PLAYER;
					break;
				case 6:
					_config[i] = GameSettingManager.RIGHTHAND_KEYPOS_LOCK;
					break;
				}
			}
		}
		else
		{
			ResetDefault(HandMode.Right);
		}
	}

	public void ResetDefault(HandMode mode)
	{
		if (mode == HandMode.Left)
		{
			_handMode = 0;
			Vector2 rIGHTHAND_KEYPOS_SWITCH = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH;
			rIGHTHAND_KEYPOS_SWITCH.x *= -1f;
			_config[1] = rIGHTHAND_KEYPOS_SWITCH;
			rIGHTHAND_KEYPOS_SWITCH = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH2;
			rIGHTHAND_KEYPOS_SWITCH.x *= -1f;
			_config[5] = rIGHTHAND_KEYPOS_SWITCH;
			rIGHTHAND_KEYPOS_SWITCH = GameSettingManager.RIGHTHAND_KEYPOS_OUGI;
			rIGHTHAND_KEYPOS_SWITCH.x *= -1f;
			_config[2] = rIGHTHAND_KEYPOS_SWITCH;
			rIGHTHAND_KEYPOS_SWITCH = GameSettingManager.RIGHTHAND_KEYPOS_SKILL;
			rIGHTHAND_KEYPOS_SWITCH.x *= -1f;
			_config[3] = rIGHTHAND_KEYPOS_SWITCH;
			rIGHTHAND_KEYPOS_SWITCH = GameSettingManager.RIGHTHAND_KEYPOS_PLAYER;
			rIGHTHAND_KEYPOS_SWITCH.x *= -1f;
			_config[4] = rIGHTHAND_KEYPOS_SWITCH;
			rIGHTHAND_KEYPOS_SWITCH = GameSettingManager.RIGHTHAND_KEYPOS_LOCK;
			rIGHTHAND_KEYPOS_SWITCH.x *= -1f;
			_config[6] = rIGHTHAND_KEYPOS_SWITCH;
		}
		else
		{
			_handMode = 1;
			_config[1] = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH;
			_config[5] = GameSettingManager.RIGHTHAND_KEYPOS_SWITCH2;
			_config[2] = GameSettingManager.RIGHTHAND_KEYPOS_OUGI;
			_config[3] = GameSettingManager.RIGHTHAND_KEYPOS_SKILL;
			_config[4] = GameSettingManager.RIGHTHAND_KEYPOS_PLAYER;
			_config[6] = GameSettingManager.RIGHTHAND_KEYPOS_LOCK;
		}
	}

	public void Dispose()
	{
		_config = null;
	}

	public void Reset()
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			VecInt2 screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
			_border.width = screenSize.x;
			_border.height = (float)screenSize.y - GameSettingManager.KEYPOS_FORBID_AREA.y;
			_border.y = (0f - GameSettingManager.KEYPOS_FORBID_AREA.y) / 2f;
		}
		Current = -1;
		ResetConfig();
	}
}
