namespace VGame.YIUI
{
	public static class RawImageSetter
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PreloadCharacterIllustrationsByID>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<int> characterIDs;

			public ECharacterIllustrationType illustrationType;

			private VGame.Core.Pool.PooledObject<List<string>> <__paths>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					List<string> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__paths>5__2 = VGame.Core.Pool.ListPool<string>.Get(out *(List<string>*)((UIntPtr)(&list)));
					}
					try
					{
						int num2;
						if (num != 0)
						{
							num2 = 0;
							string text = default;
							int current = default;
							while (true)
							{
								switch (num2)
								{
								default:
									if (characterIDs != null)
									{
										goto IL_0077;
									}
									break;
								case 1:
								{
									List<int>.Enumerator enumerator = characterIDs.GetEnumerator();
									try
									{
										while (true)
										{
											IL_00dc:
											num2 = 1;
											while (true)
											{
												switch (num2)
												{
												case 3:
													if (!list.Contains(text))
													{
														num2 = 0;
														continue;
													}
													break;
												case 0:
													list.Add(text);
													break;
												case 1:
													if (!enumerator.MoveNext())
													{
														goto end_IL_00b3;
													}
													num2 = 2;
													continue;
												case 4:
													text = RawImageSetter.ResolveCharacterIllustrationPath((current), (((byte)(0))) != 0, (ECharacterIllustrationType)((int)illustrationType), (RawImage)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
													if (!string.IsNullOrWhiteSpace(text))
													{
														num2 = 3;
														continue;
													}
													break;
												default:
													current = enumerator.Current;
													if (current > 0)
													{
														num2 = 4;
														continue;
													}
													break;
												}
												goto IL_00dc;
												continue;
												end_IL_00b3:
												break;
											}
											break;
										}
									}
									finally
									{
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 0:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											default:
												if (num < ExprUtility.Multiply((-1691519837), (0)))
												{
													num2 = 0;
													continue;
												}
												break;
											}
											break;
										}
									}
									break;
								}
								}
								break;
								IL_0077:
								num2 = 1;
							}
							num2 = 1;
						}
						else
						{
							num2 = 2;
						}
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_02a0;
							default:
								eTTask = ((ETTask)(TextureLoader.PreloadTexturesAsync((List<string>)(list), (string)("RawImageSetter")))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_02a0;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_02a0:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__paths>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 0;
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
					<__paths>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__paths>5__2 = default;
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

		private static readonly Dictionary<int, string> CharacterIllustrationTypeSuffixMapping = new Dictionary<int, string> { 
		{
			1,
			"_TEAMEDITOR"
		} };

		public static void SetCharacterIllustrationByIP(this RawImage image, IPCharacterEnum characterIP, bool isSetNativeSize = false, Action loadedCallback = null, bool isFull = false)
		{
			int num = 7;
			CIPCharacter cIPCharacter = default;
			object obj5 = default;
			int num4 = default;
			object obj4 = default;
			object obj3 = default;
			int num3 = default;
			object obj = default;
			while (true)
			{
				string text3;
				object obj2;
				int num2;
				string text2;
				switch (num)
				{
				case 4:
					text3 = ((CIPCharacter)(cIPCharacter)).Illustration;
					goto IL_0117;
				case 3:
					Log.LogError((string)(obj5), (IPCharacterEnum)(num4), (string)(obj4));
					return;
				case 6:
					obj2 = obj3;
					num2 = num3;
					text2 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
					goto IL_0106;
				default:
					cIPCharacter = ((TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((IPCharacterEnum)((int)characterIP));
					if (cIPCharacter == null)
					{
						num = 0;
					}
					else
					{
						num = (isFull ? 5 : 4);
					}
					break;
				case 5:
					text3 = ((CIPCharacter)(cIPCharacter)).IllustrationFull;
					goto IL_0117;
				case 0:
					if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						num3 = (int)characterIP;
						obj3 = "不存在指定角色配置，请检查配置表是否正确，角色 IP：{0}，组件路径：{1}";
						num = 2;
					}
					else
					{
						num3 = (int)characterIP;
						obj3 = "不存在指定角色配置，请检查配置表是否正确，角色 IP：{0}，组件路径：{1}";
						num = 6;
					}
					break;
				case 2:
					obj2 = obj3;
					num2 = num3;
					text2 = string.Empty;
					goto IL_0106;
				case 1:
					{
						string text = (string)obj;
						((RawImage)(image)).SetImageByTextureName((string)(text), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (Action)(loadedCallback));
						return;
					}
					IL_0117:
					obj = text3;
					num = 1;
					break;
					IL_0106:
					obj4 = text2;
					num4 = num2;
					obj5 = obj2;
					num = 3;
					break;
				}
			}
		}

		public static void SetCharacterIllustrationByID(this RawImage image, int characterID, bool isSetNativeSize = false, Action loadedCallback = null, bool isFull = false, ECharacterIllustrationType illustrationType = ECharacterIllustrationType.Normal)
		{
			int num = 8;
			object obj2 = default;
			int num2 = default;
			object obj3 = default;
			int num3 = default;
			object obj4 = default;
			string text = default;
			CCharacter cCharacter = default;
			string text4 = default;
			object obj = default;
			while (true)
			{
				object obj5;
				int num4;
				string text3;
				string text2;
				switch (num)
				{
				case 9:
					obj5 = obj2;
					num4 = num2;
					text3 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
					goto IL_0188;
				case 2:
					Log.LogError((string)(obj3), (num3), (string)(obj4));
					return;
				case 6:
					text = RawImageSetter.ResolveCharacterIllustrationPath((characterID), ((isFull ? ((byte)1) : ((byte)0))) != 0, (ECharacterIllustrationType)((int)illustrationType), (RawImage)(image), (((byte)(1))) != 0);
					if (!string.IsNullOrWhiteSpace(text))
					{
						num = 1;
						break;
					}
					return;
				case 7:
					if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						num2 = characterID;
						obj2 = "不存在指定角色配置，请检查配置表是否正确，角色 ID：{0}，组件路径：{1}";
						num = 0;
					}
					else
					{
						num2 = characterID;
						obj2 = "不存在指定角色配置，请检查配置表是否正确，角色 ID：{0}，组件路径：{1}";
						num = 9;
					}
					break;
				case 3:
					text2 = ((CCharacter)(cCharacter)).Illustration;
					goto IL_0199;
				case 4:
					text2 = ((CCharacter)(cCharacter)).IllustrationFull;
					goto IL_0199;
				case 5:
					((RawImage)(image)).SetImageByTextureName((string)(text4), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (Action)(loadedCallback));
					return;
				case 0:
					obj5 = obj2;
					num4 = num2;
					text3 = string.Empty;
					goto IL_0188;
				case 10:
					text4 = (string)obj;
					num = ((illustrationType != ECharacterIllustrationType.Normal) ? 6 : 5);
					break;
				default:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((characterID));
					if (cCharacter != null)
					{
						num = ((!isFull) ? 3 : 4);
					}
					else
					{
						num = 7;
					}
					break;
				case 1:
					{
						TextureLoader.SetTexture((RawImage)(image), (string)(text), (string)("RawImageSetter"), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (Action)(loadedCallback));
						return;
					}
					IL_0199:
					obj = text2;
					num = 10;
					break;
					IL_0188:
					obj4 = text3;
					num3 = num4;
					obj3 = obj5;
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PreloadCharacterIllustrationsByID>d__3))]
		public unsafe static ETTask PreloadCharacterIllustrationsByID(List<int> characterIDs, ECharacterIllustrationType illustrationType = ECharacterIllustrationType.Normal)
		{
			<PreloadCharacterIllustrationsByID>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.characterIDs = characterIDs;
			obj.illustrationType = illustrationType;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(RawImageSetter.<PreloadCharacterIllustrationsByID>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static string ResolveCharacterIllustrationPath(int characterID, bool isFull, ECharacterIllustrationType illustrationType, RawImage image, bool logError)
		{
			int num = 15;
			cfg.common.Texture texture2 = default;
			string text6 = default;
			object obj14 = default;
			int num8 = default;
			object obj13 = default;
			string text4 = default;
			object obj4 = default;
			int num3 = default;
			object obj2 = default;
			object obj17 = default;
			int num9 = default;
			object obj16 = default;
			object obj15 = default;
			object obj5 = default;
			int num4 = default;
			CCharacter cCharacter = default;
			object obj18 = default;
			int num10 = default;
			object obj19 = default;
			cfg.common.Texture texture = default;
			object obj9 = default;
			int num5 = default;
			object obj7 = default;
			object obj6 = default;
			object obj11 = default;
			while (true)
			{
				object obj;
				int num2;
				object obj3;
				string text;
				object obj12;
				int num7;
				string text5;
				string text3;
				object obj10;
				int num6;
				object obj8;
				string text2;
				switch (num)
				{
				case 21:
					if (string.IsNullOrWhiteSpace(((cfg.common.Texture)(texture2)).Path))
					{
						goto IL_0135;
					}
					num = 13;
					continue;
				case 18:
					text6 = ((cfg.common.Texture)(texture2)).Path;
					break;
				case 3:
					Log.LogError((string)(obj14), (num8), (string)(obj13));
					goto IL_0308;
				case 16:
				{
					string text7 = text4;
					if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						obj4 = text7;
						num3 = characterID;
						obj2 = "不存在指定贴图配置，请检查配置表是否正确，角色 ID：{0}，贴图名称：{1}，组件路径：{2}";
						num = 14;
					}
					else
					{
						obj4 = text7;
						num3 = characterID;
						obj2 = "不存在指定贴图配置，请检查配置表是否正确，角色 ID：{0}，贴图名称：{1}，组件路径：{2}";
						num = 4;
					}
					continue;
				}
				case 7:
					texture2 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(text4));
					if (texture2 != null)
					{
						num = 21;
						continue;
					}
					goto IL_0135;
				case 4:
					obj = obj2;
					num2 = num3;
					obj3 = obj4;
					text = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
					goto IL_03c9;
				case 10:
					Log.LogError((string)(obj17), (num9), (string)(obj16), (string)(obj15));
					goto IL_0190;
				case 20:
					obj12 = obj5;
					num7 = num4;
					text5 = string.Empty;
					goto IL_0369;
				case 2:
					text3 = ((CCharacter)(cCharacter)).Illustration;
					goto IL_037b;
				case 11:
					obj10 = obj18;
					num6 = num10;
					obj8 = obj19;
					text2 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
					goto IL_0401;
				case 12:
				{
					string text8 = text6;
					if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						obj19 = text8;
						num10 = characterID;
						obj18 = "不存在指定类型立绘资源，已回退默认立绘，请检查资源是否存在，角色 ID：{0}，资源路径：{1}，组件路径：{2}";
						num = 6;
					}
					else
					{
						obj19 = text8;
						num10 = characterID;
						obj18 = "不存在指定类型立绘资源，已回退默认立绘，请检查资源是否存在，角色 ID：{0}，资源路径：{1}，组件路径：{2}";
						num = 11;
					}
					continue;
				}
				case 19:
				{
					cfg.common.Texture texture3 = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(text4));
					if (texture3 == null)
					{
						texture = texture3;
						num = 8;
					}
					else
					{
						texture = texture3;
						num = 1;
					}
					continue;
				}
				case 6:
					obj10 = obj18;
					num6 = num10;
					obj8 = obj19;
					text2 = string.Empty;
					goto IL_0401;
				case 0:
					Log.LogError((string)(obj9), (num5), (string)(obj7), (string)(obj6));
					goto IL_0192;
				case 8:
					return null;
				case 13:
					text6 = RawImageSetter.GetCharacterIllustrationByType((string)(((cfg.common.Texture)(texture2)).Path), (ECharacterIllustrationType)((int)illustrationType));
					if (ResManager.AssetExist((string)(text6)))
					{
						break;
					}
					if (logError)
					{
						num = 12;
						continue;
					}
					goto IL_0192;
				default:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((characterID));
					if (cCharacter != null)
					{
						num = (isFull ? 5 : 2);
						continue;
					}
					if (logError && illustrationType != ECharacterIllustrationType.Normal)
					{
						num = 17;
						continue;
					}
					goto IL_0308;
				case 22:
					obj12 = obj5;
					num7 = num4;
					text5 = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
					goto IL_0369;
				case 9:
					text4 = (string)obj11;
					num = ((illustrationType != ECharacterIllustrationType.Normal) ? 7 : 19);
					continue;
				case 5:
					text3 = ((CCharacter)(cCharacter)).IllustrationFull;
					goto IL_037b;
				case 17:
					if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						num4 = characterID;
						obj5 = "不存在指定角色配置，请检查配置表是否正确，角色 ID：{0}，组件路径：{1}";
						num = 20;
					}
					else
					{
						num4 = characterID;
						obj5 = "不存在指定角色配置，请检查配置表是否正确，角色 ID：{0}，组件路径：{1}";
						num = 22;
					}
					continue;
				case 1:
					return ((cfg.common.Texture)(texture)).Path;
				case 14:
					{
						obj = obj2;
						num2 = num3;
						obj3 = obj4;
						text = string.Empty;
						goto IL_03c9;
					}
					IL_0401:
					obj6 = text2;
					obj7 = obj8;
					num5 = num6;
					obj9 = obj10;
					num = 0;
					continue;
					IL_037b:
					obj11 = text3;
					num = 9;
					continue;
					IL_0369:
					obj13 = text5;
					num8 = num7;
					obj14 = obj12;
					num = 3;
					continue;
					IL_03c9:
					obj15 = text;
					obj16 = obj3;
					num9 = num2;
					obj17 = obj;
					num = 10;
					continue;
					IL_0135:
					if (logError)
					{
						num = 16;
						continue;
					}
					goto IL_0190;
					IL_0192:
					num = 18;
					continue;
					IL_0190:
					return null;
					IL_0308:
					return null;
				}
				break;
			}
			return text6;
		}

		private static string GetCharacterIllustrationByType(string texturePath, ECharacterIllustrationType illustrationType)
		{
			int num = 1;
			string value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!CharacterIllustrationTypeSuffixMapping.TryGetValue((int)illustrationType, out value))
					{
						return texturePath;
					}
					break;
				case 0:
				{
					string extension = Path.GetExtension(texturePath);
					return ZString.Concat((string)(texturePath.Substring(0, ExprUtility.Subtract((texturePath.Length), (extension.Length)))), (string)(value), (string)(extension));
				}
				}
				num = 0;
			}
		}

		public static void SetImageByTextureName(this RawImage image, string textureName, bool isSetNativeSize = false, Action loadedCallback = null)
		{
			int num = 1;
			object obj5 = default;
			object obj7 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				string text;
				switch (num)
				{
				case 5:
					obj4 = obj5;
					obj6 = obj7;
					text = ((Transform)(((UnityEngine.Component)(image)).transform)).GetHierarchyPath();
					goto IL_00aa;
				case 4:
					if (!(UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						obj7 = textureName;
						obj5 = "指定贴图名称为空，请检查配置表是否正确，贴图名称：{0}，组件路径：{1}";
						num = 0;
					}
					else
					{
						obj7 = textureName;
						obj5 = "指定贴图名称为空，请检查配置表是否正确，贴图名称：{0}，组件路径：{1}";
						num = 5;
					}
					break;
				default:
					num = ((!string.IsNullOrWhiteSpace(textureName)) ? 2 : 4);
					break;
				case 0:
					obj4 = obj5;
					obj6 = obj7;
					text = string.Empty;
					goto IL_00aa;
				case 3:
					Log.LogError((string)(obj), (string)(obj2), (string)(obj3));
					return;
				case 2:
					{
						TextureLoader.SetTextureByName((RawImage)(image), (string)(textureName), (string)("RawImageSetter"), ((isSetNativeSize ? ((byte)1) : ((byte)0))) != 0, (Action)(loadedCallback));
						return;
					}
					IL_00aa:
					obj3 = text;
					obj2 = obj6;
					obj = obj4;
					num = 3;
					break;
				}
			}
		}
	}
}
