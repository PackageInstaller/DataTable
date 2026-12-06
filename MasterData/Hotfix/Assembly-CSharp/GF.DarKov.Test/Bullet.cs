using UnityEngine;

namespace GF.DarKov.Test;

public class Bullet : MonoBehaviour
{
	private uint MAMHEBJEOJH;

	private float AOLAGJDAGLA;

	private ParticleSystem[] BGHEIEEEKJM;

	public Bullet()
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

	private void Update()
	{
		if (AOLAGJDAGLA > 0f)
		{
			AOLAGJDAGLA -= Time.deltaTime;
			if (AOLAGJDAGLA < 0f)
			{
				BulletManager.MLMCLCIFFBP(this);
				return;
			}
			Vector3 vector = transform.forward * MAMHEBJEOJH * Time.deltaTime;
			transform.position += vector;
		}
	}

	private void Awake()
	{
		BGHEIEEEKJM = GetComponentsInChildren<ParticleSystem>();
	}

	public void FEFCMDCNIAL(uint GMLNMKJCLGK, float IIHOOPNILOB)
	{
		MAMHEBJEOJH = GMLNMKJCLGK;
		AOLAGJDAGLA = IIHOOPNILOB;
		ParticleSystem[] bGHEIEEEKJM = BGHEIEEEKJM;
		for (int i = 0; i < bGHEIEEEKJM.Length; i++)
		{
			bGHEIEEEKJM[i].Clear();
		}
	}
}
