namespace VGame.YIUI.BattleTopHud
{
	public sealed class Item_Buff_Skill : Item_Buff_SkillBase
	{
		private Item_Buff_SkillData _data;

		private Action<RectTransform, string, string> _onClickShowTips;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Buff_SkillBase)(this)).u_ComUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickShowTips)));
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

		public void SetData(Item_Buff_SkillData data)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					((TMP_Text)(((Item_Buff_SkillBase)(this)).u_ComTxt_NumTextMeshProUGUI)).SetText((string)(data.num.ToString()), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Item_Buff_SkillBase)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				case 1:
					((ETTask)(((Image)(((Item_Buff_SkillBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					goto IL_0032;
				case 4:
					num = ((data.num <= ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 2);
					continue;
				case 5:
					if (!string.IsNullOrEmpty(data.Icon))
					{
						num = 1;
						continue;
					}
					goto IL_0032;
				case 0:
					{
						((GameObject)(((UnityEngine.Component)(((Item_Buff_SkillBase)(this)).u_ComTxt_NumTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0032:
					num = 4;
					continue;
				}
				_data = data;
				((GameObject)(((UnityEngine.Component)(((Item_Buff_SkillBase)(this)).u_ComNonEmptyRectTransform)).gameObject)).SetActive((((data != null) ? ((byte)1) : ((byte)0))) != 0);
				((GameObject)(((UnityEngine.Component)(((Item_Buff_SkillBase)(this)).u_ComEmptyRectTransform)).gameObject)).SetActive((((data == null) ? ((byte)1) : ((byte)0))) != 0);
				if (data == null)
				{
					return;
				}
				num = 5;
			}
		}

		public void SetTipsCallback(Action<RectTransform, string, string> onClickShowTips)
		{
			_onClickShowTips = onClickShowTips;
		}

		private void OnClickShowTips()
		{
			int num = 4;
			Action<RectTransform, string, string> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Action<RectTransform, string, string> onClickShowTips = _onClickShowTips;
					if (onClickShowTips == null)
					{
						action = onClickShowTips;
						num = 0;
					}
					else
					{
						action = onClickShowTips;
						num = 1;
					}
					break;
				}
				default:
					if (_data == null)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if (!string.IsNullOrEmpty(_data.Desc))
					{
						num = 2;
						break;
					}
					return;
				case 0:
					return;
				case 1:
					action(((UnityEngine.Component)(((Item_Buff_SkillBase)(this)).u_ComUIButton)).transform as RectTransform, _data.Name, _data.Desc);
					return;
				}
			}
		}
	}
}
