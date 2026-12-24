namespace UnityEngine.UI.YIUILoopScrollRect
{
	public abstract class LoopScrollRectMulti : LoopScrollRectBase
	{
		[NonSerialized]
		[HideInInspector]
		public LoopScrollMultiDataSource dataSource;

		protected override void ProvideData(Transform transform, int index)
		{
			if (WrappersManagerImpl.IsPatched(766))
			{
				WrappersManagerImpl.GetPatch(766).__Gen_Wrap_184(this, transform, index);
			}
			else
			{
				dataSource.ProvideData(transform, index);
			}
		}

		protected override RectTransform GetFromTempPool(int itemIdx)
		{
			if (WrappersManagerImpl.IsPatched(767))
			{
				return WrappersManagerImpl.GetPatch(767).__Gen_Wrap_185(this, itemIdx);
			}
			RectTransform rectTransform = prefabSource.GetObject(itemIdx).transform as RectTransform;
			rectTransform.transform.SetParent(m_Content, worldPositionStays: false);
			rectTransform.gameObject.SetActive(value: true);
			ProvideData(rectTransform, itemIdx);
			return rectTransform;
		}

		protected override void ReturnToTempPool(bool fromStart, int count)
		{
			if (WrappersManagerImpl.IsPatched(768))
			{
				WrappersManagerImpl.GetPatch(768).__Gen_Wrap_186(this, fromStart, count);
				return;
			}
			if (fromStart)
			{
				for (int num = count - 1; num >= 0; num--)
				{
					prefabSource.ReturnObject(m_Content.GetChild(num));
				}
				return;
			}
			int num2 = m_Content.childCount - count;
			for (int num3 = m_Content.childCount - 1; num3 >= num2; num3--)
			{
				prefabSource.ReturnObject(m_Content.GetChild(num3));
			}
		}

		protected override void ClearTempPool()
		{
			if (WrappersManagerImpl.IsPatched(769))
			{
				WrappersManagerImpl.GetPatch(769).__Gen_Wrap_11(this);
			}
		}
	}
}
