namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class DragItemGroup : UIBehaviour
	{
		public string ItemPrefab = "";

		public List<RectTransform> slotRootList = new List<RectTransform>();

		private Canvas _Canvas;

		public Transform DragRoot;

		public Canvas m_Canvas
		{
			get
			{
								goto __obf_state_3_default;
				__obf_state_3_default:
					if ((UnityEngine.Object)(_Canvas) == (UnityEngine.Object)(null))
					{
						goto __obf_state_3_0;
					}
					goto IL_005c;
				__obf_state_3_0:
					_Canvas = DragItemGroup.FindInParents<Canvas>((GameObject)(((UnityEngine.Component)(this)).gameObject));
					goto IL_005c;
				__obf_state_3_2:
					{
						return _Canvas;
					}
				IL_005c:
					goto __obf_state_3_2;


			}
		}

		protected override void Awake()
		{
			((UIBehaviour)(this)).Awake();
			_Canvas = DragItemGroup.FindInParents<Canvas>((GameObject)(((UnityEngine.Component)(this)).gameObject));
		}

		protected override void OnDestroy()
		{
		}

		public Transform CreateItem(DragItemSlot slot)
		{
			int num = 1;
			GameObject gameObject = default;
			DragItem dragItem = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					gameObject = GameObjectPoolHelper.GetObjectFromPool((string)(ItemPrefab), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (5));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 4;
					break;
				case 2:
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(gameObject), (((byte)(1))) != 0);
					Log.Error((string)(ItemPrefab + " is not a DargItem"));
					gameObject = null;
					return null;
				case 4:
					dragItem = ((GameObject)(gameObject)).GetComponent<DragItem>();
					num = ((UnityEngine.Object)(dragItem) == (UnityEngine.Object)(null) ? 2 : 0);
					break;
				default:
					if (!(UnityEngine.Object)(slot.curItem) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return null;
				case 0:
					dragItem.Group = this;
					dragItem.curSlot = slot;
					slot.curItem = dragItem;
					((DragItemSlot)(slot)).SetDefaultPos();
					return ((GameObject)(gameObject)).transform;
				}
			}
		}

		public static T FindInParents<T>(GameObject go) where T : UnityEngine.Component
		{
			if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
			{
				return null;
			}
			T component = go.GetComponent<T>();
			if ((UnityEngine.Object)(component) != (UnityEngine.Object)(null))
			{
				return component;
			}
			Transform transform = ((Transform)(((GameObject)(go)).transform)).parent;
			while ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null) && (UnityEngine.Object)(component) == (UnityEngine.Object)(null))
			{
				component = ((UnityEngine.Component)(transform)).gameObject.GetComponent<T>();
				transform = ((Transform)(transform)).parent;
			}
			return component;
		}

		public void ReinitItem(DragItemSlot slot)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(slot.curItem) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					slot.curItem.Group = this;
					slot.curItem.curSlot = slot;
					((DragItemSlot)(slot)).SetDefaultPos();
					return;
				}
				num = 0;
			}
		}

		public void ReleaseItem(DragItemSlot slot)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(slot.curItem) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((DragItem)(slot.curItem)).FreeRelease();
					slot.curItem.curSlot = null;
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((UnityEngine.Component)(slot.curItem)).gameObject), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					slot.curItem = null;
					return;
				}
				num = 0;
			}
		}

		public void ReleaseItem(DragItem item)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(item.curSlot) != (UnityEngine.Object)(null) ? 0 : 1);
					break;
				case 0:
					((DragItemGroup)(this)).ReleaseItem((DragItemSlot)(item.curSlot));
					return;
				case 1:
					((DragItem)(item)).FreeRelease();
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(((UnityEngine.Component)(item)).gameObject), (((byte)(1))) != 0);
					return;
				}
			}
		}
	}
}
