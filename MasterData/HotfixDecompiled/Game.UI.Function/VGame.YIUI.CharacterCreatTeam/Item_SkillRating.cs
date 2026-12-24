namespace VGame.YIUI.CharacterCreatTeam
{
	public sealed class Item_SkillRating : Item_SkillRatingBase
	{
		private cfg.Cultivation.EAttributeType _type;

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

		public void Update(cfg.Cultivation.EAttributeType type, int value)
		{
						goto __obf_state_866_default;
			__obf_state_866_0:
				((TMP_Text)(((Item_SkillRatingBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(CultivationViewUtil.GetAttributeName((cfg.Cultivation.EAttributeType)((int)type)));
				goto IL_00c3;
			__obf_state_866_2:
				if ((UnityEngine.Object)(((Item_SkillRatingBase)(this)).u_ComTxt_NumTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_866_4;
				}
				goto IL_00b8;
			__obf_state_866_4:
				((TMP_Text)(((Item_SkillRatingBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(value.ToString());
				goto IL_00b8;
			__obf_state_866_default:
				_type = type;
				if ((UnityEngine.Object)(((Item_SkillRatingBase)(this)).u_ComTxt_NameTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_866_0;
				}
				goto IL_00c3;
			__obf_state_866_3:
				{
					((Item_SkillRating)(this)).RefreshGrade((value));
					return;
				}
			IL_00c3:
				goto __obf_state_866_2;
			IL_00b8:
				goto __obf_state_866_3;


		}

		private unsafe void RefreshGrade(int value)
		{
			int num = 6;
			TextMeshProUGUI textMeshProUGUI = default;
			cfg.Cultivation.AttributeGrade attributeGrade = default;
			Item_Common_Rating_Small item_Common_Rating_Small = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((TMP_Text)(textMeshProUGUI)).text = (string)(((cfg.Cultivation.AttributeGrade)(attributeGrade)).Name);
					goto IL_0032;
				case 5:
					((TMP_Text)(textMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 2:
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					goto IL_0032;
				case 3:
					if (!(UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					continue;
				case 4:
					textMeshProUGUI = ((Item_Common_Rating_SmallBase)(item_Common_Rating_Small)).u_ComTxt_RatingTextMeshProUGUI;
					num = ((CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)_type), (value), out attributeGrade) && attributeGrade != null) ? 2 : 3);
					continue;
				case 0:
					{
						((Item_Common_Rating_Small)(item_Common_Rating_Small)).ApplyStateRating((cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(attributeGrade)).GradeType));
						return;
					}
					IL_0032:
					num = 0;
					continue;
				}
				item_Common_Rating_Small = ((Item_SkillRatingBase)(this)).u_UIItem_Common_Rating_Small;
				if (item_Common_Rating_Small != null)
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		private static Item_Common_Rating_SmallBase.ERating GetRatingState(cfg.Cultivation.EAttributeGradeType gradeType)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (Item_Common_Rating_SmallBase.ERating)(1);
				case 1:
					return (Item_Common_Rating_SmallBase.ERating)ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (Item_Common_Rating_SmallBase.ERating)(4);
				}
				switch (ExprUtility.Subtract(((int)gradeType), (3)))
				{
				case 9:
				case 10:
					return (Item_Common_Rating_SmallBase.ERating)3;
				default:
					num = 2;
					break;
				case 3:
				case 4:
					num = 0;
					break;
				case 6:
				case 7:
					return (Item_Common_Rating_SmallBase.ERating)2;
				case 0:
					num = 1;
					break;
				}
			}
		}
	}
}
