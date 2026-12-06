using UnityEngine;

namespace Utage;

public class AdvCommandSendMessageByName : AdvCommand
{
	public bool IsWait { get; set; }

	public AdvEngine Engine { get; private set; }

	public AdvCommandSendMessageByName(StringGridRow row)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (23 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public override void DoCommand(AdvEngine engine)
	{
		Engine = engine;
		string text = ParseCell<string>(AdvColumnName.Arg1);
		string mNIMGEJOJEM = ParseCell<string>(AdvColumnName.Arg2);
		GameObject gameObject = GameObject.Find(text);
		if (gameObject == null)
		{
			Debug.LogError(text + " is not found in current scene");
		}
		else
		{
			LHNGKALMHLN.KCKMMCFDMMA(gameObject, mNIMGEJOJEM, this);
		}
	}

	public override bool Wait(AdvEngine engine)
	{
		return IsWait;
	}
}
