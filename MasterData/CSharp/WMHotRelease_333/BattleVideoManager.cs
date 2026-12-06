using System.Runtime.CompilerServices;

public class BattleVideoManager
{
	public static BattleVideoManager Inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.BattleVideoManager;
		}
	}

	public BattleVideoRecord Recorder { get; private set; } = new BattleVideoRecord();

	public BattleVideoPlayer Player { get; private set; } = new BattleVideoPlayer();

	public void Init(string videoPath)
	{
		if (BaseBattleScene.inst.FromVideo)
		{
			Player.InitVideoData(videoPath);
		}
		else
		{
			Recorder.InitRecord();
		}
	}

	public void PlayVideo()
	{
		BattleUI.inst.OnClickStartBattle();
	}

	public void OnBattleStart()
	{
		if (HotApp.inst.IsEditor)
		{
			if (BaseBattleScene.inst.FromVideo)
			{
				Player.OnBattleStart();
			}
			else
			{
				Recorder.OnBattleStart();
			}
		}
	}

	public void Clear()
	{
		if (HotApp.inst.IsEditor)
		{
			if (BaseBattleScene.inst.FromVideo)
			{
				Player.Clear();
			}
			else
			{
				Recorder.Clear();
			}
		}
	}
}
