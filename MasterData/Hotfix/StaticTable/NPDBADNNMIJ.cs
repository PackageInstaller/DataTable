using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPDBADNNMIJ : FNJFJGIKAEC, IMessage<NPDBADNNMIJ>, IMessage, IEquatable<NPDBADNNMIJ>, IDeepCloneable<NPDBADNNMIJ>
{
	private static readonly MessageParser<NPDBADNNMIJ> MMNJJHHIGGP = new MessageParser<NPDBADNNMIJ>(() => new NPDBADNNMIJ());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int HGLAGKLLMPH = 2;

	private uint IGAFCKJHAPN;

	public const int DDCMPBCLCPO = 3;

	private uint DKLBCIIDCLL;

	public const int AGGHECKELDI = 4;

	private static readonly MapField<uint, uint>.Codec MFKOCLNNDMJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> MDAKFLKGFFD = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NPDBADNNMIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookAttrReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OJFHDCIPLDE
	{
		get
		{
			return IGAFCKJHAPN;
		}
		set
		{
			IGAFCKJHAPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHGKAMBEHEH
	{
		get
		{
			return DKLBCIIDCLL;
		}
		set
		{
			DKLBCIIDCLL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IGOPINPCECC => MDAKFLKGFFD;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public uint PCHAGOEKBJC => OJFHDCIPLDE;

	public uint ECNNNCPGHBK => BHGKAMBEHEH;

	public MapField<uint, uint> AFCIMNGEEJG => IGOPINPCECC;

	[DebuggerNonUserCode]
	public NPDBADNNMIJ(NPDBADNNMIJ FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		IGAFCKJHAPN = FAGMGGJEEDO.IGAFCKJHAPN;
		DKLBCIIDCLL = FAGMGGJEEDO.DKLBCIIDCLL;
		MDAKFLKGFFD = FAGMGGJEEDO.MDAKFLKGFFD.Clone();
	}

	[DebuggerNonUserCode]
	public NPDBADNNMIJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NPDBADNNMIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (OJFHDCIPLDE != FAGMGGJEEDO.OJFHDCIPLDE)
		{
			return false;
		}
		if (BHGKAMBEHEH != FAGMGGJEEDO.BHGKAMBEHEH)
		{
			return false;
		}
		if (!IGOPINPCECC.Equals(FAGMGGJEEDO.IGOPINPCECC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (OJFHDCIPLDE != 0)
		{
			num ^= OJFHDCIPLDE.GetHashCode();
		}
		if (BHGKAMBEHEH != 0)
		{
			num ^= BHGKAMBEHEH.GetHashCode();
		}
		return num ^ IGOPINPCECC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NPDBADNNMIJ Clone()
	{
		return new NPDBADNNMIJ(this);
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (OJFHDCIPLDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OJFHDCIPLDE);
		}
		if (BHGKAMBEHEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BHGKAMBEHEH);
		}
		MDAKFLKGFFD.WriteTo(PIDKCNDGKEF, MFKOCLNNDMJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPDBADNNMIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.OJFHDCIPLDE != 0)
			{
				OJFHDCIPLDE = FAGMGGJEEDO.OJFHDCIPLDE;
			}
			if (FAGMGGJEEDO.BHGKAMBEHEH != 0)
			{
				BHGKAMBEHEH = FAGMGGJEEDO.BHGKAMBEHEH;
			}
			MDAKFLKGFFD.Add(FAGMGGJEEDO.MDAKFLKGFFD);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (OJFHDCIPLDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJFHDCIPLDE);
		}
		if (BHGKAMBEHEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHGKAMBEHEH);
		}
		return num + MDAKFLKGFFD.CalculateSize(MFKOCLNNDMJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPDBADNNMIJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OJFHDCIPLDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BHGKAMBEHEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				MDAKFLKGFFD.AddEntriesFrom(NJLELAOLJLP, MFKOCLNNDMJ);
				break;
			}
		}
	}
}
