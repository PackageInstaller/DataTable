using CommonFrameWork;
using UnityEngine;
using UnityEngine.Events;

public class MoveToMono : MonoBehaviour
{
	private Vector3 LJNFBIDEJGP;

	private Vector3 DPIAECBLHNP;

	private Quaternion NKLEEFKJOKN;

	private float GMLNMKJCLGK;

	private float KNBHGDFMCPO;

	private bool HHDAJADNEMG;

	private float JBPJKDMJIFN;

	private float NAHLBLBBLGO;

	private Vector3 IELCECJECBE;

	private Quaternion HCCHGEPEGFP;

	private float MEEPBPJJGMN;

	private bool DFHJHIKFDPL;

	public UnityAction completed;

	private Vector3 BFHJGOCGKHI;

	private bool IHMCKJAKPHA;

	public MoveToMono()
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

	public void IEEGFOEAEKH()
	{
		HHDAJADNEMG = false;
		completed?.Invoke();
	}

	private void Update()
	{
		if (Singleton<LLDABKLNGOM>.Instance.BJOCDONIKOC())
		{
			IEEGFOEAEKH();
		}
		else
		{
			if (!HHDAJADNEMG)
			{
				return;
			}
			if (HHDAJADNEMG)
			{
				Vector3 vector = new Vector3(IELCECJECBE.x - DPIAECBLHNP.x, IELCECJECBE.y - DPIAECBLHNP.y, 0f);
				if (vector == Vector3.zero)
				{
					IEEGFOEAEKH();
					return;
				}
				Vector3 vector2 = Vector3.Cross(BFHJGOCGKHI, -vector);
				float num = Vector3.Angle(BFHJGOCGKHI, -vector);
				if (vector2.z < 0f)
				{
					num = 360f - num;
				}
				NKLEEFKJOKN = Quaternion.AngleAxis(num, Vector3.forward) * HCCHGEPEGFP;
				if (!IHMCKJAKPHA)
				{
					float num2 = MEEPBPJJGMN / GMLNMKJCLGK;
					if (num2 == 0f)
					{
						num2 = 1f;
					}
					JBPJKDMJIFN += Time.deltaTime / num2;
					gameObject.transform.position = Vector3.Lerp(IELCECJECBE, LJNFBIDEJGP, JBPJKDMJIFN);
				}
				if (KNBHGDFMCPO == 0f)
				{
					KNBHGDFMCPO = 1f;
				}
				float num3 = Mathf.Abs(Quaternion.Angle(HCCHGEPEGFP, NKLEEFKJOKN)) / KNBHGDFMCPO;
				if (num3 == 0f)
				{
					num3 = 1f;
				}
				NAHLBLBBLGO += Time.deltaTime / num3;
				gameObject.transform.rotation = Quaternion.Slerp(HCCHGEPEGFP, NKLEEFKJOKN, NAHLBLBBLGO);
			}
			if (IHMCKJAKPHA)
			{
				if (gameObject.transform.rotation.eulerAngles == NKLEEFKJOKN.eulerAngles)
				{
					IEEGFOEAEKH();
				}
			}
			else if (gameObject.transform.position.x == LJNFBIDEJGP.x && gameObject.transform.position.y == LJNFBIDEJGP.y && gameObject.transform.rotation.eulerAngles == NKLEEFKJOKN.eulerAngles)
			{
				IEEGFOEAEKH();
			}
		}
	}
}
