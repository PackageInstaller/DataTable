namespace YIUIFramework
{
	[AddComponentMenu("YIUI/CScrollViewOneCenter")]
	[RequireComponent(typeof(ScrollRect))]
	public class CScrollViewOneCenter : MonoBehaviour, IEndDragHandler, IEventSystemHandler, IDragHandler, IBeginDragHandler
	{
		public enum ScrollDirection
		{
			Horizontal,
			Vertical
		}

		public bool canDrag;

		public ScrollDirection Dir;

		public bool playOnAwake;

		public float smoothTime = 0.2f;

		public float centerScale = 1f;

		public float otherScale = 0.8f;

		[Range(0f, 1f)]
		public float centerRange = 0.5f;

		[Tooltip("松手时速度超过此阈值，将按速度方向翻到下一个/上一个Item")]
		public float velocityThreshold = 200f;

		private ScrollRect scrollView;

		private Transform scrollViewContent;

		private List<float> childrenPos = new List<float>();

		private float targetPos;

		private List<RectTransform> childRectList = new List<RectTransform>();

		private bool isInit;

		[SerializeField]
		private int curCenterChildIndex = -1;

		private float viewportSize = 1f;

		public int CurCenterChildIndex
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1528))
				{
					return WrappersManagerImpl.GetPatch(1528).__Gen_Wrap_88(this);
				}
				return curCenterChildIndex;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1529))
				{
					WrappersManagerImpl.GetPatch(1529).__Gen_Wrap_18(this, value);
				}
				else if (curCenterChildIndex != value)
				{
					curCenterChildIndex = value;
					UnityEngine.Debug.Log($"滚动到第：{curCenterChildIndex}个，物体名称：{childRectList[curCenterChildIndex]}");
					scrollCallback?.Invoke(curCenterChildIndex, childRectList[curCenterChildIndex]);
				}
			}
		}

		public event Action<int, RectTransform> scrollCallback;

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(1530))
			{
				WrappersManagerImpl.GetPatch(1530).__Gen_Wrap_11(this);
				return;
			}
			scrollView = GetComponent<ScrollRect>();
			scrollViewContent = scrollView.content;
			if (playOnAwake)
			{
				Init();
			}
		}

		public void ManualStart()
		{
			if (WrappersManagerImpl.IsPatched(1543))
			{
				WrappersManagerImpl.GetPatch(1543).__Gen_Wrap_11(this);
			}
			else
			{
				Init();
			}
		}

		private void Init()
		{
			if (WrappersManagerImpl.IsPatched(1531))
			{
				WrappersManagerImpl.GetPatch(1531).__Gen_Wrap_11(this);
				return;
			}
			childrenPos.Clear();
			childRectList.Clear();
			LayoutGroup component = scrollViewContent.GetComponent<LayoutGroup>();
			if (component == null)
			{
				enabled = false;
			}
			foreach (RectTransform item in scrollViewContent)
			{
				childRectList.Add(item);
			}
			scrollView.movementType = ScrollRect.MovementType.Unrestricted;
			float num = 0f;
			RectTransform component2 = scrollView.GetComponent<RectTransform>();
			viewportSize = ((Dir == ScrollDirection.Horizontal) ? component2.rect.width : component2.rect.height);
			if (viewportSize <= 0f)
			{
				viewportSize = 1f;
			}
			switch (Dir)
			{
			case ScrollDirection.Horizontal:
				if (component is HorizontalLayoutGroup)
				{
					float num4 = scrollView.GetComponent<RectTransform>().rect.width * 0.5f - GetChildItemWidth(0) * 0.5f;
					num = (component as HorizontalLayoutGroup).spacing;
					childrenPos.Add(num4);
					for (int k = 1; k < childRectList.Count; k++)
					{
						num4 -= GetChildItemWidth(k) * 0.5f + GetChildItemWidth(k - 1) * 0.5f + num;
						childrenPos.Add(num4);
					}
				}
				else if (component is GridLayoutGroup)
				{
					GridLayoutGroup gridLayoutGroup2 = component as GridLayoutGroup;
					float num5 = scrollView.GetComponent<RectTransform>().rect.width * 0.5f - gridLayoutGroup2.cellSize.x * 0.5f;
					childrenPos.Add(num5);
					for (int l = 0; l < childRectList.Count - 1; l++)
					{
						num5 -= gridLayoutGroup2.cellSize.x + gridLayoutGroup2.spacing.x;
						childrenPos.Add(num5);
					}
				}
				break;
			case ScrollDirection.Vertical:
				if (component is VerticalLayoutGroup)
				{
					float num2 = (0f - scrollView.GetComponent<RectTransform>().rect.height) * 0.5f + GetChildItemHeight(0) * 0.5f;
					num = (component as VerticalLayoutGroup).spacing;
					childrenPos.Add(num2);
					for (int i = 1; i < childRectList.Count; i++)
					{
						num2 += GetChildItemHeight(i) * 0.5f + GetChildItemHeight(i - 1) * 0.5f + num;
						childrenPos.Add(num2);
					}
				}
				else if (component is GridLayoutGroup)
				{
					GridLayoutGroup gridLayoutGroup = component as GridLayoutGroup;
					float num3 = (0f - scrollView.GetComponent<RectTransform>().rect.height) * 0.5f + gridLayoutGroup.cellSize.y * 0.5f;
					childrenPos.Add(num3);
					for (int j = 1; j < childRectList.Count; j++)
					{
						num3 += gridLayoutGroup.cellSize.y + gridLayoutGroup.spacing.y;
						childrenPos.Add(num3);
					}
				}
				break;
			}
			EndDragScroll();
			isInit = true;
		}

		public void SetCellScale()
		{
			if (WrappersManagerImpl.IsPatched(1538))
			{
				WrappersManagerImpl.GetPatch(1538).__Gen_Wrap_11(this);
			}
			else if (childrenPos != null && childrenPos.Count != 0 && childRectList != null)
			{
				float currentPos = ((Dir == ScrollDirection.Horizontal) ? scrollViewContent.localPosition.x : scrollViewContent.localPosition.y);
				ScaleByContentPos(currentPos);
			}
		}

		private void ScaleByContentPos(float currentPos)
		{
			if (WrappersManagerImpl.IsPatched(1539))
			{
				WrappersManagerImpl.GetPatch(1539).__Gen_Wrap_16(this, currentPos);
			}
			else
			{
				if (childrenPos.Count != childRectList.Count)
				{
					return;
				}
				float num = Mathf.Clamp01(centerRange) * viewportSize;
				for (int i = 0; i < childRectList.Count; i++)
				{
					float num2 = Mathf.Abs(childrenPos[i] - currentPos);
					if (num2 <= num)
					{
						float t = ((num <= 0f) ? 1f : Mathf.Clamp01(num2 / num));
						float t2 = Mathf.SmoothStep(0f, 1f, t);
						float num3 = Mathf.Lerp(centerScale, otherScale, t2);
						childRectList[i].localScale = Vector3.one * num3;
					}
					else
					{
						childRectList[i].localScale = Vector3.one * otherScale;
					}
				}
			}
		}

		private void ApplyFinalTwoStepScales()
		{
			if (WrappersManagerImpl.IsPatched(1536))
			{
				WrappersManagerImpl.GetPatch(1536).__Gen_Wrap_11(this);
			}
			else
			{
				if (childRectList == null || childRectList.Count == 0)
				{
					return;
				}
				for (int i = 0; i < childRectList.Count; i++)
				{
					if (i == curCenterChildIndex)
					{
						childRectList[i].localScale = Vector3.one * centerScale;
					}
					else
					{
						childRectList[i].localScale = Vector3.one * otherScale;
					}
				}
			}
		}

		private float GetChildItemWidth(int index)
		{
			if (WrappersManagerImpl.IsPatched(1532))
			{
				return WrappersManagerImpl.GetPatch(1532).__Gen_Wrap_116(this, index);
			}
			return childRectList[index].sizeDelta.x;
		}

		private float GetChildItemHeight(int index)
		{
			if (WrappersManagerImpl.IsPatched(1533))
			{
				return WrappersManagerImpl.GetPatch(1533).__Gen_Wrap_116(this, index);
			}
			return childRectList[index].sizeDelta.y;
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1544))
			{
				WrappersManagerImpl.GetPatch(1544).__Gen_Wrap_12(this, eventData);
			}
			else if (canDrag)
			{
				DragScroll();
			}
		}

		private void DragScroll()
		{
			if (WrappersManagerImpl.IsPatched(1545))
			{
				WrappersManagerImpl.GetPatch(1545).__Gen_Wrap_11(this);
				return;
			}
			switch (Dir)
			{
			case ScrollDirection.Horizontal:
				targetPos = FindClosestChildPos(scrollViewContent.localPosition.x);
				break;
			case ScrollDirection.Vertical:
				targetPos = FindClosestChildPos(scrollViewContent.localPosition.y);
				break;
			}
			SetCellScale();
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1546))
			{
				WrappersManagerImpl.GetPatch(1546).__Gen_Wrap_12(this, eventData);
			}
			else if (canDrag)
			{
				EndDragScroll();
			}
		}

		private void EndDragScroll()
		{
			if (WrappersManagerImpl.IsPatched(1534))
			{
				WrappersManagerImpl.GetPatch(1534).__Gen_Wrap_11(this);
				return;
			}
			float num = ((Dir == ScrollDirection.Horizontal) ? scrollView.velocity.x : scrollView.velocity.y);
			scrollView.StopMovement();
			scrollViewContent.DOKill();
			float currentPos = ((Dir == ScrollDirection.Horizontal) ? scrollViewContent.localPosition.x : scrollViewContent.localPosition.y);
			targetPos = FindClosestChildPos(currentPos);
			if (Mathf.Abs(num) > velocityThreshold && childrenPos.Count > 1)
			{
				int num2 = curCenterChildIndex;
				num2 = ((Dir != ScrollDirection.Horizontal) ? (num2 + ((num > 0f) ? 1 : (-1))) : (num2 + ((num < 0f) ? 1 : (-1))));
				num2 = (CurCenterChildIndex = Mathf.Clamp(num2, 0, childrenPos.Count - 1));
				targetPos = childrenPos[num2];
			}
			switch (Dir)
			{
			case ScrollDirection.Horizontal:
				if (smoothTime <= 0f)
				{
					scrollViewContent.localPosition = new Vector3(targetPos, scrollViewContent.localPosition.y, scrollViewContent.localPosition.z);
					ApplyFinalTwoStepScales();
					break;
				}
				scrollViewContent.DOLocalMoveX(targetPos, smoothTime).OnUpdate(() =>
				{
					SetCellScale();
				}).OnComplete(() =>
				{
					ApplyFinalTwoStepScales();
				});
				break;
			case ScrollDirection.Vertical:
				if (smoothTime <= 0f)
				{
					scrollViewContent.localPosition = new Vector3(scrollViewContent.localPosition.x, targetPos, scrollViewContent.localPosition.z);
					ApplyFinalTwoStepScales();
					break;
				}
				scrollViewContent.DOLocalMoveY(targetPos, smoothTime).OnUpdate(() =>
				{
					SetCellScale();
				}).OnComplete(() =>
				{
					ApplyFinalTwoStepScales();
				});
				break;
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(1547))
			{
				WrappersManagerImpl.GetPatch(1547).__Gen_Wrap_12(this, eventData);
			}
			else if (canDrag)
			{
				scrollViewContent.DOKill();
				for (int i = 0; i < childRectList.Count; i++)
				{
					childRectList[i].DOKill();
				}
			}
		}

		private float FindClosestChildPos(float currentPos)
		{
			if (WrappersManagerImpl.IsPatched(1535))
			{
				return WrappersManagerImpl.GetPatch(1535).__Gen_Wrap_45(this, currentPos);
			}
			float result = 0f;
			float num = float.PositiveInfinity;
			int num2 = -1;
			for (int i = 0; i < childrenPos.Count; i++)
			{
				float num3 = childrenPos[i];
				float num4 = Mathf.Abs(num3 - currentPos);
				if (!(num4 < num))
				{
					break;
				}
				num = num4;
				result = num3;
				num2 = i;
			}
			CurCenterChildIndex = num2;
			return result;
		}

		public void ScrollToNext()
		{
			if (WrappersManagerImpl.IsPatched(1548))
			{
				WrappersManagerImpl.GetPatch(1548).__Gen_Wrap_11(this);
			}
			else if (isInit)
			{
				int num = CurCenterChildIndex;
				num = ++num % childRectList.Count;
				if (num >= 0 && num < childRectList.Count && num != CurCenterChildIndex)
				{
					ScrollToIndex(num);
				}
			}
		}

		public void ScrollToPrev()
		{
			if (WrappersManagerImpl.IsPatched(1554))
			{
				WrappersManagerImpl.GetPatch(1554).__Gen_Wrap_11(this);
			}
			else if (isInit)
			{
				int num = CurCenterChildIndex;
				if (--num < 0)
				{
					num = childRectList.Count - 1;
				}
				if (num >= 0 && num < childRectList.Count && num != CurCenterChildIndex)
				{
					ScrollToIndex(num);
				}
			}
		}

		private void ScrollToIndex(int index)
		{
			if (WrappersManagerImpl.IsPatched(1549))
			{
				WrappersManagerImpl.GetPatch(1549).__Gen_Wrap_18(this, index);
			}
			else
			{
				if (!isInit)
				{
					return;
				}
				float num = childrenPos[index];
				scrollView.StopMovement();
				scrollViewContent.DOKill();
				for (int i = 0; i < childRectList.Count; i++)
				{
					childRectList[i].DOKill();
				}
				CurCenterChildIndex = index;
				if (smoothTime <= 0f)
				{
					if (Dir == ScrollDirection.Horizontal)
					{
						scrollViewContent.localPosition = new Vector3(num, scrollViewContent.localPosition.y, scrollViewContent.localPosition.z);
					}
					else
					{
						scrollViewContent.localPosition = new Vector3(scrollViewContent.localPosition.x, num, scrollViewContent.localPosition.z);
					}
					SetCellScale();
					ApplyFinalTwoStepScales();
				}
				else if (Dir == ScrollDirection.Horizontal)
				{
					scrollViewContent.DOLocalMoveX(num, smoothTime).OnUpdate(() =>
					{
						SetCellScale();
					}).OnComplete(() =>
					{
						ApplyFinalTwoStepScales();
					});
				}
				else
				{
					scrollViewContent.DOLocalMoveY(num, smoothTime).OnUpdate(() =>
					{
						SetCellScale();
					}).OnComplete(() =>
					{
						ApplyFinalTwoStepScales();
					});
				}
			}
		}
	}
}
