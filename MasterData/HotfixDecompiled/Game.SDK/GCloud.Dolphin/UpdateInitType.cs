namespace GCloud.Dolphin
{
	public enum UpdateInitType
	{
		UpdateInitType_OnlyProgram = 1,
		UpdateInitType_OnlySource,
		UpdateInitType_SourceCheckAndSync,
		UpdateInitType_SourceCheckAndSync_Optimize_Full,
		UpdateInitType_SourceCheckAndSync_Optimize_Part,
		UpdateInitType_SourceCheckAndSync_Optimize_Full_Scatter,
		UpdateInitType_Only_FirstExtract_All,
		UpdateInitType_Only_FirstExtract_Part,
		UpdateInitType_Only_FirstExtract_Fix,
		UpdateInitType_Normal
	}
}
