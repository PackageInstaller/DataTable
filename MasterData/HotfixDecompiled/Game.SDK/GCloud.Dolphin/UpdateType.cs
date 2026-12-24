namespace GCloud.Dolphin
{
	public enum UpdateType
	{
		UpdateType_Source = 1,
		UpdateType_Program,
		UpdateType_SourceCheckAndSync,
		UpdateType_SourceCheckAndSync_Optimize_Full,
		UpdateType_SourceCheckAndSync_Optimize_Part,
		UpdateType_SourceCheckAndSync_Optimize_Full_Scatter,
		UpdateType_Only_FirstExtract_All,
		UpdateType_Only_FirstExtract_Part,
		UpdateType_Only_FirstExtract_Fix,
		UpdateType_First_ResCheckAndSourceUpdate,
		UpdateType_Only_Qts_Subpatch,
		UpdateType_Qts_Source_Check,
		UpdateType_Qts_Pre_Download,
		UpdateType_Normal
	}
}
