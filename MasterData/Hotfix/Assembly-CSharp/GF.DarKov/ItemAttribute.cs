using System;

namespace GF.DarKov;

[Serializable]
public class ItemAttribute
{
	public uint attributeId { get; private set; }

	public float value { get; private set; }

	public ItemAttribute(uint KJIHJJBIAOP, float AANCOLACKNB)
	{
		attributeId = KJIHJJBIAOP;
		value = AANCOLACKNB;
	}

	public void LIBMGKDBOIK(float OHIONKIABCO)
	{
		value = OHIONKIABCO;
	}

	public override string ToString()
	{
		return $"[ItemAttribute] ID:{attributeId}, Value:{value}";
	}
}
