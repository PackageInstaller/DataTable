using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class PeakArenaSideDetailInfo
{
	[CompilerGenerated]
	private string _0024VMA;

	[CompilerGenerated]
	private string _0024wMA;

	[CompilerGenerated]
	private long _0024WMA;

	[CompilerGenerated]
	private int _0024xMA;

	[CompilerGenerated]
	private int _0024XMA;

	public List<PeakArenaSideCharInfo> CharInfos = new List<PeakArenaSideCharInfo>();

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024VMA;
		}
		[CompilerGenerated]
		set
		{
			_0024VMA = value;
		}
	}

	public string UserName
	{
		[CompilerGenerated]
		get
		{
			return _0024wMA;
		}
		[CompilerGenerated]
		set
		{
			_0024wMA = value;
		}
	}

	public long HeadIcon
	{
		[CompilerGenerated]
		get
		{
			return _0024WMA;
		}
		[CompilerGenerated]
		set
		{
			_0024WMA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024xMA;
		}
		[CompilerGenerated]
		set
		{
			_0024xMA = value;
		}
	}

	public int Nameplate
	{
		[CompilerGenerated]
		get
		{
			return _0024XMA;
		}
		[CompilerGenerated]
		set
		{
			_0024XMA = value;
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("SideDetail: UserId={0}, UserName={1}, HeadIcon={2}, Level={3}, Nameplate={4}, CharCount={5}", UserId, UserName, HeadIcon, Level, Nameplate, (CharInfos != null) ? CharInfos.Count : 0);
		if (CharInfos != null)
		{
			foreach (PeakArenaSideCharInfo charInfo in CharInfos)
			{
				stringBuilder.AppendLine();
				stringBuilder.Append("  ");
				stringBuilder.Append(charInfo.ToString());
			}
		}
		return stringBuilder.ToString();
	}
}
