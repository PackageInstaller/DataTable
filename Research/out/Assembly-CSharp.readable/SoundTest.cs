using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Utility;
using UnityEngine;

public class SoundTest : MonoBehaviour
{
	public void PlayBGM(string p1)
	{
		AudioPlayUtility.PlayBackGroundMusic(p1);
	}

	public void StopBGM()
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.BGMusic);
	}

	public void PlaySound(string p1)
	{
		AudioPlayUtility.PlaySoundIndependently(p1);
	}

	public void PlaySpeech(string p1)
	{
		AudioPlayUtility.PlaySpeechSound(p1);
	}

	public void StopSpeech(string p1)
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
	}

	public void MuteSound(bool p1, bool p2, bool p3, bool p4)
	{
		AudioPlayUtility.SetMuteState(p1, p2, p3, p4);
	}
}
