using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LMHOOAHNLFG : IMessage<LMHOOAHNLFG>, IMessage, IEquatable<LMHOOAHNLFG>, IDeepCloneable<LMHOOAHNLFG>, IBufferMessage
{
	private static readonly MessageParser<LMHOOAHNLFG> MMNJJHHIGGP = new MessageParser<LMHOOAHNLFG>(() => new LMHOOAHNLFG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EKKLJCDNKEA = 1;

	private static readonly MapField<ulong, uint>.Codec HCEMGCOKGDL = new MapField<ulong, uint>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<ulong, uint> ICAOBPJPFBI = new MapField<ulong, uint>();

	public const int HEECCFNBDHF = 2;

	private uint IDABDCNBFIM;

	public const int AGEONECDBIF = 3;

	private uint PIJDNKBFFNK;

	public const int GDNJMNMCBNB = 4;

	private uint FIIFNBMKKKJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LMHOOAHNLFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(14);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, uint> CJBLFEMMNPC => ICAOBPJPFBI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PFJOPNHAJGA
	{
		get
		{
			return IDABDCNBFIM;
		}
		set
		{
			IDABDCNBFIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMLMGBIGBDM
	{
		get
		{
			return PIJDNKBFFNK;
		}
		set
		{
			PIJDNKBFFNK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GBFLKDJDDLB
	{
		get
		{
			return FIIFNBMKKKJ;
		}
		set
		{
			FIIFNBMKKKJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LMHOOAHNLFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			ICAOBPJPFBI.Add(FAGMGGJEEDO.ICAOBPJPFBI);
			if (FAGMGGJEEDO.PFJOPNHAJGA != 0)
			{
				PFJOPNHAJGA = FAGMGGJEEDO.PFJOPNHAJGA;
			}
			if (FAGMGGJEEDO.LMLMGBIGBDM != 0)
			{
				LMLMGBIGBDM = FAGMGGJEEDO.LMLMGBIGBDM;
			}
			if (FAGMGGJEEDO.GBFLKDJDDLB != 0)
			{
				GBFLKDJDDLB = FAGMGGJEEDO.GBFLKDJDDLB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMHOOAHNLFG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CJBLFEMMNPC.GetHashCode();
		if (PFJOPNHAJGA != 0)
		{
			num ^= PFJOPNHAJGA.GetHashCode();
		}
		if (LMLMGBIGBDM != 0)
		{
			num ^= LMLMGBIGBDM.GetHashCode();
		}
		if (GBFLKDJDDLB != 0)
		{
			num ^= GBFLKDJDDLB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMHOOAHNLFG Clone()
	{
		return new LMHOOAHNLFG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMHOOAHNLFG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMHOOAHNLFG(LMHOOAHNLFG FAGMGGJEEDO)
		: this()
	{
		ICAOBPJPFBI = FAGMGGJEEDO.ICAOBPJPFBI.Clone();
		IDABDCNBFIM = FAGMGGJEEDO.IDABDCNBFIM;
		PIJDNKBFFNK = FAGMGGJEEDO.PIJDNKBFFNK;
		FIIFNBMKKKJ = FAGMGGJEEDO.FIIFNBMKKKJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LMHOOAHNLFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CJBLFEMMNPC.Equals(FAGMGGJEEDO.CJBLFEMMNPC))
		{
			return false;
		}
		if (PFJOPNHAJGA != FAGMGGJEEDO.PFJOPNHAJGA)
		{
			return false;
		}
		if (LMLMGBIGBDM != FAGMGGJEEDO.LMLMGBIGBDM)
		{
			return false;
		}
		if (GBFLKDJDDLB != FAGMGGJEEDO.GBFLKDJDDLB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += ICAOBPJPFBI.CalculateSize(HCEMGCOKGDL);
		if (PFJOPNHAJGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFJOPNHAJGA);
		}
		if (LMLMGBIGBDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMLMGBIGBDM);
		}
		if (GBFLKDJDDLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GBFLKDJDDLB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
			case 10u:
				ICAOBPJPFBI.AddEntriesFrom(ref NJLELAOLJLP, HCEMGCOKGDL);
				break;
			case 16u:
				PFJOPNHAJGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LMLMGBIGBDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GBFLKDJDDLB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		ICAOBPJPFBI.WriteTo(ref PIDKCNDGKEF, HCEMGCOKGDL);
		if (PFJOPNHAJGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PFJOPNHAJGA);
		}
		if (LMLMGBIGBDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LMLMGBIGBDM);
		}
		if (GBFLKDJDDLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GBFLKDJDDLB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
