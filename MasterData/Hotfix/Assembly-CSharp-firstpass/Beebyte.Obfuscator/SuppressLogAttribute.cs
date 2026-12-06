using System;

namespace Beebyte.Obfuscator;

[AttributeUsage(AttributeTargets.Method)]
public class SuppressLogAttribute : Attribute
{
	private readonly MessageCode NMIFGPPCGMM;

	private SuppressLogAttribute()
	{
	}

	public SuppressLogAttribute(MessageCode BAFMFOJJDJA)
	{
		NMIFGPPCGMM = BAFMFOJJDJA;
	}
}
