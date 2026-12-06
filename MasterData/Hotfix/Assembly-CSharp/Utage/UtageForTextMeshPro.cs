using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/TextMeshPro/UtageForTextMeshPro")]
public class UtageForTextMeshPro : MonoBehaviour
{
	private void Awake()
	{
		TextData.CreateCustomTextParser = CreateCustomTextParser;
		TextData.MakeCustomLogText = MakeCustomLogText;
	}

	private void OnDestroy()
	{
		TextData.CreateCustomTextParser = null;
		TextData.MakeCustomLogText = null;
	}

	private TextParser CreateCustomTextParser(string text)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private string MakeCustomLogText(string text)
	{
		return new TextMeshProTextParser(text, isParseParamOnly: true).NoneMetaString;
	}

	public UtageForTextMeshPro()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
