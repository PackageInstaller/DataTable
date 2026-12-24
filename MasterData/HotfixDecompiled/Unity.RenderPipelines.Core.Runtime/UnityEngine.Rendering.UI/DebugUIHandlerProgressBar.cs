namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerProgressBar : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public Text valueLabel;

		public RectTransform progressBarRect;

		private DebugUI.ProgressBarValue m_Value;

		private float m_Timer;

		protected override void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1975))
			{
				WrappersManagerImpl.GetPatch(1975).__Gen_Wrap_12(this);
			}
			else
			{
				m_Timer = 0f;
			}
		}

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1976))
			{
				WrappersManagerImpl.GetPatch(1976).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Value = CastWidget<DebugUI.ProgressBarValue>();
			nameLabel.text = m_Value.displayName;
			UpdateValue();
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1978))
			{
				return WrappersManagerImpl.GetPatch(1978).__Gen_Wrap_257(this, fromNext, previous);
			}
			nameLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(1979))
			{
				WrappersManagerImpl.GetPatch(1979).__Gen_Wrap_12(this);
			}
			else
			{
				nameLabel.color = colorDefault;
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(1980))
			{
				WrappersManagerImpl.GetPatch(1980).__Gen_Wrap_12(this);
				return;
			}
			if (m_Timer >= m_Value.refreshRate)
			{
				UpdateValue();
				m_Timer -= m_Value.refreshRate;
			}
			m_Timer += Time.deltaTime;
		}

		private void UpdateValue()
		{
			if (WrappersManagerImpl.IsPatched(1977))
			{
				WrappersManagerImpl.GetPatch(1977).__Gen_Wrap_12(this);
				return;
			}
			float num = (float)m_Value.GetValue();
			valueLabel.text = m_Value.FormatString(num);
			Vector3 localScale = progressBarRect.localScale;
			localScale.x = num;
			progressBarRect.localScale = localScale;
		}

		public void <>iFixBaseProxy_OnEnable()
		{
			base.OnEnable();
		}

		public void <>iFixBaseProxy_SetWidget(DebugUI.Widget P0)
		{
			base.SetWidget(P0);
		}

		public bool <>iFixBaseProxy_OnSelection(bool P0, DebugUIHandlerWidget P1)
		{
			return base.OnSelection(P0, P1);
		}

		public void <>iFixBaseProxy_OnDeselection()
		{
			base.OnDeselection();
		}
	}
}
