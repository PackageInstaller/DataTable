using UnityEngine;

public class EnableTest : MonoBehaviour
{
	private void Awake()
	{
		Debug.LogError("## " + name + " Awake", gameObject);
	}

	private void OnEnable()
	{
		Debug.LogError("## " + name + " OnEnable", gameObject);
	}

	private void OnDisable()
	{
		Debug.LogError("## " + name + " OnDisable", gameObject);
	}

	private void OnDestroy()
	{
		Debug.LogError("## " + name + " OnDestroy");
	}

	public EnableTest()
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
