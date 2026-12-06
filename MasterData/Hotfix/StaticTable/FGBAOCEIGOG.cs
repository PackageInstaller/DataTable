using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FGBAOCEIGOG : FNJFJGIKAEC, IMessage<FGBAOCEIGOG>, IMessage, IEquatable<FGBAOCEIGOG>, IDeepCloneable<FGBAOCEIGOG>
{
	private static readonly MessageParser<FGBAOCEIGOG> MMNJJHHIGGP = new MessageParser<FGBAOCEIGOG>(() => new FGBAOCEIGOG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int HGDPAEDOMCG = 3;

	private uint NPLJLMHKGDE;

	public const int PCHPFAMMEBB = 4;

	private uint PICHAGHNCBC;

	public const int NFMMGGDKPJO = 5;

	private uint DAOPIGNELOI;

	public const int LMEHLJDIEFP = 6;

	private static readonly MapField<uint, uint>.Codec KFLBBBCACFP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> LPHHEEEHHDD = new MapField<uint, uint>();

	public const int LCPPAPNEAAG = 7;

	private uint IMFBMEJPPPD;

	public const int NIFHBMDKHKJ = 8;

	private static readonly MapField<uint, uint>.Codec CHBGHIJDLCE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 66u);

	private readonly MapField<uint, uint> CDAPFNKGLPL = new MapField<uint, uint>();

	public const int NKDFCCPPDCD = 9;

	private uint LPEPDPLKPPL;

	public const int LIJHINFLEMJ = 10;

	private uint ECIPABADPCL;

	public const int MJCJLOAFPFI = 11;

	private uint AOMKBPKBIDH;

	[DebuggerNonUserCode]
	public static MessageParser<FGBAOCEIGOG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameCReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJFCMMIGEDN
	{
		get
		{
			return PICHAGHNCBC;
		}
		set
		{
			PICHAGHNCBC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BAAJNGGKEJC
	{
		get
		{
			return DAOPIGNELOI;
		}
		set
		{
			DAOPIGNELOI = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> ACCJKOAMKGM => LPHHEEEHHDD;

	[DebuggerNonUserCode]
	public uint KMLBKMBJKPH
	{
		get
		{
			return IMFBMEJPPPD;
		}
		set
		{
			IMFBMEJPPPD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> OBGBNKJBAGM => CDAPFNKGLPL;

	[DebuggerNonUserCode]
	public uint ADCDJOAMCIH
	{
		get
		{
			return LPEPDPLKPPL;
		}
		set
		{
			LPEPDPLKPPL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JIPCEGJDGIF
	{
		get
		{
			return ECIPABADPCL;
		}
		set
		{
			ECIPABADPCL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ENNDLHPAPOI
	{
		get
		{
			return AOMKBPKBIDH;
		}
		set
		{
			AOMKBPKBIDH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint ICILCOOOHEK => LJFCMMIGEDN;

	public uint OCNEJLAJPFH => BAAJNGGKEJC;

	public MapField<uint, uint> FNEGCPDHFOI => ACCJKOAMKGM;

	public uint MPLEHMENABB => KMLBKMBJKPH;

	public MapField<uint, uint> KBMKDNAHJFF => OBGBNKJBAGM;

	public uint KKEDFFPLFKF => ADCDJOAMCIH;

	public uint EIDLLAIHCCC => JIPCEGJDGIF;

	public uint NBCMIIHIEAJ => ENNDLHPAPOI;

	[DebuggerNonUserCode]
	public FGBAOCEIGOG Clone()
	{
		return new FGBAOCEIGOG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FGBAOCEIGOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.LJFCMMIGEDN != 0)
			{
				LJFCMMIGEDN = FAGMGGJEEDO.LJFCMMIGEDN;
			}
			if (FAGMGGJEEDO.BAAJNGGKEJC != 0)
			{
				BAAJNGGKEJC = FAGMGGJEEDO.BAAJNGGKEJC;
			}
			LPHHEEEHHDD.Add(FAGMGGJEEDO.LPHHEEEHHDD);
			if (FAGMGGJEEDO.KMLBKMBJKPH != 0)
			{
				KMLBKMBJKPH = FAGMGGJEEDO.KMLBKMBJKPH;
			}
			CDAPFNKGLPL.Add(FAGMGGJEEDO.CDAPFNKGLPL);
			if (FAGMGGJEEDO.ADCDJOAMCIH != 0)
			{
				ADCDJOAMCIH = FAGMGGJEEDO.ADCDJOAMCIH;
			}
			if (FAGMGGJEEDO.JIPCEGJDGIF != 0)
			{
				JIPCEGJDGIF = FAGMGGJEEDO.JIPCEGJDGIF;
			}
			if (FAGMGGJEEDO.ENNDLHPAPOI != 0)
			{
				ENNDLHPAPOI = FAGMGGJEEDO.ENNDLHPAPOI;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FGBAOCEIGOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (LJFCMMIGEDN != FAGMGGJEEDO.LJFCMMIGEDN)
		{
			return false;
		}
		if (BAAJNGGKEJC != FAGMGGJEEDO.BAAJNGGKEJC)
		{
			return false;
		}
		if (!ACCJKOAMKGM.Equals(FAGMGGJEEDO.ACCJKOAMKGM))
		{
			return false;
		}
		if (KMLBKMBJKPH != FAGMGGJEEDO.KMLBKMBJKPH)
		{
			return false;
		}
		if (!OBGBNKJBAGM.Equals(FAGMGGJEEDO.OBGBNKJBAGM))
		{
			return false;
		}
		if (ADCDJOAMCIH != FAGMGGJEEDO.ADCDJOAMCIH)
		{
			return false;
		}
		if (JIPCEGJDGIF != FAGMGGJEEDO.JIPCEGJDGIF)
		{
			return false;
		}
		if (ENNDLHPAPOI != FAGMGGJEEDO.ENNDLHPAPOI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGBAOCEIGOG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (LJFCMMIGEDN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJFCMMIGEDN);
		}
		if (BAAJNGGKEJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAAJNGGKEJC);
		}
		num += LPHHEEEHHDD.CalculateSize(KFLBBBCACFP);
		if (KMLBKMBJKPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMLBKMBJKPH);
		}
		num += CDAPFNKGLPL.CalculateSize(CHBGHIJDLCE);
		if (ADCDJOAMCIH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ADCDJOAMCIH);
		}
		if (JIPCEGJDGIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPCEGJDGIF);
		}
		if (ENNDLHPAPOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENNDLHPAPOI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (LJFCMMIGEDN != 0)
		{
			num ^= LJFCMMIGEDN.GetHashCode();
		}
		if (BAAJNGGKEJC != 0)
		{
			num ^= BAAJNGGKEJC.GetHashCode();
		}
		num ^= ACCJKOAMKGM.GetHashCode();
		if (KMLBKMBJKPH != 0)
		{
			num ^= KMLBKMBJKPH.GetHashCode();
		}
		num ^= OBGBNKJBAGM.GetHashCode();
		if (ADCDJOAMCIH != 0)
		{
			num ^= ADCDJOAMCIH.GetHashCode();
		}
		if (JIPCEGJDGIF != 0)
		{
			num ^= JIPCEGJDGIF.GetHashCode();
		}
		if (ENNDLHPAPOI != 0)
		{
			num ^= ENNDLHPAPOI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FGBAOCEIGOG()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FGBAOCEIGOG(FGBAOCEIGOG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		PICHAGHNCBC = FAGMGGJEEDO.PICHAGHNCBC;
		DAOPIGNELOI = FAGMGGJEEDO.DAOPIGNELOI;
		LPHHEEEHHDD = FAGMGGJEEDO.LPHHEEEHHDD.Clone();
		IMFBMEJPPPD = FAGMGGJEEDO.IMFBMEJPPPD;
		CDAPFNKGLPL = FAGMGGJEEDO.CDAPFNKGLPL.Clone();
		LPEPDPLKPPL = FAGMGGJEEDO.LPEPDPLKPPL;
		ECIPABADPCL = FAGMGGJEEDO.ECIPABADPCL;
		AOMKBPKBIDH = FAGMGGJEEDO.AOMKBPKBIDH;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (LJFCMMIGEDN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LJFCMMIGEDN);
		}
		if (BAAJNGGKEJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BAAJNGGKEJC);
		}
		LPHHEEEHHDD.WriteTo(PIDKCNDGKEF, KFLBBBCACFP);
		if (KMLBKMBJKPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KMLBKMBJKPH);
		}
		CDAPFNKGLPL.WriteTo(PIDKCNDGKEF, CHBGHIJDLCE);
		if (ADCDJOAMCIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(ADCDJOAMCIH);
		}
		if (JIPCEGJDGIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JIPCEGJDGIF);
		}
		if (ENNDLHPAPOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(ENNDLHPAPOI);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LJFCMMIGEDN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BAAJNGGKEJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				LPHHEEEHHDD.AddEntriesFrom(NJLELAOLJLP, KFLBBBCACFP);
				break;
			case 56u:
				KMLBKMBJKPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				CDAPFNKGLPL.AddEntriesFrom(NJLELAOLJLP, CHBGHIJDLCE);
				break;
			case 72u:
				ADCDJOAMCIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JIPCEGJDGIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				ENNDLHPAPOI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
