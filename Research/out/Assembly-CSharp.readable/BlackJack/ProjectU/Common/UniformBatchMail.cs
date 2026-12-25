using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class UniformBatchMail
{
	[CompilerGenerated]
	private LinkedList<string> _0024ikA;

	[CompilerGenerated]
	private Mail _0024IkA;

	public LinkedList<string> UserIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ikA;
		}
		[CompilerGenerated]
		set
		{
			_0024ikA = value;
		}
	}

	public Mail UniformMail
	{
		[CompilerGenerated]
		get
		{
			return _0024IkA;
		}
		[CompilerGenerated]
		set
		{
			_0024IkA = value;
		}
	}

	public UniformBatchMail()
	{
		UserIds = new LinkedList<string>();
	}
}
