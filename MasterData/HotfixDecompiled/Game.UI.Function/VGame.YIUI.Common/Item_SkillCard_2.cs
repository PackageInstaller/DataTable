namespace VGame.YIUI.Common
{
	public sealed class Item_SkillCard_2 : Item_SkillCard_2Base
	{
		private int _characterId;

		private int _skillId;

		private bool _isUnlock;

		private Action<string, string, string> _actionTips;

		private const string ColorTag = "<color=#04d156>{0}</color>";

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
			((UnityEventBase)(((Button)(((Item_SkillCard_2Base)(this)).u_ComPressBtnUIButton)).onClick)).RemoveAllListeners();
			_actionTips = null;
		}

		public unsafe void SetData(CNumericSkill conf, int curLogic, bool showValue = false, bool showFrame = false, bool preview = false, bool isRoundedCorner = false)
		{
			if (conf == null)
			{
				return;
			}
			int num = 1;
			Item_SkillCard_2 item_SkillCard_3 = default;
			Color color = default;
			bool flag = default;
			int num4 = default;
			Item_SkillCard_2 item_SkillCard_ = default;
			int num3 = default;
			while (true)
			{
				Item_SkillCard_2 item_SkillCard_2;
				int num5;
				int num2;
				switch (num)
				{
				case 3:
					item_SkillCard_2 = item_SkillCard_3;
					num5 = 1;
					goto IL_02d2;
				case 10:
					((ETTask)(((Image)(((Item_SkillCard_2Base)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CNumericSkill)(conf)).Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_0259;
				case 5:
					item_SkillCard_2 = item_SkillCard_3;
					num5 = 0;
					goto IL_02d2;
				case 9:
					num2 = (((uint)((CNumericSkill)(conf)).IconType > (uint)(0)) ? 1 : 0);
					goto IL_02e1;
				case 11:
				{
					cfg.Board.ERarityType eRarityType = (cfg.Board.ERarityType)ExprUtility.Subtract(((int)((CNumericSkill)(conf)).IconType), (ExprUtility.Xor((-2097817526), (-2097817525))));
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).Get((cfg.Board.ERarityType)((int)eRarityType)))).Color), out color);
					((Graphic)(((Item_SkillCard_2Base)(this)).u_ComRightAngleFrameProceduralImage)).color = (color);
					((Graphic)(((Item_SkillCard_2Base)(this)).u_ComRoundedFrameProceduralImage)).color = (color);
					goto IL_0264;
				}
				case 4:
					flag = (byte)num4 != 0;
					if (flag)
					{
						num = 11;
						continue;
					}
					goto IL_0264;
				case 2:
					Log.LogError((string)("[Item_SkillCard_2] Icon is empty Name{0} ID{1}"), (string)(((CNumericSkill)(conf)).Name), (((CNumericSkill)(conf)).Id));
					goto IL_0259;
				case 6:
					((GameObject)(((UnityEngine.Component)(((Item_SkillCard_2Base)(this)).u_ComPlus_IconRectTransform)).gameObject)).SetActive((((((CNumericSkill)(conf)).PSkillLevel > ExprUtility.Xor((-2097817526), (-2097817525))) ? ((byte)1) : ((byte)0))) != 0);
					((Item_SkillCard_2)(this)).SetLockState((((curLogic < ((CNumericSkill)(conf)).UnlockValue) ? ((byte)1) : ((byte)0))) != 0);
					((Item_SkillCard_2)(this)).SetValueText((((CNumericSkill)(conf)).UnlockValue), ((showValue ? ((byte)1) : ((byte)0))) != 0, ((preview ? ((byte)1) : ((byte)0))) != 0);
					num = (showFrame ? 9 : 8);
					continue;
				case 0:
					((Item_SkillCard_2Base)(item_SkillCard_)).ApplyStateIsBattle((Item_SkillCard_2Base.EIsBattle)(num3));
					num = ((!string.IsNullOrEmpty(((CNumericSkill)(conf)).Icon)) ? 10 : 2);
					continue;
				case 8:
					num2 = 0;
					goto IL_02e1;
				case 7:
					{
						((Item_SkillCard_2)(this)).SetFrameState(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_02e1:
					num4 = num2;
					num = 4;
					continue;
					IL_0259:
					num = 6;
					continue;
					IL_02d2:
					num3 = num5;
					item_SkillCard_ = item_SkillCard_2;
					num = 0;
					continue;
					IL_0264:
					num = 7;
					continue;
				}
				_skillId = ((CNumericSkill)(conf)).Id;
				if (!isRoundedCorner)
				{
					item_SkillCard_3 = this;
					num = 5;
				}
				else
				{
					item_SkillCard_3 = this;
					num = 3;
				}
			}
		}

		public void SetFrameState(bool selected)
		{
			int num = 1;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 0:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_006d;
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006d;
				case 3:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_006d:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 3;
					continue;
				}
				UIStateBinder uIStateBinder4 = ((Item_SkillCard_2Base)(this)).u_ComFrame;
				if (!selected)
				{
					uIStateBinder3 = uIStateBinder4;
					num = 0;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 2;
				}
			}
		}

		public void SetSelectedSkill(int skillId)
		{
			int num = 3;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num2 = default;
			while (true)
			{
				GameObject gameObject2;
				int num3;
				switch (num)
				{
				case 2:
					gameObject2 = gameObject3;
					num3 = 0;
					goto IL_0071;
				case 1:
					gameObject2 = gameObject3;
					num3 = ((_skillId == skillId) ? 1 : 0);
					goto IL_0071;
				case 0:
					{
						((GameObject)(gameObject)).SetActive((((byte)num2)) != 0);
						return;
					}
					IL_0071:
					num2 = num3;
					gameObject = gameObject2;
					num = 0;
					continue;
				}
				GameObject gameObject4 = ((UnityEngine.Component)(((Item_SkillCard_2Base)(this)).u_ComImg_SelectFrameImage)).gameObject;
				if (skillId != -1)
				{
					gameObject3 = gameObject4;
					num = 1;
				}
				else
				{
					gameObject3 = gameObject4;
					num = 2;
				}
			}
		}

		public void OnClickAddListener(Action<Item_SkillCard_2> action)
		{
			((UnityEventBase)(((Button)(((Item_SkillCard_2Base)(this)).u_ComPressBtnUIButton)).onClick)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_SkillCard_2Base)(this)).u_ComPressBtnUIButton)).onClick)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 1;
				Action<Item_SkillCard_2> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						Action<Item_SkillCard_2> action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 2;
						}
						else
						{
							action2 = action3;
							num = 0;
						}
						break;
					}
					case 2:
						return;
					case 0:
						action2(this);
						return;
					}
				}
			})));
		}

		public void SetClickAudio(int soundId)
		{
			((Item_SkillCard_2Base)(this)).u_ComPressBtnUIButton.btnAudioId = soundId;
		}

		public void SetLockState(bool isLock)
		{
			((UIStateBinder)(((Item_SkillCard_2Base)(this)).u_ComState)).ApplyState(((isLock ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetValueText(int value, bool showValue, bool preview)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("<color=#04d156>{0}</color>"), (value));
					goto IL_0065;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = value.ToString();
					goto IL_0065;
				case 0:
					{
						((TMP_Text)(textMeshProUGUI)).SetText((string)(obj), (((byte)(1))) != 0);
						((UIStateBinder)(((Item_SkillCard_2Base)(this)).u_ComValue)).ApplyState(((showValue ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0065:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 0;
					continue;
				}
				TextMeshProUGUI textMeshProUGUI4 = ((Item_SkillCard_2Base)(this)).u_ComTxt_ValueTextMeshProUGUI;
				if (!preview)
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 2;
				}
			}
		}

		public void OnRelease()
		{
			_actionTips = null;
			((UnityEventBase)(((Button)(((Item_SkillCard_2Base)(this)).u_ComPressBtnUIButton)).onClick)).RemoveAllListeners();
		}
	}
}
