namespace VGame.YIUI.PhoneImagePreview
{
	[PanelEvent]
	public sealed class PhoneImagePreviewPanel : PhoneImagePreviewPanelBase, IYIUIOpen<string>, IYIUIOpen
	{
		public enum ImageFitMode
		{
			HeightFit,
			WidthFit
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public string p1;

			public PhoneImagePreviewPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PhoneImagePreviewPanel phoneImagePreviewPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = (PhoneScanPhotoCache.IsLocal((string)(p1)) ? 0 : 1);
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009d;
						case 4:
							((PhoneImagePreviewPanel)(phoneImagePreviewPanel)).ScaleImageByFitMode((Image)(((PhoneImagePreviewPanelBase)(phoneImagePreviewPanel)).u_ComImagePreviewImage), (PhoneImagePreviewPanel.ImageFitMode)(0), (198296465));
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_009d;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((PhoneImagePreviewPanel)(phoneImagePreviewPanel)).SetLocalTexture((string)(PhoneScanPhotoCache.ExtractTag((string)(p1))));
							goto IL_0146;
						case 1:
							VGame.YIUI.TextureLoader.SetTextureSync((Image)(((PhoneImagePreviewPanelBase)(phoneImagePreviewPanel)).u_ComImagePreviewImage), (string)(p1), (string)("PhoneImagePreviewPanel"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							goto IL_0146;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0146:
							num2 = 4;
							continue;
							IL_009d:
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const int UpOffset = 80;

		private const int DownOffset = 80;

		private Texture2D _localTex;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((PhoneImagePreviewPanelBase)(this)).u_ComImagePreviewBGButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClickImagePreviewBGButton)));
		}

		private void OnClickImagePreviewBGButton()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0))));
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
			((PhoneImagePreviewPanel)(this)).ReleaseLocalTex();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		public unsafe ETTask<bool> OnOpen(string p1)
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetLocalTexture(string tag)
		{
			int num = 2;
			Texture2D texture2D = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					if ((UnityEngine.Object)(((PhoneImagePreviewPanelBase)(this)).u_ComImagePreviewImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 1:
					_localTex = texture2D;
					goto IL_006a;
				default:
					((PhoneImagePreviewPanel)(this)).ReleaseLocalTex();
					texture2D = PhoneScanPhotoCache.Load((string)(tag), (((byte)(1))) != 0);
					num = ((!(UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null)) ? 5 : 1);
					break;
				case 5:
					texture2D = PhoneScanPhotoCache.LoadInvalidPhoto((string)("PhoneImagePreviewPanel"));
					goto IL_006a;
				case 4:
					{
						((Image)(((PhoneImagePreviewPanelBase)(this)).u_ComImagePreviewImage)).sprite = (Sprite)(Sprite.Create((Texture2D)(texture2D), (new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(texture2D)).width, ((UnityEngine.Texture)(texture2D)).height)), (new Vector2(1671585825, 1671585825)), (-1148162845)));
						((Graphic)(((PhoneImagePreviewPanelBase)(this)).u_ComImagePreviewImage)).SetNativeSize();
						return;
					}
					IL_006a:
					num = 3;
					break;
				}
			}
		}

		private void ReleaseLocalTex()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_localTex) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					UnityEngine.Object.Destroy((UnityEngine.Object)(_localTex));
					_localTex = null;
					return;
				}
				num = 1;
			}
		}

		public unsafe void ScaleImageByFitMode(Image targetImage, ImageFitMode mode, float maxLimit)
		{
			int num = 8;
			float x = default;
			RectTransform rectTransform = default;
			float num4 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					x = ((RectTransform)(rectTransform)).sizeDelta.x;
					num = ((x > maxLimit) ? 1 : 4);
					break;
				case 0:
				{
					rectTransform = ((Graphic)(targetImage)).rectTransform;
					Rect rect = ((Sprite)(((Image)(targetImage)).sprite)).rect;
					float num5 = ((Rect*)((nint)(&rect)))->width;
					rect = ((Sprite)(((Image)(targetImage)).sprite)).rect;
					float num6 = ((Rect*)((nint)(&rect)))->height;
					num4 = ExprUtility.Divide((num5), (num6));
					num2 = 1913848805;
					num3 = 1913848805;
					num = ((mode != ImageFitMode.HeightFit) ? 9 : 3);
					break;
				}
				case 1:
					num2 = maxLimit;
					num3 = num2 / num4;
					goto IL_01cf;
				case 9:
					if (mode != (ImageFitMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto IL_01cf;
					}
					num = 5;
					break;
				default:
					if (!(UnityEngine.Object)(((PhoneImagePreviewPanelBase)(this)).u_ComImagePreviewImage) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_006e;
				case 3:
					num3 = maxLimit;
					num2 = ExprUtility.Multiply((num3), (num4));
					goto IL_01cf;
				case 4:
					num2 = x;
					num3 = ((RectTransform)(rectTransform)).sizeDelta.y;
					goto IL_01cf;
				case 2:
					UnityEngine.Debug.LogWarning(("Image组件为空或未设置Sprite，无法执行适配！"));
					return;
				case 6:
					if (!(UnityEngine.Object)(((Image)(targetImage)).sprite) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_006e;
				case 7:
					{
						((RectTransform)(rectTransform)).sizeDelta = (new Vector2(num2, num3));
						return;
					}
					IL_01cf:
					num = 7;
					break;
					IL_006e:
					num = 2;
					break;
				}
			}
		}
	}
}
