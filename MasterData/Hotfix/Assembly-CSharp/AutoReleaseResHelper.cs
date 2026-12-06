using CommonFrameWork;
using UnityEngine;

public class AutoReleaseResHelper : MonoBehaviour
{
	public GameObject instance;

	public GameObject asset;

	private void OnDestroy()
	{
		if (asset != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(asset);
			Object.Destroy(instance);
		}
		else
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(instance);
		}
	}

	public void IEKIGKAANPC()
	{
		if (!Application.isPlaying)
		{
			Object.DestroyImmediate(instance);
		}
	}

	public AutoReleaseResHelper()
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
