namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerWidget : MonoBehaviour
	{
		[HideInInspector]
		public Color colorDefault = new Color(0.8f, 0.8f, 0.8f, 1f);

		[HideInInspector]
		public Color colorSelected = new Color(0.25f, 0.65f, 0.8f, 1f);

		protected DebugUI.Widget m_Widget;

		public DebugUIHandlerWidget parentUIHandler { get; set; }

		public DebugUIHandlerWidget previousUIHandler { get; set; }

		public DebugUIHandlerWidget nextUIHandler { get; set; }

		protected virtual void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2076))
			{
				WrappersManagerImpl.GetPatch(2076).__Gen_Wrap_12(this);
			}
		}

		internal virtual void SetWidget(DebugUI.Widget widget)
		{
			if (WrappersManagerImpl.IsPatched(715))
			{
				WrappersManagerImpl.GetPatch(715).__Gen_Wrap_7(this, widget);
			}
			else
			{
				m_Widget = widget;
			}
		}

		internal DebugUI.Widget GetWidget()
		{
			if (WrappersManagerImpl.IsPatched(707))
			{
				return WrappersManagerImpl.GetPatch(707).__Gen_Wrap_259(this);
			}
			return m_Widget;
		}

		protected T CastWidget<T>() where T : DebugUI.Widget
		{
			T val = m_Widget as T;
			string text = ((m_Widget == null) ? "null" : m_Widget.GetType().ToString());
			if (val == null)
			{
				throw new InvalidOperationException("Can't cast " + text + " to " + typeof(T));
			}
			return val;
		}

		public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (WrappersManagerImpl.IsPatched(699))
			{
				return WrappersManagerImpl.GetPatch(699).__Gen_Wrap_257(this, fromNext, previous);
			}
			return true;
		}

		public virtual void OnDeselection()
		{
			if (WrappersManagerImpl.IsPatched(696))
			{
				WrappersManagerImpl.GetPatch(696).__Gen_Wrap_12(this);
			}
		}

		public virtual void OnAction()
		{
			if (WrappersManagerImpl.IsPatched(1872))
			{
				WrappersManagerImpl.GetPatch(1872).__Gen_Wrap_12(this);
			}
		}

		public virtual void OnIncrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1875))
			{
				WrappersManagerImpl.GetPatch(1875).__Gen_Wrap_101(this, fast);
			}
		}

		public virtual void OnDecrement(bool fast)
		{
			if (WrappersManagerImpl.IsPatched(1874))
			{
				WrappersManagerImpl.GetPatch(1874).__Gen_Wrap_101(this, fast);
			}
		}

		public virtual DebugUIHandlerWidget Previous()
		{
			if (WrappersManagerImpl.IsPatched(705))
			{
				return WrappersManagerImpl.GetPatch(705).__Gen_Wrap_258(this);
			}
			if (previousUIHandler != null)
			{
				return previousUIHandler;
			}
			if (parentUIHandler != null)
			{
				return parentUIHandler;
			}
			return null;
		}

		public virtual DebugUIHandlerWidget Next()
		{
			if (WrappersManagerImpl.IsPatched(701))
			{
				return WrappersManagerImpl.GetPatch(701).__Gen_Wrap_258(this);
			}
			if (nextUIHandler != null)
			{
				return nextUIHandler;
			}
			if (parentUIHandler != null)
			{
				DebugUIHandlerWidget debugUIHandlerWidget = parentUIHandler;
				while (debugUIHandlerWidget != null)
				{
					DebugUIHandlerWidget debugUIHandlerWidget2 = debugUIHandlerWidget.nextUIHandler;
					if (debugUIHandlerWidget2 != null)
					{
						return debugUIHandlerWidget2;
					}
					debugUIHandlerWidget = debugUIHandlerWidget.parentUIHandler;
				}
			}
			return null;
		}
	}
}
