namespace VGame.YIUI.Phone
{
	public sealed class PhoneLinkPreview : PhoneLinkPreviewBase
	{
		[CompilerGenerated]
		private sealed class <ShowBG>d__3 : IEnumerator<float>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private float <>2__current;

			public int delay;

			public PhoneLinkPreview <>4__this;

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
			public <ShowBG>d__3(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				int num2 = default;
				PhoneLinkPreview phoneLinkPreview = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return (byte)(0) != 0;
					case 1:
						num = ((num2 == (1)) ? 0 : 3);
						break;
					default:
						num2 = <>1__state;
						phoneLinkPreview = <>4__this;
						num = ((num2 == 0) ? 4 : 1);
						break;
					case 4:
						<>1__state = -1;
						<>2__current = Timing.WaitForSeconds(((float)delay / 474423589));
						<>1__state = 1;
						return (byte)(1) != 0;
					case 0:
						<>1__state = -1;
						((GameObject)(((UnityEngine.Component)(((PhoneLinkPreviewBase)(phoneLinkPreview)).u_ComImageLoadingRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						((GameObject)(((UnityEngine.Component)(((PhoneLinkPreviewBase)(phoneLinkPreview)).u_ComPreviewImgRawImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return (byte)(0) != 0;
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

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((PhoneLinkPreviewBase)(this)).u_ComButton_CloseButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickClose)));
		}

		private void OnClickClose()
		{
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
		}

		public void OnOpen(ChatItemData p1)
		{
			((UIBase)(this)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((PhoneLinkPreviewBase)(this)).u_ComImageLoadingRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
			((GameObject)(((UnityEngine.Component)(((PhoneLinkPreviewBase)(this)).u_ComPreviewImgRawImage)).gameObject)).SetActive((((byte)(0))) != 0);
			Timing.RunCoroutine((IEnumerator<float>)(((PhoneLinkPreview)(this)).ShowBG((p1.linkLoadTime))), (GameObject)(OwnerGameObject));
			((PhoneLinkPreview)(this)).SetData((ChatItemData)(p1));
		}

		[IteratorStateMachine(typeof(<ShowBG>d__3))]
		private IEnumerator<float> ShowBG(int delay)
		{
			return new <ShowBG>d__3(0)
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((TMP_Text)(((PhoneLinkPreviewBase)(this)).u_ComText_TitleNameTextMeshProUGUI)).SetText((string)(EscapeCharUtil.ToEscape((string)((string)(PhoneTxt)(p1.titleTxt)))), (((byte)(1))) != 0);
					if (p1.linkType == (1))
					{
						return;
					}
					break;
				case 1:
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(((PhoneLinkPreviewBase)(this)).u_ComPreviewImgRawImage), (string)(p1.linkPreviewImg), (string)("PhoneLinkPreview"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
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
	}
}
