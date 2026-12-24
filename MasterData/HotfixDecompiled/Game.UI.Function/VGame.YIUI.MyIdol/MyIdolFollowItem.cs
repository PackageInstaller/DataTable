namespace VGame.YIUI.MyIdol
{
	public sealed class MyIdolFollowItem : MyIdolFollowItemBase
	{
		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private bool _isFollowIdol;

		private int _slotIndex = -1;

		private MyIdolFollowIconDrag _iconDrag;

		private const string AnimDropable = "UI_MyIdolFollowItem_Dropable";

		private const int DropHighlightLayer = 1;

		private bool _dropHighlightOn;

		protected override void Initialize()
		{
			int num = 9;
			Canvas canvas = default;
			Transform transform = default;
			RectTransform rectTransform = default;
			object obj2 = default;
			MyIdolFollowIconDrag myIdolFollowIconDrag = default;
			GameObject gameObject = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 12:
					obj = null;
					goto IL_0244;
				case 6:
					obj = null;
					goto IL_0244;
				case 0:
					obj = ((UnityEngine.Component)(canvas)).transform;
					goto IL_0244;
				case 3:
					if ((UnityEngine.Object)(_iconDrag) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 5:
				{
					Canvas canvas2 = ((UnityEngine.Component)(transform)).GetComponentInParent<Canvas>();
					if ((object)canvas2 == null)
					{
						canvas = canvas2;
						num = 10;
					}
					else
					{
						canvas = canvas2;
						num = 0;
					}
					break;
				}
				case 8:
					rectTransform = obj2 as RectTransform;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					_iconDrag.dragCanvas = rectTransform;
					_iconDrag.onDragEnd = OnIconDragEnd;
					return;
				case 7:
					myIdolFollowIconDrag = ((GameObject)(((UnityEngine.Component)(((MyIdolFollowItemBase)(this)).u_ComMyIdolAvatarIconImage)).gameObject)).AddComponent<MyIdolFollowIconDrag>();
					goto IL_0078;
				case 2:
				{
					Transform transform2 = ((GameObject)(gameObject)).transform;
					if ((object)transform2 == null)
					{
						transform = transform2;
						num = 6;
					}
					else
					{
						transform = transform2;
						num = 5;
					}
					break;
				}
				case 10:
					obj = null;
					goto IL_0244;
				case 4:
				{
					_iconDrag = myIdolFollowIconDrag;
					GameObject ownerGameObject = OwnerGameObject;
					if ((object)ownerGameObject == null)
					{
						gameObject = ownerGameObject;
						num = 12;
					}
					else
					{
						gameObject = ownerGameObject;
						num = 2;
					}
					break;
				}
				default:
				{
					UIAnimationAdapter[] array = new UIAnimationAdapter[1];
					array[0] = ((MyIdolFollowItemBase)(this)).u_ComUIAnimationAdapter_1;
					((UIBase)(this)).AddExtraAnimAdapter((array));
					if ((UnityEngine.Object)(((MyIdolFollowItemBase)(this)).u_ComMyIdolAvatarIconImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 11;
					break;
				}
				case 11:
					{
						myIdolFollowIconDrag = ((GameObject)(((UnityEngine.Component)(((MyIdolFollowItemBase)(this)).u_ComMyIdolAvatarIconImage)).gameObject)).GetComponent<MyIdolFollowIconDrag>();
						if ((UnityEngine.Object)(myIdolFollowIconDrag) == (UnityEngine.Object)(null))
						{
							num = 7;
							break;
						}
						goto IL_0078;
					}
					IL_0244:
					obj2 = obj;
					num = 8;
					break;
					IL_0078:
					num = 4;
					break;
				}
			}
		}

		protected override void OnDestroy()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_iconDrag) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					_iconDrag.onDragStart = null;
					_iconDrag.onDragEnd = null;
					return;
				}
				num = 1;
			}
		}

		public void SetMyIdolFollowItem(FollowIdolData data, int slotIndex = -1)
		{
			int num = 1;
			MyIdolFollowItem myIdolFollowItem = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			MyIdolFollowItem myIdolFollowItem3 = default;
			MyIdolFollowItem myIdolFollowItem6 = default;
			int isFollowIdol = default;
			MyIdolFollowItem myIdolFollowItem5 = default;
			int ipCharacterEnum = default;
			while (true)
			{
				MyIdolFollowItem myIdolFollowItem4;
				int num3;
				MyIdolFollowItem myIdolFollowItem2;
				int num2;
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 12:
					myIdolFollowItem4 = myIdolFollowItem;
					num3 = 0;
					goto IL_0294;
				case 4:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((MyIdolFollowItemBase)(this)).u_ComMyIdolNameTexTextMeshProUGUI;
					if (!_isFollowIdol)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 7;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 6;
					}
					break;
				}
				case 5:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					if ((UnityEngine.Object)(_iconDrag) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 3:
				{
					CStreamerInfo cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)data.CharacterIP));
					((ETTask)(((Image)(((MyIdolFollowItemBase)(this)).u_ComMyIdolAvatarIconImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).StreamerIcon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					goto IL_0232;
				}
				case 2:
					((MyIdolFollowIconDrag)(_iconDrag)).SetSlotData((_slotIndex), (cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
					return;
				case 10:
					myIdolFollowItem2 = myIdolFollowItem3;
					num2 = (int)data.CharacterIP;
					goto IL_02bc;
				case 7:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "";
					goto IL_02e5;
				case 11:
					myIdolFollowItem6._isFollowIdol = (byte)isFollowIdol != 0;
					if (!_isFollowIdol)
					{
						myIdolFollowItem3 = this;
						num = 9;
					}
					else
					{
						myIdolFollowItem3 = this;
						num = 10;
					}
					break;
				case 0:
					myIdolFollowItem5._ipCharacterEnum = (cfg.ip_character.IPCharacterEnum)ipCharacterEnum;
					((GameObject)(((UnityEngine.Component)(((MyIdolFollowItemBase)(this)).u_ComImg_SelectFrameRectTransform)).gameObject)).SetActive(((_isFollowIdol ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyIdolFollowItemBase)(this)).u_ComMyIdolNoneFollowIconRectTransform)).gameObject)).SetActive(((((_isFollowIdol ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((MyIdolFollowItemBase)(this)).u_ComMyIdolIconRectTransform)).gameObject)).SetActive(((_isFollowIdol ? ((byte)1) : ((byte)0))) != 0);
					if (_isFollowIdol)
					{
						num = 3;
						break;
					}
					goto IL_0232;
				case 8:
					myIdolFollowItem4 = myIdolFollowItem;
					num3 = (((uint)data.CharacterIP > (uint)(0)) ? 1 : 0);
					goto IL_0294;
				case 9:
					myIdolFollowItem2 = myIdolFollowItem3;
					num2 = 0;
					goto IL_02bc;
				case 6:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ((cfg.ip_character.CIPCharacter)(((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum)))).Name;
					goto IL_02e5;
				default:
					{
						_slotIndex = slotIndex;
						if (data != null)
						{
							myIdolFollowItem = this;
							num = 8;
						}
						else
						{
							myIdolFollowItem = this;
							num = 12;
						}
						break;
					}
					IL_0232:
					num = 4;
					break;
					IL_0294:
					isFollowIdol = num3;
					myIdolFollowItem6 = myIdolFollowItem4;
					num = 11;
					break;
					IL_02e5:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 5;
					break;
					IL_02bc:
					ipCharacterEnum = num2;
					myIdolFollowItem5 = myIdolFollowItem2;
					num = 0;
					break;
				}
			}
		}

		public void SetMyIdolFollowItemForClone(cfg.ip_character.IPCharacterEnum ipEnum)
		{
			int num = 2;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				int num2;
				switch (num)
				{
				case 6:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "";
					goto IL_0178;
				case 3:
					num2 = ((((ipEnum == (cfg.ip_character.IPCharacterEnum)-1) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0152;
				case 4:
				{
					bool flag = (byte)num3 != 0;
					((GameObject)(((UnityEngine.Component)(((MyIdolFollowItemBase)(this)).u_ComImg_SelectFrameRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					CStreamerInfo cStreamerInfo = ((TbStreamerInfo)(((Tables)(CfgManager.tables)).TbStreamerInfo)).Get((cfg.ip_character.IPCharacterEnum)((int)ipEnum));
					((ETTask)(((Image)(((MyIdolFollowItemBase)(this)).u_ComMyIdolAvatarIconImage)).SetImageSpriteByIconStr((string)(((CStreamerInfo)(cStreamerInfo)).StreamerIcon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					TextMeshProUGUI textMeshProUGUI4 = ((MyIdolFollowItemBase)(this)).u_ComMyIdolNameTexTextMeshProUGUI;
					if (!flag)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 6;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 0;
					}
					break;
				}
				case 1:
					num2 = 0;
					goto IL_0152;
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ((cfg.ip_character.CIPCharacter)(((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).Get((cfg.ip_character.IPCharacterEnum)((int)ipEnum)))).Name;
					goto IL_0178;
				default:
					_ipCharacterEnum = ipEnum;
					num = ((ipEnum == cfg.ip_character.IPCharacterEnum.None) ? 1 : 3);
					break;
				case 5:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0152:
					num3 = num2;
					num = 4;
					break;
					IL_0178:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 5;
					break;
				}
			}
		}

		public void PlayDropHighlight()
		{
			UnityEngine.Animation animation = default;
						goto __obf_state_513_default;
			__obf_state_513_0:
				if ((UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)("UI_MyIdolFollowItem_Dropable"))) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_513_3;
			__obf_state_513_2:
				animation = ((MyIdolFollowItem)(this)).GetDropHighlightAnimation();
				if (!(UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
				{
					goto __obf_state_513_0;
				}
				return;
			__obf_state_513_default:
				if (!_dropHighlightOn)
				{
					goto __obf_state_513_2;
				}
				return;
			__obf_state_513_3:
				{
					_dropHighlightOn = (byte)(1) != 0;
					UnityEngine.AnimationState animationState = ((UnityEngine.Animation)(animation))[(string)("UI_MyIdolFollowItem_Dropable")];
					((UnityEngine.AnimationState)(animationState)).layer = (1);
					((UnityEngine.AnimationState)(animationState)).wrapMode = (WrapMode)(2);
					((UnityEngine.AnimationState)(animationState)).speed = (1908845755);
					((UnityEngine.AnimationState)(animationState)).time = (1913848805);
					((UnityEngine.Animation)(animation)).Play((string)("UI_MyIdolFollowItem_Dropable"));
					return;
				}


		}

		public void StopDropHighlight()
		{
			UnityEngine.Animation animation = default;
						goto __obf_state_514_default;
			__obf_state_514_default:
				if (!_dropHighlightOn)
				{
					return;
				}
				goto __obf_state_514_0;
			__obf_state_514_0:
				_dropHighlightOn = (byte)(0) != 0;
				animation = ((MyIdolFollowItem)(this)).GetDropHighlightAnimation();
				if ((UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_514_2;
			__obf_state_514_2:
				if (!(UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)("UI_MyIdolFollowItem_Dropable"))) == (UnityEngine.Object)(null))
				{
					goto __obf_state_514_3;
				}
				return;
			__obf_state_514_3:
				{
					((UnityEngine.Animation)(animation)).Stop((string)("UI_MyIdolFollowItem_Dropable"));
					UnityEngine.AnimationState animationState = ((UnityEngine.Animation)(animation))[(string)("UI_MyIdolFollowItem_Dropable")];
					((UnityEngine.AnimationState)(animationState)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					((UnityEngine.AnimationState)(animationState)).weight = (1908845755);
					((UnityEngine.AnimationState)(animationState)).time = (1913848805);
					((UnityEngine.AnimationState)(animationState)).speed = (1913848805);
					((UnityEngine.Animation)(animation)).Sample();
					((UnityEngine.AnimationState)(animationState)).enabled = (((byte)(0))) != 0;
					return;
				}


		}

		private UnityEngine.Animation GetDropHighlightAnimation()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(((MyIdolFollowItemBase)(this)).u_ComUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return ((UnityEngine.Component)(((MyIdolFollowItemBase)(this)).u_ComUIAnimationAdapter)).GetComponent<UnityEngine.Animation>();
				}
				num = 1;
			}
		}

		private void OnIconDragStart(int fromIndex)
		{
		}

		private void OnIconDragEnd(int fromIndex, int toIndex)
		{
			MyIdolFollowPanel myIdolFollowPanel = default;
						goto __obf_state_515_default;
			__obf_state_515_3:
				if (toIndex == fromIndex)
				{
					return;
				}
				goto __obf_state_515_0;
			__obf_state_515_default:
				if (toIndex < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_515_3;
			__obf_state_515_0:
				myIdolFollowPanel = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<MyIdolFollowPanel>();
				if (myIdolFollowPanel == null)
				{
					return;
				}
				goto __obf_state_515_2;
			__obf_state_515_2:
				((MyIdolFollowPanel)(myIdolFollowPanel)).SwapFollowSlot((fromIndex), (toIndex));
				return;


		}
	}
}
