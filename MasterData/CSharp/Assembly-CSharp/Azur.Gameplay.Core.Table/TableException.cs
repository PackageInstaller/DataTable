using System;

namespace Azur.Gameplay.Core.Table;

public class TableException : Exception
{
	public ETableExceptionReason reason;

	public TableException(ETableExceptionReason reason, string msg)
		: base(msg)
	{
		this.reason = reason;
	}
}
