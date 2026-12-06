using System.Collections.Generic;

public sealed class FDMLJBGFLJA : LPIDFFJBKED
{
	private readonly Dictionary<uint, DEADNLFFIOM> LPJFPKFOFGN = new Dictionary<uint, DEADNLFFIOM>();

	private readonly Dictionary<uint, uint> HOBLKCACIJB = new Dictionary<uint, uint>();

	public void NIJCKENBIHJ()
	{
		LPJFPKFOFGN.Clear();
		HOBLKCACIJB.Clear();
	}

	public List<DEADNLFFIOM> BLHMOCIPJFB(PFOODOBIPBM BOPKJLOJELG)
	{
		List<DEADNLFFIOM> list = new List<DEADNLFFIOM>();
		foreach (KeyValuePair<uint, DEADNLFFIOM> item in LPJFPKFOFGN)
		{
			if (item.Value.FEEBKCEFLHH == BOPKJLOJELG)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public void EMIPHNEDBMN(DEADNLFFIOM HLABJKKJEDK)
	{
		if (HLABJKKJEDK.DECAHODEMEC != 0)
		{
			if (LPJFPKFOFGN.TryGetValue(HLABJKKJEDK.DECAHODEMEC, out var value) && value.EJNJEKKMDMC != 0 && value.EJNJEKKMDMC != HLABJKKJEDK.EJNJEKKMDMC)
			{
				GOJDPNANAGH(value.EJNJEKKMDMC, HLABJKKJEDK.DECAHODEMEC);
			}
			LPJFPKFOFGN.set_Item(HLABJKKJEDK.DECAHODEMEC, HLABJKKJEDK);
			if (HLABJKKJEDK.EJNJEKKMDMC != 0)
			{
				HOBLKCACIJB.set_Item(HLABJKKJEDK.EJNJEKKMDMC, HLABJKKJEDK.DECAHODEMEC);
			}
		}
	}

	public bool PDLJNHAHOLC(uint FJLPDJOIEAI, out DEADNLFFIOM HLABJKKJEDK)
	{
		HLABJKKJEDK = default;
		if (FJLPDJOIEAI == 0)
		{
			return false;
		}
		if (!HOBLKCACIJB.TryGetValue(FJLPDJOIEAI, out var value))
		{
			return false;
		}
		if (LPJFPKFOFGN.TryGetValue(value, out HLABJKKJEDK))
		{
			return true;
		}
		HOBLKCACIJB.Remove(FJLPDJOIEAI);
		return false;
	}

	public bool IFJABGMAMOB(uint BELEJMIPJMO)
	{
		return LPJFPKFOFGN.ContainsKey(BELEJMIPJMO);
	}

	public bool BPHECINOEEH(uint BELEJMIPJMO)
	{
		if (LPJFPKFOFGN.TryGetValue(BELEJMIPJMO, out var value) && value.EJNJEKKMDMC != 0)
		{
			GOJDPNANAGH(value.EJNJEKKMDMC, BELEJMIPJMO);
		}
		return LPJFPKFOFGN.Remove(BELEJMIPJMO);
	}

	public bool AMAABGFEOPB(uint BELEJMIPJMO, out DEADNLFFIOM HLABJKKJEDK)
	{
		return LPJFPKFOFGN.TryGetValue(BELEJMIPJMO, out HLABJKKJEDK);
	}

	public void MFOGPANNPIO(PFOODOBIPBM BOPKJLOJELG, List<DEADNLFFIOM> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			return;
		}
		JNPKKNPHAOK.Clear();
		foreach (KeyValuePair<uint, DEADNLFFIOM> item in LPJFPKFOFGN)
		{
			if (item.Value.FEEBKCEFLHH == BOPKJLOJELG)
			{
				JNPKKNPHAOK.Add(item.Value);
			}
		}
	}

	private void GOJDPNANAGH(uint FJLPDJOIEAI, uint BELEJMIPJMO)
	{
		if (FJLPDJOIEAI != 0 && HOBLKCACIJB.TryGetValue(FJLPDJOIEAI, out var value) && value == BELEJMIPJMO)
		{
			HOBLKCACIJB.Remove(FJLPDJOIEAI);
		}
	}
}
