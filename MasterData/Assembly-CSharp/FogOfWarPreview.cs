using BlackJack.ProjectU.Scene;
using UnityEngine;

public class FogOfWarPreview : MonoBehaviour
{
	public FogOfWarPass m_fogOfWarPass;

	public Camera m_mainCamera;

	public int m_width = 30;

	public int m_height = 30;

	[Space]
	[Header("迷雾展开位置，调试使用")]
	public Vector2Int m_position = new Vector2Int(7, 7);

	public int m_step = 3;

	private SceneFogOfWarHandler m_sceneFogOfWarHandler;

	private BJCustomRender m_bjCustomRender;
}
