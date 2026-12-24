namespace Slate.ActionClips
{
	public static class MouthClipUtility
	{
		private static int GetLipsyncConfigId(int animClipKey)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Add((animClipKey), (100));
				case 0:
					if (animClipKey >= ExprUtility.Multiply((-1222258517), (-646131112)))
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					if (animClipKey <= 199)
					{
						num = 1;
						continue;
					}
					goto IL_002c;
				default:
					if (animClipKey >= 100)
					{
						num = 4;
						continue;
					}
					goto IL_002c;
				case 3:
					{
						if (animClipKey <= ExprUtility.Xor((-1168556284), (-1168556497)))
						{
							return animClipKey;
						}
						break;
					}
					IL_002c:
					num = 0;
					continue;
				}
				break;
			}
			return -1;
		}

		public static string[] GetLipsyncBsNames(int animClipKey)
		{
			int num = 0;
			int num2 = default;
			CEditorMouthAssets cEditorMouthAssets = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = MouthClipUtility.GetLipsyncConfigId((animClipKey));
					num = ((num2 != -1) ? 7 : 8);
					break;
				case 2:
					if (string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).I))
					{
						num = 1;
						break;
					}
					goto IL_003e;
				case 3:
				{
					string[] array = new string[5];
					array[ExprUtility.Multiply((-1691519837), (0))] = ((CEditorMouthAssets)(cEditorMouthAssets)).A;
					array[1] = ((CEditorMouthAssets)(cEditorMouthAssets)).I;
					array[2] = ((CEditorMouthAssets)(cEditorMouthAssets)).U;
					array[3] = ((CEditorMouthAssets)(cEditorMouthAssets)).E;
					array[4] = ((CEditorMouthAssets)(cEditorMouthAssets)).O;
					return array;
				}
				case 1:
					if (string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).U))
					{
						num = 4;
						break;
					}
					goto IL_003e;
				case 5:
					if (string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).A))
					{
						num = 2;
						break;
					}
					goto IL_003e;
				case 7:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((num2));
					if (cEditorMouthAssets != null)
					{
						num = 5;
						break;
					}
					goto IL_0138;
				case 9:
					if (!string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).O))
					{
						goto IL_003e;
					}
					goto IL_0138;
				case 8:
					return new string[0];
				case 4:
					if (string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).E))
					{
						num = 9;
						break;
					}
					goto IL_003e;
				case 6:
					{
						StoryDebug.LogWarning((string)("[MouthClipUtility] Get Lipsync BlendShape Names failed, configId: " + num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return new string[0];
					}
					IL_0138:
					num = 6;
					break;
					IL_003e:
					num = 3;
					break;
				}
			}
		}

		public static float[] GetLipsyncBsMaxWeights(int animClipKey)
		{
			int num = 0;
			CEditorMouthAssets cEditorMouthAssets = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return new float[ExprUtility.Multiply((-1691519837), (0))];
				case 1:
				{
					float[] array = new float[5];
					array[0] = ((CEditorMouthAssets)(cEditorMouthAssets)).AMaxWeight;
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CEditorMouthAssets)(cEditorMouthAssets)).IMaxWeight;
					array[2] = ((CEditorMouthAssets)(cEditorMouthAssets)).UMaxWeight;
					array[3] = ((CEditorMouthAssets)(cEditorMouthAssets)).EMaxWeight;
					array[4] = ((CEditorMouthAssets)(cEditorMouthAssets)).OMaxWeight;
					return array;
				}
				default:
					num2 = MouthClipUtility.GetLipsyncConfigId((animClipKey));
					num = ((num2 != -1) ? 3 : 2);
					break;
				case 3:
					cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((num2));
					num = ((cEditorMouthAssets == null) ? 4 : 1);
					break;
				case 4:
					StoryDebug.LogWarning((string)("[MouthClipUtility] GetLipsyncBsMaxWeights failed, configId: " + num2), (((byte)(0))) != 0);
					return new float[0];
				}
			}
		}
	}
}
