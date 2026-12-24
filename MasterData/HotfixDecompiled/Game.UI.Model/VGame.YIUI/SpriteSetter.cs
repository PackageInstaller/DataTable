namespace VGame.YIUI
{
	public static class SpriteSetter
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetByIconPath>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string iconPath;

			public string iconName;

			public Image image;

			public bool isSetNative;

			public bool afterEnable;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 8);
					object obj = default;
					object obj2 = default;
					object obj3 = default;
					ETTask eTTask = default;
					object obj7 = default;
					object obj8 = default;
					object obj9 = default;
					object obj10 = default;
					while (true)
					{
						object obj4;
						object obj5;
						object obj6;
						string text3;
						switch (num2)
						{
						case 6:
						{
							string text = iconName;
							string text2 = iconPath;
							if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
							{
								obj = text2;
								obj2 = text;
								obj3 = "指定名称配置的图标为空，请检查配置表是否正确，图标名称：{0}，图标路径：{1}，组件路径：{2}";
								num2 = 5;
							}
							else
							{
								obj = text2;
								obj2 = text;
								obj3 = "指定名称配置的图标为空，请检查配置表是否正确，图标名称：{0}，图标路径：{1}，组件路径：{2}";
								num2 = 7;
							}
							continue;
						}
						case 1:
							eTTask = ((ETTask)(((Image)(image)).SetImageSprite((string)(iconPath), ((isSetNative ? ((byte)1) : ((byte)0))) != 0, ((afterEnable ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0087;
						case 7:
							obj4 = obj3;
							obj5 = obj2;
							obj6 = obj;
							text3 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
							goto IL_01db;
						case 0:
							Log.LogError((string)(obj7), (string)(obj8), (string)(obj9), (string)(obj10));
							break;
						case 5:
							obj4 = obj3;
							obj5 = obj2;
							obj6 = obj;
							text3 = string.Empty;
							goto IL_01db;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0087;
						default:
							num2 = (string.IsNullOrWhiteSpace(iconPath) ? 6 : 1);
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0087:
							num2 = 4;
							continue;
							IL_01db:
							obj10 = text3;
							obj9 = obj6;
							obj8 = obj5;
							obj7 = obj4;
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
		private struct <SetCharacterIconByID>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int characterID;

			public Image image;

			public ECharacterIconSize iconSize;

			public bool isSetNative;

			public bool afterEnable;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 4 : 6);
					object obj13 = default;
					int num8 = default;
					object obj12 = default;
					object obj16 = default;
					object obj15 = default;
					object obj14 = default;
					string text4 = default;
					object obj9 = default;
					object obj7 = default;
					ETTask eTTask = default;
					int num5 = default;
					object obj5 = default;
					Icon icon = default;
					CCharacter cCharacter = default;
					object obj10 = default;
					int num6 = default;
					object obj11 = default;
					object obj = default;
					int num3 = default;
					object obj2 = default;
					object obj3 = default;
					while (true)
					{
						object obj17;
						int num10;
						object obj18;
						string text5;
						object obj6;
						object obj8;
						string text2;
						object obj4;
						int num4;
						string text;
						switch (num2)
						{
						case 11:
							obj17 = obj13;
							num10 = num8;
							obj18 = obj12;
							text5 = string.Empty;
							goto IL_03c6;
						case 3:
							Log.LogError((string)(obj16), (string)(obj15), (string)(obj14));
							break;
						case 9:
							obj17 = obj13;
							num10 = num8;
							obj18 = obj12;
							text5 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
							goto IL_03c6;
						case 10:
						{
							string text6 = text4;
							if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
							{
								obj9 = text6;
								obj7 = "不存在指定图标配置，请检查配置表是否正确，图标名称：{0}，组件路径：{1}";
								num2 = 12;
							}
							else
							{
								obj9 = text6;
								obj7 = "不存在指定图标配置，请检查配置表是否正确，图标名称：{0}，组件路径：{1}";
								num2 = 13;
							}
							continue;
						}
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016c;
						case 8:
						{
							int num9 = characterID;
							if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
							{
								num5 = num9;
								obj5 = "不存在指定角色配置，请检查配置表是否正确，角色 ID：{0}，组件路径：{1}";
								num2 = 7;
							}
							else
							{
								num5 = num9;
								obj5 = "不存在指定角色配置，请检查配置表是否正确，角色 ID：{0}，组件路径：{1}";
								num2 = 17;
							}
							continue;
						}
						case 12:
							obj6 = obj7;
							obj8 = obj9;
							text2 = string.Empty;
							goto IL_03fa;
						case 1:
						{
							string text7 = SpriteSetter.GetCharacterIconBySize((string)(((Icon)(icon)).Path), (ECharacterIconSize)((int)iconSize));
							eTTask = ((ETTask)(SpriteSetter.SetByIconPath((Image)(image), (string)(text4), (string)(text7), ((isSetNative ? ((byte)1) : ((byte)0))) != 0, ((afterEnable ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_016c;
						}
						case 5:
							text4 = ((CCharacter)(cCharacter)).Icon;
							num2 = ((!string.IsNullOrWhiteSpace(text4)) ? 0 : 15);
							continue;
						default:
							cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((characterID));
							num2 = ((cCharacter != null) ? 5 : 8);
							continue;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							obj4 = obj5;
							num4 = num5;
							text = string.Empty;
							goto IL_0390;
						case 0:
							icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(text4));
							num2 = ((icon == null) ? 10 : 1);
							continue;
						case 15:
						{
							int num7 = characterID;
							string text3 = text4;
							if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
							{
								obj12 = text3;
								num8 = num7;
								obj13 = "指定角色配置的图标为空，请检查配置表是否正确，角色 ID：{0}，图标名称：{1}，组件路径：{2}";
								num2 = 11;
							}
							else
							{
								obj12 = text3;
								num8 = num7;
								obj13 = "指定角色配置的图标为空，请检查配置表是否正确，角色 ID：{0}，图标名称：{1}，组件路径：{2}";
								num2 = 9;
							}
							continue;
						}
						case 2:
							Log.LogError((string)(obj10), (num6), (string)(obj11));
							break;
						case 13:
							obj6 = obj7;
							obj8 = obj9;
							text2 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
							goto IL_03fa;
						case 17:
							obj4 = obj5;
							num4 = num5;
							text = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
							goto IL_0390;
						case 18:
							Log.LogError((string)(obj), (num3), (string)(obj2), (string)(obj3));
							break;
						case 14:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03fa:
							obj14 = text2;
							obj15 = obj8;
							obj16 = obj6;
							num2 = 3;
							continue;
							IL_0390:
							obj11 = text;
							num6 = num4;
							obj10 = obj4;
							num2 = 2;
							continue;
							IL_016c:
							num2 = 14;
							continue;
							IL_03c6:
							obj3 = text5;
							obj2 = obj18;
							num3 = num10;
							obj = obj17;
							num2 = 18;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetCharacterIconByIP>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public IPCharacterEnum characterIP;

			public Image image;

			public ECharacterIconSize iconSize;

			public bool isSetNative;

			public bool afterEnable;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 10 : 4);
					string text3 = default;
					object obj14 = default;
					object obj12 = default;
					Icon icon = default;
					CIPCharacter cIPCharacter = default;
					object obj16 = default;
					int num8 = default;
					object obj18 = default;
					object obj10 = default;
					int num6 = default;
					ETTask eTTask = default;
					object obj6 = default;
					int num4 = default;
					object obj7 = default;
					object obj8 = default;
					object obj4 = default;
					int num3 = default;
					object obj5 = default;
					object obj = default;
					object obj2 = default;
					object obj3 = default;
					while (true)
					{
						object obj15;
						int num7;
						object obj17;
						string text5;
						object obj9;
						int num5;
						string text;
						object obj11;
						object obj13;
						string text4;
						switch (num2)
						{
						case 15:
						{
							string text7 = text3;
							if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
							{
								obj14 = text7;
								obj12 = "不存在指定图标配置，请检查配置表是否正确，图标名称：{0}，组件路径：{1}";
								num2 = 2;
							}
							else
							{
								obj14 = text7;
								obj12 = "不存在指定图标配置，请检查配置表是否正确，图标名称：{0}，组件路径：{1}";
								num2 = 5;
							}
							continue;
						}
						case 11:
							icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(text3));
							num2 = ((icon != null) ? 3 : 15);
							continue;
						default:
							cIPCharacter = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((IPCharacterEnum)((int)characterIP));
							num2 = ((cIPCharacter != null) ? 14 : 8);
							continue;
						case 12:
							obj15 = obj16;
							num7 = num8;
							obj17 = obj18;
							text5 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
							goto IL_03bd;
						case 14:
							text3 = ((CIPCharacter)(cIPCharacter)).Icon;
							num2 = ((!string.IsNullOrWhiteSpace(text3)) ? 11 : 13);
							continue;
						case 17:
							obj9 = obj10;
							num5 = num6;
							text = string.Empty;
							goto IL_0387;
						case 2:
							obj11 = obj12;
							obj13 = obj14;
							text4 = string.Empty;
							goto IL_03f1;
						case 18:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
						{
							IPCharacterEnum iPCharacterEnum2 = characterIP;
							if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
							{
								num6 = (int)iPCharacterEnum2;
								obj10 = "不存在指定角色配置，请检查配置表是否正确，角色 IP：{0}，组件路径：{1}";
								num2 = 17;
							}
							else
							{
								num6 = (int)iPCharacterEnum2;
								obj10 = "不存在指定角色配置，请检查配置表是否正确，角色 IP：{0}，组件路径：{1}";
								num2 = 0;
							}
							continue;
						}
						case 13:
						{
							IPCharacterEnum iPCharacterEnum = characterIP;
							string text6 = text3;
							if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
							{
								obj18 = text6;
								num8 = (int)iPCharacterEnum;
								obj16 = "指定角色配置的图标为空，请检查配置表是否正确，角色 IP：{0}，图标名称：{1}，组件路径：{2}";
								num2 = 7;
							}
							else
							{
								obj18 = text6;
								num8 = (int)iPCharacterEnum;
								obj16 = "指定角色配置的图标为空，请检查配置表是否正确，角色 IP：{0}，图标名称：{1}，组件路径：{2}";
								num2 = 12;
							}
							continue;
						}
						case 7:
							obj15 = obj16;
							num7 = num8;
							obj17 = obj18;
							text5 = string.Empty;
							goto IL_03bd;
						case 5:
							obj11 = obj12;
							obj13 = obj14;
							text4 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
							goto IL_03f1;
						case 3:
						{
							string text2 = SpriteSetter.GetCharacterIconBySize((string)(((Icon)(icon)).Path), (ECharacterIconSize)((int)iconSize));
							eTTask = ((ETTask)(SpriteSetter.SetByIconPath((Image)(image), (string)(text3), (string)(text2), ((isSetNative ? ((byte)1) : ((byte)0))) != 0, ((afterEnable ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								continue;
							}
							goto IL_0317;
						}
						case 0:
							obj9 = obj10;
							num5 = num6;
							text = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
							goto IL_0387;
						case 16:
							Log.LogError((string)(obj6), (IPCharacterEnum)(num4), (string)(obj7), (string)(obj8));
							break;
						case 6:
							Log.LogError((string)(obj4), (IPCharacterEnum)(num3), (string)(obj5));
							break;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0317;
						case 9:
							Log.LogError((string)(obj), (string)(obj2), (string)(obj3));
							break;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0317:
							num2 = 1;
							continue;
							IL_03bd:
							obj8 = text5;
							obj7 = obj17;
							num4 = num7;
							obj6 = obj15;
							num2 = 16;
							continue;
							IL_03f1:
							obj3 = text4;
							obj2 = obj13;
							obj = obj11;
							num2 = 9;
							continue;
							IL_0387:
							obj5 = text;
							num3 = num5;
							obj4 = obj9;
							num2 = 6;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetDeferredSpriteAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Image image;

			public string atlas;

			public string spriteName;

			public bool isSetNative;

			public bool afterEnable;

			private long <request>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<request>5__2 = (nextIconRequest += 1);
						PendingIcons[image] = <request>5__2;
					}
					try
					{
						int num2 = ((num == 0) ? 1 : 4);
						ETTask<SpriteAtlas> eTTask = default;
						SpriteAtlas spriteAtlas = default;
						object obj = default;
						while (true)
						{
							object obj2;
							switch (num2)
							{
							case 6:
								if (SpriteSetter.IsCurrentRequest((Image)(image), (<request>5__2)))
								{
									num2 = 7;
									continue;
								}
								break;
							default:
								eTTask = ((ETTask<SpriteAtlas>)(SpriteLoader.LoadAtlasForOwnerAsync((string)(atlas), (UnityEngine.Component)(image)))).GetAwaiter();
								if (!((ETTask<SpriteAtlas>)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0198;
							case 1:
								eTTask = (ETTask<SpriteAtlas>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0198;
							case 3:
								spriteAtlas = ((ETTask<SpriteAtlas>)(eTTask)).GetResult();
								if (!(UnityEngine.Object)(image))
								{
									break;
								}
								num2 = 6;
								continue;
							case 7:
								if (!(UnityEngine.Object)(spriteAtlas))
								{
									obj2 = null;
									goto IL_0201;
								}
								num2 = 5;
								continue;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<SpriteAtlas>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 5:
								obj2 = ((SpriteAtlas)(spriteAtlas)).GetSprite((string)(spriteName));
								goto IL_0201;
							case 0:
								{
									Sprite sprite = (Sprite)obj;
									SpriteSetter.ApplySprite((Image)(image), (Sprite)(sprite), (string)(atlas), (string)(spriteName), ((isSetNative ? ((byte)1) : ((byte)0))) != 0, ((afterEnable ? ((byte)1) : ((byte)0))) != 0);
									break;
								}
								IL_0201:
								obj = obj2;
								num2 = 0;
								continue;
								IL_0198:
								num2 = 3;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if (SpriteSetter.IsCurrentRequest((Image)(image), (<request>5__2)))
								{
									num2 = 0;
									continue;
								}
								break;
							case 0:
								PendingIcons.Remove(image);
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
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
		private struct <SetImageSprite>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Image image;

			public string configSpritePath;

			public bool isSetNative;

			public bool afterEnable;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 7);
					ETTask eTTask = default;
					string text = default;
					string text2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							break;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							Log.LogWarning((string)(ZString.Format((string)("图集精灵资源加载失败{0}[{1}]"), (string)(text), (string)(text2))));
							break;
						case 8:
							num2 = (SpriteSetter.UsesDeferredAtlas((string)(text)) ? 0 : 4);
							continue;
						case 0:
							eTTask = ((ETTask)(SpriteSetter.SetDeferredSpriteAsync((Image)(image), (string)(text), (string)(text2), ((isSetNative ? ((byte)1) : ((byte)0))) != 0, ((afterEnable ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_016d;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016d;
						case 1:
							PendingIcons.Remove(image);
							(text, text2) = SpriteLoader.GetAtlasSpritePathByConfigPath((string)(configSpritePath));
							if (!string.IsNullOrWhiteSpace(text))
							{
								num2 = 3;
								continue;
							}
							goto IL_0127;
						default:
							if (!(UnityEngine.Object)(image))
							{
								break;
							}
							num2 = 1;
							continue;
						case 3:
							if (!string.IsNullOrWhiteSpace(text2))
							{
								num2 = 8;
								continue;
							}
							goto IL_0127;
						case 4:
							{
								Sprite sprite = SpriteLoader.LoadSpriteByAtlas((string)(text), (string)(text2), (string)(null));
								SpriteSetter.ApplySprite((Image)(image), (Sprite)(sprite), (string)(text), (string)(text2), ((isSetNative ? ((byte)1) : ((byte)0))) != 0, ((afterEnable ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_0127:
							num2 = 9;
							continue;
							IL_016d:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SetImageSpriteByIconStr>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string iconName;

			public Image image;

			public bool isSetNative;

			public bool afterEnable;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 11);
					ETTask eTTask = default;
					Icon icon = default;
					object obj2 = default;
					object obj = default;
					object obj5 = default;
					object obj6 = default;
					object obj7 = default;
					object obj3 = default;
					object obj4 = default;
					object obj11 = default;
					while (true)
					{
						object obj8;
						object obj9;
						string text2;
						object obj10;
						string text3;
						switch (num2)
						{
						case 13:
							eTTask = ((ETTask)(SpriteSetter.SetByIconPath((Image)(image), (string)(iconName), (string)(((Icon)(icon)).Path), ((isSetNative ? ((byte)1) : ((byte)0))) != 0, ((afterEnable ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00ea;
						case 0:
							obj8 = obj2;
							obj9 = obj;
							text2 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
							goto IL_02ce;
						case 9:
							Log.LogError((string)(obj5), (string)(obj6), (string)(obj7));
							break;
						case 2:
							Log.LogError((string)(obj3), (string)(obj4));
							break;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ea;
						case 10:
							if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
							{
								obj11 = "图标名称为空，请检查传入数据是否正确，组件路径：{0}";
								num2 = 7;
							}
							else
							{
								obj11 = "图标名称为空，请检查传入数据是否正确，组件路径：{0}";
								num2 = 8;
							}
							continue;
						case 8:
							obj10 = obj11;
							text3 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
							goto IL_029e;
						case 7:
							obj10 = obj11;
							text3 = string.Empty;
							goto IL_029e;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = (string.IsNullOrWhiteSpace(iconName) ? 10 : 4);
							continue;
						case 12:
							obj8 = obj2;
							obj9 = obj;
							text2 = string.Empty;
							goto IL_02ce;
						case 6:
						{
							string text = iconName;
							if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
							{
								obj = text;
								obj2 = "不存在指定图标配置，请检查配置表是否正确，图标名称：{0}，组件路径：{1}";
								num2 = 12;
							}
							else
							{
								obj = text;
								obj2 = "不存在指定图标配置，请检查配置表是否正确，图标名称：{0}，组件路径：{1}";
								num2 = 0;
							}
							continue;
						}
						case 4:
							icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(iconName));
							num2 = ((icon == null) ? 6 : 13);
							continue;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ea:
							num2 = 3;
							continue;
							IL_02ce:
							obj7 = text2;
							obj6 = obj9;
							obj5 = obj8;
							num2 = 9;
							continue;
							IL_029e:
							obj4 = text3;
							obj3 = obj10;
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

		private static readonly Dictionary<Image, long> PendingIcons = new Dictionary<Image, long>();

		private static long nextIconRequest;

		private static readonly Dictionary<int, string> CharacterIconSizeSuffixMapping = new Dictionary<int, string> { 
		{
			1,
			"_BIG"
		} };

		[AsyncStateMachine(typeof(<SetCharacterIconByIP>d__3))]
		public unsafe static ETTask SetCharacterIconByIP(this Image image, IPCharacterEnum characterIP, bool isSetNative = false, bool afterEnable = true, ECharacterIconSize iconSize = ECharacterIconSize.Normal)
		{
			<SetCharacterIconByIP>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.characterIP = characterIP;
			obj.isSetNative = isSetNative;
			obj.afterEnable = afterEnable;
			obj.iconSize = iconSize;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteSetter.<SetCharacterIconByIP>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetCharacterIconByID>d__4))]
		public unsafe static ETTask SetCharacterIconByID(this Image image, int characterID, bool isSetNative = false, bool afterEnable = true, ECharacterIconSize iconSize = ECharacterIconSize.Normal)
		{
			<SetCharacterIconByID>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.characterID = characterID;
			obj.isSetNative = isSetNative;
			obj.afterEnable = afterEnable;
			obj.iconSize = iconSize;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteSetter.<SetCharacterIconByID>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static string GetCharacterIconBySize(string iconPath, ECharacterIconSize size)
		{
			int num = 0;
			string value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!CharacterIconSizeSuffixMapping.TryGetValue((int)size, out value))
					{
						return iconPath;
					}
					break;
				case 1:
				{
					string extension = Path.GetExtension(iconPath);
					return ZString.Concat((string)(iconPath.Substring(0, iconPath.Length - extension.Length)), (string)(value), (string)(extension));
				}
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<SetImageSpriteByIconStr>d__6))]
		public unsafe static ETTask SetImageSpriteByIconStr(this Image image, string iconName, bool isSetNative = true, bool afterEnable = true)
		{
			<SetImageSpriteByIconStr>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.iconName = iconName;
			obj.isSetNative = isSetNative;
			obj.afterEnable = afterEnable;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteSetter.<SetImageSpriteByIconStr>d__6*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetByIconPath>d__7))]
		private unsafe static ETTask SetByIconPath(this Image image, string iconName, string iconPath, bool isSetNative = true, bool afterEnable = true)
		{
			<SetByIconPath>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.iconName = iconName;
			obj.iconPath = iconPath;
			obj.isSetNative = isSetNative;
			obj.afterEnable = afterEnable;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteSetter.<SetByIconPath>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetImageSprite>d__8))]
		public unsafe static ETTask SetImageSprite(this Image image, string configSpritePath, bool isSetNative = true, bool afterEnable = true)
		{
			<SetImageSprite>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.configSpritePath = configSpritePath;
			obj.isSetNative = isSetNative;
			obj.afterEnable = afterEnable;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteSetter.<SetImageSprite>d__8*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool UsesDeferredAtlas(string atlas)
		{
			return atlas == "Skill";
		}

		[AsyncStateMachine(typeof(<SetDeferredSpriteAsync>d__10))]
		private unsafe static ETTask SetDeferredSpriteAsync(Image image, string atlas, string spriteName, bool isSetNative, bool afterEnable)
		{
			<SetDeferredSpriteAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.image = image;
			obj.atlas = atlas;
			obj.spriteName = spriteName;
			obj.isSetNative = isSetNative;
			obj.afterEnable = afterEnable;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SpriteSetter.<SetDeferredSpriteAsync>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsCurrentRequest(Image image, long request)
		{
			int num = 0;
			long value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return value == request;
				case 2:
					return (byte)(0) != 0;
				}
				num = ((!PendingIcons.TryGetValue(image, out value)) ? 2 : 1);
			}
		}

		private static void ApplySprite(Image image, Sprite icon, string atlas, string spriteName, bool isSetNative, bool afterEnable)
		{
						goto __obf_state_16_default;
			__obf_state_16_4:
				((Behaviour)(image)).enabled = (((byte)(0))) != 0;
				goto IL_00b6;
			__obf_state_16_2:
				((Graphic)(image)).SetNativeSize();
				goto IL_0026;
			__obf_state_16_default:
				if ((UnityEngine.Object)(icon))
				{
					goto __obf_state_16_5;
				}
				if (afterEnable)
				{
					goto __obf_state_16_4;
				}
				goto IL_00b6;
			__obf_state_16_0:
				Log.LogWarning((string)(ZString.Format((string)("图集加载完成，但精灵资源加载失败{0}[{1}]"), (string)(atlas), (string)(spriteName))));
				return;
			__obf_state_16_5:
				((Image)(image)).sprite = (Sprite)(icon);
				AssetScopeBinder.RetainForOwner((UnityEngine.Component)(image), (string)(atlas));
				if (isSetNative)
				{
					goto __obf_state_16_2;
				}
				goto IL_0026;
			__obf_state_16_3:
				{
					((Behaviour)(image)).enabled = (((byte)(1))) != 0;
					return;
				}
			IL_0026:
				if (afterEnable)
				{
					goto __obf_state_16_3;
				}
				return;
			IL_00b6:
				goto __obf_state_16_0;


		}
	}
}
