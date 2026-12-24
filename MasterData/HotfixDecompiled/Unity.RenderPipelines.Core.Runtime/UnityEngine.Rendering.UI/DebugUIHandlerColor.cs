namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerColor : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public UIFoldout valueToggle;

		public Image colorImage;

		public DebugUIHandlerIndirectFloatField fieldR;

		public DebugUIHandlerIndirectFloatField fieldG;

		public DebugUIHandlerIndirectFloatField fieldB;

		public DebugUIHandlerIndirectFloatField fieldA;

		private DebugUI.ColorField m_Field;

		private DebugUIHandlerContainer m_Container;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1881))
			{
				WrappersManagerImpl.GetPatch(1881).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.ColorField>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			nameLabel.text = m_Field.displayName;
			fieldR.getter = () => m_Field.GetValue().r;
			fieldR.setter = (float x) =>
			{
				SetValue(x, r: true);
			};
			fieldR.nextUIHandler = fieldG;
			SetupSettings(fieldR);
			fieldG.getter = () => m_Field.GetValue().g;
			fieldG.setter = (float x) =>
			{
				SetValue(x, r: false, g: true);
			};
			fieldG.previousUIHandler = fieldR;
			fieldG.nextUIHandler = fieldB;
			SetupSettings(fieldG);
			fieldB.getter = () => m_Field.GetValue().b;
			fieldB.setter = (float x) =>
			{
				SetValue(x, r: false, g: false, b: true);
			};
			fieldB.previousUIHandler = fieldG;
			fieldB.nextUIHandler = (m_Field.showAlpha ? fieldA : null);
			SetupSettings(fieldB);
			fieldA.gameObject.SetActive(m_Field.showAlpha);
			fieldA.getter = () => m_Field.GetValue().a;
			fieldA.setter = (float x) =>
			{
				SetValue(x, r: false, g: false, b: false, a: true);
			};
			fieldA.previousUIHandler = fieldB;
			SetupSettings(fieldA);
			UpdateColor();
		}

		private void SetValue(float x, bool r = false, bool g = false, bool b = false, bool a = false)
		{
			if (WrappersManagerImpl.IsPatched(1884))
			{
				WrappersManagerImpl.GetPatch(1884).__Gen_Wrap_700(this, x, r, g, b, a);
				return;
			}
			Color value = m_Field.GetValue();
			if (r)
			{
				value.r = x;
			}
			if (g)
			{
				value.g = x;
			}
			if (b)
			{
				value.b = x;
			}
			if (a)
			{
				value.a = x;
			}
			m_Field.SetValue(value);
			UpdateColor();
		}

		private void SetupSettings(DebugUIHandlerIndirectFloatField field)
		{
			if (WrappersManagerImpl.IsPatched(1886))
			{
				WrappersManagerImpl.GetPatch(1886).__Gen_Wrap_7(this, field);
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
			if (WrappersManagerImpl.IsPatched(1898))
			{
				return WrappersManagerImpl.GetPatch(1898).__Gen_Wrap_257(this, fromNext, previous);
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
			if (WrappersManagerImpl.IsPatched(1899))
			{
				WrappersManagerImpl.GetPatch(1899).__Gen_Wrap_12(this);
			}
			else
			{
				nameLabel.color = colorDefault;
			}
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1900))
			{
				WrappersManagerImpl.GetPatch(1900).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = true;
			}
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1901))
			{
				WrappersManagerImpl.GetPatch(1901).__Gen_Wrap_101(this, fast);
			}
			else
			{
				valueToggle.isOn = false;
			}
		}

		public override void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(1902))
			{
				WrappersManagerImpl.GetPatch(1902).__Gen_Wrap_12(this);
			}
			else
			{
				valueToggle.isOn = !valueToggle.isOn;
			}
		}

		internal void UpdateColor()
		{
			if (WrappersManagerImpl.IsPatched(1885))
			{
				WrappersManagerImpl.GetPatch(1885).__Gen_Wrap_12(this);
			}
			else if (colorImage != null)
			{
				colorImage.color = m_Field.GetValue();
			}
		}

		public override DebugUIHandlerWidget Next()
		{
			if (WrappersManagerImpl.IsPatched(1903))
			{
				return WrappersManagerImpl.GetPatch(1903).__Gen_Wrap_258(this);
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
