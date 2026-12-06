using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNCABLHLMFD : FNJFJGIKAEC, IMessage<KNCABLHLMFD>, IMessage, IEquatable<KNCABLHLMFD>, IDeepCloneable<KNCABLHLMFD>
{
	private static readonly MessageParser<KNCABLHLMFD> MMNJJHHIGGP = new MessageParser<KNCABLHLMFD>(() => new KNCABLHLMFD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int OJFGLEBFHAO = 3;

	private static readonly FieldCodec<uint> GKOEJCCBIMC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GJMLLDADFHL = new RepeatedField<uint>();

	public const int AGOLBDGMNEM = 4;

	private static readonly FieldCodec<uint> IIJAFJAGNIF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KEBBFBFMNPD = new RepeatedField<uint>();

	public const int PHCOGKFBBMI = 5;

	private uint NDKILNPPCJF;

	public const int DJIAKHAEMJO = 6;

	private static readonly FieldCodec<uint> OADMIFCPJML = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> IKEMLBMNGCP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KNCABLHLMFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCellCombineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KAHFIGNOOLA => GJMLLDADFHL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> JMEICFJDPEA => KEBBFBFMNPD;

	[DebuggerNonUserCode]
	public uint JAEAGGNICAA
	{
		get
		{
			return NDKILNPPCJF;
		}
		set
		{
			NDKILNPPCJF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GLGMPINFLGM => IKEMLBMNGCP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> MHMDDAPPKEC => KAHFIGNOOLA;

	public RepeatedField<uint> CDCPPJFGNEH => JMEICFJDPEA;

	public uint EPFFCEBLEFK => JAEAGGNICAA;

	public RepeatedField<uint> EGBLBEIGJAA => GLGMPINFLGM;

	[DebuggerNonUserCode]
	public bool Equals(KNCABLHLMFD FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!GJMLLDADFHL.Equals(FAGMGGJEEDO.GJMLLDADFHL))
		{
			return false;
		}
		if (!KEBBFBFMNPD.Equals(FAGMGGJEEDO.KEBBFBFMNPD))
		{
			return false;
		}
		if (JAEAGGNICAA != FAGMGGJEEDO.JAEAGGNICAA)
		{
			return false;
		}
		if (!IKEMLBMNGCP.Equals(FAGMGGJEEDO.IKEMLBMNGCP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNCABLHLMFD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += GJMLLDADFHL.CalculateSize(GKOEJCCBIMC);
		num += KEBBFBFMNPD.CalculateSize(IIJAFJAGNIF);
		if (JAEAGGNICAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAEAGGNICAA);
		}
		return num + IKEMLBMNGCP.CalculateSize(OADMIFCPJML);
	}

	[DebuggerNonUserCode]
	public KNCABLHLMFD(KNCABLHLMFD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		GJMLLDADFHL = FAGMGGJEEDO.GJMLLDADFHL.Clone();
		KEBBFBFMNPD = FAGMGGJEEDO.KEBBFBFMNPD.Clone();
		NDKILNPPCJF = FAGMGGJEEDO.NDKILNPPCJF;
		IKEMLBMNGCP = FAGMGGJEEDO.IKEMLBMNGCP.Clone();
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GJMLLDADFHL.AddEntriesFrom(NJLELAOLJLP, GKOEJCCBIMC);
				break;
			case 32u:
			case 34u:
				KEBBFBFMNPD.AddEntriesFrom(NJLELAOLJLP, IIJAFJAGNIF);
				break;
			case 40u:
				JAEAGGNICAA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
			case 50u:
				IKEMLBMNGCP.AddEntriesFrom(NJLELAOLJLP, OADMIFCPJML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		GJMLLDADFHL.WriteTo(PIDKCNDGKEF, GKOEJCCBIMC);
		KEBBFBFMNPD.WriteTo(PIDKCNDGKEF, IIJAFJAGNIF);
		if (JAEAGGNICAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JAEAGGNICAA);
		}
		IKEMLBMNGCP.WriteTo(PIDKCNDGKEF, OADMIFCPJML);
	}

	[DebuggerNonUserCode]
	public KNCABLHLMFD Clone()
	{
		return new KNCABLHLMFD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNCABLHLMFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			GJMLLDADFHL.Add(FAGMGGJEEDO.GJMLLDADFHL);
			KEBBFBFMNPD.Add(FAGMGGJEEDO.KEBBFBFMNPD);
			if (FAGMGGJEEDO.JAEAGGNICAA != 0)
			{
				JAEAGGNICAA = FAGMGGJEEDO.JAEAGGNICAA;
			}
			IKEMLBMNGCP.Add(FAGMGGJEEDO.IKEMLBMNGCP);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= GJMLLDADFHL.GetHashCode();
		num ^= KEBBFBFMNPD.GetHashCode();
		if (JAEAGGNICAA != 0)
		{
			num ^= JAEAGGNICAA.GetHashCode();
		}
		return num ^ IKEMLBMNGCP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KNCABLHLMFD()
	{
	}
}
