using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IBDBEJKAEEO : global::ANCBEFNHEDD<PLADJDCIPGF>, EFLHNFKDIHH
{
	[CompilerGenerated]
	private sealed class DIGKGNBLDLA
	{
		public GJMCJGDHEHA item;

		public IBDBEJKAEEO _003C_003E4__this;

		public uint id;

		public DIGKGNBLDLA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void ACGHNAMOCBG()
		{
			item.MHEEICBDOEE();
			_003C_003E4__this.AJEIKDPGGEK.FBJGDNOFLEI(item);
			_003C_003E4__this.DEJPAIEMDBO.Remove(id);
		}
	}

	private Dictionary<uint, GJMCJGDHEHA> DEJPAIEMDBO = new Dictionary<uint, GJMCJGDHEHA>();

	private bool KFAOGEAHCKL;

	public override void OHFINPJHGHO(bool LAPECPONGPF)
	{
	}

	public void IFEOEGOLKAI()
	{
		foreach (GJMCJGDHEHA value in DEJPAIEMDBO.Values)
		{
			value.KBIEPEIGKDF();
		}
	}

	private void OHEAKDOJJOL(uint IHCHOJFOAAJ, LCCMNPBEFNE BLBAOLKJKLI)
	{
		DIGKGNBLDLA CS_0024_003C_003E8__locals15 = new DIGKGNBLDLA();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.id = IHCHOJFOAAJ;
		if (!KFAOGEAHCKL)
		{
			return;
		}
		if (!DEJPAIEMDBO.TryGetValue(CS_0024_003C_003E8__locals15.id, out CS_0024_003C_003E8__locals15.item))
		{
			CS_0024_003C_003E8__locals15.item = AJEIKDPGGEK.MFONBGIKOBK();
			DEJPAIEMDBO.Add(CS_0024_003C_003E8__locals15.id, CS_0024_003C_003E8__locals15.item);
		}
		if (BLBAOLKJKLI.GMPECKGJPBL)
		{
			CS_0024_003C_003E8__locals15.item.AGHHMENBCAK(IDJOLHPECMD: true);
			CS_0024_003C_003E8__locals15.item.CJINIBIHACP(BLBAOLKJKLI);
			return;
		}
		CS_0024_003C_003E8__locals15.item.KNFFPJOJBEL(() =>
		{
			CS_0024_003C_003E8__locals15.item.MHEEICBDOEE();
			CS_0024_003C_003E8__locals15._003C_003E4__this.AJEIKDPGGEK.FBJGDNOFLEI(CS_0024_003C_003E8__locals15.item);
			CS_0024_003C_003E8__locals15._003C_003E4__this.DEJPAIEMDBO.Remove(CS_0024_003C_003E8__locals15.id);
		});
	}

	private void LECNDBACKIC(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		KFAOGEAHCKL = JOCLPKEJGPM > 0;
		foreach (GJMCJGDHEHA value in DEJPAIEMDBO.Values)
		{
			value.AGHHMENBCAK(KFAOGEAHCKL);
		}
	}

	public override void KHKKOIACPJF(BDFKKLCPFGI CKAAEELGKDP)
	{
		JLOBJJHKJEK jLOBJJHKJEK = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.FAPJIKPLONK;
		jLOBJJHKJEK.COHPIKBDKCK.BKLNOBHICGJ(OHEAKDOJJOL);
		jLOBJJHKJEK.AIHEEEHKPIF.BKLNOBHICGJ(LPPJEOJDHDG);
		DMKADGNKAHF mFIOGNJJLCB = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.MFIOGNJJLCB;
		mFIOGNJJLCB.BKLNOBHICGJ(8015, LECNDBACKIC);
		mFIOGNJJLCB.PJLPKNLMIEL(8015, out var IMBDBDFDNLH);
		KFAOGEAHCKL = IMBDBDFDNLH > 0;
	}

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		foreach (GJMCJGDHEHA value in DEJPAIEMDBO.Values)
		{
			value.MHEEICBDOEE();
		}
		DEJPAIEMDBO.Clear();
		AJEIKDPGGEK.GNEMKICJADL();
		JLOBJJHKJEK jLOBJJHKJEK = DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.FAPJIKPLONK;
		jLOBJJHKJEK.COHPIKBDKCK.MODICEEOPPK(OHEAKDOJJOL);
		jLOBJJHKJEK.AIHEEEHKPIF.MODICEEOPPK(LPPJEOJDHDG);
		PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.MFIOGNJJLCB.MODICEEOPPK(8015, LECNDBACKIC);
	}

	private void LPPJEOJDHDG(uint IHCHOJFOAAJ, LCCMNPBEFNE BLBAOLKJKLI)
	{
		if (DEJPAIEMDBO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			value.CJINIBIHACP(BLBAOLKJKLI);
		}
	}
}
