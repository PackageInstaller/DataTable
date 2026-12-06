using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Other/DontDestoryOnLoad")]
public class DontDestoryOnLoad : MonoBehaviour
{
	[SerializeField]
	private bool dontDestoryOnLoad;

	private void Awake()
	{
		if (dontDestoryOnLoad)
		{
			Object.DontDestroyOnLoad(gameObject);
		}
	}

	public DontDestoryOnLoad()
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
