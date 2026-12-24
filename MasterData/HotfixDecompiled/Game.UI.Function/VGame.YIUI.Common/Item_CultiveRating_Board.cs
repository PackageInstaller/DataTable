namespace VGame.YIUI.Common
{
	public sealed class Item_CultiveRating_Board : Item_CultiveRating_BoardBase
	{
		private Dictionary<int, Item_CultiveRating_Group> _attributeComponents = new Dictionary<int, Item_CultiveRating_Group>();

		private void InitAttributeComponents()
		{
			_attributeComponents = new Dictionary<int, Item_CultiveRating_Group>
			{
				{
					0,
					((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_1
				},
				{
					1,
					((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_2
				},
				{
					2,
					((Item_CultiveRating_BoardBase)(this)).u_UIItem_CultiveRating_Group_3
				}
			};
		}

		protected override void Initialize()
		{
			((Item_CultiveRating_Board)(this)).InitAttributeComponents();
		}

		public void UpdateAttributeGrowth(cfg.Cultivation.EAttributeType type, int growthValue)
		{
			int num = 0;
			Item_CultiveRating_Group value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_attributeComponents.TryGetValue((int)type, out value))
					{
						return;
					}
					break;
				case 1:
					((Item_CultiveRating_Group)(value)).UpdateGrowth((growthValue), (((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void UpdateAttributes(Dictionary<int, int> attributes)
		{
			if (attributes == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				Dictionary<int, int>.Enumerator enumerator = attributes.GetEnumerator();
				try
				{
					Item_CultiveRating_Group value = default;
					int num4 = default;
					int num5 = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 2:
								((Item_CultiveRating_Group)(value)).Update((cfg.Cultivation.EAttributeType)(num4), (num5));
								break;
							default:
								(num4, num5) = enumerator.Current;
								if (_attributeComponents.TryGetValue(num4, out value))
								{
									num = 2;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
