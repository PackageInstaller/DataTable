namespace UnityEngine.UI
{
	public abstract class LoopScrollRect : LoopScrollRectBase
	{
		[NonSerialized]
		[HideInInspector]
		public LoopScrollDataSourceInstance dataSource = new LoopScrollDataSourceInstance();

		protected override void ProvideData(Transform transform, int index)
		{
			((LoopScrollDataSourceInstance)(dataSource)).ProvideData((Transform)(transform), (index));
		}

		protected override void ReleaseData(Transform transform)
		{
			((LoopScrollDataSourceInstance)(dataSource)).ReleaseData((Transform)(transform));
		}

		protected override RectTransform GetFromTempPool(int itemIdx)
		{
			int num = 3;
			RectTransform rectTransform = default;
			while (true)
			{
				switch (num)
				{
				default:
					rectTransform = null;
					num = ((deletedItemTypeStart <= 0) ? 4 : 2);
					break;
				case 5:
					rectTransform = ((GameObject)(((LoopScrollPrefabSourceInstance)(prefabSource)).GetObject((itemIdx)))).transform as RectTransform;
					((Transform)(((UnityEngine.Component)(rectTransform)).transform)).SetParent((Transform)(m_Content), (((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0043;
				case 1:
					deletedItemTypeEnd -= ExprUtility.Xor((-2097817526), (-2097817525));
					rectTransform = ((Transform)(m_Content)).GetChild((((Transform)(m_Content)).childCount - (1))) as RectTransform;
					((Transform)(rectTransform)).SetSiblingIndex((itemIdx - itemTypeStart + deletedItemTypeStart));
					goto IL_0043;
				case 2:
					deletedItemTypeStart = ExprUtility.Subtract((deletedItemTypeStart), (1));
					rectTransform = ((Transform)(m_Content)).GetChild((0)) as RectTransform;
					((Transform)(rectTransform)).SetSiblingIndex((ExprUtility.Add((ExprUtility.Subtract((itemIdx), (itemTypeStart))), (deletedItemTypeStart))));
					goto IL_0043;
				case 4:
					num = ((deletedItemTypeEnd > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 5);
					break;
				case 0:
					{
						((LoopScrollRectBase)(this)).ProvideData((Transform)(rectTransform), (itemIdx));
						return rectTransform;
					}
					IL_0043:
					num = 0;
					break;
				}
			}
		}

		protected override void ReturnToTempPool(bool fromStart, int count)
		{
			switch ((!fromStart) ? 1 : 0)
			{
			default:
				deletedItemTypeStart = ExprUtility.Add((deletedItemTypeStart), (count));
				break;
			case 1:
				deletedItemTypeEnd += count;
				break;
			}
		}

		protected override void ClearTempPool()
		{
			int num = 9;
			int num2 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = deletedItemTypeStart - (1);
					goto IL_0056;
				case 4:
					if (deletedItemTypeEnd > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					return;
				case 0:
					((LoopScrollRectBase)(this)).ReleaseData((Transform)(((UnityEngine.Component)(((Transform)(m_Content)).GetChild((num3)))).transform));
					((LoopScrollPrefabSourceInstance)(prefabSource)).ReturnObject((Transform)(((Transform)(m_Content)).GetChild((num3))), (((byte)(0))) != 0);
					num3 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01ce;
				default:
					if (deletedItemTypeStart > 0)
					{
						num = 3;
						break;
					}
					goto IL_004e;
				case 7:
					deletedItemTypeStart = 0;
					goto IL_004e;
				case 5:
					num = ((num3 >= num4) ? 0 : 2);
					break;
				case 6:
					((LoopScrollRectBase)(this)).ReleaseData((Transform)(((UnityEngine.Component)(((Transform)(m_Content)).GetChild((num2)))).transform));
					((LoopScrollPrefabSourceInstance)(prefabSource)).ReturnObject((Transform)(((Transform)(m_Content)).GetChild((num2))), (((byte)(0))) != 0);
					num2 -= 1;
					goto IL_0056;
				case 1:
					num4 = ExprUtility.Subtract((((Transform)(m_Content)).childCount), (deletedItemTypeEnd));
					num3 = ((Transform)(m_Content)).childCount - (1);
					goto IL_01ce;
				case 8:
					num = ((num2 < 0) ? 7 : 6);
					break;
				case 2:
					{
						deletedItemTypeEnd = 0;
						return;
					}
					IL_01ce:
					num = 5;
					break;
					IL_0056:
					num = 8;
					break;
					IL_004e:
					num = 4;
					break;
				}
			}
		}

		public void AddItemRefreshListener(Action<Transform, int> scrollMoveEvent)
		{
						goto __obf_state_30_default;
			__obf_state_30_default:
				if (dataSource == null || scrollMoveEvent == null)
				{
					goto __obf_state_30_0;
				}
				goto IL_0059;
			__obf_state_30_0:
				Log.Error((string)("dataSource or scrollMoveEvent is error!"));
				UnityEngine.Debug.LogError(("dataSource or scrollMoveEvent is error!"));
				goto IL_0059;
			__obf_state_30_2:
				{
					dataSource.scrollMoveEvent = null;
					dataSource.scrollMoveEvent = scrollMoveEvent;
					return;
				}
			IL_0059:
				goto __obf_state_30_2;


		}

		public void AddItemReleaseListener(Action<Transform> releaseEvent)
		{
						goto __obf_state_31_default;
			__obf_state_31_0:
				Log.Error((string)("dataSource or scrollMoveEvent is error!"));
				UnityEngine.Debug.LogError(("dataSource or scrollMoveEvent is error!"));
				goto IL_0051;
			__obf_state_31_default:
				if (dataSource == null || releaseEvent == null)
				{
					goto __obf_state_31_0;
				}
				goto IL_0051;
			__obf_state_31_1:
				{
					dataSource.releaseEvent = null;
					dataSource.releaseEvent = releaseEvent;
					return;
				}
			IL_0051:
				goto __obf_state_31_1;


		}
	}
}
