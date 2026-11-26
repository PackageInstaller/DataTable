using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

public class MusicGameTrackTest : MonoBehaviour
{
	public void StartTest()
	{
		AzurWorld.MusicGameMgr.StartMusicGame("Jenga_BPM102", "Play_Music_GamePlay_JengaChallenge");
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Minus))
		{
			StartTest();
		}
	}
}
