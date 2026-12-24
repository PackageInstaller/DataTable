namespace VGame.YIUI.NewbieGuideFacePopStyle
{
	public sealed class NewbieGuideFacePopStyleItem : NewbieGuideFacePopStyleItemBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnim>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStyleItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStyleItem newbieGuideFacePopStyleItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 3:
							eTTask = ((ETTask)(((Animator)(((NewbieGuideFacePopStyleItemBase)(newbieGuideFacePopStyleItem)).u_ComCultivationTipsItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0054;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((UIBase)(newbieGuideFacePopStyleItem)).SetActive((((byte)(1))) != 0);
							if ((UnityEngine.Object)(((NewbieGuideFacePopStyleItemBase)(newbieGuideFacePopStyleItem)).u_ComCultivationTipsItemAnimator) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0054:
							num2 = 2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayShowAnim>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStyleItem <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStyleItem newbieGuideFacePopStyleItem = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(((Animator)(((NewbieGuideFacePopStyleItemBase)(newbieGuideFacePopStyleItem)).u_ComCultivationTipsItemAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0054;
						default:
							((UIBase)(newbieGuideFacePopStyleItem)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if ((UnityEngine.Object)(((NewbieGuideFacePopStyleItemBase)(newbieGuideFacePopStyleItem)).u_ComCultivationTipsItemAnimator) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 3;
							continue;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0054:
							num2 = 0;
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
				<>1__state = -2;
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

		private string _sourcePath;

		private Sprite _currentSprite;

		private string _signSourcePath;

		private Sprite _currentSignSprite;

		private int _loadVersion;

		public void UpdateAsync(NewbieGuideFacePopStyleItemData data)
		{
			((TMP_Text)(((NewbieGuideFacePopStyleItemBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(Lang.GetText((data.TitleTextId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((NewbieGuideFacePopStyleItemBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(Lang.GetText((data.DescriptionTextId), (((byte)(0))) != 0)), (((byte)(1))) != 0);
			((TMP_Text)(((NewbieGuideFacePopStyleItemBase)(this)).u_ComTxt_NumTextMeshProUGUI)).text = (string)(data.Index);
			((NewbieGuideFacePopStyleItem)(this)).SetImageSprite((Image)(((NewbieGuideFacePopStyleItemBase)(this)).u_ComBg_PopupImage), (string)(data.ImagePath));
			((NewbieGuideFacePopStyleItem)(this)).SetImageSprite((Image)(((NewbieGuideFacePopStyleItemBase)(this)).u_ComImg_SignImage), (string)(data.IconPath));
		}

		public void Update(NewbieGuideFacePopStyleItemData data)
		{
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
			((NewbieGuideFacePopStyleItem)(this)).UpdateAsync((NewbieGuideFacePopStyleItemData)(data));
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__7))]
		public unsafe ETTask PlayShowAnim()
		{
			<PlayShowAnim>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnim>d__8))]
		public unsafe ETTask PlayHideAnim()
		{
			<PlayHideAnim>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetImageSprite(Image image, string signImagePath)
		{
			int num = 1;
			Sprite sprite = default;
			object obj2 = default;
			string item = default;
			SpriteAtlas spriteAtlas = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					sprite = (Sprite)obj2;
					goto IL_005b;
				case 5:
					sprite = AssetCache.GetCachedAssetAutoLoad<Sprite>((string)(signImagePath));
					goto IL_005b;
				default:
					if (!string.IsNullOrEmpty(signImagePath))
					{
						num = 7;
						break;
					}
					return;
				case 0:
					((Image)(image)).sprite = (Sprite)(sprite);
					return;
				case 3:
				{
					(string, string) tuple = NewbieGuideFacePopStyleItem.GetAtlasSpritePathByConfigPath((string)(signImagePath));
					string item2 = tuple.Item1;
					item = tuple.Item2;
					spriteAtlas = AssetCache.GetCachedAssetAutoLoad<SpriteAtlas>((string)(item2));
					if ((UnityEngine.Object)(spriteAtlas))
					{
						num = 4;
						break;
					}
					obj = null;
					goto IL_0116;
				}
				case 7:
					num = ((!signImagePath.EndsWith(".png")) ? 3 : 5);
					break;
				case 4:
					obj = ((SpriteAtlas)(spriteAtlas)).GetSprite((string)(item));
					goto IL_0116;
				case 6:
					{
						if ((UnityEngine.Object)(sprite) != (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						return;
					}
					IL_005b:
					num = 6;
					break;
					IL_0116:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		public static (string atlas, string spriteName) GetAtlasSpritePathByConfigPath(string spriteLoadPath)
		{
			int num = 2;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = spriteLoadPath.Split((char)47, (StringSplitOptions)(0));
					num = ((array.Length < 2) ? 1 : 0);
					break;
				case 1:
					return (atlas: string.Empty, spriteName: string.Empty);
				case 0:
				{
					string item = array[ExprUtility.Multiply((-1691519837), (0))];
					string path = array[array.Length - ExprUtility.Xor((-2097817526), (-2097817525))];
					path = System.IO.Path.GetFileNameWithoutExtension(path);
					return (atlas: item, spriteName: path);
				}
				}
			}
		}
	}
}
