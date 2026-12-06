using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utage;

public class AdvGamepadInputBinding : MonoBehaviour
{
	[Serializable]
	public class InputBinding
	{
		public NDLPBGGFIIO.HACJFDKDGEB InputAction;

		public GFPSHintContainer GamepadButton;

		public Component TargetButton;

		public InputBinding()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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

	private class AdvPlayerInput : NDJHGLCBJBB
	{
		private Dictionary<NDLPBGGFIIO.HACJFDKDGEB, HashSet<ONNDCBOHEOB>> _scrollReceivers;

		public Action<NDLPBGGFIIO.FGBGIFJMMGI> OnPlatformChange;

		public override void OnSwitchPlatform(NDLPBGGFIIO.FGBGIFJMMGI platform)
		{
			OnPlatformChange?.Invoke(platform);
		}

		public override void Init()
		{
		}

		protected override void OnUpdate()
		{
			if (_scrollReceivers == null)
			{
				return;
			}
			foreach (HashSet<ONNDCBOHEOB> value in _scrollReceivers.Values)
			{
				if (value == null)
				{
					continue;
				}
				foreach (ONNDCBOHEOB item in value)
				{
					item.OnScroll();
				}
			}
		}

		public void RegisterScrollReceiver(NDLPBGGFIIO.HACJFDKDGEB inputAction, GFPSHintContainer button, GFPSScrollInput scrollInput)
		{
			if (button != null)
			{
				button.CBIPLGMGOHJ();
				button.HACMGHNIMIE(inputAction, GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation);
			}
			if (_scrollReceivers == null)
			{
				_scrollReceivers = new Dictionary<NDLPBGGFIIO.HACJFDKDGEB, HashSet<ONNDCBOHEOB>>(2);
			}
			if (!_scrollReceivers.TryGetValue(inputAction, out var value))
			{
				value = new HashSet<ONNDCBOHEOB>();
				_scrollReceivers.Add(inputAction, value);
			}
			value.Add(scrollInput);
		}

		public void UnregisterScrollReceiver(NDLPBGGFIIO.HACJFDKDGEB inputAction, GFPSScrollInput scrollInput)
		{
			if (_scrollReceivers != null && _scrollReceivers.TryGetValue(inputAction, out var value))
			{
				value.Remove(scrollInput);
			}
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public InputBinding binding;

		public AdvGamepadInputBinding _003C_003E4__this;

		public _003C_003Ec__DisplayClass6_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CInit_003Eb__1(NDLPBGGFIIO.HACJFDKDGEB action, object userData)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF7*/;
		}

		internal void _003CInit_003Eb__3(NDLPBGGFIIO.HACJFDKDGEB action, object userData)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xF7*/;
		}

		internal void _003CInit_003Eb__2()
		{
			_003C_003E4__this.GamepadCallback(binding.TargetButton);
		}
	}

	private bool firstStart;

	[SerializeField]
	public InputBinding[] InputBindings;

	private AdvPlayerInput _input;

	private bool _isInited;

	private void Init()
	{
		if (_isInited)
		{
			return;
		}
		_isInited = true;
		if (!NCLIFGJMABN.HMPIAHGAOHN() || InputBindings == null || InputBindings.Length == 0)
		{
			return;
		}
		_input = new AdvPlayerInput();
		_input.OnPlatformChange = (NDLPBGGFIIO.FGBGIFJMMGI platform) =>
		{
			if (platform == NDLPBGGFIIO.FGBGIFJMMGI.Gamepad)
			{
				ShowVirtualButton();
			}
		};
		InputBinding[] inputBindings = InputBindings;
		for (int num = 0; num < inputBindings.Length; num++)
		{
			_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals19 = new _003C_003Ec__DisplayClass6_0();
			CS_0024_003C_003E8__locals19._003C_003E4__this = this;
			CS_0024_003C_003E8__locals19.binding = inputBindings[num];
			if (!(CS_0024_003C_003E8__locals19.binding.TargetButton != null))
			{
				continue;
			}
			if (CS_0024_003C_003E8__locals19.binding.GamepadButton == null)
			{
				if (CS_0024_003C_003E8__locals19.binding.TargetButton is GFPSScrollInput scrollInput)
				{
					_input.RegisterScrollReceiver(CS_0024_003C_003E8__locals19.binding.InputAction, null, scrollInput);
					continue;
				}
				_input.GNPMEPJBKBM(CS_0024_003C_003E8__locals19.binding.InputAction, (NDLPBGGFIIO.HACJFDKDGEB action, object userData) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xF7*/;
				});
			}
			else if (CS_0024_003C_003E8__locals19.binding.TargetButton is GFPSScrollInput scrollInput2)
			{
				_input.RegisterScrollReceiver(CS_0024_003C_003E8__locals19.binding.InputAction, CS_0024_003C_003E8__locals19.binding.GamepadButton, scrollInput2);
			}
			else if (CS_0024_003C_003E8__locals19.binding.TargetButton is EventTrigger)
			{
				CS_0024_003C_003E8__locals19.binding.GamepadButton.gameObject.SetActive(value: true);
				bool jBDIMCDFCIE = ((((NDLPBGGFIIO.LNMKBCEGJEN & NDLPBGGFIIO.KGDMOFABKKB.PS_Controller) > (NDLPBGGFIIO.KGDMOFABKKB)0) ? 4 : 16) & 0xC) > 0;
				CS_0024_003C_003E8__locals19.binding.GamepadButton.HACMGHNIMIE(CS_0024_003C_003E8__locals19.binding.InputAction, jBDIMCDFCIE);
				_input.GNPMEPJBKBM(CS_0024_003C_003E8__locals19.binding.InputAction, (NDLPBGGFIIO.HACJFDKDGEB action, object userData) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Unknown opcode: 0xF7*/;
				});
			}
			else
			{
				_input.GNPMEPJBKBM(CS_0024_003C_003E8__locals19.binding.InputAction, CS_0024_003C_003E8__locals19.binding.GamepadButton, 0, () =>
				{
					CS_0024_003C_003E8__locals19._003C_003E4__this.GamepadCallback(CS_0024_003C_003E8__locals19.binding.TargetButton);
				});
			}
		}
	}

	private void GamepadCallback(Component target, NDLPBGGFIIO.HACJFDKDGEB action = NDLPBGGFIIO.HACJFDKDGEB.None, object userData = null)
	{
		if (target is Button { onClick: var onClick })
		{
			onClick?.Invoke();
		}
		else if (target is UIContainer uIContainer)
		{
			uIContainer.BAELAHFIHKD().onClick?.Invoke();
		}
		else
		{
			if (!(target is EventTrigger eventTrigger))
			{
				return;
			}
			foreach (EventTrigger.Entry trigger in eventTrigger.triggers)
			{
				if (trigger.eventID == EventTriggerType.PointerDown)
				{
					trigger.callback?.Invoke(null);
				}
			}
		}
	}

	private void Awake()
	{
		if (!KBEBLHEANKM.JMCMDBIOGOP() && !_isInited)
		{
			Init();
		}
	}

	private void OnEnable()
	{
		if (firstStart)
		{
			if (!_isInited)
			{
				Init();
			}
			_input?.JHPBPHNNDNB();
			ShowVirtualButton();
		}
	}

	private void Start()
	{
		if (!_isInited)
		{
			Init();
		}
		if (gameObject.activeInHierarchy && enabled)
		{
			_input?.JHPBPHNNDNB();
			ShowVirtualButton();
			firstStart = true;
		}
	}

	private void OnDisable()
	{
		_input?.ILLIIPANEOH();
	}

	private void ShowVirtualButton()
	{
		if (InputBindings == null || InputBindings.Length == 0 || GameRoot.Instance == null || !NCLIFGJMABN.HMPIAHGAOHN())
		{
			return;
		}
		InputBinding[] inputBindings = InputBindings;
		foreach (InputBinding inputBinding in inputBindings)
		{
			if (inputBinding.TargetButton == null || inputBinding.TargetButton is EventTrigger)
			{
				inputBinding.GamepadButton.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	private void OnDestroy()
	{
		_input?.FKBEHNIDJED();
		_input = null;
	}

	public void ShowButtons(bool show)
	{
		if (!gameObject.activeSelf)
		{
			return;
		}
		enabled = show;
		InputBinding[] inputBindings = InputBindings;
		foreach (InputBinding inputBinding in inputBindings)
		{
			if (!(inputBinding.GamepadButton == null) && inputBinding.GamepadButton.HFMJBAMEBMN != null)
			{
				inputBinding.GamepadButton.HFMJBAMEBMN.SetActive(show);
			}
		}
	}

	public AdvGamepadInputBinding()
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
