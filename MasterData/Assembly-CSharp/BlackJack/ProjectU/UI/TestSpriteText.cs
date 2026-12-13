using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TestSpriteText : MonoBehaviour
{
	public ActiveSpriteText text;

	public string str;

	private void OnGUI()
	{
		if (!(text == null))
		{
			if (GUI.Button(new Rect(0f, 0f, 100f, 50f), "StartSpeed"))
			{
				text.PlaySpeedDefault(str);
			}
			if (GUI.Button(new Rect(0f, 50f, 100f, 50f), "StartTime"))
			{
				text.PlayTimeDefault(str);
			}
		}
	}
}
