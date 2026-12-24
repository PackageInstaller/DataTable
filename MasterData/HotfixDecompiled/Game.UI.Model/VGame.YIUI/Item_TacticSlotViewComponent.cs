namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_TacticSlotViewComponent : Entity, IAwake
	{
		private RectTransform m_RT_SizeRectTransform;

		private RectTransform m_RT_RootRectTransform;

		public Transform uiTransform;

		public int dataIndex;

		public RectTransform RT_SizeRectTransform
		{
			get
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_RT_SizeRectTransform) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0093;
					case 4:
						m_RT_SizeRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Size"));
						goto IL_0093;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 2 : 1);
						break;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					case 0:
						{
							return m_RT_SizeRectTransform;
						}
						IL_0093:
						num = 0;
						break;
					}
				}
			}
		}

		public RectTransform RT_RootRectTransform
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						if ((UnityEngine.Object)(m_RT_RootRectTransform) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0048;
					case 0:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((!(UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null)) ? 1 : 0);
						break;
					case 3:
						m_RT_RootRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root"));
						goto IL_0048;
					case 4:
						{
							return m_RT_RootRectTransform;
						}
						IL_0048:
						num = 4;
						break;
					}
				}
			}
		}

		public Item_TacticSlotViewComponent BindTrans(Transform trans, int dataIndex = 0)
		{
			((Item_TacticSlotViewComponent)(this)).DestroyWidget();
			uiTransform = trans;
			this.dataIndex = dataIndex;
			return this;
		}

		public void DestroyWidget()
		{
			m_RT_SizeRectTransform = null;
			m_RT_RootRectTransform = null;
			uiTransform = null;
			dataIndex = 0;
		}
	}
}
