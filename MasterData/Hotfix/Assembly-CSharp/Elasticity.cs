using UnityEngine;

public class Elasticity : MonoBehaviour
{
	[Header("弹力大小")]
	public float forceSize;

	public Elasticity()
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

	private void OnCollisionEnter2D(Collision2D BMALJDGNHOM)
	{
		BMALJDGNHOM.collider.gameObject.CompareTag("Player");
	}

	private void IGLGOCPCCMN(GameObject PJIBLJBPEAO, Collision2D BMALJDGNHOM)
	{
		Vector3 lastPos = PJIBLJBPEAO.GetComponent<PlayerComponents>().lastPos;
		Vector3 vector = PJIBLJBPEAO.transform.position - lastPos;
		Vector3 zero = Vector3.zero;
		zero = vector * forceSize;
		PJIBLJBPEAO.GetComponent<Rigidbody2D>().AddForce(zero, ForceMode2D.Impulse);
	}

	private void GLGDOBENLAI()
	{
	}
}
