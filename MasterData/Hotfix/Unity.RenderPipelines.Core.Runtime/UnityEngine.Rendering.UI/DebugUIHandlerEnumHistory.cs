using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI;

public class DebugUIHandlerEnumHistory : DebugUIHandlerEnumField
{
	[CompilerGenerated]
	private sealed class _003CRefreshAfterSanitization_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DebugUIHandlerEnumHistory _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA7*/;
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
				/*Error near IL_0002: Unknown opcode: 0xA7*/;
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
			DebugUIHandlerEnumHistory debugUIHandlerEnumHistory = _003C_003E4__this;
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
				debugUIHandlerEnumHistory.m_Field.currentIndex = debugUIHandlerEnumHistory.m_Field.getIndex();
				debugUIHandlerEnumHistory.valueLabel.text = debugUIHandlerEnumHistory.m_Field.enumNames[debugUIHandlerEnumHistory.m_Field.currentIndex].text;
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

	private Text[] historyValues;

	private const float xDecal = 60f;

	internal override void SetWidget(DebugUI.Widget widget)
	{
		int num = (widget as DebugUI.HistoryEnumField)?.historyDepth ?? 0;
		historyValues = new Text[num];
		for (int i = 0; i < num; i++)
		{
			Text text = Object.Instantiate(valueLabel, transform);
			Vector3 position = text.transform.position;
			position.x += (float)(i + 1) * 60f;
			text.transform.position = position;
			Text component = text.GetComponent<Text>();
			component.color = new Color32(110, 110, 110, byte.MaxValue);
			historyValues[i] = component;
		}
		base.SetWidget(widget);
	}

	protected override void UpdateValueLabel()
	{
		int num = m_Field.currentIndex;
		if (num < 0)
		{
			num = 0;
		}
		valueLabel.text = m_Field.enumNames[num].text;
		DebugUI.HistoryEnumField historyEnumField = m_Field as DebugUI.HistoryEnumField;
		int num2 = historyEnumField?.historyDepth ?? 0;
		for (int i = 0; i < num2; i++)
		{
			if (i < historyValues.Length && historyValues[i] != null)
			{
				historyValues[i].text = historyEnumField.enumNames[historyEnumField.GetHistoryValue(i)].text;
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
