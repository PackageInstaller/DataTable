using UnityEngine;
using UnityEngine.Video;

public class VideoScaler : HotBehaviour
{
	private void Start()
	{
		Scaler();
	}

	private void Scaler()
	{
		VideoPlayer component = GetComponent<VideoPlayer>();
		if (component == null)
		{
			Debug.LogError("没有找到视频播放组件VidepPlayer, 当前预制:" + gameObject.name);
			return;
		}
		Vector2 sizeDelta = gameObject.GetComponentInParent<Canvas>().GetComponent<RectTransform>().sizeDelta;
		float num = sizeDelta.x / sizeDelta.y;
		VideoClip clip = component.clip;
		int num2 = 2048;
		int num3 = 1024;
		float num4 = num2 / num3;
		RectTransform rectTransform = (RectTransform)transform;
		if (num4 > num)
		{
			int num5 = Mathf.CeilToInt(sizeDelta.y);
			int num6 = Mathf.CeilToInt((float)num5 / (float)num3 * (float)num2);
			rectTransform.sizeDelta = new Vector2(num6, num5);
		}
		else
		{
			int num7 = Mathf.CeilToInt(sizeDelta.x);
			int num8 = Mathf.CeilToInt((float)num7 / (float)num2 * (float)num3);
			rectTransform.sizeDelta = new Vector2(num7, num8);
		}
	}

	public override void Update()
	{
		if (WMUtilPlatform.IsEditor)
		{
			Scaler();
		}
	}
}
