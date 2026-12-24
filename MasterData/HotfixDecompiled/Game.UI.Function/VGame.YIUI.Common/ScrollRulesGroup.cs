namespace VGame.YIUI.Common
{
	public sealed class ScrollRulesGroup : ScrollRulesGroupBase, UnityEngine.UI.YIUILoopScrollRect.LoopScrollPrefabSource, UnityEngine.UI.YIUILoopScrollRect.LoopScrollMultiDataSource, UnityEngine.UI.YIUILoopScrollRect.LoopScrollSizeHelper
	{
		private readonly List<(string title, string content)> _contentList = new List<(string, string)>();

		private readonly List<float> _itemHeights = new List<float>();

		private readonly List<float> _itemSizeSum = new List<float>();

		private readonly Queue<Item_Info_Content> _pool = new Queue<Item_Info_Content>();

		private Item_Info_Content _probe;

		private VerticalLayoutGroup _contentLayout;

		private int _paddingTop;

		private unsafe float ItemWidth
		{
			get
			{
				Rect rect = ((RectTransform)(((ScrollRulesGroupBase)(this)).u_ComContentRectTransform)).rect;
				return ((Rect*)((nint)(&rect)))->width;
			}
		}

		protected override void Initialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((ScrollRulesGroupBase)(this)).u_ComScrollViewLoopVerticalScrollRectMulti.prefabSource = this;
					((ScrollRulesGroupBase)(this)).u_ComScrollViewLoopVerticalScrollRectMulti.dataSource = this;
					((ScrollRulesGroupBase)(this)).u_ComScrollViewLoopVerticalScrollRectMulti.sizeHelper = this;
					_contentLayout = ((UnityEngine.Component)(((ScrollRulesGroupBase)(this)).u_ComContentRectTransform)).GetComponent<VerticalLayoutGroup>();
					if ((UnityEngine.Object)(_contentLayout) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					_paddingTop = ((RectOffset)(((LayoutGroup)(_contentLayout)).padding)).top;
					return;
				}
				num = 0;
			}
		}

		public unsafe void SetData(List<(string title, string content)> contentList)
		{
						goto __obf_state_1319_default;
			__obf_state_1319_default:
				_contentList.Clear();
				if (contentList != null)
				{
					goto __obf_state_1319_1;
				}
				goto IL_0048;
			__obf_state_1319_1:
				_contentList.AddRange(contentList);
				goto IL_0048;
			__obf_state_1319_0:
				{
					((ScrollRulesGroup)(this)).MeasureItems();
					Canvas.ForceUpdateCanvases();
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(OwnerRectTransform));
					((ScrollRulesGroup)(this)).ApplyAlignment();
					((ScrollRulesGroupBase)(this)).u_ComScrollViewLoopVerticalScrollRectMulti.totalCount = _contentList.Count;
					((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ScrollRulesGroupBase)(this)).u_ComScrollViewLoopVerticalScrollRectMulti)).RefillCells((ExprUtility.Multiply((-1691519837), (0))), (1913848805));
					object[] array = new object[4];
					array[0] = _contentList.Count;
					array[1] = ((Transform)(((ScrollRulesGroupBase)(this)).u_ComContentRectTransform)).childCount;
					int num2 = 2;
					Rect rect = ((RectTransform)(((ScrollRulesGroupBase)(this)).u_ComContentRectTransform)).rect;
					array[num2] = ((Rect*)((nint)(&rect)))->height;
					int num3 = 3;
					rect = ((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ScrollRulesGroupBase)(this)).u_ComScrollViewLoopVerticalScrollRectMulti)).viewport)).rect;
					array[num3] = ((Rect*)((nint)(&rect)))->height;
					Log.Info((string)(string.Format("[ScrollRules] SetData count={0} child={1} contentH={2} viewH={3}", array)));
					return;
				}
			IL_0048:
				goto __obf_state_1319_0;


		}

		public GameObject GetObject(int index)
		{
			int num = 3;
			Item_Info_Content item_Info_Content2 = default;
			while (true)
			{
				Item_Info_Content item_Info_Content3;
				switch (num)
				{
				case 0:
					item_Info_Content3 = _pool.Dequeue();
					goto IL_006a;
				case 2:
					item_Info_Content3 = ((ScrollRulesGroup)(this)).CreateItem();
					goto IL_006a;
				default:
					num = ((_pool.Count > 0) ? 0 : 2);
					break;
				case 1:
					{
						Item_Info_Content item_Info_Content = item_Info_Content2;
						Log.Info((string)($"[ScrollRules] GetObject index={index} pool={_pool.Count} contentChild={((Transform)(((ScrollRulesGroupBase)(this)).u_ComContentRectTransform)).childCount}"));
						return item_Info_Content.OwnerGameObject;
					}
					IL_006a:
					item_Info_Content2 = item_Info_Content3;
					num = 1;
					break;
				}
			}
		}

		public void ReturnObject(Transform trans)
		{
			Item_Info_Content item_Info_Content = default;
						goto __obf_state_1320_default;
			__obf_state_1320_0:
				if (item_Info_Content == _probe)
				{
					return;
				}
				goto __obf_state_1320_1;
			__obf_state_1320_3:
				item_Info_Content = ScrollRulesGroup.GetItem((Transform)(trans));
				if (item_Info_Content == null)
				{
					return;
				}
				goto __obf_state_1320_0;
			__obf_state_1320_4:
				if (!(UnityEngine.Object)(((Transform)(trans)).parent) == (UnityEngine.Object)(((ScrollRulesGroupBase)(this)).u_ComScrollItemCacheRectTransform))
				{
					goto __obf_state_1320_3;
				}
				return;
			__obf_state_1320_default:
				if (!(UnityEngine.Object)(trans) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1320_4;
				}
				return;
			__obf_state_1320_1:
				((Transform)(trans)).SetParent((Transform)(((ScrollRulesGroupBase)(this)).u_ComScrollItemCacheRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				_pool.Enqueue(item_Info_Content);
				Log.Info((string)($"[ScrollRules] ReturnObject pool={_pool.Count} contentChild={((Transform)(((ScrollRulesGroupBase)(this)).u_ComContentRectTransform)).childCount}"));
				return;


		}

		public void ProvideData(Transform trans, int index)
		{
			Item_Info_Content item_Info_Content = default;
						goto __obf_state_1321_default;
			__obf_state_1321_0:
				if (index >= _contentList.Count)
				{
					return;
				}
				goto __obf_state_1321_1;
			__obf_state_1321_3:
				if (index < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1321_0;
			__obf_state_1321_default:
				item_Info_Content = ScrollRulesGroup.GetItem((Transform)(trans));
				if (item_Info_Content == null)
				{
					return;
				}
				goto __obf_state_1321_3;
			__obf_state_1321_1:
				{
					(string, string) tuple = _contentList[index];
					((Item_Info_Content)(item_Info_Content)).SetData((string)(tuple.Item1), (string)(tuple.Item2), (ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (null));
					RectTransform ownerRectTransform = item_Info_Content.OwnerRectTransform;
					((RectTransform)(ownerRectTransform)).pivot = (new Vector2(1671585825, 1908845755));
					((RectTransform)(ownerRectTransform)).sizeDelta = (new Vector2(((ScrollRulesGroup)(this)).ItemWidth, ((RectTransform)(ownerRectTransform)).sizeDelta.y));
					ScrollRulesGroup.FitTextWidth((RectTransform)(ownerRectTransform));
					((LayoutElement)(ScrollRulesGroup.GetOrAddLayoutElement((RectTransform)(ownerRectTransform)))).preferredHeight = (_itemHeights[index]);
					return;
				}


		}

		public Vector2 GetItemsSize(int itemsCount)
		{
						goto __obf_state_1322_default;
			__obf_state_1322_0:
				return Vector2.zero;
			__obf_state_1322_default:
				if (itemsCount > 0)
				{
					goto __obf_state_1322_1;
				}
				goto IL_001e;
			__obf_state_1322_1:
				if (_itemSizeSum.Count != 0)
				{
					goto __obf_state_1322_2;
				}
				goto IL_001e;
			__obf_state_1322_2:
				{
					int index = ExprUtility.Subtract((Mathf.Min((itemsCount), (_itemSizeSum.Count))), (1));
					return new Vector2(1913848805, _itemSizeSum[index]);
				}
			IL_001e:
				goto __obf_state_1322_0;


		}

		private unsafe void ApplyAlignment()
		{
			int num = 8;
			RectTransform rectTransform3 = default;
			bool flag = default;
			RectOffset rectOffset = default;
			float num2 = default;
			RectTransform rectTransform = default;
			Vector2 vector = default;
			while (true)
			{
				RectTransform rectTransform4;
				Vector2 vector2;
				switch (num)
				{
				case 1:
					rectTransform4 = rectTransform3;
					vector2 = new Vector2(1671585825, 1908845755);
					goto IL_023e;
				case 6:
				{
					RectTransform rectTransform2 = ((ScrollRulesGroupBase)(this)).u_ComContentRectTransform;
					if (!flag)
					{
						rectTransform3 = rectTransform2;
						num = 5;
					}
					else
					{
						rectTransform3 = rectTransform2;
						num = 1;
					}
					break;
				}
				case 0:
					rectOffset = ((LayoutGroup)(_contentLayout)).padding;
					((RectOffset)(rectOffset)).top = (_paddingTop);
					((LayoutGroup)(_contentLayout)).padding = (RectOffset)(rectOffset);
					num2 = ExprUtility.Add((((RectOffset)(rectOffset)).vertical), (ExprUtility.Multiply((((HorizontalOrVerticalLayoutGroup)(_contentLayout)).spacing), (Mathf.Max((0), (ExprUtility.Subtract((_contentList.Count), (1))))))));
					if (_itemSizeSum.Count > 0)
					{
						num = 2;
						break;
					}
					goto IL_01fe;
				case 4:
				{
					float num3 = num2;
					Rect rect = ((RectTransform)(((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((ScrollRulesGroupBase)(this)).u_ComScrollViewLoopVerticalScrollRectMulti)).viewport)).rect;
					flag = num3 > ((Rect*)((nint)(&rect)))->height;
					if (!flag)
					{
						num = 7;
						break;
					}
					goto IL_0063;
				}
				case 7:
					((RectOffset)(rectOffset)).top = (0);
					((LayoutGroup)(_contentLayout)).padding = (RectOffset)(rectOffset);
					goto IL_0063;
				case 2:
					num2 += _itemSizeSum[_itemSizeSum.Count - ExprUtility.Xor((-2097817526), (-2097817525))];
					goto IL_01fe;
				case 5:
					rectTransform4 = rectTransform3;
					vector2 = new Vector2(1671585825, 1671585825);
					goto IL_023e;
				default:
					if (!(UnityEngine.Object)(_contentLayout) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 3:
					{
						((RectTransform)(rectTransform)).pivot = (vector);
						return;
					}
					IL_0063:
					num = 6;
					break;
					IL_023e:
					vector = vector2;
					rectTransform = rectTransform4;
					num = 3;
					break;
					IL_01fe:
					num = 4;
					break;
				}
			}
		}

		private void MeasureItems()
		{
			float num2 = default;
			int num3 = default;
			Item_Info_Content item_Info_Content = default;
			RectTransform ownerRectTransform = default;
			LayoutElement layoutElement = default;
						goto __obf_state_1323_default;
			__obf_state_1323_3:
				num2 = 1913848805;
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0053;
			__obf_state_1323_4:
				if (num3 < _contentList.Count)
				{
					goto __obf_state_1323_2;
				}
				return;
			__obf_state_1323_2:
				{
					(string, string) tuple = _contentList[num3];
					((Item_Info_Content)(item_Info_Content)).SetData((string)(tuple.Item1), (string)(tuple.Item2), (ETextStyle)(1), (null));
					ScrollRulesGroup.FitTextWidth((RectTransform)(ownerRectTransform));
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(ownerRectTransform));
					float num4 = LayoutUtility.GetPreferredHeight((RectTransform)(ownerRectTransform));
					_itemHeights.Add(num4);
					num2 = ExprUtility.Add((num2), (num4));
					_itemSizeSum.Add(num2);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0053;
				}
			__obf_state_1323_1:
				((LayoutElement)(layoutElement)).preferredHeight = (943836882);
				goto IL_0145;
			__obf_state_1323_5:
				item_Info_Content = ((ScrollRulesGroup)(this)).GetProbe();
				ownerRectTransform = item_Info_Content.OwnerRectTransform;
				((RectTransform)(ownerRectTransform)).sizeDelta = (new Vector2(((ScrollRulesGroup)(this)).ItemWidth, ((RectTransform)(ownerRectTransform)).sizeDelta.y));
				layoutElement = ((UnityEngine.Component)(ownerRectTransform)).GetComponent<LayoutElement>();
				if ((UnityEngine.Object)(layoutElement) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1323_1;
				}
				goto IL_0145;
			__obf_state_1323_default:
				{
					_itemHeights.Clear();
					_itemSizeSum.Clear();
					if (_contentList.Count == 0)
					{
						return;
					}
					goto __obf_state_1323_5;
				}
			IL_0053:
				goto __obf_state_1323_4;
			IL_0145:
				goto __obf_state_1323_3;


		}

		private Item_Info_Content GetProbe()
		{
			int num = 1;
			ScrollRulesGroup scrollRulesGroup3 = default;
			ScrollRulesGroup scrollRulesGroup = default;
			Item_Info_Content probe = default;
			while (true)
			{
				ScrollRulesGroup scrollRulesGroup2;
				Item_Info_Content item_Info_Content;
				switch (num)
				{
				default:
					num = ((_probe != null) ? 3 : 4);
					break;
				case 4:
					if (_pool.Count <= 0)
					{
						scrollRulesGroup3 = this;
						num = 5;
					}
					else
					{
						scrollRulesGroup3 = this;
						num = 0;
					}
					break;
				case 3:
					return _probe;
				case 5:
					scrollRulesGroup2 = scrollRulesGroup3;
					item_Info_Content = ((ScrollRulesGroup)(this)).CreateItem();
					goto IL_009e;
				case 0:
					scrollRulesGroup2 = scrollRulesGroup3;
					item_Info_Content = _pool.Dequeue();
					goto IL_009e;
				case 2:
					{
						scrollRulesGroup._probe = probe;
						((Transform)(_probe.OwnerRectTransform)).SetParent((Transform)(((ScrollRulesGroupBase)(this)).u_ComScrollItemCacheRectTransform), (((byte)(0))) != 0);
						return _probe;
					}
					IL_009e:
					probe = item_Info_Content;
					scrollRulesGroup = scrollRulesGroup2;
					num = 2;
					break;
				}
			}
		}

		private Item_Info_Content CreateItem()
		{
			GameObject gameObject = ((YIUILoader)(YIUILoader.Instance)).InstantiateGameObject((string)("VGameUI/Common/Prefabs/Item/Item_Info_Content.prefab"));
			((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((ScrollRulesGroupBase)(this)).u_ComContentRectTransform), (((byte)(0))) != 0);
			return YIUIFactory.CreateCommon<Item_Info_Content>((GameObject)(gameObject));
		}

		private static Item_Info_Content GetItem(Transform trans)
		{
			int num = 0;
			UIBindCDETable uIBindCDETable = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					uIBindCDETable = (UIBindCDETable)obj2;
					if (!(UnityEngine.Object)(uIBindCDETable) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return null;
				default:
					if ((UnityEngine.Object)(trans) == (UnityEngine.Object)(null))
					{
						obj = null;
						break;
					}
					num = 1;
					continue;
				case 1:
					obj = ((UnityEngine.Component)(trans)).GetComponent<UIBindCDETable>();
					break;
				case 3:
					return uIBindCDETable.UIBase as Item_Info_Content;
				}
				obj2 = obj;
				num = 2;
			}
		}

		private static LayoutElement GetOrAddLayoutElement(RectTransform rect)
		{
			int num = 1;
			LayoutElement layoutElement;
			while (true)
			{
				switch (num)
				{
				default:
					layoutElement = ((UnityEngine.Component)(rect)).GetComponent<LayoutElement>();
					if ((UnityEngine.Object)(layoutElement) == (UnityEngine.Object)(null))
					{
						goto IL_004a;
					}
					break;
				case 0:
					layoutElement = ((GameObject)(((UnityEngine.Component)(rect)).gameObject)).AddComponent<LayoutElement>();
					break;
				}
				break;
				IL_004a:
				num = 0;
			}
			return layoutElement;
		}

		private unsafe static void FitTextWidth(RectTransform item)
		{
			int num = 0;
			int num2 = default;
			VerticalLayoutGroup verticalLayoutGroup = default;
			float num5 = default;
			float num3 = default;
			RectTransform rectTransform = default;
			while (true)
			{
				float num6;
				switch (num)
				{
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0156;
				case 9:
					num6 = ((RectOffset)(((LayoutGroup)(verticalLayoutGroup)).padding)).left;
					break;
				case 8:
				{
					float num4 = num5;
					Rect rect = ((RectTransform)(item)).rect;
					num3 = ((Rect*)((nint)(&rect)))->width - num4 * -1492999995;
					if (num3 <= 1913848805)
					{
						return;
					}
					num = 1;
					continue;
				}
				case 5:
					((RectTransform)(rectTransform)).sizeDelta = (new Vector2(num3, ((RectTransform)(rectTransform)).sizeDelta.y));
					goto IL_00ff;
				case 4:
					if (!Mathf.Approximately((((RectTransform)(rectTransform)).sizeDelta.x), (num3)))
					{
						num = 5;
						continue;
					}
					goto IL_00ff;
				default:
					verticalLayoutGroup = ((UnityEngine.Component)(item)).GetComponent<VerticalLayoutGroup>();
					if (!(UnityEngine.Object)(verticalLayoutGroup) != (UnityEngine.Object)(null))
					{
						num6 = 1913848805;
						break;
					}
					num = 9;
					continue;
				case 2:
					if (num2 < ((Transform)(item)).childCount)
					{
						num = 7;
						continue;
					}
					return;
				case 7:
					rectTransform = ((Transform)(item)).GetChild((num2)) as RectTransform;
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_00ff;
				case 6:
					if (((UnityEngine.Object)(rectTransform)).name.StartsWith("Txt_"))
					{
						num = 4;
						continue;
					}
					goto IL_00ff;
				case 1:
					{
						num2 = 0;
						goto IL_0156;
					}
					IL_00ff:
					num = 3;
					continue;
					IL_0156:
					num = 2;
					continue;
				}
				num5 = num6;
				num = 8;
			}
		}
	}
}
