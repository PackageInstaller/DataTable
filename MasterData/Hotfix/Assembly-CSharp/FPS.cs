using UnityEngine;

public class FPS : DevInfo
{
	public static FPS Instance;

	private float accum;

	private int frames;

	private void Awake()
	{
		Instance = this;
	}

	public void Show(bool show)
	{
		infoLabel.enabled = show;
		enabled = show;
	}

	protected override void RefreshInfo()
	{
		accum += Time.timeScale / Time.deltaTime;
		frames++;
	}

	protected override void ShowInfo()
	{
		infoLabel.text = "FPS: " + (accum / (float)frames).ToString("f2");
		accum = 0f;
		frames = 0;
	}
}
