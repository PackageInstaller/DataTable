using System;
using System.Collections.Generic;
using UnityEngine;

namespace CustomLive2d;

[DefaultExecutionOrder(0)]
[ExecuteInEditMode]
public class CustomLive2dUpdateController : MonoBehaviour
{
	private Action PEDDPHGKJNK;

	private void LateUpdate()
	{
		if (PEDDPHGKJNK != null)
		{
			PEDDPHGKJNK();
		}
	}

	public void NNANHFAGKBI(float LMPKNNDBFFF)
	{
		NNANHFAGKBI(LMPKNNDBFFF, LMPKNNDBFFF);
	}

	private void Start()
	{
		OOBMAFNFHCM();
	}

	public void OOBMAFNFHCM()
	{
		PEDDPHGKJNK = null;
		List<CAKKIBNOMFF> list = new List<CAKKIBNOMFF>(gameObject.GetComponents<CAKKIBNOMFF>());
		EBAALPIFLFI.ICLJNAELBFI(list);
		foreach (CAKKIBNOMFF item in list)
		{
			PEDDPHGKJNK = (Action)Delegate.Combine(PEDDPHGKJNK, new Action(item.IFEOEGOLKAI));
		}
	}

	public void NNANHFAGKBI(float DCIDJFDDMKA, float BDAAOLONFIE)
	{
		CustomLive2dMotionController component = GetComponent<CustomLive2dMotionController>();
		if (component != null)
		{
			component.NNANHFAGKBI(DCIDJFDDMKA);
		}
		CustomLive2dExpressionController component2 = GetComponent<CustomLive2dExpressionController>();
		if (component2 != null)
		{
			component2.NNANHFAGKBI(BDAAOLONFIE);
		}
		CustomLive2dEyesBlinkController component3 = GetComponent<CustomLive2dEyesBlinkController>();
		if (component3 != null && component3.enabled)
		{
			component3.LHBAFILBNCE();
		}
		CustomLive2dMouthController component4 = GetComponent<CustomLive2dMouthController>();
		if (component4 != null && component4.enabled)
		{
			component4.GBMAMCOEABP();
		}
	}

	public CustomLive2dUpdateController()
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
