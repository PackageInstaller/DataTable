using System;
using GameLogic.Data;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public struct CommonRotateActivityData
{
	public GameData_RotationDungeon csvData;

	public ProtoData_RotationActivity_ScoreInfo scoreInfo;

	public DateTime startTime;

	public int state;

	public int grade;
}
