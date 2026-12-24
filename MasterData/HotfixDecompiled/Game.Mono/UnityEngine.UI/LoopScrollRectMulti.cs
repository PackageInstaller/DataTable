namespace UnityEngine.UI
{
	public abstract class LoopScrollRectMulti : LoopScrollRectBase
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
			RectTransform rectTransform = ((GameObject)(((LoopScrollPrefabSourceInstance)(prefabSource)).GetObject((itemIdx)))).transform as RectTransform;
			((Transform)(((UnityEngine.Component)(rectTransform)).transform)).SetParent((Transform)(m_Content), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((LoopScrollRectBase)(this)).ProvideData((Transform)(rectTransform), (itemIdx));
			return rectTransform;
		}

		protected override void ReturnToTempPool(bool fromStart, int count)
		{
			int num = ((!fromStart) ? 5 : 2);
			int num2 = default;
			int num3 = default;
			int num4 = default;
						goto __obf_state_46_1;
			__obf_state_46_4:
				((LoopScrollRectBase)(this)).ReleaseData((Transform)(((UnityEngine.Component)(((Transform)(m_Content)).GetChild((num2)))).transform));
				((LoopScrollPrefabSourceInstance)(prefabSource)).ReturnObject((Transform)(((Transform)(m_Content)).GetChild((num2))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0134;
			__obf_state_46_0:
				if (num3 < num4)
				{
					return;
				}
				goto __obf_state_46_3;
			__obf_state_46_default:
				num2 = count - (1);
				goto IL_0134;
			__obf_state_46_5:
				num4 = ExprUtility.Subtract((((Transform)(m_Content)).childCount), (count));
				num3 = ((Transform)(m_Content)).childCount - ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00b0;
			__obf_state_46_3:
				((LoopScrollRectBase)(this)).ReleaseData((Transform)(((UnityEngine.Component)(((Transform)(m_Content)).GetChild((num3)))).transform));
				((LoopScrollPrefabSourceInstance)(prefabSource)).ReturnObject((Transform)(((Transform)(m_Content)).GetChild((num3))), (((byte)(0))) != 0);
				num3 = ExprUtility.Subtract((num3), (1));
				goto IL_00b0;
			__obf_state_46_1:
				{
					if (num2 >= 0)
					{
						goto __obf_state_46_4;
					}
					return;
				}
			IL_00b0:
				goto __obf_state_46_0;
			IL_0134:
				goto __obf_state_46_1;


		}

		protected override void ClearTempPool()
		{
		}
	}
}
