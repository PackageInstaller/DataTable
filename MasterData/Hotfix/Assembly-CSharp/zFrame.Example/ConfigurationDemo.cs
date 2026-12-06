using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using zFrame.UI;

namespace zFrame.Example;

public class ConfigurationDemo : MonoBehaviour
{
	public Joystick joystick;

	private Text EFAOABPGIJN;

	public Text text2;

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			joystick.JOLGEEEFOGF = !joystick.JOLGEEEFOGF;
			text2.text = (joystick.JOLGEEEFOGF ? "切换为动态摇杆" : "切换成静态摇杆");
		}
	}

	[CompilerGenerated]
	private void PLJLJDHIALO(Vector2 NECKPKCEBJM)
	{
		EFAOABPGIJN.text = $"Horizontal ：{NECKPKCEBJM.x} \nVertical：{NECKPKCEBJM.y}";
	}

	private void Start()
	{
		EFAOABPGIJN = GetComponent<Text>();
		joystick.OnValueChanged.AddListener((Vector2 NECKPKCEBJM) =>
		{
			EFAOABPGIJN.text = $"Horizontal ：{NECKPKCEBJM.x} \nVertical：{NECKPKCEBJM.y}";
		});
	}

	public ConfigurationDemo()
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
