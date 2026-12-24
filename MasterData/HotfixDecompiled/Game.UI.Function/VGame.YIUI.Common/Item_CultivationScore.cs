namespace VGame.YIUI.Common
{
	public sealed class Item_CultivationScore : Item_CultivationScoreBase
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

		public unsafe void SetItemData(int ratingScore, string ratingText, int ratingStyleID, int scriptID)
		{
			int num = 7;
			Color color2 = default;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((TMP_Text)(((Item_CultivationScoreBase)(this)).u_ComTxt_ScoreTextMeshProUGUI)).text = (string)(ratingScore.ToString());
					num = (Enum.IsDefined(typeof(Cfg.Cultivation.EMemoryCardGradeType), ratingStyleID) ? 8 : 0);
					break;
				case 1:
					((Graphic)(((Item_CultivationScoreBase)(this)).u_ComTxt_RankTextMeshProUGUI)).color = (color2);
					((Graphic)(((Item_CultivationScoreBase)(this)).u_ComTxt_Rank_STextMeshProUGUI)).color = (color2);
					return;
				case 2:
					if (((Item_CultivationScore)(this)).TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).TextColor), out color2))
					{
						num = 1;
						break;
					}
					return;
				case 8:
					cCultivationRatingStyle = ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)(ratingStyleID));
					if (cCultivationRatingStyle != null)
					{
						num = 4;
						break;
					}
					return;
				case 6:
					((TMP_Text)(((Item_CultivationScoreBase)(this)).u_ComTxt_RankTextMeshProUGUI)).text = (string)(ratingText);
					((TMP_Text)(((Item_CultivationScoreBase)(this)).u_ComTxt_Rank_STextMeshProUGUI)).text = (string)(ratingText);
					goto IL_00f2;
				default:
					if (!string.IsNullOrEmpty(ratingText))
					{
						num = 6;
						break;
					}
					goto IL_00f2;
				case 5:
					((Graphic)(((Item_CultivationScoreBase)(this)).u_ComBg_RankProceduralImage)).color = (color);
					goto IL_007a;
				case 0:
					Log.LogError((string)("[Item_CultivationScore] SetItemData: ratingStyleID is not defined] {0}"), (ratingStyleID));
					return;
				case 4:
					{
						if (((Item_CultivationScore)(this)).TryParseColor((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).ImageColor), out color))
						{
							num = 5;
							break;
						}
						goto IL_007a;
					}
					IL_007a:
					num = 2;
					break;
					IL_00f2:
					num = 3;
					break;
				}
			}
		}

		private unsafe bool TryParseColor(string hex, out Color color)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					if (!hex.StartsWith("#"))
					{
						num = 2;
						break;
					}
					goto IL_0055;
				default:
					color = Color.white;
					num = (string.IsNullOrEmpty(hex) ? 1 : 3);
					break;
				case 2:
					hex = "#" + hex;
					goto IL_0055;
				case 0:
					{
						return UnityEngine.ColorUtility.TryParseHtmlString((string)(hex), out color);
					}
					IL_0055:
					num = 0;
					break;
				}
			}
		}
	}
}
