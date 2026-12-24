namespace VGame.YIUI.Common
{
	public sealed class CommonStoryItem : CommonStoryItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayPressedAnimation>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonStoryItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonStoryItem commonStoryItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0159;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CommonStoryItemBase)(commonStoryItem)).u_ComUIAnimationAdapter)).Play((string)("UI_CommonStoryItem_Pressed"), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0159;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0159:
							num2 = 1;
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const string ShowAnim = "UI_CommonStoryItem_Show";

		private const string HideAnim = "UI_CommonStoryItem_Hide";

		private const string LoopAnim = "UI_CommonStoryItem_Loop";

		private const string PressedAnim = "UI_CommonStoryItem_Pressed";

		private const int DefaultPictureTextureId = 50000101;

		protected override void Initialize()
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

		[AsyncStateMachine(typeof(<PlayPressedAnimation>d__9))]
		public unsafe ETTask PlayPressedAnimation()
		{
			<PlayPressedAnimation>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickAction()
		{
		}

		public void UpdateData(PersonalStoryDisplayData data, int index, int totalCount)
		{
			if (data == null)
			{
				return;
			}
			int num = 0;
			string text = default;
			EnumVtuberPersonalStoryType status = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 2:
					((CommonStoryItemBase)(this)).ApplyStatestatue((CommonStoryItemBase.Estatue)(ExprUtility.Multiply((-1691519837), (0))));
					((TMP_Text)(((CommonStoryItemBase)(this)).u_ComStoryNameTextMeshProUGUI)).text = (string)(text);
					((Image)(((CommonStoryItemBase)(this)).u_ComImg_PictureImage)).sprite = (Sprite)(null);
					return;
				case 7:
					((CommonStoryItemBase)(this)).ApplyStatestatue((CommonStoryItemBase.Estatue)(1));
					((TMP_Text)(((CommonStoryItemBase)(this)).u_ComStoryNameTextMeshProUGUI)).text = (string)(text);
					((Image)(((CommonStoryItemBase)(this)).u_ComImg_PictureImage)).sprite = (Sprite)(null);
					return;
				case 3:
					((CommonStoryItemBase)(this)).ApplyStatestatue((CommonStoryItemBase.Estatue)(2));
					((TMP_Text)(((CommonStoryItemBase)(this)).u_ComStoryNameTextMeshProUGUI)).text = (string)(text);
					num = (string.IsNullOrEmpty(data.Icon) ? 4 : 9);
					break;
				default:
					((CommonStoryItem)(this)).ApplyPosState((index));
					((CommonStoryItem)(this)).ApplyLineState((index), (totalCount), (EnumVtuberPersonalStoryType)((int)data.Status));
					if (data.Status != (EnumVtuberPersonalStoryType)2)
					{
						num = 6;
						break;
					}
					text2 = data.StoryTitle;
					goto IL_0220;
				case 5:
					num = ((status != (EnumVtuberPersonalStoryType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 7);
					break;
				case 9:
					VGame.YIUI.TextureLoader.SetTextureByName((Image)(((CommonStoryItemBase)(this)).u_ComImg_PictureImage), (string)(data.Icon), (string)("CommonStoryItem"), (((byte)(0))) != 0);
					return;
				case 8:
					text2 = data.LockedTitle;
					goto IL_0220;
				case 6:
					if (string.IsNullOrEmpty(data.LockedTitle))
					{
						text2 = "未解锁";
						goto IL_0220;
					}
					num = 8;
					break;
				case 1:
					text = (string)obj;
					status = data.Status;
					num = ((status == EnumVtuberPersonalStoryType.EVtuberPersonalStoryTypeLocked) ? 2 : 5);
					break;
				case 4:
					{
						VGame.YIUI.TextureLoader.SetTextureById((Image)(((CommonStoryItemBase)(this)).u_ComImg_PictureImage), (50000101), (string)("CommonStoryItem"), (((byte)(0))) != 0);
						return;
					}
					IL_0220:
					obj = text2;
					num = 1;
					break;
				}
			}
		}

		private void ApplyPosState(int index)
		{
			int num = 0;
			CommonStoryItem commonStoryItem3 = default;
			CommonStoryItem commonStoryItem = default;
			int num2 = default;
			while (true)
			{
				CommonStoryItem commonStoryItem2;
				int num3;
				switch (num)
				{
				case 2:
					commonStoryItem2 = commonStoryItem3;
					num3 = 1;
					goto IL_0090;
				case 3:
					commonStoryItem2 = commonStoryItem3;
					num3 = 0;
					goto IL_0090;
				case 1:
					{
						((CommonStoryItemBase)(commonStoryItem)).ApplyStateheight((CommonStoryItemBase.Eheight)(num2));
						return;
					}
					IL_0090:
					num2 = num3;
					commonStoryItem = commonStoryItem2;
					num = 1;
					continue;
				}
				if ((index + ExprUtility.Xor((-2097817526), (-2097817525))) % 2 != ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					commonStoryItem3 = this;
					num = 2;
				}
				else
				{
					commonStoryItem3 = this;
					num = 3;
				}
			}
		}

		private void ApplyLineState(int index, int totalCount, EnumVtuberPersonalStoryType status)
		{
			int num = 8;
			bool flag = default;
			CommonStoryItem commonStoryItem5 = default;
			CommonStoryItem commonStoryItem3 = default;
			CommonStoryItem commonStoryItem4 = default;
			int num4 = default;
			CommonStoryItem commonStoryItem = default;
			int num2 = default;
			while (true)
			{
				CommonStoryItem commonStoryItem2;
				int num3;
				CommonStoryItem commonStoryItem6;
				int num5;
				switch (num)
				{
				case 3:
					if (!flag)
					{
						commonStoryItem5 = this;
						num = 1;
					}
					else
					{
						commonStoryItem5 = this;
						num = 4;
					}
					break;
				default:
					num = ((index < totalCount - (1)) ? 0 : 6);
					break;
				case 5:
					commonStoryItem2 = commonStoryItem3;
					num3 = 2;
					goto IL_0139;
				case 1:
					commonStoryItem6 = commonStoryItem5;
					num5 = 1;
					goto IL_0161;
				case 4:
					commonStoryItem6 = commonStoryItem5;
					num5 = 0;
					goto IL_0161;
				case 9:
					if (!flag)
					{
						commonStoryItem3 = this;
						num = 10;
					}
					else
					{
						commonStoryItem3 = this;
						num = 5;
					}
					break;
				case 6:
					((CommonStoryItemBase)(this)).ApplyStateThestateoftheline((CommonStoryItemBase.EThestateoftheline)(4));
					return;
				case 2:
					((CommonStoryItemBase)(commonStoryItem4)).ApplyStateThestateoftheline((CommonStoryItemBase.EThestateoftheline)(num4));
					return;
				case 0:
					flag = status == (EnumVtuberPersonalStoryType)2;
					num = (((index + (1)) % 2 == (1)) ? 9 : 3);
					break;
				case 10:
					commonStoryItem2 = commonStoryItem3;
					num3 = 3;
					goto IL_0139;
				case 7:
					{
						((CommonStoryItemBase)(commonStoryItem)).ApplyStateThestateoftheline((CommonStoryItemBase.EThestateoftheline)(num2));
						return;
					}
					IL_0139:
					num4 = num3;
					commonStoryItem4 = commonStoryItem2;
					num = 2;
					break;
					IL_0161:
					num2 = num5;
					commonStoryItem = commonStoryItem6;
					num = 7;
					break;
				}
			}
		}
	}
}
