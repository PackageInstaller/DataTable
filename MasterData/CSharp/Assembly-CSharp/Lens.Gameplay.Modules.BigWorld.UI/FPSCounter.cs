using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class FPSCounter : MonoBehaviour
{
	public Text fpsText;

	private float showTime = 0.5f;

	private int count;

	private float deltaTime;

	private void Update()
	{
		count++;
		deltaTime += Time.deltaTime;
		if (deltaTime >= showTime)
		{
			float num = (float)count / deltaTime;
			float num2 = deltaTime * 1000f / (float)count;
			string text = $"{num2:0.0} ms ({num:0.00}帧每秒)";
			fpsText.text = text;
			count = 0;
			deltaTime = 0f;
		}
	}
}
