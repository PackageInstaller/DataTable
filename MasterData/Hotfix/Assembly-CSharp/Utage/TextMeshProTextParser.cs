using System.Collections.Generic;

namespace Utage;

public class TextMeshProTextParser : TextParser
{
	private static readonly List<string> defaultTagTbl = new List<string>
	{
		"align", "/align", "alpha", "color", "/color", "b", "/b", "i", "/i", "cspace",
		"/cspace", "font", "/font", "indent", "/indent", "line-height", "/line-height", "line-indent", "/line-indent", "link",
		"/link", "lowercase", "/lowercase", "uppercase", "/uppercase", "smallcaps", "/smallcaps", "margin", "/margin", "margin-left",
		"/margin-left", "margin-right", "/margin-right", "mark", "/mark", "mspace", "/mspace", "nobr", "/nobr", "page",
		"/page", "pos", "size", "/size", "space", "s", "/s", "u", "/u", "style",
		"/style", "sub", "/sub", "sup", "/sup", "voffset", "/voffset", "width", "/width", "gradient",
		"/gradient"
	};

	private bool Noparase { get; set; }

	public TextMeshProTextParser(string text, bool isParseParamOnly = false)
		: base(text, isParseParamOnly)
	{
	}

	protected override bool ParseNovelTag(string name, string arg)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		if (Noparase)
		{
			if (name == "/noparse")
			{
				Noparase = false;
				return true;
			}
			return false;
		}
		if (defaultTagTbl.Contains(name))
		{
			return true;
		}
		if (name.get_Chars(0) == '#')
		{
			return true;
		}
		switch (name)
		{
		case "noparse":
			Noparase = true;
			return true;
		case "sprite":
		case "sprite name":
		case "sprite index":
			TryAddEmoji(arg);
			return true;
		case "dash":
			AddDash(arg);
			AddDash(arg);
			return true;
		default:
			return base.ParseNovelTag(name, arg);
		}
	}

	protected override TagData MakeTag(string fullString, string name, string arg)
	{
		switch (name)
		{
		case "color":
		{
			string text = ToTextMeshProColorString(arg);
			return new TagData("<color=" + text + ">", name, text);
		}
		case "group":
			return new TagData("<nobr>", "nobr", arg);
		case "/group":
			return new TagData("</nobr>", "nobr", arg);
		case "strike":
			return new TagData("<s>", "s", arg);
		case "/strike":
			return new TagData("</s>", "/s", arg);
		case "emoji":
			return new TagData("<sprite name=\"" + arg + "\">", "sprite", arg);
		case "dash":
		{
			int num = int.Parse(arg);
			return new TagData("<nobr><space=0.25em><s> <space=" + (num - 1) + "em> </s><space=-0.25em></nobr>", name, arg);
		}
		case "ruby":
		case "/ruby":
		case "em":
		case "/em":
		case "tips":
		case "/tips":
		case "sound":
		case "/sound":
		case "speed":
		case "/speed":
		case "interval":
		case "param":
		case "format":
			return new TagData(fullString, name, arg, ignoreTagString: true);
		default:
			return new TagData(fullString, name, arg);
		}
	}

	private unsafe string ToTextMeshProColorString(string color)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and F8
		//IL_003e->IL0072: Incompatible stack heights: 0 vs 4
		//IL_003f->IL003f: Incompatible stack heights: 1 vs 0
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if (/*Error near IL_0021: Stack underflow*/ >= /*Error near IL_0021: Stack underflow*/)
		{
			if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0023: Stack underflow*/)
			{
				/*Error near IL_0023: ldloca 139 (out-of-bounds)*/;
				/*Error near IL_0054: ldloca 121 (out-of-bounds)*/;
				/*Error near IL_0056: Unknown opcode: 0xCD*/;
			}
			/*Error near IL_0055: Not a type handle*/;
		}
		if (/*Error near IL_002f: Stack underflow*/ == /*Error near IL_0028: ldarg 74 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0034: Stack underflow*/ > checked(/*Error near IL_0032: Stack underflow*/ + /*Error near IL_002f: ldarg 6 (out-of-bounds)*/))
		{
			if (!((double)/*Error near IL_0037: Stack underflow*/ >= *(double*)(nint)/*Error near IL_0035: Stack underflow*/))
			{
				if ((int)/*Error near IL_003c: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003e: Stack underflow*/ < /*Error near IL_003e: Stack underflow*/)
				{
					_ = 1;
					goto IL_003f;
				}
			}
			else
			{
				/*Error near IL_006c: ldloc 27 (out-of-bounds)*/;
				checked
				{
					_ = (nint)/*Error near IL_006e: ldarg 3 (out-of-bounds)*/;
					/*Error near IL_0070: ldarg 2 (out-of-bounds)*/;
					/*Error near IL_0071: ldloc 3 (out-of-bounds)*/;
				}
			}
			/*Error near IL_0072: Unknown opcode: 0xCC*/;
		}
		goto IL_003f;
		IL_003f:
		/*Error near IL_003f: Invalid field token*/;
	}
}
