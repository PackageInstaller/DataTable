namespace VGame.YIUI.Pad
{
	public sealed class Node_Bottom : Node_BottomBase
	{
		private bool isCollect;

		private bool isLike;

		private int likeCount;

		private int favoriteCount;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Node_BottomBase)(this)).u_ComBtn_LikeYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickLike)));
			((UnityEngine.Events.UnityEvent)(((Button)(((Node_BottomBase)(this)).u_ComBtn_CollectYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnCLickCollect)));
		}

		private void ToggleInteraction(ref bool isActive, Animator animator, TextMeshProUGUI textComponent, int baseCount)
		{
			int num = 2;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 0:
					num6 = ExprUtility.Add((baseCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00b2;
				default:
					isActive = (isActive ? 1 : 0) == 0;
					num5 = (isActive ? UIAnimNameDefine.ShowHash : UIAnimNameDefine.HideHash);
					num = 3;
					break;
				case 3:
				{
					int num4 = num5;
					((Animator)(animator)).Play((num4), (ExprUtility.Multiply((-1691519837), (0))), (1913848805));
					if (!isActive)
					{
						num6 = baseCount;
						goto IL_00b2;
					}
					num = 0;
					break;
				}
				case 1:
					{
						int num2 = num3;
						((TMP_Text)(textComponent)).SetText((string)(num2.ToString()), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_00b2:
					num3 = num6;
					num = 1;
					break;
				}
			}
		}

		private unsafe void OnCLickCollect()
		{
			((Node_Bottom)(this)).ToggleInteraction(ref isCollect, (Animator)(((Node_BottomBase)(this)).u_ComBtn_CollectAnimator), (TextMeshProUGUI)(((Node_BottomBase)(this)).u_ComTxt_CollectTextMeshProUGUI), (favoriteCount));
		}

		private unsafe void OnClickLike()
		{
			((Node_Bottom)(this)).ToggleInteraction(ref isLike, (Animator)(((Node_BottomBase)(this)).u_ComBtn_LikeAnimator), (TextMeshProUGUI)(((Node_BottomBase)(this)).u_ComTxt_LikeTextMeshProUGUI), (likeCount));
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

		public void SetData(NewsData data)
		{
			CNews newsCfg = data.NewsCfg;
			likeCount = ((CNews)(newsCfg)).Like;
			favoriteCount = ((CNews)(newsCfg)).Favorite;
			((TMP_Text)(((Node_BottomBase)(this)).u_ComTxt_CollectTextMeshProUGUI)).SetText((string)(favoriteCount.ToString()), (((byte)(1))) != 0);
			((TMP_Text)(((Node_BottomBase)(this)).u_ComTxt_LikeTextMeshProUGUI)).SetText((string)(likeCount.ToString()), (((byte)(1))) != 0);
			string text = Lang.GetText((((CNews)(newsCfg)).Title), (((byte)(0))) != 0);
			((TMP_Text)(((Node_BottomBase)(this)).u_ComTxt_MainTitleTextMeshProUGUI)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			string text2 = Lang.GetText((((CNews)(newsCfg)).SubTitle), (((byte)(0))) != 0);
			((TMP_Text)(((Node_BottomBase)(this)).u_ComTxt_SubTitleTextMeshProUGUI)).SetText((string)(text2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			string text3 = Lang.GetText((((CNews)(newsCfg)).Content), (((byte)(0))) != 0);
			((TMP_Text)(((Node_BottomBase)(this)).u_ComTxt_DetailTextMeshProUGUI)).SetText((string)(text3), (((byte)(1))) != 0);
			((UIStateBinder)(((Node_BottomBase)(this)).u_ComBottomState)).ApplyState(((int)((CNews)(newsCfg)).Style));
		}
	}
}
