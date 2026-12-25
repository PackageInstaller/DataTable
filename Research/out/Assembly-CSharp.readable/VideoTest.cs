using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoTest : MonoBehaviour
{
	private void Update()
	{
		GetComponent<RawImage>().texture = GetComponent<VideoPlayer>().texture;
	}
}
