using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class PeakArenaSideDetailInfo
{
	[CompilerGenerated]
	private string _0024lmA;

	[CompilerGenerated]
	private string _0024LmA;

	[CompilerGenerated]
	private long _0024mmA;

	[CompilerGenerated]
	private int _0024MmA;

	[CompilerGenerated]
	private int _0024nmA;

	public List<PeakArenaSideCharInfo> CharInfos = new List<PeakArenaSideCharInfo>();

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024lmA;
		}
		[CompilerGenerated]
		set
		{
			_0024lmA = value;
		}
	}

	public string UserName
	{
		[CompilerGenerated]
		get
		{
			return _0024LmA;
		}
		[CompilerGenerated]
		set
		{
			_0024LmA = value;
		}
	}

	public long HeadIcon
	{
		[CompilerGenerated]
		get
		{
			return _0024mmA;
		}
		[CompilerGenerated]
		set
		{
			_0024mmA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024MmA;
		}
		[CompilerGenerated]
		set
		{
			_0024MmA = value;
		}
	}

	public int Nameplate
	{
		[CompilerGenerated]
		get
		{
			return _0024nmA;
		}
		[CompilerGenerated]
		set
		{
			_0024nmA = value;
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
