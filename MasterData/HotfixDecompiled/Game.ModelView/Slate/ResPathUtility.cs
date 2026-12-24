namespace Slate
{
	public static class ResPathUtility
	{
		public static int ParseCutsceneID(string cutsceneName)
		{
			int num = 2;
			string text = default;
			Match match = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					text = "^(?<prefix>\\w+)_(?<cutsceneID>\\d+).*";
					match = Regex.Match((string)(cutsceneName), (string)(text));
					num = ((!((Group)(match)).Success) ? 0 : 3);
					continue;
				case 0:
					UnityEngine.Debug.LogError(("format of file name is invalid, path=" + cutsceneName + ", expect format=" + text));
					return -1;
				case 3:
					((Capture)(((GroupCollection)(((Match)(match)).Groups))[(string)("prefix")])).Value;
					return int.Parse(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(string)("cutsceneID")])).Value);
				}
				if (cutsceneName.Contains("Cutscene"))
				{
					num = 1;
					continue;
				}
				return -1;
			}
		}

		public static int ParseCutsceneAnimNum(int cutsceneID)
		{
			return 2;
		}

		public static bool TryGetResPath(int cutsceneID, string resName, out List<string> resPaths)
		{
			int num = 5;
			string text = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					resPaths.Add(text);
					goto IL_0048;
				case 9:
					num3 = ResPathUtility.ParseCutsceneAnimNum((cutsceneID));
					num = ((num3 > 0) ? 0 : 7);
					break;
				default:
					resPaths = new List<string>();
					num = ((cutsceneID < 0) ? 4 : 9);
					break;
				case 8:
					num = ((num2 <= num3) ? 3 : 6);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 3:
				{
					object[] array = new object[6];
					array[0] = cutsceneID;
					array[1] = cutsceneID;
					array[2] = num2;
					array[3] = cutsceneID;
					array[4] = num2;
					array[5] = resName;
					text = string.Format("Assets/ArtRes/Cutscenes/Cutscene{0}/Cutscene{1}_Cam0{2}/Cutscene{3}_Cam0{4}_{5}.anim", array);
					_ = Application.dataPath + "/../" + text;
					if ((1) != 0)
					{
						num = 1;
						break;
					}
					goto IL_0048;
				}
				case 2:
					num2 += 1;
					goto IL_00d6;
				case 0:
					num2 = 1;
					goto IL_00d6;
				case 6:
					{
						return (byte)(1) != 0;
					}
					IL_00d6:
					num = 8;
					break;
					IL_0048:
					num = 2;
					break;
				}
			}
		}
	}
}
