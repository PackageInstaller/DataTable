namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerObjectList : DebugUIHandlerField<DebugUI.ObjectListField>
	{
		private int m_Index;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1957))
			{
				WrappersManagerImpl.GetPatch(1957).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Index = 0;
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1958))
			{
				WrappersManagerImpl.GetPatch(1958).__Gen_Wrap_101(this, fast);
				return;
			}
			m_Index++;
			UpdateValueLabel();
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1959))
			{
				WrappersManagerImpl.GetPatch(1959).__Gen_Wrap_101(this, fast);
				return;
			}
			m_Index--;
			UpdateValueLabel();
		}

		public override void UpdateValueLabel()
		{
			if (WrappersManagerImpl.IsPatched(1960))
			{
				WrappersManagerImpl.GetPatch(1960).__Gen_Wrap_12(this);
				return;
			}
			string labelText = "Empty";
			Object[] value = m_Field.GetValue();
			if (value != null)
			{
				m_Index = Math.Clamp(m_Index, 0, value.Length - 1);
				labelText = value[m_Index].name;
			}
			SetLabelText(labelText);
		}

		public void <>iFixBaseProxy_SetWidget(DebugUI.Widget P0)
		{
			SetWidget(P0);
		}

		public void <>iFixBaseProxy_OnIncrement(bool P0)
		{
			base.OnIncrement(P0);
		}

		public void <>iFixBaseProxy_OnDecrement(bool P0)
		{
			base.OnDecrement(P0);
		}
	}
}
