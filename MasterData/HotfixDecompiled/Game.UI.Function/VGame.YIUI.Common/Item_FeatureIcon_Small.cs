namespace VGame.YIUI.Common
{
	public sealed class Item_FeatureIcon_Small : Item_FeatureIcon_SmallBase
	{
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

		public void SetData(Item_FeatureIcon_SmallData data)
		{
			int num;
			if (data != null)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_007c;
			IL_007c:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((Image)(((Item_FeatureIcon_SmallBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				case 2:
					((Item_FeatureIcon_SmallBase)(this)).ApplyStateStates((Item_FeatureIcon_SmallBase.EStates)(0));
					((Item_FeatureIcon_SmallBase)(this)).ApplyStateColor((Item_FeatureIcon_SmallBase.EColor)((int)Item_FeatureIcon_Small.RarityToColor((data.Rarity))));
					if (!string.IsNullOrEmpty(data.Icon))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					((Item_FeatureIcon_SmallBase)(this)).ApplyStateStates((Item_FeatureIcon_SmallBase.EStates)(1));
					return;
				}
				if (!data.IsEmpty)
				{
					num = 2;
					continue;
				}
				break;
			}
			goto IL_007c;
		}

		private static EColor RarityToColor(int rarity)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (EColor)ExprUtility.Xor((-2097817526), (-2097817525));
				case 5:
					return (EColor)3;
				case 2:
					return (EColor)(0);
				case 1:
					return (EColor)ExprUtility.Add((2018297415), (-2018297411));
				case 4:
					return (EColor)2;
				}
				num = ExprUtility.Subtract((rarity), (ExprUtility.Xor((-2097817526), (-2097817525)))) switch
				{
					1 => 4, 
					2 => 0, 
					3 => 2, 
					0 => 5, 
					_ => 1, 
				};
			}
		}
	}
}
