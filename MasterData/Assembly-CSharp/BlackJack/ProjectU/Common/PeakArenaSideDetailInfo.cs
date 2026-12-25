using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace BlackJack.ProjectU.Common;

public class PeakArenaSideDetailInfo
{
	[CompilerGenerated]
	private string _0024OnA;

	[CompilerGenerated]
	private string _0024pnA;

	[CompilerGenerated]
	private long _0024PnA;

	[CompilerGenerated]
	private int _0024qnA;

	[CompilerGenerated]
	private int _0024QnA;

	public List<PeakArenaSideCharInfo> CharInfos = new List<PeakArenaSideCharInfo>();

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024OnA;
		}
		[CompilerGenerated]
		set
		{
			_0024OnA = value;
		}
	}

	public string UserName
	{
		[CompilerGenerated]
		get
		{
			return _0024pnA;
		}
		[CompilerGenerated]
		set
		{
			_0024pnA = value;
		}
	}

	public long HeadIcon
	{
		[CompilerGenerated]
		get
		{
			return _0024PnA;
		}
		[CompilerGenerated]
		set
		{
			_0024PnA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024qnA;
		}
		[CompilerGenerated]
		set
		{
			_0024qnA = value;
		}
	}

	public int Nameplate
	{
		[CompilerGenerated]
		get
		{
			return _0024QnA;
		}
		[CompilerGenerated]
		set
		{
			_0024QnA = value;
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
