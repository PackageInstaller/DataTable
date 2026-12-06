using System;
using UnityEngine;

public class OAPLJDDPONB : MCKDKOLAOEB.ANINKHPPHEN
{
	public OAPLJDDPONB(MCKDKOLAOEB NAKDHOEPBKA)
		: base(NAKDHOEPBKA)
	{
	}

	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override void LJBAPOOLLCD()
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(IBBCCIFKNNG("Time") + " " + IBBCCIFKNNG("Information"), GUILayout.Height(20f));
		GUILayout.EndHorizontal();
		GUILayout.BeginVertical("Box", GUILayout.Height(275f));
		GUILayout.Label(IBBCCIFKNNG("Current Time") + ": " + DateTime.Now.ToString("yyyy/MM/dd hh:mm:ss"));
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Elapse Time"), (int)Time.realtimeSinceStartup));
		GUILayout.Label(string.Format("{0}: {1}", IBBCCIFKNNG("Time Scale"), Time.timeScale));
		GUILayout.EndVertical();
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("0.1 " + IBBCCIFKNNG("Multiple"), GUILayout.Height(20f)))
		{
			Time.timeScale = 0.1f;
		}
		if (GUILayout.Button("0.2 " + IBBCCIFKNNG("Multiple"), GUILayout.Height(20f)))
		{
			Time.timeScale = 0.2f;
		}
		if (GUILayout.Button("0.5 " + IBBCCIFKNNG("Multiple"), GUILayout.Height(20f)))
		{
			Time.timeScale = 0.5f;
		}
		if (GUILayout.Button("1 " + IBBCCIFKNNG("Multiple"), GUILayout.Height(20f)))
		{
			Time.timeScale = 1f;
		}
		if (GUILayout.Button("2 " + IBBCCIFKNNG("Multiple"), GUILayout.Height(20f)))
		{
			Time.timeScale = 2f;
		}
		if (GUILayout.Button("5 " + IBBCCIFKNNG("Multiple"), GUILayout.Height(20f)))
		{
			Time.timeScale = 5f;
		}
		if (GUILayout.Button("10 " + IBBCCIFKNNG("Multiple"), GUILayout.Height(20f)))
		{
			Time.timeScale = 10f;
		}
		GUILayout.EndHorizontal();
	}
}
