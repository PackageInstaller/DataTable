namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerPanel : MonoBehaviour
	{
		public Text nameLabel;

		public ScrollRect scrollRect;

		public RectTransform viewport;

		public DebugUIHandlerCanvas Canvas;

		private RectTransform m_ScrollTransform;

		private RectTransform m_ContentTransform;

		private RectTransform m_MaskTransform;

		private DebugUIHandlerWidget m_ScrollTarget;

		protected internal DebugUI.Panel m_Panel;

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(1967))
			{
				WrappersManagerImpl.GetPatch(1967).__Gen_Wrap_12(this);
				return;
			}
			m_ScrollTransform = scrollRect.GetComponent<RectTransform>();
			m_ContentTransform = GetComponent<DebugUIHandlerContainer>().contentHolder;
			m_MaskTransform = GetComponentInChildren<Mask>(includeInactive: true).rectTransform;
		}

		internal void SetPanel(DebugUI.Panel panel)
		{
			if (WrappersManagerImpl.IsPatched(1864))
			{
				WrappersManagerImpl.GetPatch(1864).__Gen_Wrap_7(this, panel);
				return;
			}
			m_Panel = panel;
			nameLabel.text = panel.displayName;
		}

		internal DebugUI.Panel GetPanel()
		{
			if (WrappersManagerImpl.IsPatched(1968))
			{
				return WrappersManagerImpl.GetPatch(1968).__Gen_Wrap_191(this);
			}
			return m_Panel;
		}

		public void SelectNextItem()
		{
			if (WrappersManagerImpl.IsPatched(1969))
			{
				WrappersManagerImpl.GetPatch(1969).__Gen_Wrap_12(this);
			}
			else
			{
				Canvas.SelectNextPanel();
			}
		}

		public void SelectPreviousItem()
		{
			if (WrappersManagerImpl.IsPatched(1970))
			{
				WrappersManagerImpl.GetPatch(1970).__Gen_Wrap_12(this);
			}
			else
			{
				Canvas.SelectPreviousPanel();
			}
		}

		public void OnScrollbarClicked()
		{
			if (WrappersManagerImpl.IsPatched(1971))
			{
				WrappersManagerImpl.GetPatch(1971).__Gen_Wrap_12(this);
			}
			else
			{
				DebugManager.instance.SetScrollTarget(null);
			}
		}

		internal void SetScrollTarget(DebugUIHandlerWidget target)
		{
			if (WrappersManagerImpl.IsPatched(698))
			{
				WrappersManagerImpl.GetPatch(698).__Gen_Wrap_7(this, target);
			}
			else
			{
				m_ScrollTarget = target;
			}
		}

		internal void UpdateScroll()
		{
			if (WrappersManagerImpl.IsPatched(1876))
			{
				WrappersManagerImpl.GetPatch(1876).__Gen_Wrap_12(this);
			}
			else if (!(m_ScrollTarget == null))
			{
				RectTransform component = m_ScrollTarget.GetComponent<RectTransform>();
				float yPosInScroll = GetYPosInScroll(component);
				float num = (GetYPosInScroll(m_MaskTransform) - yPosInScroll) / (m_ContentTransform.rect.size.y - m_ScrollTransform.rect.size.y);
				float value = scrollRect.verticalNormalizedPosition - num;
				value = Mathf.Clamp01(value);
				scrollRect.verticalNormalizedPosition = Mathf.Lerp(scrollRect.verticalNormalizedPosition, value, Time.deltaTime * 10f);
			}
		}

		private float GetYPosInScroll(RectTransform target)
		{
			if (WrappersManagerImpl.IsPatched(1877))
			{
				return WrappersManagerImpl.GetPatch(1877).__Gen_Wrap_400(this, target);
			}
			Vector3 vector = new Vector3((0.5f - target.pivot.x) * target.rect.size.x, (0.5f - target.pivot.y) * target.rect.size.y, 0f);
			Vector3 position = target.localPosition + vector;
			Vector3 position2 = target.parent.TransformPoint(position);
			return m_ScrollTransform.TransformPoint(position2).y;
		}

		internal DebugUIHandlerWidget GetFirstItem()
		{
			if (WrappersManagerImpl.IsPatched(1867))
			{
				return WrappersManagerImpl.GetPatch(1867).__Gen_Wrap_258(this);
			}
			return GetComponent<DebugUIHandlerContainer>().GetFirstItem();
		}

		public void ResetDebugManager()
		{
			if (WrappersManagerImpl.IsPatched(1972))
			{
				WrappersManagerImpl.GetPatch(1972).__Gen_Wrap_12(this);
			}
			else
			{
				DebugManager.instance.Reset();
			}
		}
	}
}
