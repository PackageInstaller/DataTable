namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerValue : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public Text valueLabel;

		private DebugUI.Value m_Field;

		protected internal float m_Timer;

		private static readonly Color k_ZeroColor = Color.gray;

		protected override void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2008))
			{
				WrappersManagerImpl.GetPatch(2008).__Gen_Wrap_12(this);
			}
			else
			{
				m_Timer = 0f;
			}
		}

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(2009))
			{
				WrappersManagerImpl.GetPatch(2009).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.Value>();
			nameLabel.text = m_Field.displayName;
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(2010))
			{
				return WrappersManagerImpl.GetPatch(2010).__Gen_Wrap_257(this, fromNext, previous);
			}
			nameLabel.color = colorSelected;
			valueLabel.color = colorSelected;
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(2011))
			{
				WrappersManagerImpl.GetPatch(2011).__Gen_Wrap_12(this);
				return;
			}
			nameLabel.color = colorDefault;
			valueLabel.color = colorDefault;
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(2012))
			{
				WrappersManagerImpl.GetPatch(2012).__Gen_Wrap_12(this);
				return;
			}
			if (m_Timer >= m_Field.refreshRate)
			{
				object value = m_Field.GetValue();
				valueLabel.text = m_Field.FormatString(value);
				if (value is float)
				{
					valueLabel.color = (((float)value == 0f) ? k_ZeroColor : colorDefault);
				}
				m_Timer -= m_Field.refreshRate;
			}
			m_Timer += Time.deltaTime;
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
