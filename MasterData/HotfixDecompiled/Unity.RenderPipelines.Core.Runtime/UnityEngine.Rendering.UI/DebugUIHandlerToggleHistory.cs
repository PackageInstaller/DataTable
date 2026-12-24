namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerToggleHistory : DebugUIHandlerToggle
	{
		[CompilerGenerated]
		private sealed class <RefreshAfterSanitization>d__4 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public DebugUIHandlerToggleHistory <>4__this;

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
				DebugUIHandlerToggleHistory debugUIHandlerToggleHistory = <>4__this;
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
				throw new NotSupportedException();
			}
		}

		private Toggle[] historyToggles;

		private const float k_XOffset = 230f;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1992))
			{
				WrappersManagerImpl.GetPatch(1992).__Gen_Wrap_7(this, widget);
				return;
			}
			int num = (widget as DebugUI.HistoryBoolField)?.historyDepth ?? 0;
			historyToggles = new Toggle[num];
			float num2 = ((num > 0) ? (230f / (float)num) : 0f);
			for (int i = 0; i < num; i++)
			{
				Toggle toggle = Object.Instantiate(valueToggle, transform);
				Vector3 position = toggle.transform.position;
				position.x += (float)(i + 1) * num2;
				toggle.transform.position = position;
				Image component = toggle.transform.GetChild(0).GetComponent<Image>();
				component.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(-1f, -1f, 2f, 2f), Vector2.zero);
				component.color = new Color32(50, 50, 50, 120);
				component.transform.GetChild(0).GetComponent<Image>().color = new Color32(110, 110, 110, byte.MaxValue);
				historyToggles[i] = toggle.GetComponent<Toggle>();
			}
			base.SetWidget(widget);
		}

		protected internal override void UpdateValueLabel()
		{
			if (WrappersManagerImpl.IsPatched(1993))
			{
				WrappersManagerImpl.GetPatch(1993).__Gen_Wrap_12(this);
				return;
			}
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

		[IteratorStateMachine(typeof(<RefreshAfterSanitization>d__4))]
		private IEnumerator RefreshAfterSanitization()
		{
			if (WrappersManagerImpl.IsPatched(1994))
			{
				return WrappersManagerImpl.GetPatch(1994).__Gen_Wrap_701(this);
			}
			return new <RefreshAfterSanitization>d__4(0)
			{
				<>4__this = this
			};
		}

		public new void <>iFixBaseProxy_SetWidget(DebugUI.Widget P0)
		{
			base.SetWidget(P0);
		}

		public void <>iFixBaseProxy_UpdateValueLabel()
		{
			base.UpdateValueLabel();
		}
	}
}
