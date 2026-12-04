using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public static class AudioExtend
{
	public static float GetTotalTime(this AudioPlayback playback, bool onlyPeriod)
	{
		if (onlyPeriod)
		{
			return ManagerCenter.Audio.GetAudioPeriodSec(playback.cueSheet, playback.cueName);
		}
		return ((int)ManagerCenter.Audio.GetAudioLength(playback.cueSheet, playback.cueName)).MillisecToSec();
	}
}
