namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerFoldout : DebugUIHandlerWidget
	{
		public Text nameLabel;

		public UIFoldout valueToggle;

		private DebugUI.Foldout m_Field;

		private DebugUIHandlerContainer m_Container;

		private const float k_FoldoutXOffset = 215f;

		private const float k_XOffset = 230f;

		internal override void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(1923))
			{
				WrappersManagerImpl.GetPatch(1923).__Gen_Wrap_7(this, widget);
				return;
			}
			base.SetWidget(widget);
			m_Field = CastWidget<DebugUI.Foldout>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			nameLabel.text = m_Field.displayName;
			int num = m_Field.columnLabels?.Length ?? 0;
			float num2 = ((num > 0) ? (230f / (float)num) : 0f);
			for (int i = 0; i < num; i++)
			{
				GameObject gameObject = Object.Instantiate(nameLabel.gameObject, GetComponent<DebugUIHandlerContainer>().contentHolder);
				gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
				RectTransform obj = gameObject.transform as RectTransform;
				RectTransform rectTransform = nameLabel.transform as RectTransform;
				Vector2 anchorMax = (obj.anchorMin = new Vector2(0f, 1f));
				obj.anchorMax = anchorMax;
				obj.sizeDelta = new Vector2(100f, 26f);
				Vector3 vector2 = rectTransform.anchoredPosition;
				vector2.x += (float)(i + 1) * num2 + 215f;
				obj.anchoredPosition = vector2;
				obj.pivot = new Vector2(0f, 0.5f);
				obj.eulerAngles = new Vector3(0f, 0f, 13f);
				Text component = gameObject.GetComponent<Text>();
				component.fontSize = 15;
				component.text = m_Field.columnLabels[i];
			}
			UpdateValue();
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(1925))
			{
				return WrappersManagerImpl.GetPatch(1925).__Gen_Wrap_257(this, fromNext, previous);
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
			if (WrappersManagerImpl.IsPatched(1926))
			{
				WrappersManagerImpl.GetPatch(1926).__Gen_Wrap_12(this);
			}
			else
			{
				nameLabel.color = colorDefault;
			}
		}

		public override void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1927))
			{
				WrappersManagerImpl.GetPatch(1927).__Gen_Wrap_101(this, fast);
				return;
			}
			m_Field.SetValue(value: true);
			UpdateValue();
		}

		public override void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1928))
			{
				WrappersManagerImpl.GetPatch(1928).__Gen_Wrap_101(this, fast);
				return;
			}
			m_Field.SetValue(value: false);
			UpdateValue();
		}

		public override void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(1929))
			{
				WrappersManagerImpl.GetPatch(1929).__Gen_Wrap_12(this);
				return;
			}
			bool value = !m_Field.GetValue();
			m_Field.SetValue(value);
			UpdateValue();
		}

		private void UpdateValue()
		{
			if (WrappersManagerImpl.IsPatched(1924))
			{
				WrappersManagerImpl.GetPatch(1924).__Gen_Wrap_12(this);
			}
			else
			{
				valueToggle.isOn = m_Field.GetValue();
			}
		}

		public override DebugUIHandlerWidget Next()
		{
			if (WrappersManagerImpl.IsPatched(1930))
			{
				return WrappersManagerImpl.GetPatch(1930).__Gen_Wrap_258(this);
			}
			if (!m_Field.GetValue() || m_Container == null)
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
