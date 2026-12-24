namespace VGame.YIUI.Common
{
	public sealed class Item_Battle_Rating : Item_Battle_RatingBase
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

		public static (cfg.Cultivation.CCultivationRatingStyle style, string overrideName) GetTeamRating(VGame.Battle.Model.TeamExtraBuildData extraData)
		{
			int num = ((extraData != null) ? 4 : 1);
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle3 = default;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			object obj = default;
			while (true)
			{
				cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle2;
				object obj2;
				switch (num)
				{
				case 4:
				{
					cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle4 = ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)((int)extraData.rankLevel));
					if (extraData.rankNameTextID <= 0)
					{
						cCultivationRatingStyle3 = cCultivationRatingStyle4;
						num = 3;
					}
					else
					{
						cCultivationRatingStyle3 = cCultivationRatingStyle4;
						num = 2;
					}
					break;
				}
				case 2:
					cCultivationRatingStyle2 = cCultivationRatingStyle3;
					obj2 = Lang.GetText((extraData.rankNameTextID), (((byte)(0))) != 0);
					goto IL_00b7;
				case 3:
					cCultivationRatingStyle2 = cCultivationRatingStyle3;
					obj2 = null;
					goto IL_00b7;
				default:
					return (style: null, overrideName: null);
				case 0:
					{
						cfg.Cultivation.CCultivationRatingStyle item = cCultivationRatingStyle;
						string item2 = (string)obj;
						return (style: item, overrideName: item2);
					}
					IL_00b7:
					obj = obj2;
					cCultivationRatingStyle = cCultivationRatingStyle2;
					num = 0;
					break;
				}
			}
		}

		public unsafe void SetRating(cfg.Cultivation.CCultivationRatingStyle styleCfg, string overrideName = null)
		{
			int num = 1;
			Color color2 = default;
			string text = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((Graphic)(((Item_Battle_RatingBase)(this)).u_ComTxt_LevelTextMeshProUGUI)).color = (color2);
					goto IL_00a0;
				case 0:
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					if (styleCfg != null)
					{
						num = 3;
						break;
					}
					goto IL_00a0;
				case 6:
					text = Lang.GetText((((cfg.Cultivation.CCultivationRatingStyle)(styleCfg)).GradeName), (((byte)(0))) != 0);
					goto IL_017e;
				case 9:
					num = (string.IsNullOrEmpty(text) ? 10 : 0);
					break;
				case 2:
					if (UIViewHelper.TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(styleCfg)).TextColor), out color2))
					{
						num = 4;
						break;
					}
					goto IL_00a0;
				case 10:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				default:
					text = overrideName;
					if (string.IsNullOrEmpty(text) && styleCfg != null)
					{
						num = 7;
						break;
					}
					goto IL_017e;
				case 7:
					if ((int)((cfg.Cultivation.CCultivationRatingStyle)(styleCfg)).RatingGradeType > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 6;
						break;
					}
					goto IL_017e;
				case 3:
					if (UIViewHelper.TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(styleCfg)).ImageColor), out color))
					{
						num = 5;
						break;
					}
					goto IL_010f;
				case 5:
					((Graphic)(((Item_Battle_RatingBase)(this)).u_ComBgImage)).color = (color);
					goto IL_010f;
				case 8:
					{
						((TMP_Text)(((Item_Battle_RatingBase)(this)).u_ComTxt_LevelTextMeshProUGUI)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00a0:
					num = 8;
					break;
					IL_010f:
					num = 2;
					break;
					IL_017e:
					num = 9;
					break;
				}
			}
		}

		public void PlayShowAnim()
		{
			((ETTask)(((UIAnimationAdapter)(((Item_Battle_RatingBase)(this)).u_ComItem_Battle_RatingUIAnimationAdapter)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
		}
	}
}
