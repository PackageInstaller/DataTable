using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerToggleHistory : DebugUIHandlerToggle
{
	[CompilerGenerated]
	private sealed class _003CRefreshAfterSanitization_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugUIHandlerToggleHistory _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF9*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF9*/;
			}
		}

		[DebuggerHidden]
		public _003CRefreshAfterSanitization_003Ed__4(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DebugUIHandlerToggleHistory debugUIHandlerToggleHistory = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				debugUIHandlerToggleHistory.valueToggle.isOn = debugUIHandlerToggleHistory.m_Field.getter();
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private Toggle[] historyToggles;

	private const float xDecal = 60f;

	internal override void SetWidget(DebugUI.Widget widget)
	{
		int num = (widget as DebugUI.HistoryBoolField)?.historyDepth ?? 0;
		historyToggles = new Toggle[num];
		for (int i = 0; i < num; i++)
		{
			Toggle toggle = Object.Instantiate(valueToggle, transform);
			Vector3 position = toggle.transform.position;
			position.x += (float)(i + 1) * 60f;
			toggle.transform.position = position;
			Image component = toggle.transform.GetChild(0).GetComponent<Image>();
			component.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(-1f, -1f, 2f, 2f), Vector2.zero);
			component.color = new Color32(50, 50, 50, 120);
			component.transform.GetChild(0).GetComponent<Image>().color = new Color32(110, 110, 110, byte.MaxValue);
			historyToggles[i] = toggle.GetComponent<Toggle>();
		}
		base.SetWidget(widget);
	}

	protected override void UpdateValueLabel()
	{
		base.UpdateValueLabel();
		DebugUI.HistoryBoolField historyBoolField = m_Field as DebugUI.HistoryBoolField;
		int num = historyBoolField?.historyDepth ?? 0;
		for (int i = 0; i < num; i++)
		{
			if (i < historyToggles.Length && historyToggles[i] != null)
			{
				historyToggles[i].isOn = historyBoolField.GetHistoryValue(i);
			}
		}
		if (isActiveAndEnabled)
		{
			StartCoroutine(RefreshAfterSanitization());
		}
	}

	[IteratorStateMachine(typeof(_003CRefreshAfterSanitization_003Ed__4))]
	private IEnumerator RefreshAfterSanitization()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CRefreshAfterSanitization_003Ed__4(0)
		{
			_003C_003E4__this = this
		};
	}
}
