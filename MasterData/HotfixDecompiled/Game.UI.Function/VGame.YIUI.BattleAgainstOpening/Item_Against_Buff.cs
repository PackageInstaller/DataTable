namespace VGame.YIUI.BattleAgainstOpening
{
	public sealed class Item_Against_Buff : Item_Against_BuffBase
	{
		public const string AnimFlyLeft = "L";

		public const string AnimFlyRight = "R";

		public const string AnimFlyHide = "FlyHide";

		public const string AnimD = "D";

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

		public unsafe void SetData(int featureId, bool showMore = false)
		{
			int num = 4;
			CFeature cFeature = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				default:
					((GameObject)(((UnityEngine.Component)(((Item_Against_BuffBase)(this)).u_ComRootRectTransform)).gameObject)).SetActive(((showMore ? ((byte)1) : ((byte)0))) != 0);
					num = (showMore ? 2 : 1);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((Item_Against_BuffBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 1:
					cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((featureId));
					num = ((cFeature == null) ? 0 : 3);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_Against_BuffBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
					((GameObject)(((UnityEngine.Component)(((Item_Against_BuffBase)(this)).u_ComImg_IconImage)).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Image)(((Item_Against_BuffBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CFeature)(cFeature)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)((int)((CFeature)(cFeature)).Rarity)))).Color), out color);
					((Graphic)(((Item_Against_BuffBase)(this)).u_ComImg_RarityProceduralImage)).color = (color);
					return;
				}
			}
		}

		public ETTask PlayShowAnimation()
		{
			return ((UIAnimationAdapter)(((Item_Against_BuffBase)(this)).u_ComUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0));
		}

		public ETTask PlayExitAnimation(bool toLeft, bool isWin, bool shouldFly)
		{
			string text = default;
			object obj = default;
						goto __obf_state_1047_default;
			__obf_state_1047_default:
				((UIStateBinder)(((Item_Against_BuffBase)(this)).u_ComIsRight)).ApplyState(((((toLeft ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
				text = "D";
				if (isWin)
				{
					if (shouldFly)
					{
						obj = ((!toLeft) ? "R" : "L");
					}
					else
					{
						obj = "FlyHide";
					}
					goto __obf_state_1047_2;
				}
				goto IL_0073;
			__obf_state_1047_2:
				text = (string)obj;
				goto IL_0073;
			__obf_state_1047_1:
				{
					return ((UIAnimationAdapter)(((Item_Against_BuffBase)(this)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)(text));
				}
			IL_0073:
				goto __obf_state_1047_1;


		}
	}
}
