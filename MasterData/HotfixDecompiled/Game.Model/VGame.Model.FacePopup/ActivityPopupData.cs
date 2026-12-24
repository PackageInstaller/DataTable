namespace VGame.Model.FacePopup
{
	public class ActivityPopupData
	{
		public int MainHeadingId;

		public int ExplanatoryTextId;

		public int SkipId;

		public string SkipLink;

		public int SkipParameter;

		public string BtnImage;

		public int ActivityStyle;

		public string Prefab;

		public const string PrefabChallenge = "Item_VtuberChallenge";

		public const string PrefabBless = "Item_VtuberBless";

		private static readonly PropertyInfo s_BtnImageProp = typeof(FacePhoto).GetProperty("BtnImage");

		private static readonly PropertyInfo s_ActivityStyleProp = typeof(FacePhoto).GetProperty("ActivityStyle");

		public int Id { get; set; }

		public int GroupId { get; set; }

		public string ImagePath { get; set; }

		public int Priority { get; set; }

		public bool ForceShow { get; set; }

		public int ThemeIndex { get; set; }

		public int TotalInTheme { get; set; }

		public bool HasJump
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (string.IsNullOrEmpty(SkipLink) ? 1 : 0) == 0;
					case 0:
						return (byte)(1) != 0;
					}
					num = ((SkipId <= 0) ? 1 : 0);
				}
			}
		}

		public bool HasSupportedFacePrefab()
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return text == "Item_VtuberBless";
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				text = ActivityPopupData.NormalizePrefabName((string)(Prefab));
				num = ((text == "Item_VtuberChallenge") ? 1 : 2);
			}
		}

		public bool IsChallengePrefab()
		{
			return ActivityPopupData.NormalizePrefabName((string)(Prefab)) == "Item_VtuberChallenge";
		}

		public static string NormalizePrefabName(string prefab)
		{
			string text = default;
			int num2 = default;
						goto __obf_state_1252_default;
			__obf_state_1252_0:
				text = text.Substring(num2 + (1));
				goto IL_0095;
			__obf_state_1252_3:
				text = prefab.Trim();
				num2 = text.LastIndexOf((char)47);
				if (num2 >= 0)
				{
					goto __obf_state_1252_0;
				}
				goto IL_0095;
			__obf_state_1252_default:
				if (string.IsNullOrWhiteSpace(prefab))
				{
					return string.Empty;
				}
				goto __obf_state_1252_3;
			__obf_state_1252_4:
				if (text.EndsWith(".prefab", (StringComparison)5))
				{
					goto __obf_state_1252_1;
				}
				goto IL_004a;
			__obf_state_1252_1:
				text = text.Substring(0, text.Length - ".prefab".Length);
				goto IL_004a;
			__obf_state_1252_2:
				{
					return text.Trim();
				}
			IL_004a:
				goto __obf_state_1252_2;
			IL_0095:
				goto __obf_state_1252_4;


		}

		public void ParseFromConfig(FacePhoto config, int themeIndex = 1, int totalInTheme = 1)
		{
			((ActivityPopupData)(this)).Id = (((FacePhoto)(config)).ID);
			((ActivityPopupData)(this)).GroupId = (((FacePhoto)(config)).GroupID);
			((ActivityPopupData)(this)).ImagePath = (string)(((FacePhoto)(config)).Canshu);
			MainHeadingId = ((FacePhoto)(config)).MainHeading;
			ExplanatoryTextId = ((FacePhoto)(config)).ExplanatoryTxt;
			SkipId = ((FacePhoto)(config)).SkipID;
			SkipLink = ((FacePhoto)(config)).SkipLink;
			SkipParameter = ((FacePhoto)(config)).SkipParameter;
			BtnImage = ActivityPopupData.ReadBtnImage((FacePhoto)(config));
			ActivityStyle = ActivityPopupData.ReadActivityStyle((FacePhoto)(config));
			Prefab = ((FacePhoto)(config)).Prefab;
			((ActivityPopupData)(this)).ThemeIndex = (themeIndex);
			((ActivityPopupData)(this)).TotalInTheme = (totalInTheme);
			((ActivityPopupData)(this)).Priority = (((FacePhoto)(config)).Priority);
			((ActivityPopupData)(this)).ForceShow = (((byte)(0))) != 0;
		}

		private static string ReadBtnImage(FacePhoto config)
		{
			int num = 3;
			PropertyInfo propertyInfo = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = propertyInfo.GetValue(config);
					goto IL_0050;
				case 2:
					obj2 = null;
					goto IL_0050;
				case 0:
					{
						return obj as string;
					}
					IL_0050:
					obj = obj2;
					num = 0;
					continue;
				}
				PropertyInfo propertyInfo2 = s_BtnImageProp;
				if ((object)propertyInfo2 == null)
				{
					propertyInfo = propertyInfo2;
					num = 2;
				}
				else
				{
					propertyInfo = propertyInfo2;
					num = 1;
				}
			}
		}

		private static int ReadActivityStyle(FacePhoto config)
		{
			int num = 2;
			object obj = default;
			object obj3 = default;
			PropertyInfo propertyInfo2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj = obj3;
					num = ((!(obj is int)) ? 1 : 5);
					continue;
				case 0:
					obj2 = propertyInfo2.GetValue(config);
					break;
				default:
				{
					PropertyInfo propertyInfo = s_ActivityStyleProp;
					if ((object)propertyInfo == null)
					{
						propertyInfo2 = propertyInfo;
						num = 4;
					}
					else
					{
						propertyInfo2 = propertyInfo;
						num = 0;
					}
					continue;
				}
				case 1:
					return 0;
				case 4:
					obj2 = null;
					break;
				case 5:
					return (int)obj;
				}
				obj3 = obj2;
				num = 3;
			}
		}

		public bool IsLastInTheme()
		{
			return ((((ActivityPopupData)(this)).ThemeIndex < ((ActivityPopupData)(this)).TotalInTheme) ? 1 : 0) == 0;
		}

		public bool IsFirstInTheme()
		{
			return ((((ActivityPopupData)(this)).ThemeIndex > ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0) == 0;
		}
	}
}
