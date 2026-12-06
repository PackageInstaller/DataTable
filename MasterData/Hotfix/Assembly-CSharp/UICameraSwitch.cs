using System;
using CommonFrameWork;
using UnityEngine;

public class UICameraSwitch : MonoBehaviour
{
	private Camera OKFPOCEIBBH;

	private Canvas ABDMLPHPMIP;

	private RenderMode ABFPALGFPNF;

	private Camera HPOHKANGAKL;

	private void Start()
	{
		OKFPOCEIBBH = GetComponent<Camera>();
		if (OKFPOCEIBBH == null)
		{
			throw new Exception("can not find ui camera!");
		}
		ABDMLPHPMIP = Singleton<KOOODOBOGBA>.Instance.LCLMCDEGNKG.GetComponent<Canvas>();
		if (ABDMLPHPMIP != null && ABDMLPHPMIP.renderMode != RenderMode.ScreenSpaceCamera)
		{
			ABFPALGFPNF = ABDMLPHPMIP.renderMode;
			HPOHKANGAKL = ABDMLPHPMIP.worldCamera;
			ABDMLPHPMIP.renderMode = RenderMode.ScreenSpaceCamera;
			ABDMLPHPMIP.worldCamera = OKFPOCEIBBH;
		}
	}

	private void OnDestroy()
	{
		if (ABDMLPHPMIP != null)
		{
			ABDMLPHPMIP.renderMode = ABFPALGFPNF;
			ABDMLPHPMIP.worldCamera = HPOHKANGAKL;
		}
	}

	public UICameraSwitch()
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
