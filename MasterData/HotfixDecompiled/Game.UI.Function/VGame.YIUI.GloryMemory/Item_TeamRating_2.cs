namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_TeamRating_2 : Item_TeamRating_2Base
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
			int num = 5;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			object obj2 = default;
			Color color2 = default;
			cfg.Cultivation.CultivationRating cultivationRating = default;
			Color color = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					cCultivationRatingStyle = (cfg.Cultivation.CCultivationRatingStyle)obj2;
					num = ((cCultivationRatingStyle != null) ? 1 : 3);
					break;
				case 1:
					((TMP_Text)(((Item_TeamRating_2Base)(this)).u_ComTxt_RankTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).GradeName)));
					if (UIViewHelper.TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).ImageColor), out color2))
					{
						num = 6;
						break;
					}
					goto IL_01fd;
				default:
					((TMP_Text)(((Item_TeamRating_2Base)(this)).u_ComTxt_ScoreTextMeshProUGUI)).text = (string)(ZString.Format((string)("评分: {0}"), (score)));
					cultivationRating = ((cfg.Cultivation.TbCultivationRating)(((Tables)(CfgManager.tables)).TbCultivationRating)).GetRating((scriptID), (grade));
					if (cultivationRating != null)
					{
						num = 7;
						break;
					}
					obj = null;
					goto IL_0209;
				case 4:
					if (UIViewHelper.TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).TextColor), out color))
					{
						num = 0;
						break;
					}
					return;
				case 3:
					Log.LogWarning((string)("[GloryMemory][Rating] 评级配置缺失，兜底灰色: scriptID={0}, grade={1}"), (scriptID), (grade));
					((TMP_Text)(((Item_TeamRating_2Base)(this)).u_ComTxt_RankTextMeshProUGUI)).text = (string)(string.Empty);
					((Graphic)(((Item_TeamRating_2Base)(this)).u_ComBg_Rank_1ProceduralImage)).color = (DefaultGreyBgColor);
					((Graphic)(((Item_TeamRating_2Base)(this)).u_ComTxt_RankTextMeshProUGUI)).color = (Color.white);
					return;
				case 7:
					obj = ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)((int)((cfg.Cultivation.CultivationRating)(cultivationRating)).GradeType));
					goto IL_0209;
				case 6:
					((Graphic)(((Item_TeamRating_2Base)(this)).u_ComBg_Rank_1ProceduralImage)).color = (color2);
					goto IL_01fd;
				case 0:
					{
						((Graphic)(((Item_TeamRating_2Base)(this)).u_ComTxt_RankTextMeshProUGUI)).color = (color);
						return;
					}
					IL_01fd:
					num = 4;
					break;
					IL_0209:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}
	}
}
