namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerBitField : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public UIFoldout valueToggle;

		public List<DebugUIHandlerIndirectToggle> toggles;

		private DebugUI.BitField m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1830))
			{
				WrappersManagerImpl.GetPatch(1830).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.BitField>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			nameLabel.text = m_Field.displayName;
			int i = 0;
			GUIContent[] enumNames = m_Field.enumNames;
			foreach (GUIContent gUIContent in enumNames)
			{
				if (i < toggles.Count)
				{
					DebugUIHandlerIndirectToggle debugUIHandlerIndirectToggle = toggles[i];
					debugUIHandlerIndirectToggle.getter = GetValue;
					debugUIHandlerIndirectToggle.setter = SetValue;
					debugUIHandlerIndirectToggle.nextUIHandler = ((i < m_Field.enumNames.Length - 1) ? toggles[i + 1] : null);
					debugUIHandlerIndirectToggle.previousUIHandler = ((i > 0) ? toggles[i - 1] : null);
					debugUIHandlerIndirectToggle.parentUIHandler = this;
					debugUIHandlerIndirectToggle.index = i;
					debugUIHandlerIndirectToggle.nameLabel.text = gUIContent.text;
					debugUIHandlerIndirectToggle.Init();
					i++;
				}
			}
			for (; i < toggles.Count; i++)
			{
				CoreUtils.Destroy(toggles[i].gameObject);
				toggles[i] = null;
			}
		}

		private bool GetValue(int index)
		{
			if (WrappersManagerImpl.IsPatched(1831))
			{
				return WrappersManagerImpl.GetPatch(1831).__Gen_Wrap_278(this, index);
			}
			if (index == 0)
			{
				return false;
			}
			index--;
			return (Convert.ToInt32(m_Field.GetValue()) & (1 << index)) != 0;
		}

		private void SetValue(int index, bool value)
		{
			if (WrappersManagerImpl.IsPatched(1832))
			{
				WrappersManagerImpl.GetPatch(1832).__Gen_Wrap_245(this, index, value);
				return;
			}
			if (index == 0)
			{
				m_Field.SetValue(Enum.ToObject(m_Field.enumType, 0));
				{
					foreach (DebugUIHandlerIndirectToggle toggle in toggles)
					{
						if ((object)toggle != null && toggle.getter != null)
						{
							toggle.UpdateValueLabel();
						}
					}
					return;
				}
			}
			int num = Convert.ToInt32(m_Field.GetValue());
			num = ((!value) ? (num & ~m_Field.enumValues[index]) : (num | m_Field.enumValues[index]));
			m_Field.SetValue(Enum.ToObject(m_Field.enumType, num));
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1839))
			{
				return WrappersManagerImpl.GetPatch(1839).__Gen_Wrap_257(this, fromNext, previous);
			}
			if (fromNext || !valueToggle.isOn)
			{
				nameLabel.color = colorSelected;
			}
			else if (valueToggle.isOn)
			{
				if (m_Container.IsDirectChild(previous))
				{
					nameLabel.color = colorSelected;
				}
				else
				{
					DebugUIHandlerWidget lastItem = m_Container.GetLastItem();
					DebugManager.instance.ChangeSelection(lastItem, fromNext: false);
				}
			}
			return true;
		}

		public override void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(1845))
			{
				WrappersManagerImpl.GetPatch(1845).__Gen_Wrap_12(this);
			}
			else
			{
				nameLabel.color = colorDefault;
			}
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1846))
			{
				WrappersManagerImpl.GetPatch(1846).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = true;
			}
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1847))
			{
				WrappersManagerImpl.GetPatch(1847).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = false;
			}
		}

		public override void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(1848))
			{
				WrappersManagerImpl.GetPatch(1848).__Gen_Wrap_12(this);
			}
			else
			{
				valueToggle.isOn = !valueToggle.isOn;
			}
		}

		public override DebugUIHandlerWidget Next()
		{
			if (WrappersManagerImpl.IsPatched(1849))
			{
				return WrappersManagerImpl.GetPatch(1849).__Gen_Wrap_258(this);
			}
			if (!valueToggle.isOn || m_Container == null)
			{
				return base.Next();
			}
			DebugUIHandlerWidget firstItem = m_Container.GetFirstItem();
			if (firstItem == null)
			{
				return base.Next();
			}
			return firstItem;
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

		public void <>iFixBaseProxy_OnIncrement(bool P0)
		{
			base.OnIncrement(P0);
		}

		public void <>iFixBaseProxy_OnDecrement(bool P0)
		{
			base.OnDecrement(P0);
		}

		public void <>iFixBaseProxy_OnAction()
		{
			base.OnAction();
		}

		public DebugUIHandlerWidget <>iFixBaseProxy_Next()
		{
			return base.Next();
		}
	}
}
