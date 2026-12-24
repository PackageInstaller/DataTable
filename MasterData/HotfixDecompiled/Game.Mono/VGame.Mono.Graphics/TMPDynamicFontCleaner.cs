namespace VGame.Mono.Graphics
{
	public static class TMPDynamicFontCleaner
	{
		public static bool EnableInEditor = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		private static readonly List<TMP_FontAsset> s_expandedFonts = new List<TMP_FontAsset>(8);

		private static readonly List<TMP_Text> s_activeTexts = new List<TMP_Text>(64);

		public static int TrimExpandedAtlases()
		{
			int num = 7;
			TMP_FontAsset tMP_FontAsset = default;
			int num2 = default;
			Texture2D texture2D = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					tMP_FontAsset = s_expandedFonts[num2];
					texture2D = ((TMP_FontAsset)(tMP_FontAsset)).atlasTextures[0];
					if (!(UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0070;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f8;
				case 5:
					Log.LogInfo((string)("[Font] 回收动态字体扩容图集 name={0} atlasCount={1}"), (string)(((UnityEngine.Object)(tMP_FontAsset)).name), (((TMP_FontAsset)(tMP_FontAsset)).atlasTextures.Length));
					((TMP_FontAsset)(tMP_FontAsset)).ClearFontAssetData((((byte)(0))) != 0);
					goto IL_0097;
				case 9:
					return 0;
				case 6:
					Log.LogWarning((string)("[Font] 动态字体主图集不可读，跳过回收 name={0}"), (string)(((UnityEngine.Object)(tMP_FontAsset)).name));
					goto IL_0097;
				case 8:
					if (((Texture)(texture2D)).isReadable)
					{
						num = 5;
						break;
					}
					goto IL_0070;
				default:
					TMPDynamicFontCleaner.CollectExpandedFonts();
					num = ((s_expandedFonts.Count == 0) ? 9 : 2);
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00f8;
				case 1:
					num = ((num2 >= s_expandedFonts.Count) ? 4 : 3);
					break;
				case 4:
					{
						int count = s_expandedFonts.Count;
						s_expandedFonts.Clear();
						TMPDynamicFontCleaner.RebuildActiveTexts();
						return count;
					}
					IL_0097:
					num = 0;
					break;
					IL_00f8:
					num = 1;
					break;
					IL_0070:
					num = 6;
					break;
				}
			}
		}

		private static void CollectExpandedFonts()
		{
			TMP_FontAsset tMP_FontAsset = default;
			TMP_FontAsset[] array = default;
			int num2 = default;
						goto __obf_state_312_default;
			__obf_state_312_3:
				if (((TMP_FontAsset)(tMP_FontAsset)).atlasTextures.Length > (1))
				{
					goto __obf_state_312_0;
				}
				goto IL_002e;
			__obf_state_312_default:
				s_expandedFonts.Clear();
				array = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0126;
			__obf_state_312_2:
				if (((TMP_FontAsset)(tMP_FontAsset)).atlasTextures != null)
				{
					goto __obf_state_312_3;
				}
				goto IL_002e;
			__obf_state_312_4:
				num2 += 1;
				goto IL_0126;
			__obf_state_312_6:
				if (num2 < array.Length)
				{
					goto __obf_state_312_7;
				}
				return;
			__obf_state_312_0:
				s_expandedFonts.Add(tMP_FontAsset);
				goto IL_002e;
			__obf_state_312_1:
				if (((TMP_FontAsset)(tMP_FontAsset)).atlasPopulationMode == (AtlasPopulationMode)(1))
				{
					goto __obf_state_312_2;
				}
				goto IL_002e;
			__obf_state_312_7:
				{
					tMP_FontAsset = array[num2];
					if (!(UnityEngine.Object)(tMP_FontAsset) == (UnityEngine.Object)(null))
					{
						goto __obf_state_312_1;
					}
					goto IL_002e;
				}
			IL_0126:
				goto __obf_state_312_6;
			IL_002e:
				goto __obf_state_312_4;


		}

		private static void RebuildActiveTexts()
		{
			int num = 1;
			TMP_Text tMP_Text = default;
			int num2 = default;
			int num3 = default;
			TMP_Text[] array = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((Behaviour)(tMP_Text)).isActiveAndEnabled)
					{
						num = 6;
						break;
					}
					goto IL_017f;
				case 4:
					((TMP_Text)(s_activeTexts[num2])).ForceMeshUpdate((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
					num2 += 1;
					goto IL_0056;
				case 3:
					num = ((num3 < array.Length) ? 7 : 9);
					break;
				case 6:
					s_activeTexts.Add(tMP_Text);
					goto IL_017f;
				case 7:
					tMP_Text = array[num3];
					if (!(UnityEngine.Object)(tMP_Text) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_017f;
				case 8:
					num3 += 1;
					goto IL_015b;
				case 0:
					num = ((num2 < s_activeTexts.Count) ? 4 : 2);
					break;
				default:
					s_activeTexts.Clear();
					array = Resources.FindObjectsOfTypeAll<TMP_Text>();
					num3 = 0;
					goto IL_015b;
				case 9:
					num2 = 0;
					goto IL_0056;
				case 2:
					{
						s_activeTexts.Clear();
						return;
					}
					IL_017f:
					num = 8;
					break;
					IL_015b:
					num = 3;
					break;
					IL_0056:
					num = 0;
					break;
				}
			}
		}
	}
}
