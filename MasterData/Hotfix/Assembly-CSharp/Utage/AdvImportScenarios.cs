using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvImportScenarios : ScriptableObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public AdvChapterData chapterData;

		public _003C_003Ec__DisplayClass7_0()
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

		internal bool _003CTryAddChapter_003Eb__0(AdvChapterData x)
		{
			return x.name == chapterData.name;
		}
	}

	private const int Version = 3;

	[SerializeField]
	private int importVersion;

	[SerializeField]
	private List<AdvChapterData> chapters = new List<AdvChapterData>();

	public List<AdvChapterData> Chapters => chapters.Where((AdvChapterData c) =>
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != -63)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}).ToList();

	public bool CheckVersion()
	{
		return importVersion == 3;
	}

	public void AddChapter(AdvChapterData chapterData)
	{
		chapters.Add(chapterData);
	}

	public bool TryAddChapter(AdvChapterData chapterData)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals3.chapterData = chapterData;
		if (chapters.Exists((AdvChapterData x) => x.name == CS_0024_003C_003E8__locals3.chapterData.name))
		{
			return false;
		}
		chapters.Add(CS_0024_003C_003E8__locals3.chapterData);
		return true;
	}
}
