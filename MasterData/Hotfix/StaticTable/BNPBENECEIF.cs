using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNPBENECEIF : FNJFJGIKAEC, IMessage<BNPBENECEIF>, IMessage, IEquatable<BNPBENECEIF>, IDeepCloneable<BNPBENECEIF>
{
	private static readonly MessageParser<BNPBENECEIF> MMNJJHHIGGP = new MessageParser<BNPBENECEIF>(() => new BNPBENECEIF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LGGHMEGCALN = 2;

	private uint MJLALMLBKDN;

	public const int BPGLCEHHJCI = 3;

	private static readonly FieldCodec<uint> FNFAMGJDKAN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> AGEKNNFGLAG = new RepeatedField<uint>();

	public const int DGPKEELLJDD = 4;

	private uint LGBAFCGGLFB;

	public const int NPNGJMILLNL = 5;

	private uint DOBBPIKHNKI;

	public const int BFEBCPEAIBF = 6;

	private uint CHHMGEKHNON;

	[DebuggerNonUserCode]
	public static MessageParser<BNPBENECEIF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalMapReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IHJNFNNNPEO => AGEKNNFGLAG;

	[DebuggerNonUserCode]
	public uint NLKIFCHFEGF
	{
		get
		{
			return LGBAFCGGLFB;
		}
		set
		{
			LGBAFCGGLFB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MBACMPFMIBK
	{
		get
		{
			return DOBBPIKHNKI;
		}
		set
		{
			DOBBPIKHNKI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CCOAKGLJGOL
	{
		get
		{
			return CHHMGEKHNON;
		}
		set
		{
			CHHMGEKHNON = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint DPDJMCJOHHP => OBABGIKACIM;

	public RepeatedField<uint> MGDBACBKDHJ => IHJNFNNNPEO;

	public uint GLGFNHBIBNJ => NLKIFCHFEGF;

	public uint EKFNAFDCLEP => MBACMPFMIBK;

	public uint FGIAKHMPAEF => CCOAKGLJGOL;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += AGEKNNFGLAG.CalculateSize(FNFAMGJDKAN);
		if (NLKIFCHFEGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLKIFCHFEGF);
		}
		if (MBACMPFMIBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBACMPFMIBK);
		}
		if (CCOAKGLJGOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCOAKGLJGOL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNPBENECEIF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNPBENECEIF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OBABGIKACIM != 0)
			{
				OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
			}
			AGEKNNFGLAG.Add(FAGMGGJEEDO.AGEKNNFGLAG);
			if (FAGMGGJEEDO.NLKIFCHFEGF != 0)
			{
				NLKIFCHFEGF = FAGMGGJEEDO.NLKIFCHFEGF;
			}
			if (FAGMGGJEEDO.MBACMPFMIBK != 0)
			{
				MBACMPFMIBK = FAGMGGJEEDO.MBACMPFMIBK;
			}
			if (FAGMGGJEEDO.CCOAKGLJGOL != 0)
			{
				CCOAKGLJGOL = FAGMGGJEEDO.CCOAKGLJGOL;
			}
		}
	}

	[DebuggerNonUserCode]
	public BNPBENECEIF(BNPBENECEIF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		AGEKNNFGLAG = FAGMGGJEEDO.AGEKNNFGLAG.Clone();
		LGBAFCGGLFB = FAGMGGJEEDO.LGBAFCGGLFB;
		DOBBPIKHNKI = FAGMGGJEEDO.DOBBPIKHNKI;
		CHHMGEKHNON = FAGMGGJEEDO.CHHMGEKHNON;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BNPBENECEIF()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		AGEKNNFGLAG.WriteTo(PIDKCNDGKEF, FNFAMGJDKAN);
		if (NLKIFCHFEGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLKIFCHFEGF);
		}
		if (MBACMPFMIBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MBACMPFMIBK);
		}
		if (CCOAKGLJGOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(CCOAKGLJGOL);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= AGEKNNFGLAG.GetHashCode();
		if (NLKIFCHFEGF != 0)
		{
			num ^= NLKIFCHFEGF.GetHashCode();
		}
		if (MBACMPFMIBK != 0)
		{
			num ^= MBACMPFMIBK.GetHashCode();
		}
		if (CCOAKGLJGOL != 0)
		{
			num ^= CCOAKGLJGOL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BNPBENECEIF Clone()
	{
		return new BNPBENECEIF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BNPBENECEIF FAGMGGJEEDO)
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
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!AGEKNNFGLAG.Equals(FAGMGGJEEDO.AGEKNNFGLAG))
		{
			return false;
		}
		if (NLKIFCHFEGF != FAGMGGJEEDO.NLKIFCHFEGF)
		{
			return false;
		}
		if (MBACMPFMIBK != FAGMGGJEEDO.MBACMPFMIBK)
		{
			return false;
		}
		if (CCOAKGLJGOL != FAGMGGJEEDO.CCOAKGLJGOL)
		{
			return false;
		}
		return true;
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				AGEKNNFGLAG.AddEntriesFrom(NJLELAOLJLP, FNFAMGJDKAN);
				break;
			case 32u:
				NLKIFCHFEGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MBACMPFMIBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				CCOAKGLJGOL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
