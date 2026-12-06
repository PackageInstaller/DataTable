using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class GuideHelper : MonoBehaviour
{
	[SerializeField]
	private int _id;

	public int IHCHOJFOAAJ
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
			Singleton<MessageSystemEx>.Instance.SendMessage(301027u, gameObject, _id);
		}
	}

	public GuideHelper()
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
