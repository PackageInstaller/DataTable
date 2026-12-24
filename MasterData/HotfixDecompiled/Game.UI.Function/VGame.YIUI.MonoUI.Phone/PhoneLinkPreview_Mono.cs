namespace VGame.YIUI.MonoUI.Phone
{
	public class PhoneLinkPreview_Mono : VGameMonoUIBase
	{
		[CompilerGenerated]
		private sealed class <ShowBG>d__11 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public int delay;

			public PhoneLinkPreview_Mono <>4__this;

			float IEnumerator<float>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <ShowBG>d__11(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				int num2 = default;
				PhoneLinkPreview_Mono phoneLinkPreview_Mono = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						phoneLinkPreview_Mono = <>4__this;
						num = ((num2 != 0) ? 3 : 0);
						break;
					case 4:
						return (byte)(0) != 0;
					case 3:
						num = ((num2 != (1)) ? 4 : 2);
						break;
					case 0:
						<>1__state = -1;
						<>2__current = Timing.WaitForSeconds((ExprUtility.Divide((delay), (474423589))));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 2:
						<>1__state = -1;
						((GameObject)(((UnityEngine.Component)(phoneLinkPreview_Mono.u_ComImageLoadingRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						((GameObject)(((UnityEngine.Component)(phoneLinkPreview_Mono.u_ComPreviewImgRawImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		public const string ResPath = "VGameUI/Phone_New/Prefabs/PhoneLinkPreview_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "PhoneLinkPreview";

		public RectTransform u_ComImageLoadingRectTransform;

		public RawImage u_ComPreviewImgRawImage;

		public TextMeshProUGUI u_ComText_TitleNameTextMeshProUGUI;

		public UIButton u_ComButton_CloseButton;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(u_ComButton_CloseButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClose)));
		}

		private void OnClickClose()
		{
			((VGameMonoUIBase)(this)).SetActive((((byte)(0))) != 0);
		}

		public void OnOpen(ChatItemData p1)
		{
			((VGameMonoUIBase)(this)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(u_ComImageLoadingRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((GameObject)(((UnityEngine.Component)(u_ComPreviewImgRawImage)).gameObject)).SetActive((((byte)(0))) != 0);
			Timing.RunCoroutine((IEnumerator<float>)(((PhoneLinkPreview_Mono)(this)).ShowBG((p1.linkLoadTime))), (GameObject)(((VGameMonoUIBase)(this)).OwnerGameObject));
			((PhoneLinkPreview_Mono)(this)).SetData((ChatItemData)(p1));
		}

		[IteratorStateMachine(typeof(<ShowBG>d__11))]
		private IEnumerator<float> ShowBG(int delay)
		{
			return new <ShowBG>d__11(0)
			{
				<>4__this = this,
				delay = delay
			};
		}

		public void SetData(ChatItemData p1)
		{
			if (p1 == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((TMP_Text)(u_ComText_TitleNameTextMeshProUGUI)).SetText((string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(p1.titleTxt)))), (((byte)(1))) != 0);
					if (p1.linkType == (1))
					{
						return;
					}
					break;
				case 0:
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(u_ComPreviewImgRawImage), (string)(p1.linkPreviewImg), (string)("PhoneLinkPreview_Mono"), (((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
