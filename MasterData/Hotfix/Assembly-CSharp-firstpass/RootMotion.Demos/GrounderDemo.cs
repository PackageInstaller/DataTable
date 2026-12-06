using UnityEngine;

namespace RootMotion.Demos;

public class GrounderDemo : MonoBehaviour
{
	public GameObject[] characters;

	private void OnGUI()
	{
		if (GUILayout.Button("Biped"))
		{
			GPIJEPMACPH(0);
		}
		if (GUILayout.Button("Quadruped"))
		{
			GPIJEPMACPH(1);
		}
		if (GUILayout.Button("Mech"))
		{
			GPIJEPMACPH(2);
		}
		if (GUILayout.Button("Bot"))
		{
			GPIJEPMACPH(3);
		}
	}

	public void GPIJEPMACPH(int JFDBEBMJNEE)
	{
		for (int i = 0; i < characters.Length; i++)
		{
			characters[i].SetActive(i == JFDBEBMJNEE);
		}
	}
}
