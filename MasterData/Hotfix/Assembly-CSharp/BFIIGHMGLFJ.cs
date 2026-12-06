using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

[DefaultMember("Item")]
public class BFIIGHMGLFJ : List<KeyValuePair<AnimationClip, AnimationClip>>
{
	[CompilerGenerated]
	private sealed class CPICNKIJFNC
	{
		public string name;

		public CPICNKIJFNC()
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

		internal bool KOIIKFOIHEE(KeyValuePair<AnimationClip, AnimationClip> x)
		{
			return x.Key.name.Equals(name);
		}
	}

	[CompilerGenerated]
	private sealed class HCIPNDDCCJA
	{
		public string name;

		public HCIPNDDCCJA()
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

		internal bool NPLFCJMJMPM(KeyValuePair<AnimationClip, AnimationClip> x)
		{
			return x.Key.name.Equals(name);
		}
	}

	[CompilerGenerated]
	private sealed class NAIFKLAEJKB
	{
		public string name;

		internal bool GOMNDEGAEFM(KeyValuePair<AnimationClip, AnimationClip> x)
		{
			return x.Key.name.Equals(name);
		}

		public NAIFKLAEJKB()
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
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public AnimationClip JOKJKBCBJAG(string LOFOELMBDBM)
	{
		CPICNKIJFNC CS_0024_003C_003E8__locals2 = new CPICNKIJFNC();
		CS_0024_003C_003E8__locals2.name = LOFOELMBDBM;
		return Find((KeyValuePair<AnimationClip, AnimationClip> x) => x.Key.name.Equals(CS_0024_003C_003E8__locals2.name)).Value;
	}

	public void HPBNKJPDKIC(string LOFOELMBDBM, AnimationClip IMBDBDFDNLH)
	{
		HCIPNDDCCJA CS_0024_003C_003E8__locals2 = new HCIPNDDCCJA();
		CS_0024_003C_003E8__locals2.name = LOFOELMBDBM;
		int num = FindIndex((KeyValuePair<AnimationClip, AnimationClip> x) => x.Key.name.Equals(CS_0024_003C_003E8__locals2.name));
		if (num != -1)
		{
			base.set_Item(num, new KeyValuePair<AnimationClip, AnimationClip>(base.get_Item(num).Key, value));
		}
	}

	public AnimationClip GGMBBFPLMHH(string LOFOELMBDBM)
	{
		NAIFKLAEJKB CS_0024_003C_003E8__locals2 = new NAIFKLAEJKB();
		CS_0024_003C_003E8__locals2.name = LOFOELMBDBM;
		AnimationClip result = null;
		int num = FindIndex((KeyValuePair<AnimationClip, AnimationClip> x) => x.Key.name.Equals(CS_0024_003C_003E8__locals2.name));
		if (num != -1)
		{
			result = base.get_Item(num).Value;
			AnimationClip key = base.get_Item(num).Key;
			base.set_Item(num, new KeyValuePair<AnimationClip, AnimationClip>(key, key));
		}
		return result;
	}
}
