namespace UnityEngine.Rendering.UI
{
	internal class DebugUIHandlerPersistentCanvas : MonoBehaviour
	{
		public RectTransform panel;

		public RectTransform valuePrefab;

		private List<DebugUIHandlerValue> m_Items = new List<DebugUIHandlerValue>();

		private List<DebugUI.ValueTuple> m_ValueTupleWidgets = new List<DebugUI.ValueTuple>();

		[IDTag(0)]
		internal void Toggle(DebugUI.Value widget, string displayName = null)
		{
			if (WrappersManagerImpl.IsPatched(712))
			{
				WrappersManagerImpl.GetPatch(712).__Gen_Wrap_21(this, widget, displayName);
				return;
			}
			DebugUI.Value widget2 = widget;
			int num = m_Items.FindIndex((DebugUIHandlerValue x) => x.GetWidget() == widget2);
			if (num > -1)
			{
				CoreUtils.Destroy(m_Items[num].gameObject);
				m_Items.RemoveAt(num);
				return;
			}
			DebugUIHandlerValue component = Object.Instantiate(valuePrefab, panel, worldPositionStays: false).gameObject.GetComponent<DebugUIHandlerValue>();
			component.SetWidget(widget2);
			component.nameLabel.text = (string.IsNullOrEmpty(displayName) ? widget2.displayName : displayName);
			m_Items.Add(component);
		}

		[IDTag(1)]
		internal void Toggle(DebugUI.ValueTuple widget, int? forceTupleIndex = null)
		{
			if (WrappersManagerImpl.IsPatched(716))
			{
				WrappersManagerImpl.GetPatch(716).__Gen_Wrap_263(this, widget, forceTupleIndex);
				return;
			}
			DebugUI.ValueTuple widget2 = widget;
			DebugUI.ValueTuple valueTuple = m_ValueTupleWidgets.Find((DebugUI.ValueTuple x) => x == widget2);
			int num = valueTuple?.pinnedElementIndex ?? (-1);
			if (valueTuple != null)
			{
				m_ValueTupleWidgets.Remove(valueTuple);
				Toggle(widget2.values[num]);
			}
			if (forceTupleIndex.HasValue)
			{
				num = forceTupleIndex.Value;
			}
			if (num + 1 < widget2.numElements)
			{
				widget2.pinnedElementIndex = num + 1;
				string text = widget2.displayName;
				if (widget2.parent is DebugUI.Foldout)
				{
					string[] columnLabels = (widget2.parent as DebugUI.Foldout).columnLabels;
					if (columnLabels != null && widget2.pinnedElementIndex < columnLabels.Length)
					{
						text = text + " (" + columnLabels[widget2.pinnedElementIndex] + ")";
					}
				}
				Toggle(widget2.values[widget2.pinnedElementIndex], text);
				m_ValueTupleWidgets.Add(widget2);
			}
			else
			{
				widget2.pinnedElementIndex = -1;
			}
		}

		internal bool IsEmpty()
		{
			if (WrappersManagerImpl.IsPatched(1973))
			{
				return WrappersManagerImpl.GetPatch(1973).__Gen_Wrap_17(this);
			}
			return m_Items.Count == 0;
		}

		internal void Clear()
		{
			if (WrappersManagerImpl.IsPatched(1974))
			{
				WrappersManagerImpl.GetPatch(1974).__Gen_Wrap_12(this);
				return;
			}
			foreach (DebugUIHandlerValue item in m_Items)
			{
				CoreUtils.Destroy(item.gameObject);
			}
			m_Items.Clear();
		}
	}
}
