namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public sealed class NestedLoopHorizontalScrollRect : UnityEngine.UI.YIUILoopScrollRect.LoopHorizontalScrollRect
	{
		private UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase m_ParentScroll;

		private bool m_ForwardToParent;

		public override void OnBeginDrag(PointerEventData eventData)
		{
			int num = 2;
			NestedLoopHorizontalScrollRect nestedLoopHorizontalScrollRect3 = default;
			int forwardToParent = default;
			NestedLoopHorizontalScrollRect nestedLoopHorizontalScrollRect2 = default;
			while (true)
			{
				NestedLoopHorizontalScrollRect nestedLoopHorizontalScrollRect;
				int num2;
				switch (num)
				{
				case 4:
					nestedLoopHorizontalScrollRect3.m_ForwardToParent = (byte)forwardToParent != 0;
					num = ((!m_ForwardToParent) ? 5 : 3);
					continue;
				case 1:
					nestedLoopHorizontalScrollRect = nestedLoopHorizontalScrollRect2;
					num2 = 0;
					goto IL_00ca;
				case 0:
					nestedLoopHorizontalScrollRect = nestedLoopHorizontalScrollRect2;
					num2 = (((NestedLoopHorizontalScrollRect)(this)).TryGetParentScroll() ? 1 : 0);
					goto IL_00ca;
				case 3:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(m_ParentScroll)).OnBeginDrag((PointerEventData)(eventData));
					return;
				case 5:
					{
						((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(this)).OnBeginDrag((PointerEventData)(eventData));
						return;
					}
					IL_00ca:
					forwardToParent = num2;
					nestedLoopHorizontalScrollRect3 = nestedLoopHorizontalScrollRect;
					num = 4;
					continue;
				}
				if (NestedLoopHorizontalScrollRect.IsVertical(((((PointerEventData)(eventData)).position) - (((PointerEventData)(eventData)).pressPosition))))
				{
					nestedLoopHorizontalScrollRect2 = this;
					num = 0;
				}
				else
				{
					nestedLoopHorizontalScrollRect2 = this;
					num = 1;
				}
			}
		}

		public override void OnDrag(PointerEventData eventData)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(m_ParentScroll)).OnDrag((PointerEventData)(eventData));
					return;
				default:
					num = (m_ForwardToParent ? 0 : 1);
					break;
				case 1:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(this)).OnDrag((PointerEventData)(eventData));
					return;
				}
			}
		}

		public override void OnEndDrag(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!m_ForwardToParent) ? 1 : 2);
					break;
				case 2:
					m_ForwardToParent = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(m_ParentScroll)).OnEndDrag((PointerEventData)(eventData));
					return;
				case 1:
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(this)).OnEndDrag((PointerEventData)(eventData));
					return;
				}
			}
		}

		private bool TryGetParentScroll()
		{
			int num = 1;
			Transform transform = default;
			UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase loopScrollRectBase = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null)) ? 0 : 5);
					break;
				default:
					num = ((!(UnityEngine.Object)(m_ParentScroll) != (UnityEngine.Object)(null)) ? 7 : 6);
					break;
				case 4:
					transform = ((Transform)(transform)).parent;
					goto IL_0101;
				case 2:
					m_ParentScroll = loopScrollRectBase;
					return (byte)(1) != 0;
				case 5:
					loopScrollRectBase = ((UnityEngine.Component)(transform)).GetComponent<UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase>();
					if (!(UnityEngine.Object)(loopScrollRectBase) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_00d2;
				case 3:
					if (((Behaviour)(loopScrollRectBase)).isActiveAndEnabled)
					{
						num = 2;
						break;
					}
					goto IL_00d2;
				case 7:
					transform = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
					goto IL_0101;
				case 6:
					return (byte)(1) != 0;
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_00d2:
					num = 4;
					break;
					IL_0101:
					num = 8;
					break;
				}
			}
		}

		private static bool IsVertical(Vector2 delta)
		{
			return Mathf.Abs((delta.y)) > Mathf.Abs((delta.x));
		}
	}
}
