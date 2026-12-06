using System.Collections.Generic;

public class HEEEMAGJPGK : FMABEJIKOKB, GEPNBLDKMLJ
{
	public interface FGABDAMMEHB
	{
		void BNMIMODLHDJ();

		void FJCKNDEFDKB();

		void GCOIBHGFMOC();
	}

	public enum IOKCAFBBMDC
	{
		None,
		TriggerEffect,
		SoundFieldFightBackEffect,
		SoundFieldPreview,
		SoundFieldUI,
		FollowEffect,
		StareEffect
	}

	private SortedList<int, FGABDAMMEHB> HKJLOFHMLCF = new SortedList<int, FGABDAMMEHB>();

	private void PNHAJBLOGPG()
	{
		foreach (FGABDAMMEHB value in HKJLOFHMLCF.Values)
		{
			value.BNMIMODLHDJ();
		}
	}

	public void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
	}

	public void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCF*/;
	}

	private void JLCFFGNJHID()
	{
		PNHAJBLOGPG();
		if (HKJLOFHMLCF.Count > 0)
		{
			HKJLOFHMLCF.Values.get_Item(0).FJCKNDEFDKB();
		}
	}

	public void GGNKCFLDMHI(IOKCAFBBMDC OFEAMDIDEMG)
	{
		if (HKJLOFHMLCF.TryGetValue((int)OFEAMDIDEMG, out var value))
		{
			value.BNMIMODLHDJ();
			value.GCOIBHGFMOC();
			HKJLOFHMLCF.Remove((int)OFEAMDIDEMG);
		}
		JLCFFGNJHID();
	}

	public override void Destroy()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCF*/;
	}

	public void KDJOHIHABEJ()
	{
		HKJLOFHMLCF.Clear();
	}

	public HEEEMAGJPGK(BDMBBEEBBJP IGHOKCLHMJE)
		: base(IGHOKCLHMJE)
	{
	}

	public override void Init()
	{
	}

	public void CGAJFFNDHCA(FGABDAMMEHB FEEFMPNHIOM, IOKCAFBBMDC OFEAMDIDEMG)
	{
		if (!HKJLOFHMLCF.ContainsKey((int)OFEAMDIDEMG))
		{
			HKJLOFHMLCF.Add((int)OFEAMDIDEMG, FEEFMPNHIOM);
		}
		else
		{
			HKJLOFHMLCF.set_Item((int)OFEAMDIDEMG, FEEFMPNHIOM);
		}
		JLCFFGNJHID();
	}
}
