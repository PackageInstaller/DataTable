namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerEnumHistory : DebugUIHandlerEnumField
	{
		[CompilerGenerated]
		private sealed class <RefreshAfterSanitization>d__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public DebugUIHandlerEnumHistory <>4__this;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <RefreshAfterSanitization>d__4(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = <>1__state;
				DebugUIHandlerEnumHistory debugUIHandlerEnumHistory = <>4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = null;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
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
				throw new NotSupportedException();
			}
		}

		private Text[] historyValues;

		private const float k_XOffset = 230f;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1907))
			{
				WrappersManagerImpl.GetPatch(1907).__Gen_Wrap_7(this, widget);
				return;
			}
			int num = (widget as DebugUI.HistoryEnumField)?.historyDepth ?? 0;
			historyValues = new Text[num];
			float num2 = ((num > 0) ? (230f / (float)num) : 0f);
			for (int i = 0; i < num; i++)
			{
				Text text = Object.Instantiate(valueLabel, transform);
				Vector3 position = text.transform.position;
				position.x += (float)(i + 1) * num2;
				text.transform.position = position;
				Text component = text.GetComponent<Text>();
				component.color = new Color32(110, 110, 110, byte.MaxValue);
				historyValues[i] = component;
			}
			base.SetWidget(widget);
		}

		public override void UpdateValueLabel()
		{
			if (WrappersManagerImpl.IsPatched(1908))
			{
				WrappersManagerImpl.GetPatch(1908).__Gen_Wrap_12(this);
				return;
			}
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

		[IteratorStateMachine(typeof(<RefreshAfterSanitization>d__4))]
		private IEnumerator RefreshAfterSanitization()
		{
			if (WrappersManagerImpl.IsPatched(1909))
			{
				return WrappersManagerImpl.GetPatch(1909).__Gen_Wrap_701(this);
			}
			return new <RefreshAfterSanitization>d__4(0)
			{
				<>4__this = this
			};
		}

		public void <>iFixBaseProxy_SetWidget(DebugUI.Widget P0)
		{
			SetWidget(P0);
		}

		public void <>iFixBaseProxy_UpdateValueLabel()
		{
			base.UpdateValueLabel();
		}
	}
}
