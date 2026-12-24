namespace VGame.YIUI.Common
{
	public sealed class Item_ExpCard : Item_ExpCardBase, IUIElement<Item_ExpCardData>
	{
		private List<Image> _tagsImage = new List<Image>();

		protected override void Initialize()
		{
			_tagsImage.Add(((Item_ExpCardBase)(this)).u_ComPic_state_1Image);
			_tagsImage.Add(((Item_ExpCardBase)(this)).u_ComPic_state_2Image);
			_tagsImage.Add(((Item_ExpCardBase)(this)).u_ComPic_state_3Image);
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

		public unsafe void SetData(Item_ExpCardData data, int idx)
		{
			int num = 7;
			int num2 = default;
			CChessTagColorConf cChessTagColorConf = default;
			cfg.Board.CChessTagConf cChessTagConf = default;
			Color color = default;
			while (true)
			{
				switch (num)
				{
				case 8:
				{
					cfg.Board.CChessTag cChessTag = data.cChessTags[num2];
					cChessTagColorConf = ((TbChessTagColorConf)(((Tables)(CfgManager.tables)).TbChessTagColorConf)).GetOrDefault((cfg.Board.EChessTagColor)((int)((cfg.Board.CChessTag)(cChessTag)).TagColor));
					cChessTagConf = ((cfg.Board.TbChessTagConf)(((Tables)(CfgManager.tables)).TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
					if (cChessTagConf != null)
					{
						num = 0;
						break;
					}
					goto IL_0135;
				}
				case 4:
					if (num2 >= 3)
					{
						goto IL_00e2;
					}
					num = 1;
					break;
				case 2:
					num2 += 1;
					goto IL_00d6;
				case 3:
					num2 = 0;
					goto IL_00d6;
				case 5:
					((GameObject)(((UnityEngine.Component)(_tagsImage[num2])).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0196;
				default:
					((UIStateBinder)(((Item_ExpCardBase)(this)).u_ComState)).ApplyState((data.state));
					if (data.state != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					num = ((num2 >= data.cChessTags.Count) ? 5 : 8);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(_tagsImage[num2])).gameObject)).SetActive((((byte)(1))) != 0);
					((ETTask)(((Image)(_tagsImage[num2])).SetImageSpriteByIconStr((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).BG), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					UnityEngine.ColorUtility.TryParseHtmlString((string)(((CChessTagColorConf)(cChessTagColorConf)).Color), out color);
					((Graphic)(_tagsImage[num2])).color = (color);
					goto IL_0135;
				case 9:
					if (num2 >= _tagsImage.Count)
					{
						goto IL_00e2;
					}
					goto IL_0196;
				case 6:
					{
						((ETTask)(((Image)(((Item_ExpCardBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(data.Icon), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
						return;
					}
					IL_00e2:
					num = 6;
					break;
					IL_0135:
					num = 9;
					break;
					IL_0196:
					num = 2;
					break;
					IL_00d6:
					num = 4;
					break;
				}
			}
		}

		public void OnPointUpAddListener(UnityAction action)
		{
			((UnityEventBase)(((PressBtn)(((Item_ExpCardBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_ExpCardBase)(this)).u_ComPressBtnPressBtn)).OnPointUp)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 1;
				UnityAction unityAction = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						((GameObject)(((UnityEngine.Component)(((Item_ExpCardBase)(this)).u_ComImg_SelectFrammeRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						UnityAction unityAction2 = action;
						if (unityAction2 == null)
						{
							unityAction = unityAction2;
							num = 0;
						}
						else
						{
							unityAction = unityAction2;
							num = 2;
						}
						break;
					}
					case 0:
						return;
					case 2:
						unityAction();
						return;
					}
				}
			})));
		}

		public void OnPointDownAddListener(Action<Item_ExpCard> action)
		{
			((UnityEventBase)(((PressBtn)(((Item_ExpCardBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).RemoveAllListeners();
			((UnityEngine.Events.UnityEvent)(((PressBtn)(((Item_ExpCardBase)(this)).u_ComPressBtnPressBtn)).OnPointDown)).AddListener((UnityAction)((UnityAction)(() =>
			{
				int num = 1;
				Action<Item_ExpCard> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						((GameObject)(((UnityEngine.Component)(((Item_ExpCardBase)(this)).u_ComImg_SelectFrammeRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
						Action<Item_ExpCard> action3 = action;
						if (action3 == null)
						{
							action2 = action3;
							num = 0;
						}
						else
						{
							action2 = action3;
							num = 2;
						}
						break;
					}
					case 0:
						return;
					case 2:
						action2(this);
						return;
					}
				}
			})));
		}
	}
}
