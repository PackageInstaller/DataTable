namespace VGame.YIUI.Common
{
	public sealed class Item_ExplosivePoint : Item_ExplosivePointBase
	{
		private const string ExplosiveIconPath = "Node/Explosive/Bg_Title/Icon/Img_Explosive_Icon";

		private Image _explosiveIcon;

		private int appliedState = -1;

		protected override void Initialize()
		{
			int num = 0;
			Transform transform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = ((Transform)(OwnerRectTransform)).Find((string)("Node/Explosive/Bg_Title/Icon/Img_Explosive_Icon"));
					goto IL_008d;
				default:
					if (!(UnityEngine.Object)(OwnerRectTransform) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_008d;
					}
					num = 3;
					break;
				case 1:
					_explosiveIcon = ((UnityEngine.Component)(transform)).GetComponent<Image>();
					return;
				case 2:
					{
						transform = (Transform)obj;
						if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						return;
					}
					IL_008d:
					obj = obj2;
					num = 2;
					break;
				}
			}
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

		public void SetData(ExplosivePointItemData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 6;
			string text3 = default;
			PassiveSkill passiveSkill = default;
			string text = default;
			string text2 = default;
			EUIState eUIState = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (data.FeatureId != 0)
					{
						num = 1;
						break;
					}
					goto IL_00fc;
				case 5:
					text3 = ((PassiveSkill)(passiveSkill)).Name;
					text = ((PassiveSkill)(passiveSkill)).Desc;
					text2 = ((PassiveSkill)(passiveSkill)).Icon;
					goto IL_00fc;
				case 8:
					appliedState = (int)eUIState;
					((Item_ExplosivePointBase)(this)).ApplyStateUIState((Item_ExplosivePointBase.EUIState)((int)eUIState));
					return;
				case 0:
					((TMP_Text)(((Item_ExplosivePointBase)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text), (((byte)(1))) != 0);
					goto IL_0145;
				case 3:
					eUIState = (EUIState)2;
					goto IL_00fc;
				case 7:
					((TMP_Text)(((Item_ExplosivePointBase)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI)).SetText((string)(string.Empty), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0145;
				case 4:
					((TMP_Text)(((Item_ExplosivePointBase)(this)).u_ComTxt_Round_NumTextMeshProUGUI)).SetText((string)(data.Round.ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((Item_ExplosivePointBase)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI)).SetText((string)(text3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num = ((!string.IsNullOrEmpty(text)) ? 0 : 7);
					break;
				default:
					eUIState = Item_ExplosivePoint.ResolveState((ExplosivePointItemData)(data));
					text3 = string.Empty;
					text = string.Empty;
					text2 = null;
					if (eUIState != (EUIState)2)
					{
						num = 9;
						break;
					}
					goto IL_00fc;
				case 2:
					((Item_ExplosivePoint)(this)).ApplyExplosiveIcon((string)(text2));
					if (appliedState != (int)eUIState)
					{
						num = 8;
						break;
					}
					return;
				case 1:
					{
						passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((data.FeatureId), (ExprUtility.Xor((-2097817526), (-2097817525))));
						num = ((passiveSkill != null) ? 5 : 3);
						break;
					}
					IL_0145:
					num = 2;
					break;
					IL_00fc:
					num = 4;
					break;
				}
			}
		}

		private static EUIState ResolveState(ExplosivePointItemData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (EUIState)(0);
				case 2:
					num = ((data.Round < data.OfficialRound) ? 1 : 3);
					continue;
				case 3:
					return (EUIState)(1);
				}
				if (data.HasIntel)
				{
					num = 2;
					continue;
				}
				return (EUIState)2;
			}
		}

		private void ApplyExplosiveIcon(string icon)
		{
						goto __obf_state_1258_default;
			__obf_state_1258_0:
				((ETTask)(((Image)(_explosiveIcon)).SetImageSpriteByIconStr((string)(icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
				return;
			__obf_state_1258_1:
				{
					bool flag = (string.IsNullOrEmpty(icon) ? 1 : 0) == 0;
					((GameObject)(((UnityEngine.Component)(_explosiveIcon)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						goto __obf_state_1258_0;
					}
					return;
				}
			__obf_state_1258_default:
				if (!(UnityEngine.Object)(_explosiveIcon) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1258_1;
				}
				return;


		}
	}
}
