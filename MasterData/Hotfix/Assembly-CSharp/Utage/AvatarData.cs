using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[CreateAssetMenu(menuName = "Utage/AvatarData")]
public class AvatarData : ScriptableObject
{
	[Serializable]
	public class Category
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass16_0
		{
			public HashSet<string> set;

			public _003C_003Ec__DisplayClass16_0()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			internal void _003CGetAllPatternNames_003Eb__0(Sprite x)
			{
				set.Add(ToPatternName(x));
			}
		}

		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass17_0
		{
			public string pattern;

			public _003C_003Ec__DisplayClass17_0()
			{
				//IL_0003: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}

			internal bool _003CGetSprite_003Eb__0(Sprite x)
			{
				return ToPatternName(x) == pattern;
			}

			internal bool _003CGetSprite_003Eb__1(Sprite x)
			{
				if (x != null)
				{
					return x.name == pattern;
				}
				return false;
			}

			internal bool _003CGetSprite_003Eb__2(Sprite x)
			{
				if (x != null)
				{
					return x.name == ToPatternName(pattern);
				}
				return false;
			}
		}

		[SerializeField]
		private string name;

		[SerializeField]
		private int sortOrder;

		[SerializeField]
		private string tag;

		[SerializeField]
		private List<Sprite> sprites = new List<Sprite>();

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public int SortOrder
		{
			get
			{
				return sortOrder;
			}
			set
			{
				sortOrder = value;
			}
		}

		public string Tag
		{
			get
			{
				return tag;
			}
			set
			{
				tag = value;
			}
		}

		public List<Sprite> Sprites
		{
			get
			{
				return sprites;
			}
			set
			{
				sprites = value;
			}
		}

		public HashSet<string> GetAllPatternNames()
		{
			_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass16_0();
			CS_0024_003C_003E8__locals3.set = new HashSet<string>();
			Sprites.ForEach((Sprite x) =>
			{
				CS_0024_003C_003E8__locals3.set.Add(ToPatternName(x));
			});
			return CS_0024_003C_003E8__locals3.set;
		}

		public Sprite GetSprite(string pattern)
		{
			_003C_003Ec__DisplayClass17_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass17_0();
			CS_0024_003C_003E8__locals4.pattern = pattern;
			Sprite sprite = Sprites.Find((Sprite x) => ToPatternName(x) == CS_0024_003C_003E8__locals4.pattern);
			if (sprite == null)
			{
				sprite = Sprites.Find((Sprite x) => x != null && x.name == CS_0024_003C_003E8__locals4.pattern);
			}
			if (sprite == null)
			{
				sprite = Sprites.Find((Sprite x) => x != null && x.name == ToPatternName(CS_0024_003C_003E8__locals4.pattern));
			}
			return sprite;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public string optionPattern;

		public _003C_003Ec__DisplayClass11_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CMakeSortedSprites_003Eb__0(Sprite x)
		{
			return ToPatternName(x) == optionPattern;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public string optionPattern;

		public _003C_003Ec__DisplayClass13_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool _003CCheckPatternError_003Eb__0(Sprite x)
		{
			return ToPatternName(x) == optionPattern;
		}
	}

	[NotEditable]
	public List<Category> categories = new List<Category>();

	[SerializeField]
	private string optionTag = "accessory";

	[NotEditable]
	[SerializeField]
	private Vector2 size;

	public string OptionTag => optionTag;

	public Vector2 Size
	{
		get
		{
			return size;
		}
		internal set
		{
			size = value;
		}
	}

	public static string ToPatternName(Sprite sprite)
	{
		if (sprite == null)
		{
			return "";
		}
		return ToPatternName(sprite.name);
	}

	public static string ToPatternName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return "";
		}
		return name.Split('_')[0];
	}

	public List<Sprite> MakeSortedSprites(AvatarPattern pattern)
	{
		List<Sprite> list = new List<Sprite>();
		foreach (Category category in categories)
		{
			if (category.Tag != optionTag)
			{
				foreach (AvatarPattern.PartternData data in pattern.DataList)
				{
					if (!(category.Tag != data.tag))
					{
						list.Add(category.GetSprite(data.patternName));
					}
				}
				continue;
			}
			using List<string>.Enumerator enumerator3 = pattern.OptionPatternNameList.GetEnumerator();
			while (enumerator3.MoveNext())
			{
				_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass11_0();
				CS_0024_003C_003E8__locals2.optionPattern = enumerator3.Current;
				list.AddRange(category.Sprites.FindAll((Sprite x) => ToPatternName(x) == CS_0024_003C_003E8__locals2.optionPattern));
			}
		}
		return list;
	}

	public void CheckPatternError(AvatarPattern pattern)
	{
		foreach (AvatarPattern.PartternData data in pattern.DataList)
		{
			if (CheckPatternError(pattern, data))
			{
				Debug.LogErrorFormat("Tag:{0} Pattern:{1} is not found in AvatorData {2}", data.tag, data.patternName, name);
			}
		}
	}

	private bool CheckPatternError(AvatarPattern pattern, AvatarPattern.PartternData patternData)
	{
		if (string.IsNullOrEmpty(patternData.patternName))
		{
			return false;
		}
		if (patternData.patternName == "None")
		{
			return false;
		}
		foreach (Category category in categories)
		{
			if (category.Tag != optionTag)
			{
				if (!(category.Tag != patternData.tag) && category.GetSprite(patternData.patternName) != null)
				{
					return false;
				}
				continue;
			}
			using List<string>.Enumerator enumerator2 = pattern.OptionPatternNameList.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				_003C_003Ec__DisplayClass13_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass13_0();
				CS_0024_003C_003E8__locals2.optionPattern = enumerator2.Current;
				if (category.Sprites.Exists((Sprite x) => ToPatternName(x) == CS_0024_003C_003E8__locals2.optionPattern))
				{
					return false;
				}
			}
		}
		return true;
	}

	public List<string> GetAllOptionPatterns()
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (Category category in categories)
		{
			if (!(category.Tag != OptionTag))
			{
				hashSet.UnionWith(category.GetAllPatternNames());
			}
		}
		return new List<string>(hashSet);
	}
}
