namespace VGame.YIUI.TeamAdjustment
{
	public sealed class Item_CoreRank : Item_CoreRankBase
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

		public unsafe void SetData(cfg.Cultivation.EMemoryCardGradeType rankLevel)
		{
			int num = 1;
			cfg.Cultivation.CCultivationRatingStyle cCultivationRatingStyle = default;
			Color color = default;
			Color color2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCultivationRatingStyle = ((cfg.Cultivation.TbCultivationRatingStyle)(((Tables)(CfgManager.tables)).TbCultivationRatingStyle)).GetOrDefault((cfg.Cultivation.EMemoryCardGradeType)((int)rankLevel));
					if (cCultivationRatingStyle != null)
					{
						break;
					}
					return;
				case 0:
					((TMP_Text)(((Item_CoreRankBase)(this)).u_ComTxt_RankTextMeshProUGUI)).SetText((string)(Lang.GetText((((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).GradeName), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).TextColor), out color);
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((cfg.Cultivation.CCultivationRatingStyle)(cCultivationRatingStyle)).ImageColor), out color2);
					((MaskableGraphic)(((Item_CoreRankBase)(this)).u_ComTxt_RankTextMeshProUGUI)).SetColorWithoutAlpha((color));
					((MaskableGraphic)(((Item_CoreRankBase)(this)).u_ComImg_Deco_1Image)).SetColorWithoutAlpha((color));
					((MaskableGraphic)(((Item_CoreRankBase)(this)).u_ComImg_Deco_2Image)).SetColorWithoutAlpha((color));
					((MaskableGraphic)(((Item_CoreRankBase)(this)).u_ComTxt_DecoTextMeshProUGUI)).SetColorWithoutAlpha((color));
					((MaskableGraphic)(((Item_CoreRankBase)(this)).u_ComBg_RankImage)).SetColorWithoutAlpha((color2));
					return;
				}
				num = 0;
			}
		}
	}
}
