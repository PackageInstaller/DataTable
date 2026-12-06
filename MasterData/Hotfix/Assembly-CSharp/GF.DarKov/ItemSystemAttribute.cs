using System;

namespace GF.DarKov;

[Serializable]
public class ItemSystemAttribute
{
	public uint attributeId { get; private set; }

	public int value { get; private set; }

	public string name { get; private set; }

	public string displayValue { get; private set; }

	public ItemSystemAttribute(uint KJIHJJBIAOP, int AANCOLACKNB, string MNCLPFDDMCC, string OJGMNIBJHHN)
	{
		attributeId = KJIHJJBIAOP;
		value = AANCOLACKNB;
		name = MNCLPFDDMCC ?? string.Empty;
		displayValue = OJGMNIBJHHN ?? string.Empty;
	}
}
