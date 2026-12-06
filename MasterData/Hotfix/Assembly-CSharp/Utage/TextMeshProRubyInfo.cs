namespace Utage;

internal class TextMeshProRubyInfo
{
	internal string Ruby { get; set; }

	internal int BeginIndex { get; private set; }

	internal int EndIndex { get; private set; }

	internal bool IsEmphasis { get; private set; }

	internal float RemakeCspace { get; set; }

	internal TextMeshProRubyInfo(string ruby, int index, bool isEmphasis)
	{
		Ruby = ruby;
		BeginIndex = index;
		IsEmphasis = isEmphasis;
	}

	internal TextMeshProRubyInfo(string ruby, int index, int endIndex)
	{
		Ruby = ruby;
		BeginIndex = index;
		EndIndex = endIndex;
	}

	internal void SetEndIndex(int index)
	{
		EndIndex = index;
	}
}
