using UnityEngine;

namespace BlackJack.ProjectU.WindowsExt;

public class WindowResizerComponent : MonoBehaviour
{
	[Header("窗口设计比例(宽/高):")]
	[SerializeField]
	private float m_designRatio = 1.7777778f;

	[Header("允许窗口真正最大化的阈值(基于窗口设计比例):")]
	[SerializeField]
	private float m_threshold4RealFullScreen = 0.15f;

	private void Start()
	{
		Singleton<WindowResizer>.Instance.Init(m_designRatio, m_threshold4RealFullScreen);
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Escape) && Screen.fullScreen)
		{
			Screen.fullScreen = false;
		}
	}
}
