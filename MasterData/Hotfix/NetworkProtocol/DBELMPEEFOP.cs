using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DBELMPEEFOP : IMessage<DBELMPEEFOP>, IMessage, IEquatable<DBELMPEEFOP>, IDeepCloneable<DBELMPEEFOP>, IBufferMessage
{
	private static readonly MessageParser<DBELMPEEFOP> MMNJJHHIGGP = new MessageParser<DBELMPEEFOP>(() => new DBELMPEEFOP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FPKJGMFJIID = 1;

	private uint PJKNLKLMBEO;

	public const int HAPGOEPFLPO = 2;

	private static readonly FieldCodec<uint> IKNEOFPHHDI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OBDIIEIDCDK = new RepeatedField<uint>();

	public const int EGICAFKMKBH = 3;

	private static readonly MapField<uint, bool>.Codec DKAHDIKHPLD = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 26u);

	private readonly MapField<uint, bool> GIACFFCPFNH = new MapField<uint, bool>();

	public const int LGJGEALGIBK = 4;

	private uint JCGGNJMJEHE;

	public const int ABKEBCKHLEG = 5;

	private long EJBEAMICLLD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DBELMPEEFOP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JIPCCPADALL
	{
		get
		{
			return PJKNLKLMBEO;
		}
		set
		{
			PJKNLKLMBEO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DAPLNEOJGGA => OBDIIEIDCDK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> EBDJJLOICEK => GIACFFCPFNH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long BIHJBIGOFFD
	{
		get
		{
			return EJBEAMICLLD;
		}
		set
		{
			EJBEAMICLLD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JIPCCPADALL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPCCPADALL);
		}
		num += OBDIIEIDCDK.CalculateSize(IKNEOFPHHDI);
		num += GIACFFCPFNH.CalculateSize(DKAHDIKHPLD);
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (BIHJBIGOFFD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BIHJBIGOFFD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBELMPEEFOP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DBELMPEEFOP Clone()
	{
		return new DBELMPEEFOP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JIPCCPADALL != 0)
		{
			num ^= JIPCCPADALL.GetHashCode();
		}
		num ^= OBDIIEIDCDK.GetHashCode();
		num ^= EBDJJLOICEK.GetHashCode();
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (BIHJBIGOFFD != 0L)
		{
			num ^= BIHJBIGOFFD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JIPCCPADALL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JIPCCPADALL);
		}
		OBDIIEIDCDK.WriteTo(ref PIDKCNDGKEF, IKNEOFPHHDI);
		GIACFFCPFNH.WriteTo(ref PIDKCNDGKEF, DKAHDIKHPLD);
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (BIHJBIGOFFD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(BIHJBIGOFFD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DBELMPEEFOP(DBELMPEEFOP FAGMGGJEEDO)
		: this()
	{
		PJKNLKLMBEO = FAGMGGJEEDO.PJKNLKLMBEO;
		OBDIIEIDCDK = FAGMGGJEEDO.OBDIIEIDCDK.Clone();
		GIACFFCPFNH = FAGMGGJEEDO.GIACFFCPFNH.Clone();
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		EJBEAMICLLD = FAGMGGJEEDO.EJBEAMICLLD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DBELMPEEFOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JIPCCPADALL != FAGMGGJEEDO.JIPCCPADALL)
		{
			return false;
		}
		if (!OBDIIEIDCDK.Equals(FAGMGGJEEDO.OBDIIEIDCDK))
		{
			return false;
		}
		if (!EBDJJLOICEK.Equals(FAGMGGJEEDO.EBDJJLOICEK))
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (BIHJBIGOFFD != FAGMGGJEEDO.BIHJBIGOFFD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 8u:
				JIPCCPADALL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				OBDIIEIDCDK.AddEntriesFrom(ref NJLELAOLJLP, IKNEOFPHHDI);
				break;
			case 26u:
				GIACFFCPFNH.AddEntriesFrom(ref NJLELAOLJLP, DKAHDIKHPLD);
				break;
			case 32u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BIHJBIGOFFD = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DBELMPEEFOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JIPCCPADALL != 0)
			{
				JIPCCPADALL = FAGMGGJEEDO.JIPCCPADALL;
			}
			OBDIIEIDCDK.Add(FAGMGGJEEDO.OBDIIEIDCDK);
			GIACFFCPFNH.Add(FAGMGGJEEDO.GIACFFCPFNH);
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.BIHJBIGOFFD != 0L)
			{
				BIHJBIGOFFD = FAGMGGJEEDO.BIHJBIGOFFD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBELMPEEFOP);
	}
}
