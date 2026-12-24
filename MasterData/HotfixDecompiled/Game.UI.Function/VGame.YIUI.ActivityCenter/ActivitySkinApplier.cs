namespace VGame.YIUI.ActivityCenter
{
	internal static class ActivitySkinApplier
	{
		private const string ImgTypeTexture = "path";

		private const string LoaderName = "ActivityCenterPanel";

		private static readonly Dictionary<string, Sprite> s_BgSprites = new Dictionary<string, Sprite>();

		public static void ApplyBackground(Image target, ActivitySkin skin, Sprite fallback = null)
		{
			int num = 3;
			Sprite sprite = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Image)(target)).sprite = (Sprite)(sprite);
					return;
				default:
					if ((UnityEngine.Object)(target) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 6:
					text = ActivitySkinApplier.ResolveBackgroundPath((ActivitySkin)(skin));
					num = (string.IsNullOrEmpty(text) ? 5 : 2);
					break;
				case 4:
					sprite = ActivitySkinApplier.FindCachedSprite((string)(text));
					num = ((UnityEngine.Object)(sprite) != (UnityEngine.Object)(null) ? 1 : 7);
					break;
				case 5:
					if ((UnityEngine.Object)(fallback) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 2:
					if (!ActivitySkinApplier.IsPrefabSprite((Sprite)(((Image)(target)).sprite), (string)(text)))
					{
						num = 4;
						break;
					}
					return;
				case 0:
					((Image)(target)).sprite = (Sprite)(fallback);
					return;
				case 7:
					ActivitySkinApplier.LoadBackground((Image)(target), (string)(text));
					return;
				}
			}
		}

		public static void ApplyViewSkin(BaseComponent view, ActivitySkin skin)
		{
			if (view == null || skin == null)
			{
				return;
			}
			int num = 2;
			UIBindComponentTable uIBindComponentTable = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((UIBase)(view)).CDETable) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					obj2 = null;
					goto IL_0085;
				case 3:
					obj2 = ((UIBase)(view)).CDETable.ComponentTable;
					goto IL_0085;
				case 0:
					uIBindComponentTable = (UIBindComponentTable)obj;
					if ((UnityEngine.Object)(uIBindComponentTable) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					{
						ActivitySkinApplier.ApplyText((UIBindComponentTable)(uIBindComponentTable), (ActivitySkinSlots.TitleNames), (skin.NameId));
						ActivitySkinApplier.ApplyText((UIBindComponentTable)(uIBindComponentTable), (ActivitySkinSlots.SubTitleNames), (skin.SubDescId));
						ActivitySkinApplier.ApplyText((UIBindComponentTable)(uIBindComponentTable), (ActivitySkinSlots.DescNames), (skin.DescId));
						return;
					}
					IL_0085:
					obj = obj2;
					num = 0;
					break;
				}
			}
		}

		private static string ResolveBackgroundPath(ActivitySkin skin)
		{
			if (skin != null)
			{
				int num = 2;
				cfg.common.Texture texture = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						Log.LogWarning((string)("[Act][Skin] img_type 不支持 actId={0} type={1}"), (skin.ActId), (string)(skin.ImgType));
						return null;
					case 4:
						texture = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(skin.ImgRaw));
						num = ((texture == null) ? 1 : 5);
						continue;
					case 6:
						num = ((!string.Equals(skin.ImgType, "path", (StringComparison)5)) ? 3 : 0);
						continue;
					case 0:
						if (CfgManager.tables == null)
						{
							return null;
						}
						num = 4;
						continue;
					case 1:
						Log.LogWarning((string)("[Act][Skin] 大图表无此资源 actId={0} name={1}"), (skin.ActId), (string)(skin.ImgRaw));
						return null;
					case 5:
						return ((cfg.common.Texture)(texture)).Path;
					}
					if (string.IsNullOrEmpty(skin.ImgRaw))
					{
						break;
					}
					num = 6;
				}
			}
			return null;
		}

		private static bool IsPrefabSprite(Sprite sprite, string path)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((!(UnityEngine.Object)(sprite) == (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				case 1:
				{
					string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(path);
					return string.Equals(((UnityEngine.Object)(sprite)).name, fileNameWithoutExtension, (StringComparison)5);
				}
				}
			}
		}

		private static Sprite FindCachedSprite(string path)
		{
			Sprite value = default;
						goto __obf_state_1101_default;
			__obf_state_1101_0:
				if ((UnityEngine.Object)(((Sprite)(value)).texture) != (UnityEngine.Object)(null))
				{
					return value;
				}
				goto IL_0075;
			__obf_state_1101_default:
				if (s_BgSprites.TryGetValue(path, out value))
				{
					goto __obf_state_1101_1;
				}
				return null;
			__obf_state_1101_1:
				if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1101_0;
				}
				goto IL_0075;
			__obf_state_1101_2:
				{
					s_BgSprites.Remove(path);
					return null;
				}
			IL_0075:
				goto __obf_state_1101_2;


		}

		private static void LoadBackground(Image target, string path)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!VGame.YIUI.TextureLoader.SetTextureSync((Image)(target), (string)(path), (string)("ActivityCenterPanel"), (((byte)(0))) != 0))
					{
						return;
					}
					break;
				case 0:
					s_BgSprites[path] = ((Image)(target)).sprite;
					return;
				}
				num = 0;
			}
		}

		private unsafe static void ApplyText(UIBindComponentTable table, string[] slots, int textId)
		{
			int num = 4;
			TextMeshProUGUI textMeshProUGUI = default;
			string text2 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string text;
				switch (num)
				{
				case 1:
					((TMP_Text)(textMeshProUGUI)).text = (string)(text2);
					num2 += 1;
					goto IL_006b;
				case 0:
					if (!(UnityEngine.Object)(textMeshProUGUI) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 2:
					if (num2 < slots.Length)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					if (!((UIBindComponentTable)(table)).TryGetComponent((string)(slots[num2]), out textMeshProUGUI))
					{
						return;
					}
					num = 0;
					continue;
				case 3:
					text2 = (string)obj;
					num2 = 0;
					goto IL_006b;
				case 6:
					text = Lang.GetText((textId), (((byte)(0))) != 0);
					break;
				default:
					{
						if (textId <= ExprUtility.Multiply((-1691519837), (0)))
						{
							text = string.Empty;
							break;
						}
						num = 6;
						continue;
					}
					IL_006b:
					num = 2;
					continue;
				}
				obj = text;
				num = 3;
			}
		}
	}
}
