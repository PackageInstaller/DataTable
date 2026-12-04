using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class WindowAudio : MonoBehaviour
{
	[Header("音效Id")]
	[SerializeField]
	private int AudioId;

	private void OnEnable()
	{
		ManagerCenter.Audio.PlayAudioById(AudioId);
	}
}
