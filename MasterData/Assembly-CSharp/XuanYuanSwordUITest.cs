using BlackJack.ProjectU.UI;
using UnityEngine;

public class XuanYuanSwordUITest : MonoBehaviour
{
	public XuanYuanSwordTowerUITask m_task;

	public int m_totalTowers = 10;

	public int m_currTower = 1;

	public float m_testNormalPos;

	public float m_testScrollSpeed = 5f;

	public bool m_isTestScrolling;

	private GUIStyle m_buttonStyle;

	private GUIStyle m_textFieldStyle;

	private void Start()
	{
	}

	private void Update()
	{
		if (m_isTestScrolling)
		{
			_ = m_task;
		}
	}

	private void OnGUI()
	{
		if (m_buttonStyle == null)
		{
			m_buttonStyle = new GUIStyle(GUI.skin.button);
			m_buttonStyle.fontSize = 40;
			m_buttonStyle.padding = new RectOffset();
			m_textFieldStyle = new GUIStyle(GUI.skin.textField);
			m_textFieldStyle.fontSize = 40;
			m_textFieldStyle.alignment = TextAnchor.MiddleLeft;
		}
		GUILayout.BeginArea(new Rect(300f, 350f, 200f, 500f));
		if (GUILayout.Button("打开轩辕塔", m_buttonStyle, GUILayout.Width(200f), GUILayout.Height(80f)))
		{
			XuanYuanSwordTowerEvents.CheckTeamAndOpenTower(1, null, (bool flag) =>
			{
				Debug.Log("!!!!事件!! ", flag);
			});
		}
		GUILayout.EndArea();
	}
}
