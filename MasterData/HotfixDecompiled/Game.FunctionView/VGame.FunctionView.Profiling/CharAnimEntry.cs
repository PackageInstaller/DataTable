namespace VGame.FunctionView.Profiling
{
	[Serializable]
	public class CharAnimEntry
	{
		[Tooltip("角色资源路径或名称（用于 ResLoader 加载角色 Prefab）")]
		public string CharacterPath;

		[Tooltip("角色显示名（可选，仅用于 UI 展示，为空则取 CharacterPath 的文件名）")]
		public string CharacterName;

		[Tooltip("该角色要播放的动画 Clip")]
		public AnimationClip Clip;

		[Tooltip("下拉框显示的 UI 名，为空则自动使用 角色名/动画名")]
		public string UIName;

		public string GetDisplayName()
		{
			int num = 0;
			string text2 = default;
			object obj2 = default;
			object obj = default;
			while (true)
			{
				string text3;
				string text4;
				switch (num)
				{
				default:
					num = (string.IsNullOrEmpty(UIName) ? 1 : 7);
					break;
				case 1:
					if (string.IsNullOrEmpty(CharacterName))
					{
						num = 2;
						break;
					}
					text3 = CharacterName;
					goto IL_00ea;
				case 3:
					text2 = (string)obj2;
					if (!(UnityEngine.Object)(Clip) != (UnityEngine.Object)(null))
					{
						text4 = "None";
						goto IL_00f6;
					}
					num = 6;
					break;
				case 7:
					return UIName;
				case 2:
					if (!string.IsNullOrEmpty(CharacterPath))
					{
						num = 5;
						break;
					}
					text3 = "Unknown";
					goto IL_00ea;
				case 6:
					text4 = ((UnityEngine.Object)(Clip)).name;
					goto IL_00f6;
				case 5:
					text3 = System.IO.Path.GetFileNameWithoutExtension(CharacterPath);
					goto IL_00ea;
				case 4:
					{
						string text = (string)obj;
						return ZString.Format((string)("{0}/{1}"), (string)(text2), (string)(text));
					}
					IL_00ea:
					obj2 = text3;
					num = 3;
					break;
					IL_00f6:
					obj = text4;
					num = 4;
					break;
				}
			}
		}
	}
}
