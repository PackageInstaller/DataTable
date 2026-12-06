using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using ProtoObject;

public class NPJFGAEKHDD
{
	[CompilerGenerated]
	private sealed class ELLIIEMFMOP
	{
		public uint buffId;

		internal bool OOHCNCKMEMN(AMPKLFJANDA buff)
		{
			return buffId == buff.BJHIGAPDGBP;
		}

		public ELLIIEMFMOP()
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
	}

	[CompilerGenerated]
	private sealed class CIBEJLJLDGF
	{
		public uint preGunId;

		internal bool JIBKPEKNCCH(uint tmpPreGunId)
		{
			return tmpPreGunId == preGunId;
		}

		public CIBEJLJLDGF()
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
	}

	public LAIGLNOJPMP NDOJHJBIOMJ;

	public bool CHBHOPHEGHL;

	public uint NJJJDBMOLJG;

	public uint DHDLIOAEMIJ;

	public List<AMPKLFJANDA> DIKIAIPKKEG;

	public List<AMPKLFJANDA> JMJPONBPNFN;

	public List<uint> HCINLKJOOBH;

	public List<uint> ODHPEFAIDEE;

	public Dictionary<uint, InheritProperty> GKKILNPNIFD;

	public void KPEFLGCFAKM(RepeatedField<uint> EJPEBFLLLEB = null)
	{
		DIKIAIPKKEG.Clear();
		if (EJPEBFLLLEB == null)
		{
			return;
		}
		foreach (uint item in EJPEBFLLLEB)
		{
			DIKIAIPKKEG.Add(LKPKEOCIFAI.KAJONKBOBEH.GetDataById(item));
		}
	}

	public bool CINLBGJKCHK(uint GOKDABGDICC)
	{
		CIBEJLJLDGF CS_0024_003C_003E8__locals2 = new CIBEJLJLDGF();
		CS_0024_003C_003E8__locals2.preGunId = GOKDABGDICC;
		return ODHPEFAIDEE.Any((uint tmpPreGunId) => tmpPreGunId == CS_0024_003C_003E8__locals2.preGunId);
	}

	public void ILOPODGPGAF(RepeatedField<uint> MPKANFPGJGH)
	{
		HCINLKJOOBH = MPKANFPGJGH.ToList();
	}

	public void INIIHAGEKMF()
	{
		JMJPONBPNFN.Clear();
		JMJPONBPNFN = new List<AMPKLFJANDA>();
	}

	public void DALAHILCJHI(AEIJAAEPIDM HOLALIOPFCF)
	{
		NJJJDBMOLJG = HOLALIOPFCF.NJJJDBMOLJG;
		NDOJHJBIOMJ = HOLALIOPFCF.BFPDEPBEOAK;
		HKICKELDIBE(HOLALIOPFCF.JMJPONBPNFN);
		DHDLIOAEMIJ = HOLALIOPFCF.DHDLIOAEMIJ;
		ILOPODGPGAF(HOLALIOPFCF.HCINLKJOOBH);
	}

	public bool NPOFDLLMBGE(uint JDIOPLGDMBD)
	{
		ELLIIEMFMOP CS_0024_003C_003E8__locals2 = new ELLIIEMFMOP();
		CS_0024_003C_003E8__locals2.buffId = JDIOPLGDMBD;
		return DIKIAIPKKEG.Any((AMPKLFJANDA buff) => CS_0024_003C_003E8__locals2.buffId == buff.BJHIGAPDGBP);
	}

	public void EHODDDHABJC(uint GOKDABGDICC)
	{
		ODHPEFAIDEE.Remove(GOKDABGDICC);
		if (GKKILNPNIFD.ContainsKey(GOKDABGDICC))
		{
			GKKILNPNIFD.Remove(GOKDABGDICC);
		}
	}

	public void HKICKELDIBE(RepeatedField<uint> HPPJIFPELKB = null)
	{
		JMJPONBPNFN.Clear();
		if (HPPJIFPELKB == null)
		{
			return;
		}
		foreach (uint item in HPPJIFPELKB)
		{
			JMJPONBPNFN.Add(LKPKEOCIFAI.KAJONKBOBEH.GetDataById(item));
		}
	}

	public NPJFGAEKHDD(BBMLOHHJAGK IIEIIFCMEAM)
	{
		NDOJHJBIOMJ = IIEIIFCMEAM.BFPDEPBEOAK;
		NJJJDBMOLJG = IIEIIFCMEAM.NJJJDBMOLJG;
		DHDLIOAEMIJ = IIEIIFCMEAM.DHDLIOAEMIJ;
		DIKIAIPKKEG = new List<AMPKLFJANDA>();
		foreach (KeyValuePair<uint, uint> item in IIEIIFCMEAM.DIKIAIPKKEG)
		{
			DIKIAIPKKEG.Add(Singleton<NDAFDLEBNCO>.Instance.JLDFADONOKJ(item.Key, item.Value));
		}
		JMJPONBPNFN = new List<AMPKLFJANDA>();
		HKICKELDIBE(IIEIIFCMEAM.JMJPONBPNFN);
		HCINLKJOOBH = IIEIIFCMEAM.HCINLKJOOBH.ToList();
		ODHPEFAIDEE = new List<uint>();
		GKKILNPNIFD = new Dictionary<uint, InheritProperty>();
		foreach (KeyValuePair<uint, InheritProperty> item2 in IIEIIFCMEAM.GKKILNPNIFD)
		{
			ODHPEFAIDEE.Add(item2.Key);
			GKKILNPNIFD.Add(item2.Key, item2.Value);
		}
	}

	public NPJFGAEKHDD()
	{
		NJJJDBMOLJG = 0u;
		DHDLIOAEMIJ = 0u;
		DIKIAIPKKEG = new List<AMPKLFJANDA>();
		JMJPONBPNFN = new List<AMPKLFJANDA>();
		HCINLKJOOBH = new List<uint>();
		ODHPEFAIDEE = new List<uint>();
		GKKILNPNIFD = new Dictionary<uint, InheritProperty>();
	}
}
