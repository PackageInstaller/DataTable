using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace AVG3D.Common;

[Serializable]
public class AVG3DScenarioData
{
	[CompilerGenerated]
	private sealed class PJNHMGEKHMJ
	{
		public string pageId;

		public PJNHMGEKHMJ()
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

		internal bool FNLNNFOEFKA(AVG3DPageData page)
		{
			return page.id == pageId;
		}
	}

	public string id;

	public bool enableStartBlackScreen = true;

	public bool enableEndBlackScreen = true;

	public float blackScreenFadeDuration = 0.5f;

	public bool hideCommander = true;

	public bool hideOtherCharacters;

	public bool disableLobbyBGM = true;

	public bool enableRaycastHideFurniture;

	public bool enableCharacterRootMotion;

	public bool disableLight;

	public List<AVG3DPageData> pages = new List<AVG3DPageData>();

	public AVG3DPageData DGBPBNDJKID(string DDDBJCFCICI)
	{
		PJNHMGEKHMJ CS_0024_003C_003E8__locals2 = new PJNHMGEKHMJ();
		CS_0024_003C_003E8__locals2.pageId = DDDBJCFCICI;
		return pages.Find((AVG3DPageData page) => page.id == CS_0024_003C_003E8__locals2.pageId);
	}

	public void BBODBGHAFBE(AVG3DPageData JPOCADNPBHI)
	{
		pages.Add(JPOCADNPBHI);
	}

	public AVG3DPageData OOCMGHNNHDA()
	{
		if (pages == null || pages.Count == 0)
		{
			DIOLHIBEPLC.CMHFCBLMKEL("pages is null or empty");
		}
		return pages.get_Item(0);
	}
}
