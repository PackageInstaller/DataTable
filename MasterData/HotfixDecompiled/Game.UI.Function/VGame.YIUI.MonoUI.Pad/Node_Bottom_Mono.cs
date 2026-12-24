namespace VGame.YIUI.MonoUI.Pad
{
	public class Node_Bottom_Mono : VGameMonoUIBase
	{
		public const string ResPath = "VGameUI/Pad_New/Prefabs/DependentRes/Node_Bottom_Mono.prefab";

		public const string PkgName = "Pad";

		public const string ResName = "Node_Bottom";

		public TextMeshProUGUI u_ComTxt_MainTitleTextMeshProUGUI;

		public TextMeshProUGUI u_ComTxt_DetailTextMeshProUGUI;

		public TextMeshProUGUI u_ComTxt_CollectTextMeshProUGUI;

		public TextMeshProUGUI u_ComTxt_LikeTextMeshProUGUI;

		public TextMeshProUGUI u_ComTxt_SubTitleTextMeshProUGUI;

		public Animator u_ComBtn_LikeAnimator;

		public Animator u_ComBtn_CollectAnimator;

		public UIButton u_ComBtn_LikeYIUIButton;

		public UIStateBinder u_ComBottomState;

		public UIButton u_ComBtn_CommentUIButton;

		public UIButton u_ComBtn_CollectYIUIButton;

		private bool isCollect;

		private bool isLike;

		private int likeCount;

		private int favoriteCount;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void UIBind()
		{
						goto __obf_state_1143_default;
			__obf_state_1143_3:
				if ((UnityEngine.Object)(u_ComBtn_CollectYIUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1143_1;
				}
				return;
			__obf_state_1143_0:
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_LikeYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickLike)));
				goto IL_0021;
			__obf_state_1143_1:
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_CollectYIUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnCLickCollect)));
				return;
			__obf_state_1143_default:
				{
					if ((UnityEngine.Object)(u_ComBtn_LikeYIUIButton) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1143_0;
					}
					goto IL_0021;
				}
			IL_0021:
				goto __obf_state_1143_3;


		}

		protected override void UnUIBind()
		{
						goto __obf_state_1144_default;
			__obf_state_1144_3:
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_LikeYIUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClickLike)));
				goto IL_0093;
			__obf_state_1144_1:
				((UnityEngine.Events.UnityEvent)(((Button)(u_ComBtn_CollectYIUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnCLickCollect)));
				return;
			__obf_state_1144_default:
				if ((UnityEngine.Object)(u_ComBtn_LikeYIUIButton) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1144_3;
				}
				goto IL_0093;
			__obf_state_1144_2:
				{
					if ((UnityEngine.Object)(u_ComBtn_CollectYIUIButton) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1144_1;
					}
					return;
				}
			IL_0093:
				goto __obf_state_1144_2;


		}

		private void ToggleInteraction(ref bool isActive, Animator animator, TextMeshProUGUI textComponent, int baseCount)
		{
			int num = 2;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				int num6;
				switch (num)
				{
				case 0:
				{
					int num5 = num4;
					((Animator)(animator)).Play((num5), (0), (1913848805));
					if (isActive)
					{
						num = 3;
						break;
					}
					num6 = baseCount;
					goto IL_00a0;
				}
				case 3:
					num6 = ExprUtility.Add((baseCount), (1));
					goto IL_00a0;
				default:
					isActive = (isActive ? 1 : 0) == 0;
					num4 = ((!isActive) ? UIAnimNameDefine.HideHash : UIAnimNameDefine.ShowHash);
					num = 0;
					break;
				case 1:
					{
						int num2 = num3;
						((TMP_Text)(textComponent)).SetText((string)(GlobalUtil.FormatCountText((num2))), (((byte)(1))) != 0);
						return;
					}
					IL_00a0:
					num3 = num6;
					num = 1;
					break;
				}
			}
		}

		private unsafe void OnCLickCollect()
		{
			((Node_Bottom_Mono)(this)).ToggleInteraction(ref isCollect, (Animator)(u_ComBtn_CollectAnimator), (TextMeshProUGUI)(u_ComTxt_CollectTextMeshProUGUI), (favoriteCount));
		}

		private unsafe void OnClickLike()
		{
			((Node_Bottom_Mono)(this)).ToggleInteraction(ref isLike, (Animator)(u_ComBtn_LikeAnimator), (TextMeshProUGUI)(u_ComTxt_LikeTextMeshProUGUI), (likeCount));
		}

		public void SetData(NewsData data)
		{
			CNews newsCfg = data.NewsCfg;
			isCollect = (byte)(0) != 0;
			isLike = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			likeCount = ((CNews)(newsCfg)).Like;
			favoriteCount = ((CNews)(newsCfg)).Favorite;
			((TMP_Text)(u_ComTxt_CollectTextMeshProUGUI)).SetText((string)(GlobalUtil.FormatCountText((favoriteCount))), (((byte)(1))) != 0);
			((TMP_Text)(u_ComTxt_LikeTextMeshProUGUI)).SetText((string)(GlobalUtil.FormatCountText((likeCount))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			string text = Lang.GetText((((CNews)(newsCfg)).Title), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((TMP_Text)(u_ComTxt_MainTitleTextMeshProUGUI)).SetText((string)(text), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			string text2 = Lang.GetText((((CNews)(newsCfg)).SubTitle), (((byte)(0))) != 0);
			((TMP_Text)(u_ComTxt_SubTitleTextMeshProUGUI)).SetText((string)(text2), (((byte)(1))) != 0);
			string text3 = Lang.GetText((((CNews)(newsCfg)).Content), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((TMP_Text)(u_ComTxt_DetailTextMeshProUGUI)).SetText((string)(text3), (((byte)(1))) != 0);
			((UIStateBinder)(u_ComBottomState)).ApplyState(((int)((CNews)(newsCfg)).Style));
		}
	}
}
