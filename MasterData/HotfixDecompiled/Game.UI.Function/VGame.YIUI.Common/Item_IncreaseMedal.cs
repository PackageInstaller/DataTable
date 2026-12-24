namespace VGame.YIUI.Common
{
	public sealed class Item_IncreaseMedal : Item_IncreaseMedalBase
	{
		private Dictionary<int, RectTransform> _specialityComponents = new Dictionary<int, RectTransform>();

		private cfg.Cultivation.ESpecialityType _type;

		private int _level;

		private int _upgrade;

		private Action<RectTransform, string, string> _clickAction;

		protected override void Initialize()
		{
			((Item_IncreaseMedal)(this)).InitSpecialityComponents();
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

		protected override void OnEventClickAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_clickAction != null)
					{
						break;
					}
					return;
				case 1:
				{
					string arg = CultivationViewUtil.GetCharacterMedalName((cfg.Cultivation.ESpecialityType)((int)_type));
					string arg2 = CultivationViewUtil.GetCharacterMedalDesc((cfg.Cultivation.ESpecialityType)((int)_type));
					_clickAction(OwnerRectTransform, arg, arg2);
					return;
				}
				}
				num = 1;
			}
		}

		private void InitSpecialityComponents()
		{
			_specialityComponents = new Dictionary<int, RectTransform>
			{
				{
					ExprUtility.Multiply((-1691519837), (0)),
					((Item_IncreaseMedalBase)(this)).u_ComIcon_SingRectTransform
				},
				{
					1,
					((Item_IncreaseMedalBase)(this)).u_ComIcon_DanceRectTransform
				},
				{
					2,
					((Item_IncreaseMedalBase)(this)).u_ComIcon_GameRectTransform
				},
				{
					3,
					((Item_IncreaseMedalBase)(this)).u_ComIcon_TalkRectTransform
				}
			};
			((Item_IncreaseMedal)(this)).SetSpecialityComponentActive((((byte)(0))) != 0);
		}

		private void SetSpecialityComponentActive(bool active)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, RectTransform>.Enumerator enumerator = _specialityComponents.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						var (num3, _) = enumerator.Current;
						((Item_IncreaseMedal)(this)).SetSpecialityComponentActive((num3), ((active ? ((byte)1) : ((byte)0))) != 0);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void SetSpecialityComponentActive(int specialityType, bool active)
		{
			int num = 0;
			RectTransform value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_specialityComponents.TryGetValue(specialityType, out value))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(value)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void Update(cfg.Cultivation.ESpecialityType type, int level, Action<RectTransform, string, string> clickAction = null)
		{
			int num = 0;
			Item_IncreaseMedal item_IncreaseMedal3 = default;
			Item_IncreaseMedal item_IncreaseMedal = default;
			int num2 = default;
			while (true)
			{
				Item_IncreaseMedal item_IncreaseMedal2;
				int num3;
				switch (num)
				{
				case 3:
					item_IncreaseMedal2 = item_IncreaseMedal3;
					num3 = 1;
					goto IL_0065;
				case 1:
					item_IncreaseMedal2 = item_IncreaseMedal3;
					num3 = 0;
					goto IL_0065;
				case 2:
					{
						((Item_IncreaseMedalBase)(item_IncreaseMedal)).ApplyStateIsActive((Item_IncreaseMedalBase.EIsActive)(num2));
						_clickAction = clickAction;
						((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((Item_IncreaseMedal)(this)).Update((cfg.Cultivation.ESpecialityType)((int)type), (level), (((byte)(0))) != 0, (0), (Action<RectTransform, string, string>)(clickAction));
						return;
					}
					IL_0065:
					num2 = num3;
					item_IncreaseMedal = item_IncreaseMedal2;
					num = 2;
					continue;
				}
				if (level > 0)
				{
					item_IncreaseMedal3 = this;
					num = 1;
				}
				else
				{
					item_IncreaseMedal3 = this;
					num = 3;
				}
			}
		}

		public void UpdatePreview(cfg.Cultivation.ESpecialityType type, int currentLevel, int targetLevel, Action<RectTransform, string, string> clickAction)
		{
			int num = 1;
			GameObject gameObject3 = default;
			int num4 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 0:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0143;
				case 4:
				{
					GameObject gameObject4 = ((UnityEngine.Component)(((Item_IncreaseMedalBase)(this)).u_ComImg_NewRectTransform)).gameObject;
					if (currentLevel == 0)
					{
						gameObject3 = gameObject4;
						num = 5;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 0;
					}
					break;
				}
				default:
					((Item_IncreaseMedal)(this)).Update((cfg.Cultivation.ESpecialityType)((int)type), (targetLevel), (Action<RectTransform, string, string>)(clickAction));
					((TMP_Text)(((Item_IncreaseMedalBase)(this)).u_ComText_LevelTextMeshProUGUI)).text = (string)(currentLevel.ToString());
					num4 = targetLevel - currentLevel;
					((GameObject)(((UnityEngine.Component)(((Item_IncreaseMedalBase)(this)).u_ComText_UpgradeTextMeshProUGUI)).gameObject)).SetActive((((num4 > 0) ? ((byte)1) : ((byte)0))) != 0);
					if (num4 > 0)
					{
						num = 2;
						break;
					}
					goto IL_0115;
				case 2:
					((TMP_Text)(((Item_IncreaseMedalBase)(this)).u_ComText_UpgradeTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (num4)));
					goto IL_0115;
				case 5:
					gameObject2 = gameObject3;
					num3 = ((num4 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0143;
				case 3:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_0143:
					num2 = num3;
					gameObject = gameObject2;
					num = 3;
					break;
					IL_0115:
					num = 4;
					break;
				}
			}
		}

		public void Update(cfg.Cultivation.ESpecialityType type, int level, bool isNew, int upgrade, Action<RectTransform, string, string> clickAction)
		{
			_type = type;
			_level = level;
			_upgrade = upgrade;
			((Item_IncreaseMedal)(this)).UpdateSpeciality(((isNew ? ((byte)1) : ((byte)0))) != 0);
			_clickAction = clickAction;
		}

		private void UpdateSpeciality(bool isNew)
		{
			int num = 1;
			TextMeshProUGUI textMeshProUGUI2 = default;
			GameObject gameObject3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI;
				string text;
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 6:
					textMeshProUGUI = textMeshProUGUI2;
					text = _upgrade.ToString();
					goto IL_015c;
				case 4:
					gameObject2 = gameObject3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0183;
				case 3:
				{
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj);
					GameObject gameObject4 = ((UnityEngine.Component)(((Item_IncreaseMedalBase)(this)).u_ComText_UpgradeTextMeshProUGUI)).gameObject;
					if (_upgrade > _level)
					{
						gameObject3 = gameObject4;
						num = 0;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 4;
					}
					continue;
				}
				case 5:
					textMeshProUGUI = textMeshProUGUI2;
					text = _level.ToString();
					goto IL_015c;
				case 0:
					gameObject2 = gameObject3;
					num3 = (((isNew ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0183;
				case 2:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						((TMP_Text)(((Item_IncreaseMedalBase)(this)).u_ComText_UpgradeTextMeshProUGUI)).text = (string)(ZString.Format((string)(">{0}"), (_upgrade)));
						((GameObject)(((UnityEngine.Component)(((Item_IncreaseMedalBase)(this)).u_ComImg_NewRectTransform)).gameObject)).SetActive(((isNew ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_015c:
					obj = text;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 3;
					continue;
					IL_0183:
					num2 = num3;
					gameObject = gameObject2;
					num = 2;
					continue;
				}
				((Item_IncreaseMedal)(this)).SetSpecialityComponentActive((((byte)(0))) != 0);
				((Item_IncreaseMedal)(this)).SetSpecialityComponentActive(((int)_type), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((TMP_Text)(((Item_IncreaseMedalBase)(this)).u_ComText_Level_1TextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (ExprUtility.Multiply((-1691519837), (0)))));
				TextMeshProUGUI textMeshProUGUI4 = ((Item_IncreaseMedalBase)(this)).u_ComText_LevelTextMeshProUGUI;
				if (!isNew)
				{
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 5;
				}
				else
				{
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 6;
				}
			}
		}
	}
}
