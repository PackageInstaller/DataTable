namespace VGame.YIUI.MyIdol
{
	public sealed class MyIdolVotingItem : MyIdolVotingItemBase
	{
		private sealed class PressAnimBridge : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
		{
			private Animator _animator;

			private void Awake()
			{
				_animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
			}

			public void OnPointerDown(PointerEventData eventData)
			{
								goto __obf_state_525_default;
				__obf_state_525_default:
					if (((PointerEventData)(eventData)).button != PointerEventData.InputButton.Left)
					{
						return;
					}
					goto __obf_state_525_0;
				__obf_state_525_1:
					((Animator)(_animator)).PlayAnimation((string)("UI_MyIdolVotingItem_Btn_Pressed"));
					return;
				__obf_state_525_0:
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_525_1;
					}
					return;


			}

			public void OnPointerUp(PointerEventData eventData)
			{
								goto __obf_state_526_default;
				__obf_state_526_default:
					if (((PointerEventData)(eventData)).button == PointerEventData.InputButton.Left)
					{
						goto __obf_state_526_2;
					}
					return;
				__obf_state_526_1:
					((Animator)(_animator)).PlayAnimation((string)("UI_MyIdolVotingItem_Btn_Normal"));
					return;
				__obf_state_526_2:
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_526_1;
					}
					return;


			}
		}

		private const string ClickAnimName = "UI_MyIdolVotingItem_Btn_Click";

		private const string PressedAnimName = "UI_MyIdolVotingItem_Btn_Pressed";

		private const string NormalAnimName = "UI_MyIdolVotingItem_Btn_Normal";

		private Action<int> _clickAct;

		private int _votingNum;

		protected override void Initialize()
		{
			int num = 0;
			GameObject gameObject = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					((GameObject)(gameObject)).AddComponent<MyIdolVotingItem.PressAnimBridge>();
					return;
				case 1:
					gameObject = (GameObject)obj2;
					if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					if ((UnityEngine.Object)(((GameObject)(gameObject)).GetComponent<MyIdolVotingItem.PressAnimBridge>()) == (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (!(UnityEngine.Object)(((MyIdolVotingItemBase)(this)).u_ComClickAnimator) != (UnityEngine.Object)(null))
					{
						obj = null;
						break;
					}
					num = 4;
					continue;
				case 4:
					obj = ((UnityEngine.Component)(((MyIdolVotingItemBase)(this)).u_ComClickAnimator)).gameObject;
					break;
				}
				obj2 = obj;
				num = 1;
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

		protected override void OnEventClickSelectVotingAction()
		{
			int num = 1;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action(_votingNum);
					return;
				}
				((Animator)(((MyIdolVotingItemBase)(this)).u_ComClickAnimator)).PlayAnimation((string)("UI_MyIdolVotingItem_Btn_Click"));
				Action<int> clickAct = _clickAct;
				if (clickAct == null)
				{
					action = clickAct;
					num = 0;
				}
				else
				{
					action = clickAct;
					num = 2;
				}
			}
		}

		public void SetVotingInfo(int num, Action<int> callback)
		{
			int num2 = 0;
			CItemConf cItemConf = default;
			string text = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num2)
				{
				case 1:
					text2 = ((CItemConf)(cItemConf)).ItemIconName;
					goto IL_01ba;
				case 5:
					((ETTask)(((Image)(((MyIdolVotingItemBase)(this)).u_ComImg_ItemIconImage)).SetImageSpriteByIconStr((string)(text), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				case 4:
					num2 = ((!string.IsNullOrEmpty(((CItemConf)(cItemConf)).CurrencySmallIconName)) ? 2 : 1);
					continue;
				case 2:
					text2 = ((CItemConf)(cItemConf)).CurrencySmallIconName;
					goto IL_01ba;
				case 3:
					{
						text = (string)obj;
						if (!string.IsNullOrEmpty(text))
						{
							num2 = 5;
							continue;
						}
						return;
					}
					IL_01ba:
					obj = text2;
					num2 = 3;
					continue;
				}
				_votingNum = num;
				_clickAct = callback;
				((TMP_Text)(((MyIdolVotingItemBase)(this)).u_ComTicketNumTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}"), (_votingNum)));
				int num3 = ((TbMyIdolConst)(((Tables)(CfgManager.tables)).TbMyIdolConst)).ExpPerLetter * _votingNum;
				((TMP_Text)(((MyIdolVotingItemBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(ZString.Format((string)("经验{0}"), (num3)));
				long num4 = ((BackpackComponent)(((Entity)(YIUIComponent.ClientScene)).BackpackComp())).GetBagItemCountByItemID((1002000002));
				((MyIdolVotingItem)(this)).SetVotingStatus((num4));
				cItemConf = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).GetOrDefault((1002000002));
				if (cItemConf != null)
				{
					num2 = 4;
					continue;
				}
				return;
			}
		}

		public void SetVotingStatus(long itemCount)
		{
			int num = 1;
			MyIdolVotingItem myIdolVotingItem3 = default;
			MyIdolVotingItem myIdolVotingItem = default;
			int num2 = default;
			while (true)
			{
				MyIdolVotingItem myIdolVotingItem2;
				int num3;
				switch (num)
				{
				case 2:
					myIdolVotingItem2 = myIdolVotingItem3;
					num3 = 1;
					goto IL_007b;
				case 0:
					myIdolVotingItem2 = myIdolVotingItem3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_007b;
				case 3:
					{
						((MyIdolVotingItemBase)(myIdolVotingItem)).ApplyStateColor((MyIdolVotingItemBase.EColor)(num2));
						return;
					}
					IL_007b:
					num2 = num3;
					myIdolVotingItem = myIdolVotingItem2;
					num = 3;
					continue;
				}
				if (((itemCount < _votingNum) ? 1 : 0) != 0)
				{
					myIdolVotingItem3 = this;
					num = 2;
				}
				else
				{
					myIdolVotingItem3 = this;
					num = 0;
				}
			}
		}
	}
}
