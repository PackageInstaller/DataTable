using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Utility;
using UnityEngine;

public class SoundTest : MonoBehaviour
{
	public void PlayBGM(string _1)
	{
		AudioPlayUtility.PlayBackGroundMusic(_1);
	}

	public void StopBGM()
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.BGMusic);
	}

	public void PlaySound(string _1)
	{
		AudioPlayUtility.PlaySoundIndependently(_1);
	}

	public void PlaySpeech(string _1)
	{
		AudioPlayUtility.PlaySpeechSound(_1);
	}

	public void StopSpeech(string _1)
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
	}

	public void MuteSound(bool _1, bool _1, bool _1, bool _1)
	{
		AudioPlayUtility.SetMuteState(_1, _1, _1, _1);
	}
}
