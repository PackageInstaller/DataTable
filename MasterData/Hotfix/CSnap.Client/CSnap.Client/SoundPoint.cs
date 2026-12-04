using UnityEngine;

namespace CSnap.Client;

public class SoundPoint : MonoBehaviour
{
	[Header("启动音效")]
	public string playAudioName;

	[Header("结束音效")]
	public string stopAudioName;

	[Header("常驻不自动打断和销毁")]
	public bool staticPoint;
}
