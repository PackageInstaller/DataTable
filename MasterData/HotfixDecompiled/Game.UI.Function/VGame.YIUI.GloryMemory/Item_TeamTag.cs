namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamTag : Item_TeamTagBase, IUIBasePoolable
	{
		private Action<int> _onClick;

		private int _tagIndex;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected override void OnEventClickAction()
		{
			int num = 2;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(_tagIndex);
					return;
				}
				Action<int> onClick = _onClick;
				if (onClick == null)
				{
					action = onClick;
					num = 0;
				}
				else
				{
					action = onClick;
					num = 1;
				}
			}
		}

		public void OnRelease()
		{
			_onClick = null;
		}

		public void SetData(GloryMemorySlotDetailData data, int tagIndex)
		{
			int num = 1;
			Item_TeamTag item_TeamTag3 = default;
			Item_TeamTag item_TeamTag = default;
			object obj = default;
			while (true)
			{
				Item_TeamTag item_TeamTag2;
				object obj2;
				switch (num)
				{
				case 0:
					item_TeamTag2 = item_TeamTag3;
					obj2 = null;
					goto IL_004b;
				case 2:
					item_TeamTag2 = item_TeamTag3;
					obj2 = data.TagList;
					goto IL_004b;
				case 3:
					{
						((Item_TeamTag)(item_TeamTag)).SetData((List<string>)(obj), (tagIndex));
						return;
					}
					IL_004b:
					obj = obj2;
					item_TeamTag = item_TeamTag2;
					num = 3;
					continue;
				}
				if (data == null)
				{
					item_TeamTag3 = this;
					num = 0;
				}
				else
				{
					item_TeamTag3 = this;
					num = 2;
				}
			}
		}

		public void SetData(List<string> tagList, int tagIndex)
		{
			int num;
			if (tagList != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			object obj = null;
			goto IL_0064;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					goto IL_003b;
				case 3:
					goto end_IL_0008;
				case 1:
				{
					string text = (string)obj2;
					((Item_TeamTag)(this)).SetData((string)(text), (tagIndex), (Action<int>)(null));
					return;
				}
				}
				if (tagIndex >= 0)
				{
					num = 0;
					continue;
				}
				goto IL_0038;
				IL_003b:
				if (tagIndex >= tagList.Count)
				{
					goto IL_0038;
				}
				num = 3;
				continue;
				end_IL_0008:
				break;
			}
			obj = tagList[tagIndex];
			goto IL_0064;
			IL_0064:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public void SetData(string tag, int tagIndex, Action<int> onClick = null)
		{
			int num = 3;
			Item_TeamTag item_TeamTag2 = default;
			Item_TeamTag item_TeamTag3 = default;
			int num3 = default;
			bool flag = default;
			while (true)
			{
				Item_TeamTag item_TeamTag;
				int num2;
				switch (num)
				{
				case 0:
					item_TeamTag = item_TeamTag2;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a9;
				case 4:
					((Item_TeamTagBase)(item_TeamTag3)).ApplyStateIsEmpty((Item_TeamTagBase.EIsEmpty)(num3));
					if (flag)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					item_TeamTag = item_TeamTag2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a9;
				case 1:
					{
						((TMP_Text)(((Item_TeamTagBase)(this)).u_ComTxt_TagTextMeshProUGUI)).text = (string)(tag);
						return;
					}
					IL_00a9:
					num3 = num2;
					item_TeamTag3 = item_TeamTag;
					num = 4;
					continue;
				}
				_onClick = onClick;
				_tagIndex = tagIndex;
				flag = string.IsNullOrEmpty(tag);
				if (!flag)
				{
					item_TeamTag2 = this;
					num = 0;
				}
				else
				{
					item_TeamTag2 = this;
					num = 2;
				}
			}
		}
	}
}
