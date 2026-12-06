using System.Collections.Generic;

public class NAFLBLKGMGJ : FMABEJIKOKB
{
	private BDMBBEEBBJP DNCPDCJEAIG;

	private PNFOOCPAJIJ NEEBPPIPBBP;

	public void OLDDPPFABDO(Dictionary<uint, uint> EFKLPICPEEE)
	{
		foreach (KeyValuePair<uint, uint> item in EFKLPICPEEE)
		{
			NEEBPPIPBBP.HPBNKJPDKIC((int)item.Key, (int)item.Value);
		}
	}

	public NAFLBLKGMGJ(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
		DNCPDCJEAIG = AGFOOEIJDHF;
		NEEBPPIPBBP = DNCPDCJEAIG.ENJLGCDCFFB<PNFOOCPAJIJ>();
	}

	public override void Init()
	{
		switch (DNCPDCJEAIG.JOHAFKBDFPB.GDMIFPMBKHP)
		{
		}
	}

	public override void Destroy()
	{
	}
}
