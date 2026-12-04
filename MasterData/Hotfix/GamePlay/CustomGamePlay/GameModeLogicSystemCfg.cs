using System.Collections.Generic;
using Entitas;

namespace CustomGamePlay;

public class GameModeLogicSystemCfg : IResetable
{
	public enum EAdditionalParamsOperationType
	{
		Invalid,
		Add,
		Replace,
		Max
	}

	public int GameModeLogicSystemID;

	public EGameModeLogicSystemType GameModeLogicSystemType;

	public int LifeTime;

	public bool useAdditionalParams;

	public EAdditionalParamsOperationType OperationType;

	public List<int> ApplyModes = new List<int>();

	public List<int> ParamA = new List<int>();

	public List<int> ParamB = new List<int>();

	public List<int> ParamC = new List<int>();

	public List<int> ParamD = new List<int>();

	public List<int> ParamE = new List<int>();

	public GameModeLogicSystemCfg(int gameModeLogicSystemID, EGameModeLogicSystemType gameModeLogicSystemType)
	{
		GameModeLogicSystemID = gameModeLogicSystemID;
		GameModeLogicSystemType = gameModeLogicSystemType;
	}

	public void Reset()
	{
		GameModeLogicSystemType = EGameModeLogicSystemType.None;
		OperationType = EAdditionalParamsOperationType.Add;
		GameModeLogicSystemID = 0;
		LifeTime = 0;
		ApplyModes.Clear();
		ParamA.Clear();
		ParamB.Clear();
		ParamC.Clear();
		ParamD.Clear();
		ParamE.Clear();
	}
}
