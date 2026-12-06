using System;

namespace HttpProto;

[Serializable]
public class ProtoData_ActivityInfoData
{
	public int[] newUserTask;

	public ProtoData_ActivityInfoDataMainLineTask[] mainLineTasks;

	public ProtoData_Activity_DungeonMultip[] dungeonMultipInfos;

	public ProtoData_Activity_SignInfo[] signInfos;

	public ProtoData_Activity_CollectionInfo[] collectionInfos;

	public ProtoData_Activity_TaskScore[] taskScoreList;
}
