using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiToggleGroupIndexed")]
public class UguiToggleGroupIndexed : MonoBehaviour
{
	[Serializable]
	public class UguiTabButtonGroupEvent : UnityEvent<int>
	{
		public UguiTabButtonGroupEvent()
		{
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(byte)checked((ulong)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public Toggle toggle;

		public UguiToggleGroupIndexed _003C_003E4__this;

		public _003C_003Ec__DisplayClass19_0()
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

		internal void _003CAwake_003Eb__0(bool isOn)
		{
			_003C_003E4__this.OnToggleValueChanged(toggle);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		public Toggle toggle;

		public _003C_003Ec__DisplayClass21_0()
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

		internal bool _003COnToggleValueChanged_003Eb__0(Toggle obj)
		{
			return obj == toggle;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		public UguiToggleGroupIndexed _003C_003E4__this;

		public Toggle toggle;

		public _003C_003Ec__DisplayClass22_0()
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

		internal void _003CAdd_003Eb__0(bool isOn)
		{
			_003C_003E4__this.OnToggleValueChanged(toggle);
		}
	}

	[SerializeField]
	protected List<Toggle> toggles = new List<Toggle>();

	public int firstIndexOnAwake;

	public bool ignoreValueChangeOnAwake = true;

	public bool autoToggleInteractiveOff = true;

	public bool isLoopShift = true;

	public Button shiftLeftButton;

	public Button shiftRightButton;

	public Button jumpLeftEdgeButton;

	public Button jumpRightEdgeButton;

	protected int currentIndex = -1;

	public UguiTabButtonGroupEvent OnValueChanged;

	protected bool isIgnoreValueChange;

	public Toggle[] TogglesToArray => toggles.ToArray();

	public virtual int CurrentIndex
	{
		get
		{
			return currentIndex;
		}
		set
		{
			if (value >= toggles.Count)
			{
				return;
			}
			for (int i = 0; i < toggles.Count; i++)
			{
				bool flag = i == value;
				toggles.get_Item(i).isOn = flag;
				if (autoToggleInteractiveOff)
				{
					toggles.get_Item(i).interactable = !flag;
				}
			}
			if (currentIndex != value)
			{
				currentIndex = value;
				OnValueChanged.Invoke(value);
			}
		}
	}

	public int Count => toggles.Count;

	protected virtual void Awake()
	{
		for (int i = 0; i < toggles.Count; i++)
		{
			_003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass19_0();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			CS_0024_003C_003E8__locals5.toggle = toggles.get_Item(i);
			CS_0024_003C_003E8__locals5.toggle.onValueChanged.AddListener((bool isOn) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.OnToggleValueChanged(CS_0024_003C_003E8__locals5.toggle);
			});
		}
		if (ignoreValueChangeOnAwake)
		{
			currentIndex = firstIndexOnAwake;
		}
		CurrentIndex = firstIndexOnAwake;
		if ((bool)shiftLeftButton)
		{
			shiftLeftButton.onClick.AddListener(ShiftLeft);
		}
		if ((bool)shiftRightButton)
		{
			shiftRightButton.onClick.AddListener(ShiftRight);
		}
		if ((bool)jumpLeftEdgeButton)
		{
			jumpLeftEdgeButton.onClick.AddListener(JumpLeftEdge);
		}
		if ((bool)jumpRightEdgeButton)
		{
			jumpRightEdgeButton.onClick.AddListener(JumpRightEdge);
		}
	}

	protected virtual void OnToggleValueChanged(Toggle toggle)
	{
		_003C_003Ec__DisplayClass21_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass21_0();
		CS_0024_003C_003E8__locals2.toggle = toggle;
		if (!isIgnoreValueChange)
		{
			isIgnoreValueChange = true;
			CurrentIndex = toggles.FindIndex((Toggle obj) => obj == CS_0024_003C_003E8__locals2.toggle);
			isIgnoreValueChange = false;
		}
	}

	public virtual void Add(Toggle toggle)
	{
		_003C_003Ec__DisplayClass22_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass22_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.toggle = toggle;
		toggles.Add(CS_0024_003C_003E8__locals6.toggle);
		CS_0024_003C_003E8__locals6.toggle.onValueChanged.AddListener((bool isOn) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.OnToggleValueChanged(CS_0024_003C_003E8__locals6.toggle);
		});
	}

	public virtual void ClearToggles()
	{
		toggles.Clear();
	}

	public virtual void SetActiveLRButtons(bool isActive)
	{
		if ((bool)shiftLeftButton)
		{
			shiftLeftButton.gameObject.SetActive(isActive);
		}
		if ((bool)shiftRightButton)
		{
			shiftRightButton.gameObject.SetActive(isActive);
		}
		if ((bool)jumpLeftEdgeButton)
		{
			jumpLeftEdgeButton.gameObject.SetActive(isActive);
		}
		if ((bool)jumpRightEdgeButton)
		{
			jumpRightEdgeButton.gameObject.SetActive(isActive);
		}
	}

	public virtual void ShiftLeft()
	{
		if (Count > 0)
		{
			int num = CurrentIndex - 1;
			if (num < 0)
			{
				num = (isLoopShift ? (Count - 1) : 0);
			}
			CurrentIndex = num;
		}
	}

	public virtual void ShiftRight()
	{
		if (Count > 0)
		{
			int num = CurrentIndex + 1;
			if (num >= Count)
			{
				num = ((!isLoopShift) ? (Count - 1) : 0);
			}
			CurrentIndex = num;
		}
	}

	public virtual void JumpLeftEdge()
	{
		if (Count > 0)
		{
			CurrentIndex = 0;
		}
	}

	public virtual void JumpRightEdge()
	{
		if (Count > 0)
		{
			CurrentIndex = Count - 1;
		}
	}
}
