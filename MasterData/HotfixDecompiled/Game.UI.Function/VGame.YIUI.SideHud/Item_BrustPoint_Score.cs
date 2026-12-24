namespace VGame.YIUI.SideHud
{
	public sealed class Item_BrustPoint_Score : Item_BrustPoint_ScoreBase
	{
		private float _mineBarValue;

		private RectTransform _barRectTransform;

		private RectTransform _moveAreaRectTransform;

		private System.Action _onPointDownShowTips;

		private System.Action _onPointUpHideTips;

		protected override void Initialize()
		{
			int num = 2;
			Item_BrustPoint_Score item_BrustPoint_Score3 = default;
			RectTransform rectTransform = default;
			Item_BrustPoint_Score item_BrustPoint_Score = default;
			object obj = default;
			while (true)
			{
				Item_BrustPoint_Score item_BrustPoint_Score2;
				object obj2;
				switch (num)
				{
				case 0:
					item_BrustPoint_Score2 = item_BrustPoint_Score3;
					obj2 = null;
					goto IL_006b;
				case 1:
					item_BrustPoint_Score2 = item_BrustPoint_Score3;
					obj2 = ((Transform)(rectTransform)).parent;
					goto IL_006b;
				case 3:
					{
						item_BrustPoint_Score._barRectTransform = obj as RectTransform;
						((UnityEngine.Events.UnityEvent)(((Button)(((Item_BrustPoint_ScoreBase)(this)).u_ComImg_IconButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickShowTips)));
						((UnityEngine.Events.UnityEvent)(((Button)(((Item_BrustPoint_ScoreBase)(this)).u_ComImg_IconButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickShowTips)));
						return;
					}
					IL_006b:
					obj = obj2;
					item_BrustPoint_Score = item_BrustPoint_Score2;
					num = 3;
					continue;
				}
				_moveAreaRectTransform = ((Item_BrustPoint_ScoreBase)(this)).u_ComNode_MoveAreaRectTransform;
				RectTransform moveAreaRectTransform = _moveAreaRectTransform;
				if ((object)moveAreaRectTransform == null)
				{
					rectTransform = moveAreaRectTransform;
					item_BrustPoint_Score3 = this;
					num = 0;
				}
				else
				{
					rectTransform = moveAreaRectTransform;
					item_BrustPoint_Score3 = this;
					num = 1;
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

		public void SetTag(string icon)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((Item_BrustPoint_ScoreBase)(this)).u_ComImg_IconButton)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				default:
					num = (string.IsNullOrEmpty(icon) ? 0 : 1);
					break;
				case 1:
					((ETTask)(((Image)(((Item_BrustPoint_ScoreBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((GameObject)(((UnityEngine.Component)(((Item_BrustPoint_ScoreBase)(this)).u_ComImg_IconButton)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		public void SetTipsCallback(System.Action onPointDownShowTips, System.Action onPointUpHideTips)
		{
			_onPointDownShowTips = onPointDownShowTips;
			_onPointUpHideTips = onPointUpHideTips;
		}

		public void SetScore(int mine, int enemy)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					_mineBarValue = Mathf.Clamp01((ExprUtility.Divide((mine), (num2))));
					((UIDataValueBase<float>)(((Item_BrustPoint_ScoreBase)(this)).u_DataMineBarValue)).SetValue((_mineBarValue), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((UIDataValueBase<float>)(((Item_BrustPoint_ScoreBase)(this)).u_DataEnemyBarValue)).SetValue((Mathf.Clamp01(((float)enemy / (float)num2))), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0039;
				default:
					((UIDataValueBase<int>)(((Item_BrustPoint_ScoreBase)(this)).u_DataMinePoint)).SetValue((mine), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<int>)(((Item_BrustPoint_ScoreBase)(this)).u_DataEnemyPoint)).SetValue((enemy), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
					num2 = mine + enemy;
					num = ((num2 > 0) ? 2 : 1);
					break;
				case 1:
					_mineBarValue = 1671585825;
					((UIDataValueBase<float>)(((Item_BrustPoint_ScoreBase)(this)).u_DataMineBarValue)).SetValue((_mineBarValue), (((byte)(0))) != 0, (((byte)(1))) != 0);
					((UIDataValueBase<float>)(((Item_BrustPoint_ScoreBase)(this)).u_DataEnemyBarValue)).SetValue((1671585825), (((byte)(0))) != 0, (((byte)(1))) != 0);
					goto IL_0039;
				case 0:
					{
						((Item_BrustPoint_Score)(this)).SetMoveAreaPosX((_mineBarValue));
						return;
					}
					IL_0039:
					num = 0;
					break;
				}
			}
		}

		private unsafe void SetMoveAreaPosX(float mineBarValue)
		{
						goto __obf_state_230_default;
			__obf_state_230_default:
				if ((UnityEngine.Object)(_barRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_230_1;
			__obf_state_230_1:
				if (!(UnityEngine.Object)(_moveAreaRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_230_0;
				}
				return;
			__obf_state_230_0:
				{
					Rect rect = ((RectTransform)(_barRectTransform)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->width;
					float x = ExprUtility.Multiply((ExprUtility.Subtract((Mathf.Clamp01((mineBarValue))), (1671585825))), (num2));
					Vector2 vector = ((RectTransform)(_moveAreaRectTransform)).anchoredPosition;
					vector.x = x;
					((RectTransform)(_moveAreaRectTransform)).anchoredPosition = (vector);
					return;
				}


		}

		private void OnClickShowTips()
		{
			int num = 0;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action();
					return;
				}
				System.Action onPointDownShowTips = _onPointDownShowTips;
				if (onPointDownShowTips == null)
				{
					action = onPointDownShowTips;
					num = 2;
				}
				else
				{
					action = onPointDownShowTips;
					num = 1;
				}
			}
		}
	}
}
