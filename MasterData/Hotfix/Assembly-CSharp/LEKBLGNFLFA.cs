using System.Collections.Generic;

public sealed class LEKBLGNFLFA
{
	private readonly Dictionary<uint, float> GBGENGEKDOB = new Dictionary<uint, float>();

	public void FLKHFKCODLD(uint BELEJMIPJMO)
	{
		GBGENGEKDOB.Remove(BELEJMIPJMO);
	}

	public bool LDKMADAJEOM(uint BELEJMIPJMO, float NPCCFMGCDCI, float LDFDKFBCNIF)
	{
		if (!GBGENGEKDOB.TryGetValue(BELEJMIPJMO, out var value))
		{
			GBGENGEKDOB.set_Item(BELEJMIPJMO, NPCCFMGCDCI + LDFDKFBCNIF);
			return true;
		}
		return NPCCFMGCDCI < value;
	}

	public void NIJCKENBIHJ()
	{
		GBGENGEKDOB.Clear();
	}
}
