using UnityEngine;

public class ParticleAutoHide : MonoBehaviour
{
	private ParticleSystem[] FPEHKEJKHBB;

	private void Start()
	{
		FPEHKEJKHBB = GetComponentsInChildren<ParticleSystem>();
	}

	private void Update()
	{
		if (!gameObject.activeSelf && FPEHKEJKHBB == null && FPEHKEJKHBB.Length == 0)
		{
			return;
		}
		bool flag = true;
		ParticleSystem[] fPEHKEJKHBB = FPEHKEJKHBB;
		for (int i = 0; i < fPEHKEJKHBB.Length; i++)
		{
			if (!fPEHKEJKHBB[i].isStopped)
			{
				flag = false;
			}
		}
		if (flag)
		{
			gameObject.SetActive(value: false);
		}
	}

	public ParticleAutoHide()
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
