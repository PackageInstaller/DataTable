public class VideoDataFinsihEvent : VideoEventData
{
	public override void Excute()
	{
		BattleVideoManager.Inst.Player.SetVideoFinish();
	}
}
