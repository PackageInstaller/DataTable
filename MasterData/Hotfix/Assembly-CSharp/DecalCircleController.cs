using UnityEngine;

public class DecalCircleController : MonoBehaviour
{
	private float CGDKDPOCBIE;

	private static int IOFPNNHLBPD = Shader.PropertyToID("_CircleIn");

	private static int AJCAGCOKEFE = Shader.PropertyToID("_CircleOut");

	private Material BGIMEOIEOCB;

	public float CAKBEDDDAKG
	{
		set
		{
			if (value != CGDKDPOCBIE)
			{
				CGDKDPOCBIE = value;
				Vector3 localScale = transform.localScale;
				localScale.x = CGDKDPOCBIE * 2f + 0.5f;
				localScale.z = CGDKDPOCBIE * 2f + 0.5f;
				transform.localScale = localScale;
				BGIMEOIEOCB.SetFloat(IOFPNNHLBPD, CGDKDPOCBIE - 0.005f);
				BGIMEOIEOCB.SetFloat(AJCAGCOKEFE, CGDKDPOCBIE + 0.005f);
			}
		}
	}

	private void Awake()
	{
		BGIMEOIEOCB = GetComponent<MeshRenderer>().material;
	}

	public DecalCircleController()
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

	public void KENDHBLOKBB(float KKLLNAOJDIL)
	{
		CAKBEDDDAKG = KKLLNAOJDIL;
	}
}
