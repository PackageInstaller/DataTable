namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_TeamMemberSlotViewComponent : Entity, IAwake
	{
		private RectTransform m_RT_RootRectTransform;

		public Transform uiTransform;

		public int dataIndex;

		public RectTransform RT_RootRectTransform
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 4:
						m_RT_RootRectTransform = TransformFindHelper.FindDeepChild<RectTransform>((GameObject)(((UnityEngine.Component)(uiTransform)).gameObject), (string)("RT_Root"));
						goto IL_0049;
					case 2:
						Log.Error((string)("uiTransform is null."));
						return null;
					default:
						num = ((UnityEngine.Object)(uiTransform) == (UnityEngine.Object)(null) ? 2 : 3);
						break;
					case 3:
						if ((UnityEngine.Object)(m_RT_RootRectTransform) == (UnityEngine.Object)(null))
						{
							num = 4;
							break;
						}
						goto IL_0049;
					case 1:
						{
							return m_RT_RootRectTransform;
						}
						IL_0049:
						num = 1;
						break;
					}
				}
			}
		}

		public Item_TeamMemberSlotViewComponent BindTrans(Transform trans, int dataIndex = 0)
		{
			((Item_TeamMemberSlotViewComponent)(this)).DestroyWidget();
			uiTransform = trans;
			this.dataIndex = dataIndex;
			return this;
		}

		public void DestroyWidget()
		{
			m_RT_RootRectTransform = null;
			uiTransform = null;
			dataIndex = 0;
		}
	}
}
