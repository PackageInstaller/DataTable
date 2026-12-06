using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.Model;

public class RotateActivityModel : IDataModel
{
	private int _mode;

	private GameData_Rotation _rotateDataMode0;

	private GameData_Rotation _rotateDataMode1;

	public int Mode => _mode;

	public GameData_Rotation RotateDataMode0 => _rotateDataMode0;

	public GameData_Rotation RotateDataMode1 => _rotateDataMode1;

	public void Reset()
	{
	}

	public void Dispose()
	{
	}

	public void SwitchMode(int mode)
	{
		_mode = mode;
	}

	public void InitData()
	{
		List<GameData_Rotation> rotations = DataMisc.GetRotations(Singleton<RotateActivityManager>.Get().GetRotateActivityId());
		for (int i = 0; i < rotations.Count; i++)
		{
			if (rotations.get_Item(i).Sort == 1)
			{
				_rotateDataMode0 = rotations.get_Item(i);
			}
			else if (rotations.get_Item(i).Sort == 2)
			{
				_rotateDataMode1 = rotations.get_Item(i);
			}
		}
	}

	public GameData_Rotation GetCurrGameDataRotate()
	{
		if (_mode != 1)
		{
			return _rotateDataMode0;
		}
		return _rotateDataMode1;
	}

	public GameData_Rotation GetOtherGameDataRotate()
	{
		if (_mode != 1)
		{
			return _rotateDataMode1;
		}
		return _rotateDataMode0;
	}
}
