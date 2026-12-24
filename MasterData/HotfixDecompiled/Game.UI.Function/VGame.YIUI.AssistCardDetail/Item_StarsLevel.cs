namespace VGame.YIUI.AssistCardDetail
{
	public sealed class Item_StarsLevel : Item_StarsLevelBase
	{
		private List<Animator> starsAnimator = new List<Animator>();

		private const string Anim_Show = "UI_Item_SingleStar_Show";

		private const string Anim_Active = "UI_Item_SingleStar_Active";

		protected override void Initialize()
		{
			starsAnimator.Add(((Item_StarsLevelBase)(this)).u_ComStar_1Animator);
			starsAnimator.Add(((Item_StarsLevelBase)(this)).u_ComStar_2Animator);
			starsAnimator.Add(((Item_StarsLevelBase)(this)).u_ComStar_3Animator);
			starsAnimator.Add(((Item_StarsLevelBase)(this)).u_ComStar_4Animator);
			starsAnimator.Add(((Item_StarsLevelBase)(this)).u_ComStar_5Animator);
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

		public void PlayUpgradeStarAnim(int starLevel)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((Item_StarsLevel)(this)).SetStarsState((starLevel));
					num2 = 0;
					goto IL_00a0;
				case 1:
					num = ((num2 < starLevel) ? 5 : 2);
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a0;
				case 2:
					if (num2 == starLevel)
					{
						num = 3;
						break;
					}
					goto IL_005c;
				case 3:
					((Animator)(starsAnimator[num2])).PlayAndWaitAnimation((string)("UI_Item_SingleStar_Active"), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0);
					goto IL_005c;
				case 5:
					((Animator)(starsAnimator[num2])).PlayAndWaitAnimation((string)("UI_Item_SingleStar_Show"), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_005c;
				case 6:
					{
						if (num2 < starsAnimator.Count)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_00a0:
					num = 6;
					break;
					IL_005c:
					num = 4;
					break;
				}
			}
		}

		public void SetMaxStarLv(int starLv)
		{
			((UIStateBinder)(((Item_StarsLevelBase)(this)).u_ComMaxStarLv)).ApplyState((ExprUtility.Subtract((starLv), (1))));
		}

		public void PlayOnlyShowAnim(int starLevel)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= starsAnimator.Count)
					{
						return;
					}
					num = 2;
					continue;
				default:
					((Item_StarsLevel)(this)).SetStarsState((starLevel));
					num2 = 0;
					break;
				case 2:
					((Animator)(starsAnimator[num2])).PlayAndWaitAnimation((string)("UI_Item_SingleStar_Show"), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				num = 1;
			}
		}

		private void SetStarsState(int starLevel)
		{
			((UIStateBinder)(((Item_StarsLevelBase)(this)).u_ComStarLevel)).ApplyState((starLevel));
		}

		public void SetStartsRarityState(int rarity)
		{
			((UIStateBinder)(((Item_StarsLevelBase)(this)).u_ComStarRarity)).ApplyState((rarity));
		}

		public List<Animator> GetStarsAnimatorList()
		{
			return starsAnimator;
		}
	}
}
