using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class UniformBatchMail
{
	[CompilerGenerated]
	private LinkedList<string> _0024nJA;

	[CompilerGenerated]
	private Mail _0024NJA;

	public LinkedList<string> UserIds
	{
		[CompilerGenerated]
		get
		{
			return _0024nJA;
		}
		[CompilerGenerated]
		set
		{
			_0024nJA = value;
		}
	}

	public Mail UniformMail
	{
		[CompilerGenerated]
		get
		{
			return _0024NJA;
		}
		[CompilerGenerated]
		set
		{
			_0024NJA = value;
		}
	}

	public UniformBatchMail()
	{
		UserIds = new LinkedList<string>();
	}
}
