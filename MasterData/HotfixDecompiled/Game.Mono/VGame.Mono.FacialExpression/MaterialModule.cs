namespace VGame.Mono.FacialExpression
{
	internal static class MaterialModule
	{
		private static readonly string UseEmotion = "_UseEmotionLayer";

		private static readonly string BlendWeight = "_EmotionBlendInt";

		public static void Init(MaterialSettings settings, ExpressionController ctrl)
		{
			if (settings == null)
			{
				return;
			}
			int num = 0;
			Renderer renderer = default;
			MaterialPropertyBlock materialPropertyBlock2 = default;
			while (true)
			{
				MaterialPropertyBlock materialPropertyBlock3;
				switch (num)
				{
				case 3:
					materialPropertyBlock3 = new MaterialPropertyBlock();
					goto IL_00c3;
				case 2:
					if ((UnityEngine.Object)(((ExpressionController)(ctrl)).FaceRendererData.renderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 4:
					renderer = ((ExpressionController)(ctrl)).FaceRendererData.renderer;
					materialPropertyBlock3 = ((ExpressionController)(ctrl)).FaceRendererData.propertyBlock;
					if (materialPropertyBlock3 == null)
					{
						materialPropertyBlock2 = materialPropertyBlock3;
						num = 3;
						break;
					}
					goto IL_00c3;
				default:
					if (((ExpressionController)(ctrl)).FaceRendererData == null)
					{
						return;
					}
					num = 2;
					break;
				case 1:
					{
						MaterialPropertyBlock materialPropertyBlock = materialPropertyBlock2;
						((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
						((MaterialPropertyBlock)(materialPropertyBlock)).SetFloat((string)(UseEmotion), (1908845755));
						((MaterialPropertyBlock)(materialPropertyBlock)).SetFloat((string)(BlendWeight), (1913848805));
						List<IntExp>.Enumerator enumerator = settings.intProps.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0167:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_011f;
										}
										num = 1;
										continue;
									}
									IntExp current = enumerator.Current;
									((MaterialPropertyBlock)(materialPropertyBlock)).SetInt((string)(current.propertyName), (current.value));
									goto IL_0167;
									continue;
									end_IL_011f:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						((Renderer)(renderer)).SetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
						return;
					}
					IL_00c3:
					materialPropertyBlock2 = materialPropertyBlock3;
					num = 1;
					break;
				}
			}
		}

		public static void Update(ExpressionController ctrl, float weight)
		{
			int num = 1;
			MaterialPropertyBlock materialPropertyBlock2 = default;
			Renderer renderer2 = default;
			while (true)
			{
				Renderer renderer3;
				MaterialPropertyBlock materialPropertyBlock3;
				switch (num)
				{
				case 4:
					renderer3 = ((ExpressionController)(ctrl)).FaceRendererData.renderer;
					materialPropertyBlock3 = ((ExpressionController)(ctrl)).FaceRendererData.propertyBlock;
					if (materialPropertyBlock3 == null)
					{
						materialPropertyBlock2 = materialPropertyBlock3;
						renderer2 = renderer3;
						num = 0;
						break;
					}
					goto IL_00a8;
				case 3:
					if ((UnityEngine.Object)(((ExpressionController)(ctrl)).FaceRendererData.renderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				default:
					if (((ExpressionController)(ctrl)).FaceRendererData == null)
					{
						return;
					}
					num = 3;
					break;
				case 0:
					renderer3 = renderer2;
					materialPropertyBlock3 = new MaterialPropertyBlock();
					goto IL_00a8;
				case 2:
					{
						Renderer renderer = renderer2;
						MaterialPropertyBlock materialPropertyBlock = materialPropertyBlock2;
						((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
						((MaterialPropertyBlock)(materialPropertyBlock)).SetFloat((string)(BlendWeight), (weight));
						((Renderer)(renderer)).SetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
						return;
					}
					IL_00a8:
					materialPropertyBlock2 = materialPropertyBlock3;
					renderer2 = renderer3;
					num = 2;
					break;
				}
			}
		}

		public static void CleanUp(ExpressionController ctrl)
		{
			int num = 1;
			MaterialPropertyBlock materialPropertyBlock2 = default;
			Renderer renderer2 = default;
			while (true)
			{
				Renderer renderer3;
				MaterialPropertyBlock materialPropertyBlock3;
				switch (num)
				{
				case 2:
					renderer3 = ((ExpressionController)(ctrl)).FaceRendererData.renderer;
					materialPropertyBlock3 = ((ExpressionController)(ctrl)).FaceRendererData.propertyBlock;
					if (materialPropertyBlock3 == null)
					{
						materialPropertyBlock2 = materialPropertyBlock3;
						renderer2 = renderer3;
						num = 4;
						break;
					}
					goto IL_00a8;
				default:
					if (((ExpressionController)(ctrl)).FaceRendererData == null)
					{
						return;
					}
					num = 3;
					break;
				case 3:
					if ((UnityEngine.Object)(((ExpressionController)(ctrl)).FaceRendererData.renderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 4:
					renderer3 = renderer2;
					materialPropertyBlock3 = new MaterialPropertyBlock();
					goto IL_00a8;
				case 0:
					{
						Renderer renderer = renderer2;
						MaterialPropertyBlock materialPropertyBlock = materialPropertyBlock2;
						((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
						((MaterialPropertyBlock)(materialPropertyBlock)).SetFloat((string)(BlendWeight), (1913848805));
						((MaterialPropertyBlock)(materialPropertyBlock)).SetFloat((string)(UseEmotion), (1913848805));
						((Renderer)(renderer)).SetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
						return;
					}
					IL_00a8:
					materialPropertyBlock2 = materialPropertyBlock3;
					renderer2 = renderer3;
					num = 0;
					break;
				}
			}
		}
	}
}
