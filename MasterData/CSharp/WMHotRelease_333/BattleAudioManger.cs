public class BattleAudioManger
{
	private string _bgmPath = "battle_bgm_01";

	public BattleAudioManger(string bgmName)
	{
		if (bgmName != "0")
		{
			_bgmPath = bgmName;
		}
	}

	public void PlayBGM()
	{
		GameAudioManger.Inst.PlayBGM(_bgmPath);
	}

	public void StopBGM()
	{
		GameAudioManger.Inst.StopBGM();
	}

	public void OnDestroy()
	{
	}
}
