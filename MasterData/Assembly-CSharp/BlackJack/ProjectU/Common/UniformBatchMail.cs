using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class UniformBatchMail
{
	[CompilerGenerated]
	private LinkedList<string> _0024qJA;

	[CompilerGenerated]
	private Mail _0024QJA;

	public LinkedList<string> UserIds
	{
		[CompilerGenerated]
		get
		{
			return _0024qJA;
		}
		[CompilerGenerated]
		set
		{
			_0024qJA = value;
		}
	}

	public Mail UniformMail
	{
		[CompilerGenerated]
		get
		{
			return _0024QJA;
		}
		[CompilerGenerated]
		set
		{
			_0024QJA = value;
		}
	}

	public UniformBatchMail()
	{
		UserIds = new LinkedList<string>();
	}
}
