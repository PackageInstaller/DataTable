using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.UI;
using UnityEngine;

public class TestCommonUIStateController : MonoBehaviour
{
	public ActiveSpriteText m_text;

	public CommonUIStateController m_commonUIstate;

	public string str;

	private void OnGUI()
	{
		if (!(m_text == null))
		{
			if (GUI.Button(new Rect(0f, 0f, 100f, 50f), "StartSpeed"))
			{
				m_text.PlaySpeedDefault(str);
			}
			if (GUI.Button(new Rect(0f, 50f, 100f, 50f), "StartTime"))
			{
				m_text.PlayTimeDefault(str);
			}
			if (GUI.Button(new Rect(0f, 100f, 100f, 50f), "StartSpeed And UIState"))
			{
				m_text.PlaySpeedDefault(str);
				m_commonUIstate.ShowNextState();
			}
			if (GUI.Button(new Rect(0f, 150f, 100f, 50f), "StartTime And UIState"))
			{
				m_text.PlayTimeDefault(str);
				m_commonUIstate.ShowNextState();
			}
		}
	}
}
