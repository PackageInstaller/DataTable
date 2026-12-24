namespace UnityEngine.UI.YIUILoopScrollRect
{
	public abstract class LoopScrollRect : LoopScrollRectBase
	{
		[SerializeField]
		internal RectTransform u_CacheRect;

		[SerializeField]
		internal int u_MaxClickCount = 1;

		[SerializeField]
		internal bool u_AutoCancelLast = true;

		[SerializeField]
		internal bool u_RepetitionCancel;

		[NonSerialized]
		[HideInInspector]
		public LoopScrollDataSource dataSource;

		internal int u_StartLine
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(606))
				{
					return WrappersManagerImpl.GetPatch(606).__Gen_Wrap_88(this);
				}
				return StartLine;
			}
		}

		internal int u_CurrentLines
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(610))
				{
					return WrappersManagerImpl.GetPatch(610).__Gen_Wrap_88(this);
				}
				return CurrentLines;
			}
		}

		internal int u_TotalLines
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(612))
				{
					return WrappersManagerImpl.GetPatch(612).__Gen_Wrap_88(this);
				}
				return TotalLines;
			}
		}

		internal int u_EndLine
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(614))
				{
					return WrappersManagerImpl.GetPatch(614).__Gen_Wrap_88(this);
				}
				return Mathf.Min(u_StartLine + u_CurrentLines, u_TotalLines);
			}
		}

		internal int u_ContentConstraintCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(615))
				{
					return WrappersManagerImpl.GetPatch(615).__Gen_Wrap_88(this);
				}
				return contentConstraintCount;
			}
		}

		internal float u_ContentSpacing
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(616))
				{
					return WrappersManagerImpl.GetPatch(616).__Gen_Wrap_15(this);
				}
				return contentSpacing;
			}
		}

		internal int u_ItemStart
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(618))
				{
					return WrappersManagerImpl.GetPatch(618).__Gen_Wrap_88(this);
				}
				return itemTypeStart;
			}
		}

		internal int u_ItemEnd
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(619))
				{
					return WrappersManagerImpl.GetPatch(619).__Gen_Wrap_88(this);
				}
				return itemTypeEnd;
			}
		}

		protected override void ProvideData(Transform transform, int index)
		{
			if (WrappersManagerImpl.IsPatched(620))
			{
				WrappersManagerImpl.GetPatch(620).__Gen_Wrap_184(this, transform, index);
			}
			else
			{
				dataSource?.ProvideData(transform, index);
			}
		}

		protected override void ReleaseData(Transform transform)
		{
			if (WrappersManagerImpl.IsPatched(621))
			{
				WrappersManagerImpl.GetPatch(621).__Gen_Wrap_12(this, transform);
			}
			else
			{
				dataSource?.ReleaseData(transform);
			}
		}

		protected override RectTransform GetFromTempPool(int itemIdx)
		{
			if (WrappersManagerImpl.IsPatched(622))
			{
				return WrappersManagerImpl.GetPatch(622).__Gen_Wrap_185(this, itemIdx);
			}
			RectTransform rectTransform = null;
			bool flag = false;
			if (deletedItemTypeStart > 0)
			{
				deletedItemTypeStart--;
				rectTransform = m_Content.GetChild(0) as RectTransform;
				rectTransform.SetSiblingIndex(itemIdx - itemTypeStart + deletedItemTypeStart);
				flag = true;
			}
			else if (deletedItemTypeEnd > 0)
			{
				deletedItemTypeEnd--;
				rectTransform = m_Content.GetChild(m_Content.childCount - 1) as RectTransform;
				rectTransform.SetSiblingIndex(itemIdx - itemTypeStart + deletedItemTypeStart);
				flag = true;
			}
			else
			{
				rectTransform = prefabSource.GetObject(itemIdx).transform as RectTransform;
				rectTransform.transform.SetParent(m_Content, worldPositionStays: false);
				rectTransform.gameObject.SetActive(value: true);
			}
			if (flag)
			{
				ReleaseData(rectTransform);
			}
			ProvideData(rectTransform, itemIdx);
			return rectTransform;
		}

		protected override void ReturnToTempPool(bool fromStart, int count)
		{
			if (WrappersManagerImpl.IsPatched(624))
			{
				WrappersManagerImpl.GetPatch(624).__Gen_Wrap_186(this, fromStart, count);
			}
			else if (fromStart)
			{
				deletedItemTypeStart += count;
			}
			else
			{
				deletedItemTypeEnd += count;
			}
		}

		protected override void ClearTempPool()
		{
			if (WrappersManagerImpl.IsPatched(625))
			{
				WrappersManagerImpl.GetPatch(625).__Gen_Wrap_11(this);
				return;
			}
			if (deletedItemTypeStart > 0)
			{
				for (int num = deletedItemTypeStart - 1; num >= 0; num--)
				{
					prefabSource.ReturnObject(m_Content.GetChild(num));
				}
				deletedItemTypeStart = 0;
			}
			if (deletedItemTypeEnd > 0)
			{
				int num2 = m_Content.childCount - deletedItemTypeEnd;
				for (int num3 = m_Content.childCount - 1; num3 >= num2; num3--)
				{
					prefabSource.ReturnObject(m_Content.GetChild(num3));
				}
				deletedItemTypeEnd = 0;
			}
		}

		public void <>iFixBaseProxy_ReleaseData(Transform P0)
		{
			base.ReleaseData(P0);
		}
	}
}
