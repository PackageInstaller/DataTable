using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CPLDBCPDIDO : IMessage<CPLDBCPDIDO>, IMessage, IEquatable<CPLDBCPDIDO>, IDeepCloneable<CPLDBCPDIDO>, IBufferMessage
{
	private static readonly MessageParser<CPLDBCPDIDO> MMNJJHHIGGP = new MessageParser<CPLDBCPDIDO>(() => new CPLDBCPDIDO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IIAGGADAOGG = 1;

	private long CFAEOJCHKFF;

	public const int DNIBJNIFPLD = 2;

	private uint KKAPLGKNOLN;

	public const int PBHEIAHKNJD = 3;

	private static readonly FieldCodec<uint> EAHLFKDCPIH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GNLIAMDGJOG = new RepeatedField<uint>();

	public const int NADJDOEIAJK = 4;

	private bool GCAOMEOJGEL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CPLDBCPDIDO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LNNLCJNMLAG.AJBGJDMNCDO.MessageTypes.get_Item(18);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long IEBJBCIMBDM
	{
		get
		{
			return CFAEOJCHKFF;
		}
		set
		{
			CFAEOJCHKFF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BHJFHKNNFHO
	{
		get
		{
			return KKAPLGKNOLN;
		}
		set
		{
			KKAPLGKNOLN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LPKNPCOLKDJ => GNLIAMDGJOG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LJENIPPOOHC
	{
		get
		{
			return GCAOMEOJGEL;
		}
		set
		{
			GCAOMEOJGEL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CPLDBCPDIDO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEBJBCIMBDM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(IEBJBCIMBDM);
		}
		if (BHJFHKNNFHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BHJFHKNNFHO);
		}
		GNLIAMDGJOG.WriteTo(ref PIDKCNDGKEF, EAHLFKDCPIH);
		if (LJENIPPOOHC)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(LJENIPPOOHC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
				IEBJBCIMBDM = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				BHJFHKNNFHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GNLIAMDGJOG.AddEntriesFrom(ref NJLELAOLJLP, EAHLFKDCPIH);
				break;
			case 32u:
				LJENIPPOOHC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPLDBCPDIDO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CPLDBCPDIDO(CPLDBCPDIDO FAGMGGJEEDO)
		: this()
	{
		CFAEOJCHKFF = FAGMGGJEEDO.CFAEOJCHKFF;
		KKAPLGKNOLN = FAGMGGJEEDO.KKAPLGKNOLN;
		GNLIAMDGJOG = FAGMGGJEEDO.GNLIAMDGJOG.Clone();
		GCAOMEOJGEL = FAGMGGJEEDO.GCAOMEOJGEL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CPLDBCPDIDO Clone()
	{
		return new CPLDBCPDIDO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEBJBCIMBDM != 0L)
		{
			num ^= IEBJBCIMBDM.GetHashCode();
		}
		if (BHJFHKNNFHO != 0)
		{
			num ^= BHJFHKNNFHO.GetHashCode();
		}
		num ^= GNLIAMDGJOG.GetHashCode();
		if (LJENIPPOOHC)
		{
			num ^= LJENIPPOOHC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CPLDBCPDIDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IEBJBCIMBDM != 0L)
			{
				IEBJBCIMBDM = FAGMGGJEEDO.IEBJBCIMBDM;
			}
			if (FAGMGGJEEDO.BHJFHKNNFHO != 0)
			{
				BHJFHKNNFHO = FAGMGGJEEDO.BHJFHKNNFHO;
			}
			GNLIAMDGJOG.Add(FAGMGGJEEDO.GNLIAMDGJOG);
			if (FAGMGGJEEDO.LJENIPPOOHC)
			{
				LJENIPPOOHC = FAGMGGJEEDO.LJENIPPOOHC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IEBJBCIMBDM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IEBJBCIMBDM);
		}
		if (BHJFHKNNFHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHJFHKNNFHO);
		}
		num += GNLIAMDGJOG.CalculateSize(EAHLFKDCPIH);
		if (LJENIPPOOHC)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CPLDBCPDIDO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEBJBCIMBDM != FAGMGGJEEDO.IEBJBCIMBDM)
		{
			return false;
		}
		if (BHJFHKNNFHO != FAGMGGJEEDO.BHJFHKNNFHO)
		{
			return false;
		}
		if (!GNLIAMDGJOG.Equals(FAGMGGJEEDO.GNLIAMDGJOG))
		{
			return false;
		}
		if (LJENIPPOOHC != FAGMGGJEEDO.LJENIPPOOHC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
