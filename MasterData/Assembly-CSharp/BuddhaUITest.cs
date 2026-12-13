using System.Text.RegularExpressions;
using BlackJack.ProjectU.UI;
using UnityEngine;

public class BuddhaUITest : MonoBehaviour
{
	private int m_dailyLevelId = 1;

	private GUIStyle m_buttonStyle;

	private GUIStyle m_textFieldStyle;

	private void Start()
	{
		string[] array = new string[5] { "咒师职业英灵物攻&法攻提高5%", "使用后，战中我方英灵普攻射程+1", "免除1次死亡（第 3回合生效）", "死亡后对周围1格造成 30% 最大血量伤害", "受到物理攻击伤害减少 +80%" };
		string pattern = "([+-]\\d)|(\\d%)";
		string pattern2 = "[+-]\\d";
		string pattern3 = "\\d%";
		string pattern4 = "[+-]?\\d+%?";
		for (int i = 0; i < array.Length; i++)
		{
			Regex.Matches(array[i], pattern);
			Regex.Matches(array[i], pattern2);
			Regex.Matches(array[i], pattern3);
			Regex.Matches(array[i], pattern4);
			Debug.Log(Regex.Replace(array[i], pattern4, "<color=#D24E4DFF>$0</color>"));
		}
	}

	private void Update()
	{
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
		GUILayout.BeginArea(new Rect(300f, 200f, 200f, 200f));
		int.TryParse(GUILayout.TextField(m_dailyLevelId.ToString(), m_textFieldStyle, GUILayout.Width(200f), GUILayout.Height(80f)), out m_dailyLevelId);
		if (GUILayout.Button("打开浮屠城", m_buttonStyle, GUILayout.Width(200f), GUILayout.Height(80f)))
		{
			BuddhaUITask.StartTask(m_dailyLevelId);
		}
		GUILayout.EndArea();
	}
}
