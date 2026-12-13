using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildRedPointInfo
{
	[CompilerGenerated]
	private GuildDataSectionId _0024BjA;

	[CompilerGenerated]
	private GuildRedPointType _0024cjA;

	public GuildDataSectionId DataSectionId
	{
		[CompilerGenerated]
		get
		{
			return _0024BjA;
		}
		[CompilerGenerated]
		set
		{
			_0024BjA = value;
		}
	}

	public GuildRedPointType RedPointType
	{
		[CompilerGenerated]
		get
		{
			return _0024cjA;
		}
		[CompilerGenerated]
		set
		{
			_0024cjA = value;
		}
	}
}
