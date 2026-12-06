using UnityEngine;
using UnityEngine.SceneManagement;

namespace Utage;

[AddComponentMenu("Utage/ADV/Extra/AdvLoadScene")]
public class AdvLoadScene : MonoBehaviour
{
	private void LoadScene(AdvCommandSendMessageByName command)
	{
		SceneManager.LoadScene(command.ParseCell<string>(AdvColumnName.Arg3));
	}

	public AdvLoadScene()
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
