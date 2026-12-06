using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace Battle.BattleDebug;

public class LevelTriggerGM : MonoBehaviour
{
	private GUIStyle OKHIKKCBIAG;

	private AFOHHCJFKHG CECDJDBBEML;

	private float LKJDNFGPCDC;

	private void Update()
	{
		if (Time.time >= LKJDNFGPCDC)
		{
			int gCGCLDPOLFI = Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG;
			CECDJDBBEML = LNPADGHKLEF.NBLLEIFPDGP(gCGCLDPOLFI);
			LKJDNFGPCDC = Time.time + 1f;
		}
	}

	private void OnGUI()
	{
		if (OKHIKKCBIAG == null)
		{
			OKHIKKCBIAG = new GUIStyle(GUI.skin.label)
			{
				fontSize = 20,
				fontStyle = FontStyle.Bold,
				alignment = TextAnchor.UpperCenter,
				normal = 
				{
					textColor = new Color(1f, 1f, 1f, 0.5f)
				}
			};
		}
		GUILayout.BeginArea(new Rect(0f, 0f, Screen.width, Screen.height));
		AFOHHCJFKHG cECDJDBBEML = CECDJDBBEML;
		if (cECDJDBBEML == null)
		{
			GUILayout.EndArea();
			return;
		}
		int num = Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG;
		GUILayout.Label(string.Format("{0} 触发器: {1}", (num == 0) ? "主战场" : $"副战场{num}", cECDJDBBEML.OAKHMPLIKOA.Count), OKHIKKCBIAG);
		foreach (KeyValuePair<int, (int, string)> item in cECDJDBBEML.OAKHMPLIKOA)
		{
			GUILayout.Label($"{item.Key}#{item.Value.Item2}  [{item.Value.Item1}]", OKHIKKCBIAG);
		}
		GUILayout.Space(20f);
		GUILayout.Label($"计数器 : {cECDJDBBEML.LFGLHDPCCCP.Count}", OKHIKKCBIAG);
		foreach (KeyValuePair<int, int> item2 in cECDJDBBEML.LFGLHDPCCCP)
		{
			GUILayout.Label($"ID={item2.Key}  [{item2.Value}]", OKHIKKCBIAG);
		}
		GUILayout.EndArea();
	}

	public LevelTriggerGM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
