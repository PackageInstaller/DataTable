namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamRating_3 : Item_TeamRating_3Base
	{
		private static readonly Color DefaultGreyBgColor = new Color(1309713252, 1222868955, 2130051833, 1908845755);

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

		public unsafe void SetData(int score, int grade, int scriptID)
		{
			int num = 7;
			cfg.Cultivation.CultivationRating cultivationRating = default;
			Color color2 = default;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			object obj2 = default;
			Color color = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					obj = ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)((int)((cfg.Cultivation.CultivationRating)(cultivationRating)).GradeType));
					goto IL_01de;
				default:
					((TMP_Text)(((Item_TeamRating_3Base)(this)).u_ComTxt_ScoreTextMeshProUGUI)).text = (string)(ZString.Format((string)("评分: {0}"), (score)));
					cultivationRating = ((cfg.Cultivation.TbCultivationRating)(((Tables)(CfgManager.tables)).TbCultivationRating)).GetRating((scriptID), (grade));
					if (cultivationRating == null)
					{
						obj = null;
						goto IL_01de;
					}
					num = 5;
					break;
				case 6:
					((Item_TeamRating_3)(this)).ApplyTextColor((color2));
					return;
				case 0:
					cCultivationRatingStyle = (cfg.Cultivation.CCultivationRatingStyle)obj2;
					num = ((cCultivationRatingStyle != null) ? 1 : 3);
					break;
				case 2:
					if (UIViewHelper.TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).TextColor), out color2))
					{
						num = 6;
						break;
					}
					return;
				case 1:
					((TMP_Text)(((Item_TeamRating_3Base)(this)).u_ComTxt_RankTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).GradeName)));
					if (UIViewHelper.TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).ImageColor), out color))
					{
						num = 4;
						break;
					}
					goto IL_005e;
				case 3:
					Log.LogWarning((string)("[GloryMemory][Rating] 评级配置缺失，兜底灰色: scriptID={0}, grade={1}"), (scriptID), (grade));
					((TMP_Text)(((Item_TeamRating_3Base)(this)).u_ComTxt_RankTextMeshProUGUI)).text = (string)(string.Empty);
					((Item_TeamRating_3)(this)).ApplyBgColor((DefaultGreyBgColor));
					((Item_TeamRating_3)(this)).ApplyTextColor((Color.white));
					return;
				case 4:
					{
						((Item_TeamRating_3)(this)).ApplyBgColor((color));
						goto IL_005e;
					}
					IL_005e:
					num = 2;
					break;
					IL_01de:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		private void ApplyBgColor(Color color)
		{
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComBg_Rank_1Image)).SetColorWithoutAlpha((color));
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComBg_Rank_2Image)).SetColorWithoutAlpha((color));
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComBg_Rank_3Image)).SetColorWithoutAlpha((color));
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComBg_Rank_4Image)).SetColorWithoutAlpha((color));
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComBg_Rank_5Image)).SetColorWithoutAlpha((color));
		}

		private void ApplyTextColor(Color color)
		{
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComTxt_RankTextMeshProUGUI)).SetColorWithoutAlpha((color));
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComImageImage)).SetColorWithoutAlpha((color));
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComImage_1Image)).SetColorWithoutAlpha((color));
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComImage_2Image)).SetColorWithoutAlpha((color));
			((MaskableGraphic)(((Item_TeamRating_3Base)(this)).u_ComImage_3Image)).SetColorWithoutAlpha((color));
		}
	}
}
