using UnityEngine;

namespace GF2.Battle.Mono;

public class EffectLineRenderSpliter : MonoBehaviour
{
	public LineRenderer Render;

	public uint MaxLength;

	public void Start()
	{
		if (Render == null)
		{
			Debug.LogError("EffectLineRenderSpliter组件挂载的物体不存在LineRender");
		}
		Render.positionCount = 2;
	}

	public void Update()
	{
		if (KBEBLHEANKM.GFEKCFKIKHP(transform.position, MaxLength, KBEBLHEANKM.PLOOBDJHDLL() | KBEBLHEANKM.KAELPOHMDKC(), transform.forward, out var PFMMHOHNIAA))
		{
			float num = Vector3.Distance(transform.position, PFMMHOHNIAA.point);
			Render.SetPosition(0, Vector3.zero);
			Render.SetPosition(1, new Vector3(0f, 0f, num / (float)MaxLength));
		}
		else
		{
			Render.SetPosition(0, Vector3.zero);
			Render.SetPosition(1, new Vector3(0f, 0f, MaxLength));
		}
	}

	public EffectLineRenderSpliter()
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
