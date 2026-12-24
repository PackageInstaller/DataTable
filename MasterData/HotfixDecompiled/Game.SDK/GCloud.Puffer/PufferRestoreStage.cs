namespace GCloud.Puffer
{
	public enum PufferRestoreStage
	{
		PIS_StartRestore,
		PIS_LoadLocalFilelist,
		PIS_CheckFilelistMd5,
		PIS_RestoreEnd
	}
}
