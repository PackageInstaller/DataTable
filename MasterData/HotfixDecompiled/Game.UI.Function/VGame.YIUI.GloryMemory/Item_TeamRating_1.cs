namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamRating_1 : Item_TeamRating_1Base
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
			int num = 2;
			cfg.Cultivation.CultivationRating cultivationRating = default;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			Color color2 = default;
			Color color = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
					((TMP_Text)(((Item_TeamRating_1Base)(this)).u_ComTxt_ScoreTextMeshProUGUI)).text = (string)(ZString.Format((string)("评分: {0}"), (score)));
					cultivationRating = ((cfg.Cultivation.TbCultivationRating)(((Tables)(CfgManager.tables)).TbCultivationRating)).GetRating((scriptID), (grade));
					if (cultivationRating != null)
					{
						num = 0;
						break;
					}
					obj = null;
					goto IL_020c;
				case 4:
					Log.LogWarning((string)("[GloryMemory][Rating] 评级配置缺失，兜底灰色: scriptID={0}, grade={1}"), (scriptID), (grade));
					((TMP_Text)(((Item_TeamRating_1Base)(this)).u_ComTxt_RankTextMeshProUGUI)).text = (string)(string.Empty);
					((Graphic)(((Item_TeamRating_1Base)(this)).u_ComBg_Rank_1ProceduralImage)).color = (DefaultGreyBgColor);
					((Graphic)(((Item_TeamRating_1Base)(this)).u_ComTxt_RankTextMeshProUGUI)).color = (Color.white);
					return;
				case 1:
					((TMP_Text)(((Item_TeamRating_1Base)(this)).u_ComTxt_RankTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).GradeName)));
					if (UIViewHelper.TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).ImageColor), out color2))
					{
						num = 3;
						break;
					}
					goto IL_0081;
				case 5:
					if (UIViewHelper.TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).TextColor), out color))
					{
						num = 7;
						break;
					}
					return;
				case 6:
					cCultivationRatingStyle = (cfg.Cultivation.CCultivationRatingStyle)obj2;
					num = ((cCultivationRatingStyle != null) ? 1 : 4);
					break;
				case 3:
					((Graphic)(((Item_TeamRating_1Base)(this)).u_ComBg_Rank_1ProceduralImage)).color = (color2);
					goto IL_0081;
				case 7:
					((Graphic)(((Item_TeamRating_1Base)(this)).u_ComTxt_RankTextMeshProUGUI)).color = (color);
					return;
				case 0:
					{
						obj = ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)((int)((cfg.Cultivation.CultivationRating)(cultivationRating)).GradeType));
						goto IL_020c;
					}
					IL_0081:
					num = 5;
					break;
					IL_020c:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}
	}
}
