using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.Model;

public class RotateActivtyRewardModel : IDataModel
{
	private int _mode;

	private int _select;

	private CommonRotateActivityData _rotateActivityData;

	private GameData_Rotation _rotateDataMode0;

	private GameData_Rotation _rotateDataMode1;

	private List<CommonRotateReawrdData> _rotateReawrdDatas = new List<CommonRotateReawrdData>();

	public List<CommonRotateActivityData> ActivityDatas = new List<CommonRotateActivityData>();

	public int Mode => _mode;

	public int Select => _select;

	public CommonRotateActivityData RotateActivityData => _rotateActivityData;

	public List<CommonRotateReawrdData> RotateReawrdDatas => _rotateReawrdDatas;

	public void SwitchMode(int mode)
	{
		_mode = mode;
	}

	public void SwitchDungeon(int index)
	{
		_select = index;
	}

	public void InitData(GameData_Rotation rotation1, GameData_Rotation rotation2)
	{
		_rotateDataMode0 = rotation1;
		_rotateDataMode1 = rotation2;
	}

	public void SwitchDungeon(CommonRotateActivityData rotateActivityData)
	{
		_rotateActivityData = rotateActivityData;
	}

	public void UpdateRewardData()
	{
		if (_rotateActivityData.csvData == null)
		{
			return;
		}
		int iD = _rotateActivityData.csvData.ID;
		int num = ((_rotateActivityData.scoreInfo != null) ? _rotateActivityData.scoreInfo.totalScore : 0);
		_rotateReawrdDatas.Clear();
		List<GameData_RotationReward> rotationRewards = DataMisc.GetRotationRewards(iD);
		for (int i = 0; i < rotationRewards.Count; i++)
		{
			CommonRotateReawrdData item = new CommonRotateReawrdData
			{
				rotationReward = rotationRewards.get_Item(i)
			};
			if (Singleton<RotateActivityManager>.Get().CheckRotationRewardGot(rotationRewards.get_Item(i).ID))
			{
				item.state = RewardState.Got;
			}
			else if (rotationRewards.get_Item(i).Score <= num)
			{
				item.state = RewardState.CanGet;
			}
			else
			{
				item.state = RewardState.NotReach;
			}
			_rotateReawrdDatas.Add(item);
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

	public GameData_Rotation GetNormalGameDataRotate()
	{
		return _rotateDataMode0;
	}

	public GameData_Rotation GetHardGameDataRotate()
	{
		return _rotateDataMode1;
	}

	public void Reset()
	{
	}

	public void Dispose()
	{
	}
}
