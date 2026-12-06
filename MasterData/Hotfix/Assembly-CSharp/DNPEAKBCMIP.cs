using System;
using System.Collections.Generic;
using System.Globalization;
using GF2.Audio.Debugger;

internal sealed class DNPEAKBCMIP
{
	internal readonly struct AEDAMIIFKHA : IEquatable<AEDAMIIFKHA>
	{
		private readonly (string kind, string target, long epoch, long actor, long owner, long request, long attempt, long operation, long context) HOEKOFNJPOM;

		internal (string kind, string target, long epoch) KKGEHCPMFDC => (kind: HOEKOFNJPOM.kind, target: HOEKOFNJPOM.target, epoch: HOEKOFNJPOM.epoch);

		internal AEDAMIIFKHA(string KAAFGNGLFGL, string IEELGIJIDAL, long HACNLIGGPOK, long HLENOEFFOKD = 0L, long AGFOOEIJDHF = 0L, long FAMFIJKJMEL = 0L, long EFNFENKPPCP = 0L, long JKFKNACPHGC = 0L, long LBAGFFMFJLC = 0L)
		{
			HOEKOFNJPOM = (kind: KAAFGNGLFGL, target: IEELGIJIDAL, epoch: HACNLIGGPOK, actor: HLENOEFFOKD, owner: AGFOOEIJDHF, request: FAMFIJKJMEL, attempt: EFNFENKPPCP, operation: JKFKNACPHGC, context: LBAGFFMFJLC);
		}

		public bool Equals(AEDAMIIFKHA FAGMGGJEEDO)
		{
			return HOEKOFNJPOM.Equals(FAGMGGJEEDO.HOEKOFNJPOM);
		}

		public override int GetHashCode()
		{
			return HOEKOFNJPOM.GetHashCode();
		}

		public override bool Equals(object FAGMGGJEEDO)
		{
			if (FAGMGGJEEDO is AEDAMIIFKHA)
			{
				return Equals((AEDAMIIFKHA)FAGMGGJEEDO);
			}
			return false;
		}
	}

	private sealed class BFLOKBEPOAG
	{
		internal AEDAMIIFKHA JJHIEGJDPCP;

		internal AudioProfilerEvent PCDKNIBKIMO;

		internal double IMBDBDFDNLH;

		internal long LAPECPONGPF;

		internal long NHLLDNKMFMG;

		internal int CNMJEEKMAAC;

		public BFLOKBEPOAG()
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

	internal const string IGIDACAHJMJ = "KeyEvidence/1";

	private readonly Dictionary<(string kind, string target, long epoch), BFLOKBEPOAG> GNPECLMBJFD = new Dictionary<(string, string, long), BFLOKBEPOAG>();

	private readonly List<(string kind, string target, long epoch)> IONAAIANFFB = new List<(string, string, long)>();

	private readonly long BJMBFCMMPPO;

	private readonly int HGBFLAPDKOG;

	private readonly Action<AudioProfilerEvent> FNHHDHCCKBA;

	private long AOBAIAMEHOD = long.MaxValue;

	internal void CGAAIDPJBGO(AEDAMIIFKHA JJHIEGJDPCP, double IMBDBDFDNLH, AudioProfilerEvent PCDKNIBKIMO)
	{
		(string, string, long) tuple = JJHIEGJDPCP.KKGEHCPMFDC;
		if (GNPECLMBJFD.TryGetValue(tuple, out var value))
		{
			HONCNDGBDAH(tuple, value);
		}
		else if (GNPECLMBJFD.Count >= HGBFLAPDKOG)
		{
			(string, string, long) iEELGIJIDAL = default;
			BFLOKBEPOAG bFLOKBEPOAG = null;
			foreach (KeyValuePair<(string, string, long), BFLOKBEPOAG> item in GNPECLMBJFD)
			{
				if (bFLOKBEPOAG == null || bFLOKBEPOAG.PCDKNIBKIMO.monotonicUs > item.Value.PCDKNIBKIMO.monotonicUs)
				{
					iEELGIJIDAL = item.Key;
					bFLOKBEPOAG = item.Value;
				}
			}
			if (bFLOKBEPOAG != null)
			{
				HONCNDGBDAH(iEELGIJIDAL, bFLOKBEPOAG);
			}
		}
		GNPECLMBJFD.set_Item(tuple, new BFLOKBEPOAG
		{
			JJHIEGJDPCP = JJHIEGJDPCP,
			PCDKNIBKIMO = PCDKNIBKIMO,
			IMBDBDFDNLH = IMBDBDFDNLH
		});
		AOBAIAMEHOD = Math.Min(AOBAIAMEHOD, PCDKNIBKIMO.monotonicUs + BJMBFCMMPPO);
	}

	internal static bool COBLLEIEGND(AudioProfilerEvent OIAPNLFMIFI)
	{
		if ((OIAPNLFMIFI.kind == "SdkError" || (OIAPNLFMIFI.kind == "Detail" && (OIAPNLFMIFI.stage == "CategoryVolumeRequested" || OIAPNLFMIFI.stage == "BusVolumeRequested"))) && OIAPNLFMIFI.values != null)
		{
			if (!OIAPNLFMIFI.values.ContainsKey("repeatCount") && !OIAPNLFMIFI.values.ContainsKey("firstUs"))
			{
				return OIAPNLFMIFI.values.ContainsKey("lastUs");
			}
			return true;
		}
		return false;
	}

	internal void MLLJGOONJAF(long NPCCFMGCDCI)
	{
		if (NPCCFMGCDCI < AOBAIAMEHOD)
		{
			return;
		}
		AOBAIAMEHOD = long.MaxValue;
		IONAAIANFFB.Clear();
		foreach (KeyValuePair<(string, string, long), BFLOKBEPOAG> item in GNPECLMBJFD)
		{
			long num = item.Value.PCDKNIBKIMO.monotonicUs + BJMBFCMMPPO;
			if (num <= NPCCFMGCDCI)
			{
				IONAAIANFFB.Add(item.Key);
			}
			else
			{
				AOBAIAMEHOD = Math.Min(AOBAIAMEHOD, num);
			}
		}
		foreach (var item2 in IONAAIANFFB)
		{
			HONCNDGBDAH(item2, GNPECLMBJFD.get_Item(item2));
		}
		IONAAIANFFB.Clear();
	}

	internal void NIJCKENBIHJ()
	{
		GNPECLMBJFD.Clear();
		IONAAIANFFB.Clear();
		AOBAIAMEHOD = long.MaxValue;
	}

	internal DNPEAKBCMIP(Action<AudioProfilerEvent> FNHHDHCCKBA, long BJMBFCMMPPO = 1000000L, int HGBFLAPDKOG = 128)
	{
		this.FNHHDHCCKBA = FNHHDHCCKBA;
		this.BJMBFCMMPPO = BJMBFCMMPPO;
		this.HGBFLAPDKOG = HGBFLAPDKOG;
	}

	internal bool DJEPOFPLCNO(AEDAMIIFKHA JJHIEGJDPCP, double IMBDBDFDNLH, long NPCCFMGCDCI)
	{
		(string, string, long) tuple = JJHIEGJDPCP.KKGEHCPMFDC;
		if (!GNPECLMBJFD.TryGetValue(tuple, out var value))
		{
			return false;
		}
		if (!value.JJHIEGJDPCP.Equals(JJHIEGJDPCP) || !value.IMBDBDFDNLH.Equals(IMBDBDFDNLH) || NPCCFMGCDCI < Math.Max(value.NHLLDNKMFMG, value.PCDKNIBKIMO.monotonicUs) || NPCCFMGCDCI - value.PCDKNIBKIMO.monotonicUs >= BJMBFCMMPPO || value.CNMJEEKMAAC == int.MaxValue)
		{
			HONCNDGBDAH(tuple, value);
			return false;
		}
		if (value.CNMJEEKMAAC == 0)
		{
			value.LAPECPONGPF = NPCCFMGCDCI;
		}
		value.NHLLDNKMFMG = NPCCFMGCDCI;
		value.CNMJEEKMAAC++;
		return true;
	}

	internal static bool GBBBPOFBODO(AudioProfilerEvent OIAPNLFMIFI, out int CCFNJIAIHMB, out long LAPECPONGPF, out long NHLLDNKMFMG)
	{
		CCFNJIAIHMB = 0;
		LAPECPONGPF = (NHLLDNKMFMG = 0L);
		if (COBLLEIEGND(OIAPNLFMIFI) && OIAPNLFMIFI.values.TryGetValue("repeatCount", out var value) && OIAPNLFMIFI.values.TryGetValue("firstUs", out var value2) && OIAPNLFMIFI.values.TryGetValue("lastUs", out var value3) && int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out CCFNJIAIHMB) && CCFNJIAIHMB > 0 && long.TryParse(value2, NumberStyles.None, CultureInfo.InvariantCulture, out LAPECPONGPF) && long.TryParse(value3, NumberStyles.None, CultureInfo.InvariantCulture, out NHLLDNKMFMG) && LAPECPONGPF <= NHLLDNKMFMG)
		{
			return NHLLDNKMFMG == OIAPNLFMIFI.monotonicUs;
		}
		return false;
	}

	private void HONCNDGBDAH((string kind, string target, long epoch) IEELGIJIDAL, BFLOKBEPOAG FLNPDDMFBEO)
	{
		GNPECLMBJFD.Remove(IEELGIJIDAL);
		if (FLNPDDMFBEO.CNMJEEKMAAC > 0)
		{
			FNHHDHCCKBA(FLNPDDMFBEO.PCDKNIBKIMO.EILPDOLCJPH(FLNPDDMFBEO.CNMJEEKMAAC, FLNPDDMFBEO.LAPECPONGPF, FLNPDDMFBEO.NHLLDNKMFMG));
		}
	}
}
