namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerVector3 : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public UIFoldout valueToggle;

		public DebugUIHandlerIndirectFloatField fieldX;

		public DebugUIHandlerIndirectFloatField fieldY;

		public DebugUIHandlerIndirectFloatField fieldZ;

		private DebugUI.Vector3Field m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(2038))
			{
				WrappersManagerImpl.GetPatch(2038).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.Vector3Field>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			nameLabel.text = m_Field.displayName;
			fieldX.getter = () => m_Field.GetValue().x;
			fieldX.setter = (float v) =>
			{
				SetValue(v, x: true);
			};
			fieldX.nextUIHandler = fieldY;
			SetupSettings(fieldX);
			fieldY.getter = () => m_Field.GetValue().y;
			fieldY.setter = (float v) =>
			{
				SetValue(v, x: false, y: true);
			};
			fieldY.previousUIHandler = fieldX;
			fieldY.nextUIHandler = fieldZ;
			SetupSettings(fieldY);
			fieldZ.getter = () => m_Field.GetValue().z;
			fieldZ.setter = (float v) =>
			{
				SetValue(v, x: false, y: false, z: true);
			};
			fieldZ.previousUIHandler = fieldY;
			SetupSettings(fieldZ);
		}

		private void SetValue(float v, bool x = false, bool y = false, bool z = false)
		{
			if (WrappersManagerImpl.IsPatched(2041))
			{
				WrappersManagerImpl.GetPatch(2041).__Gen_Wrap_707(this, v, x, y, z);
				return;
			}
			Vector3 value = m_Field.GetValue();
			if (x)
			{
				value.x = v;
			}
			if (y)
			{
				value.y = v;
			}
			if (z)
			{
				value.z = v;
			}
			m_Field.SetValue(value);
		}

		private void SetupSettings(DebugUIHandlerIndirectFloatField field)
		{
			if (WrappersManagerImpl.IsPatched(2042))
			{
				WrappersManagerImpl.GetPatch(2042).__Gen_Wrap_7(this, field);
				return;
			}
			field.parentUIHandler = this;
			field.incStepGetter = () => m_Field.incStep;
			field.incStepMultGetter = () => m_Field.incStepMult;
			field.decimalsGetter = () => m_Field.decimals;
			field.Init();
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(2050))
			{
				return WrappersManagerImpl.GetPatch(2050).__Gen_Wrap_257(this, fromNext, previous);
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
			if (WrappersManagerImpl.IsPatched(2051))
			{
				WrappersManagerImpl.GetPatch(2051).__Gen_Wrap_12(this);
			}
			else
			{
				nameLabel.color = colorDefault;
			}
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(2052))
			{
				WrappersManagerImpl.GetPatch(2052).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = true;
			}
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(2053))
			{
				WrappersManagerImpl.GetPatch(2053).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = false;
			}
		}

		public override void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(2054))
			{
				WrappersManagerImpl.GetPatch(2054).__Gen_Wrap_12(this);
			}
			else
			{
				valueToggle.isOn = !valueToggle.isOn;
			}
		}

		public override DebugUIHandlerWidget Next()
		{
			if (WrappersManagerImpl.IsPatched(2055))
			{
				return WrappersManagerImpl.GetPatch(2055).__Gen_Wrap_258(this);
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
