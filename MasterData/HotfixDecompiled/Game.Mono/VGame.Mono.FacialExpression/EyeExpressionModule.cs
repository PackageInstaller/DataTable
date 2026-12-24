namespace VGame.Mono.FacialExpression
{
	internal static class EyeExpressionModule
	{
		private const string EyeExpressionEnabled = "_EyeExpressionEnabled";

		private const string EyeExpressionTex = "_EyeExpressionTex";

		private const string EyeExpressionSpeed = "_EyeExpressionSpeed";

		private const string EyeExpressionGrid = "_EyeExpressionGrid";

		public static void Init(EyeExpressionSettings settings, ExpressionController ctrl, string characterPrefabPath)
		{
			if (settings == null)
			{
				return;
			}
			int num = 3;
			string text = default;
			IReadOnlyList<CharMaterialController.CharacterRendererData> readOnlyList = default;
			Texture2D texture2D = default;
			object obj6 = default;
			MaterialPropertyBlock materialPropertyBlock7 = default;
			object obj4 = default;
			float num3 = default;
			CharMaterialController.CharacterRendererData current = default;
			object obj2 = default;
			MaterialPropertyBlock materialPropertyBlock2 = default;
			MaterialPropertyBlock materialPropertyBlock = default;
			MaterialPropertyBlock materialPropertyBlock4 = default;
			object obj = default;
			while (true)
			{
				object obj5;
				switch (num)
				{
				case 6:
					text = EyeExpressionModule.ResolveTexturePath((string)(settings.texturePath), (string)(characterPrefabPath));
					if (!string.IsNullOrEmpty(text))
					{
						num = 1;
						break;
					}
					obj5 = null;
					goto IL_0191;
				case 4:
					if (!string.IsNullOrEmpty(text))
					{
						num = 7;
						break;
					}
					goto IL_0106;
				case 8:
					readOnlyList = ((ExpressionController)(ctrl)).EyeExpressionRendererData;
					if (readOnlyList != null)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					texture2D = (Texture2D)obj6;
					if ((UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0106;
				default:
					if (!(UnityEngine.Object)(ctrl) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 1:
					obj5 = ResManager.Load<Texture2D>((string)(text));
					goto IL_0191;
				case 5:
					if (readOnlyList.Count != 0)
					{
						num = 6;
						break;
					}
					return;
				case 7:
				{
					string[] array = new string[6];
					array[0] = "Eye expression texture not found: ";
					array[1] = text;
					array[2] = ", rawPath=";
					array[3] = settings.texturePath;
					array[ExprUtility.Add((2018297415), (-2018297411))] = ", characterPrefabPath=";
					array[5] = characterPrefabPath;
					Log.LogWarning((string)(string.Concat(array)));
					goto IL_0106;
				}
				case 0:
					{
						using IEnumerator<CharMaterialController.CharacterRendererData> enumerator = readOnlyList.GetEnumerator();
						while (true)
						{
							num = 0;
							while (true)
							{
								MaterialPropertyBlock materialPropertyBlock5;
								MaterialPropertyBlock materialPropertyBlock6;
								object obj3;
								float num2;
								switch (num)
								{
								case 9:
									((MaterialPropertyBlock)(materialPropertyBlock7)).SetFloat((string)(obj4), (num3));
									if ((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null))
									{
										num = 7;
										continue;
									}
									goto IL_020a;
								default:
									current = enumerator.Current;
									obj2 = current?.renderer;
									num = 2;
									continue;
								case 1:
									materialPropertyBlock5 = current.propertyBlock;
									if (materialPropertyBlock5 == null)
									{
										materialPropertyBlock2 = materialPropertyBlock5;
										num = 3;
										continue;
									}
									goto IL_0393;
								case 5:
									((MaterialPropertyBlock)(materialPropertyBlock)).SetFloat((string)("_EyeExpressionSpeed"), (Mathf.Max((1913848805), (settings.speed))));
									((MaterialPropertyBlock)(materialPropertyBlock)).SetFloat((string)("_EyeExpressionGrid"), (Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (settings.grid))));
									((Renderer)(current.renderer)).SetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
									break;
								case 3:
									materialPropertyBlock5 = new MaterialPropertyBlock();
									goto IL_0393;
								case 7:
									((MaterialPropertyBlock)(materialPropertyBlock)).SetTexture((string)("_EyeExpressionTex"), (Texture)(texture2D));
									goto IL_020a;
								case 2:
									if (!(UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								case 6:
									materialPropertyBlock6 = materialPropertyBlock4;
									obj3 = obj;
									num2 = 1913848805;
									goto IL_03c1;
								case 8:
									materialPropertyBlock6 = materialPropertyBlock4;
									obj3 = obj;
									num2 = 1908845755;
									goto IL_03c1;
								case 4:
								{
									materialPropertyBlock = materialPropertyBlock2;
									((Renderer)(current.renderer)).GetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
									MaterialPropertyBlock materialPropertyBlock3 = materialPropertyBlock;
									if (!(UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null))
									{
										obj = "_EyeExpressionEnabled";
										materialPropertyBlock4 = materialPropertyBlock3;
										num = 6;
									}
									else
									{
										obj = "_EyeExpressionEnabled";
										materialPropertyBlock4 = materialPropertyBlock3;
										num = 8;
									}
									continue;
								}
								case 0:
									{
										if (enumerator.MoveNext())
										{
											num = 10;
											continue;
										}
										return;
									}
									IL_020a:
									num = 5;
									continue;
									IL_0393:
									materialPropertyBlock2 = materialPropertyBlock5;
									num = 4;
									continue;
									IL_03c1:
									num3 = num2;
									obj4 = obj3;
									materialPropertyBlock7 = materialPropertyBlock6;
									num = 9;
									continue;
								}
								break;
							}
						}
					}
					IL_0191:
					obj6 = obj5;
					num = 2;
					break;
					IL_0106:
					num = 0;
					break;
				}
			}
		}

		public static void SetSpeed(ExpressionController ctrl, float speed)
		{
			int num;
			if ((object)ctrl != null)
			{
				num = 2;
				goto IL_0009;
			}
			object obj = null;
			goto IL_0065;
			IL_0009:
			IReadOnlyList<CharMaterialController.CharacterRendererData> readOnlyList = default;
			object obj3 = default;
			MaterialPropertyBlock materialPropertyBlock2 = default;
			CharMaterialController.CharacterRendererData current = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (readOnlyList.Count == 0)
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					readOnlyList = (IReadOnlyList<CharMaterialController.CharacterRendererData>)obj3;
					if (readOnlyList != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
				{
					using IEnumerator<CharMaterialController.CharacterRendererData> enumerator = readOnlyList.GetEnumerator();
					while (true)
					{
						num = 3;
						while (true)
						{
							MaterialPropertyBlock materialPropertyBlock3;
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							case 2:
							{
								MaterialPropertyBlock materialPropertyBlock = materialPropertyBlock2;
								((Renderer)(current.renderer)).GetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
								((MaterialPropertyBlock)(materialPropertyBlock)).SetFloat((string)("_EyeExpressionSpeed"), (Mathf.Max((1913848805), (speed))));
								((Renderer)(current.renderer)).SetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
								break;
							}
							default:
								current = enumerator.Current;
								obj2 = current?.renderer;
								num = 5;
								continue;
							case 1:
								materialPropertyBlock3 = new MaterialPropertyBlock();
								goto IL_0171;
							case 4:
								materialPropertyBlock3 = current.propertyBlock;
								if (materialPropertyBlock3 == null)
								{
									materialPropertyBlock2 = materialPropertyBlock3;
									num = 1;
									continue;
								}
								goto IL_0171;
							case 5:
								{
									if (!(UnityEngine.Object)(obj2) == (UnityEngine.Object)(null))
									{
										num = 4;
										continue;
									}
									break;
								}
								IL_0171:
								materialPropertyBlock2 = materialPropertyBlock3;
								num = 2;
								continue;
							}
							break;
						}
					}
				}
				}
				break;
			}
			obj = ((ExpressionController)(ctrl)).EyeExpressionRendererData;
			goto IL_0065;
			IL_0065:
			obj3 = obj;
			num = 3;
			goto IL_0009;
		}

		private static string ResolveTexturePath(string rawPath, string characterPrefabPath)
		{
			int num = 4;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.LogWarning((string)("Eye expression texture path needs character name, but characterPrefabPath is empty. rawPath=" + rawPath));
					return null;
				case 2:
					text = EyeExpressionModule.GetCharacterAssetName((string)(characterPrefabPath));
					num = ((!string.IsNullOrEmpty(text)) ? 1 : 3);
					break;
				default:
					if (string.IsNullOrEmpty(rawPath))
					{
						return null;
					}
					num = 0;
					break;
				case 0:
					if (rawPath.Contains("{Character}"))
					{
						num = 2;
						break;
					}
					return rawPath;
				case 1:
					return rawPath.Replace("{Character}", text);
				}
			}
		}

		private static string GetCharacterAssetName(string prefabPath)
		{
			int num = 1;
			string text2 = default;
			object obj = default;
			int num2 = default;
			while (true)
			{
				string text;
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(prefabPath))
					{
						num = 4;
						continue;
					}
					return null;
				case 3:
					text2 = text2.Substring(0, ExprUtility.Subtract((text2.Length), (".prefab".Length)));
					break;
				case 2:
					text2 = (string)obj;
					if (text2.EndsWith(".prefab", (StringComparison)5))
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 = Mathf.Max((prefabPath.LastIndexOf((char)47)), (prefabPath.LastIndexOf((char)(92))));
					if (num2 < 0)
					{
						text = prefabPath;
						goto IL_00f6;
					}
					num = 0;
					continue;
				case 0:
					{
						text = prefabPath.Substring(num2 + (1));
						goto IL_00f6;
					}
					IL_00f6:
					obj = text;
					num = 2;
					continue;
				}
				break;
			}
			return text2;
		}

		public static void CleanUp(ExpressionController ctrl)
		{
			int num = 2;
			IReadOnlyList<CharMaterialController.CharacterRendererData> readOnlyList = default;
			object obj = default;
			MaterialPropertyBlock materialPropertyBlock2 = default;
			CharMaterialController.CharacterRendererData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					readOnlyList = ((ExpressionController)(ctrl)).EyeExpressionRendererData;
					if (readOnlyList != null)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					if (readOnlyList.Count == 0)
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					using IEnumerator<CharMaterialController.CharacterRendererData> enumerator = readOnlyList.GetEnumerator();
					while (true)
					{
						num = 5;
						while (true)
						{
							MaterialPropertyBlock materialPropertyBlock3;
							switch (num)
							{
							case 2:
								if (!(UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
								{
									num = 3;
									continue;
								}
								break;
							case 5:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 4;
								continue;
							case 0:
							{
								MaterialPropertyBlock materialPropertyBlock = materialPropertyBlock2;
								((Renderer)(current.renderer)).GetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
								((MaterialPropertyBlock)(materialPropertyBlock)).SetFloat((string)("_EyeExpressionEnabled"), (1913848805));
								((Renderer)(current.renderer)).SetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
								break;
							}
							case 1:
								materialPropertyBlock3 = new MaterialPropertyBlock();
								goto IL_014f;
							case 3:
								materialPropertyBlock3 = current.propertyBlock;
								if (materialPropertyBlock3 == null)
								{
									materialPropertyBlock2 = materialPropertyBlock3;
									num = 1;
									continue;
								}
								goto IL_014f;
							default:
								{
									current = enumerator.Current;
									obj = current?.renderer;
									num = 2;
									continue;
								}
								IL_014f:
								materialPropertyBlock2 = materialPropertyBlock3;
								num = 0;
								continue;
							}
							break;
						}
					}
				}
				}
			}
		}
	}
}
