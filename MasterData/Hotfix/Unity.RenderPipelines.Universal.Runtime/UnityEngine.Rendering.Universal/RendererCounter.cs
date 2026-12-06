namespace UnityEngine.Rendering.Universal;

public class RendererCounter
{
	private int count;

	public int Count => count;

	public bool Enable
	{
		get
		{
			if (count <= 0)
			{
				return ForceOn;
			}
			return true;
		}
	}

	public bool ForceOn { get; set; }

	public bool LogOn { get; set; }

	public bool MobileMode { get; set; }

	public void Increase(Object obj)
	{
		count++;
		if (LogOn)
		{
			Debug.Log($"+1: {obj};  count:{count}");
		}
	}

	public void Decrease(Object obj)
	{
		count--;
		if (count <= 0)
		{
			count = 0;
		}
		if (LogOn)
		{
			Debug.Log($"-1: {obj};  count:{count}");
		}
	}

	public RendererCounter()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < 7)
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
