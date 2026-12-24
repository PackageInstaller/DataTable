namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerVector4 : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public UIFoldout valueToggle;

		public DebugUIHandlerIndirectFloatField fieldX;

		public DebugUIHandlerIndirectFloatField fieldY;

		public DebugUIHandlerIndirectFloatField fieldZ;

		public DebugUIHandlerIndirectFloatField fieldW;

		private DebugUI.Vector4Field m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(2056))
			{
				WrappersManagerImpl.GetPatch(2056).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.Vector4Field>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			nameLabel.text = m_Field.displayName;
			fieldX.getter = () => m_Field.GetValue().x;
			fieldX.setter = (float x) =>
			{
				SetValue(x, x: true);
			};
			fieldX.nextUIHandler = fieldY;
			SetupSettings(fieldX);
			fieldY.getter = () => m_Field.GetValue().y;
			fieldY.setter = (float x) =>
			{
				SetValue(x, x: false, y: true);
			};
			fieldY.previousUIHandler = fieldX;
			fieldY.nextUIHandler = fieldZ;
			SetupSettings(fieldY);
			fieldZ.getter = () => m_Field.GetValue().z;
			fieldZ.setter = (float x) =>
			{
				SetValue(x, x: false, y: false, z: true);
			};
			fieldZ.previousUIHandler = fieldY;
			fieldZ.nextUIHandler = fieldW;
			SetupSettings(fieldZ);
			fieldW.getter = () => m_Field.GetValue().w;
			fieldW.setter = (float x) =>
			{
				SetValue(x, x: false, y: false, z: false, w: true);
			};
			fieldW.previousUIHandler = fieldZ;
			SetupSettings(fieldW);
		}

		private void SetValue(float v, bool x = false, bool y = false, bool z = false, bool w = false)
		{
			if (WrappersManagerImpl.IsPatched(2059))
			{
				WrappersManagerImpl.GetPatch(2059).__Gen_Wrap_700(this, v, x, y, z, w);
				return;
			}
			Vector4 value = m_Field.GetValue();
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
			if (w)
			{
				value.w = v;
			}
			m_Field.SetValue(value);
		}

		private void SetupSettings(DebugUIHandlerIndirectFloatField field)
		{
			if (WrappersManagerImpl.IsPatched(2060))
			{
				WrappersManagerImpl.GetPatch(2060).__Gen_Wrap_7(this, field);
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
			if (WrappersManagerImpl.IsPatched(2070))
			{
				return WrappersManagerImpl.GetPatch(2070).__Gen_Wrap_257(this, fromNext, previous);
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
			if (WrappersManagerImpl.IsPatched(2071))
			{
				WrappersManagerImpl.GetPatch(2071).__Gen_Wrap_12(this);
			}
			else
			{
				nameLabel.color = colorDefault;
			}
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(2072))
			{
				WrappersManagerImpl.GetPatch(2072).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = true;
			}
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(2073))
			{
				WrappersManagerImpl.GetPatch(2073).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = false;
			}
		}

		public override void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(2074))
			{
				WrappersManagerImpl.GetPatch(2074).__Gen_Wrap_12(this);
			}
			else
			{
				valueToggle.isOn = !valueToggle.isOn;
			}
		}

		public override DebugUIHandlerWidget Next()
		{
			if (WrappersManagerImpl.IsPatched(2075))
			{
				return WrappersManagerImpl.GetPatch(2075).__Gen_Wrap_258(this);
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
