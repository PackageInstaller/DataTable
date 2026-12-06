using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CFFCAFFPODB : IMessage<CFFCAFFPODB>, IMessage, IEquatable<CFFCAFFPODB>, IDeepCloneable<CFFCAFFPODB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CFFCAFFPODB> MMNJJHHIGGP = new MessageParser<CFFCAFFPODB>(() => new CFFCAFFPODB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int FOCDOEAPNAD = 2;

	private static readonly MapField<uint, LAKMNJLMEML>.Codec LGBMKDKEDFA = new MapField<uint, LAKMNJLMEML>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LAKMNJLMEML.IDHIIDONIOL), 18u);

	private readonly MapField<uint, LAKMNJLMEML> LOPKKPJBILG = new MapField<uint, LAKMNJLMEML>();

	public const int DEFEOEMFAFD = 3;

	private KBPGCGPOPJD HPGHEDFKANN;

	public const int HDKPFHLDJAK = 4;

	private static readonly MapField<uint, uint>.Codec BDMANBPDMAC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> GBGLHCJMLLC = new MapField<uint, uint>();

	public const int LKHJHNKEDAA = 5;

	private static readonly MapField<uint, uint>.Codec EGACJLIJGDM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> LPMFHDGGJLO = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CFFCAFFPODB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(193);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LAKMNJLMEML> CIJGIKIIAJC => LOPKKPJBILG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBPGCGPOPJD ACCOADBDKEM
	{
		get
		{
			return HPGHEDFKANN;
		}
		set
		{
			HPGHEDFKANN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OGJNIBEOKGM => GBGLHCJMLLC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> PPJKDLOLKAI => LPMFHDGGJLO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFFCAFFPODB Clone()
	{
		return new CFFCAFFPODB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CFFCAFFPODB);
	}

	public uint KGGCAEPMFHB()
	{
		return 12641u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFFCAFFPODB(CFFCAFFPODB FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		LOPKKPJBILG = FAGMGGJEEDO.LOPKKPJBILG.Clone();
		HPGHEDFKANN = ((FAGMGGJEEDO.HPGHEDFKANN != null) ? FAGMGGJEEDO.HPGHEDFKANN.Clone() : null);
		GBGLHCJMLLC = FAGMGGJEEDO.GBGLHCJMLLC.Clone();
		LPMFHDGGJLO = FAGMGGJEEDO.LPMFHDGGJLO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		LOPKKPJBILG.WriteTo(ref PIDKCNDGKEF, LGBMKDKEDFA);
		if (HPGHEDFKANN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ACCOADBDKEM);
		}
		GBGLHCJMLLC.WriteTo(ref PIDKCNDGKEF, BDMANBPDMAC);
		LPMFHDGGJLO.WriteTo(ref PIDKCNDGKEF, EGACJLIJGDM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		num ^= CIJGIKIIAJC.GetHashCode();
		if (HPGHEDFKANN != null)
		{
			num ^= ACCOADBDKEM.GetHashCode();
		}
		num ^= OGJNIBEOKGM.GetHashCode();
		num ^= PPJKDLOLKAI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LOPKKPJBILG.AddEntriesFrom(ref NJLELAOLJLP, LGBMKDKEDFA);
				break;
			case 26u:
				if (HPGHEDFKANN == null)
				{
					ACCOADBDKEM = new KBPGCGPOPJD();
				}
				NJLELAOLJLP.ReadMessage(ACCOADBDKEM);
				break;
			case 34u:
				GBGLHCJMLLC.AddEntriesFrom(ref NJLELAOLJLP, BDMANBPDMAC);
				break;
			case 42u:
				LPMFHDGGJLO.AddEntriesFrom(ref NJLELAOLJLP, EGACJLIJGDM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CFFCAFFPODB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (!CIJGIKIIAJC.Equals(FAGMGGJEEDO.CIJGIKIIAJC))
		{
			return false;
		}
		if (!object.Equals(ACCOADBDKEM, FAGMGGJEEDO.ACCOADBDKEM))
		{
			return false;
		}
		if (!OGJNIBEOKGM.Equals(FAGMGGJEEDO.OGJNIBEOKGM))
		{
			return false;
		}
		if (!PPJKDLOLKAI.Equals(FAGMGGJEEDO.PPJKDLOLKAI))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CFFCAFFPODB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		LOPKKPJBILG.Add(FAGMGGJEEDO.LOPKKPJBILG);
		if (FAGMGGJEEDO.HPGHEDFKANN != null)
		{
			if (HPGHEDFKANN == null)
			{
				ACCOADBDKEM = new KBPGCGPOPJD();
			}
			ACCOADBDKEM.MergeFrom(FAGMGGJEEDO.ACCOADBDKEM);
		}
		GBGLHCJMLLC.Add(FAGMGGJEEDO.GBGLHCJMLLC);
		LPMFHDGGJLO.Add(FAGMGGJEEDO.LPMFHDGGJLO);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		num += LOPKKPJBILG.CalculateSize(LGBMKDKEDFA);
		if (HPGHEDFKANN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ACCOADBDKEM);
		}
		num += GBGLHCJMLLC.CalculateSize(BDMANBPDMAC);
		num += LPMFHDGGJLO.CalculateSize(EGACJLIJGDM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CFFCAFFPODB()
	{
	}
}
