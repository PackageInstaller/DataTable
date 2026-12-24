namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerObjectPopupField : DebugUIHandlerField<DebugUI.ObjectPopupField>
	{
		private int m_Index;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1961))
			{
				WrappersManagerImpl.GetPatch(1961).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Index = 0;
		}

		private void ChangeSelectedObject()
		{
			if (WrappersManagerImpl.IsPatched(1962))
			{
				WrappersManagerImpl.GetPatch(1962).__Gen_Wrap_12(this);
			}
			else
			{
				if (m_Field == null)
				{
					return;
				}
				IEnumerable<Object> enumerable = m_Field.getObjects();
				if (enumerable != null)
				{
					Object[] array = enumerable.ToArray();
					int num = array.Count();
					if (m_Index >= num)
					{
						m_Index = 0;
					}
					else if (m_Index < 0)
					{
						m_Index = num - 1;
					}
					Object value = array[m_Index];
					m_Field.SetValue(value);
					UpdateValueLabel();
				}
			}
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1964))
			{
				WrappersManagerImpl.GetPatch(1964).__Gen_Wrap_101(this, fast);
				return;
			}
			m_Index++;
			ChangeSelectedObject();
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1965))
			{
				WrappersManagerImpl.GetPatch(1965).__Gen_Wrap_101(this, fast);
				return;
			}
			m_Index--;
			ChangeSelectedObject();
		}

		public override void UpdateValueLabel()
		{
			if (WrappersManagerImpl.IsPatched(1966))
			{
				WrappersManagerImpl.GetPatch(1966).__Gen_Wrap_12(this);
				return;
			}
			Object value = m_Field.GetValue();
			string labelText = ((value != null) ? value.name : "Empty");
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
