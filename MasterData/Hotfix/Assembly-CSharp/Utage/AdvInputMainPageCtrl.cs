using System;
using CommonFrameWork;
using UnityEngine;

namespace Utage;

[RequireComponent(typeof(HIDInputBindMainPage))]
public class AdvInputMainPageCtrl : MonoBehaviour
{
	private class AdvPlayerInput : NDJHGLCBJBB
	{
		public Action<NDLPBGGFIIO.FGBGIFJMMGI> OnPlatformChange;

		public override void OnSwitchPlatform(NDLPBGGFIIO.FGBGIFJMMGI platform)
		{
			OnPlatformChange?.Invoke(platform);
		}

		public override void Init()
		{
		}

		public AdvPlayerInput()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (double)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xA9*/;
		}
	}

	private HIDInputBindMainPage BindMainPage;

	private bool _inited;

	public void Init()
	{
		if (!_inited)
		{
			_inited = true;
			BindMainPage = GetComponent<HIDInputBindMainPage>();
			BindMainPage.LPGHBBNLIFA();
		}
	}

	private void Awake()
	{
		Init();
	}

	private void OnEnable()
	{
		if (!_inited)
		{
			Init();
		}
		BindMainPage?.IBNJIPPNIJI(KOOODOBOGBA.OFPKOLFGBEM.Default);
		BindMainPage?.LOBPLAJMABN();
	}

	private void OnDisable()
	{
		if (!_inited)
		{
			Init();
		}
		BindMainPage?.IBNJIPPNIJI(KOOODOBOGBA.OFPKOLFGBEM.Default);
		BindMainPage?.IJHDOHIDJAF();
		Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
	}

	public AdvInputMainPageCtrl()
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
