using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class OJHFIDMIFDC : IMessage<OJHFIDMIFDC>, IMessage, IEquatable<OJHFIDMIFDC>, IDeepCloneable<OJHFIDMIFDC>, IBufferMessage
{
	private static readonly MessageParser<OJHFIDMIFDC> MMNJJHHIGGP = new MessageParser<OJHFIDMIFDC>(() => new OJHFIDMIFDC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JOALFDDBDPG = 1;

	private uint OFCNBECJFAD;

	public const int IDOPKJECLDC = 2;

	private static readonly FieldCodec<uint> PMLOHBIFNMM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> MADBOAOBKIJ = new RepeatedField<uint>();

	public const int EAKFFJDDFAC = 3;

	private static readonly FieldCodec<uint> JMNHHALNCID = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> LEFDKDJPAHP = new RepeatedField<uint>();

	public const int PDOMOGNOMGJ = 4;

	private uint EACDIIILGGL;

	public const int CFLDEFECDNE = 5;

	private uint CGMGGKHNBND;

	public const int FILDMENFPAJ = 6;

	private uint GPKLKNDFECF;

	public const int KNPLGCJIAMO = 7;

	private uint FNBDIEJNGMI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OJHFIDMIFDC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(124);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FFIKCAKIMMI
	{
		get
		{
			return OFCNBECJFAD;
		}
		set
		{
			OFCNBECJFAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MCKPIKMCOCC => MADBOAOBKIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EHFPPPNNFKM => LEFDKDJPAHP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AEMDKCEOGNN
	{
		get
		{
			return EACDIIILGGL;
		}
		set
		{
			EACDIIILGGL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ABEHCPCHJPL
	{
		get
		{
			return CGMGGKHNBND;
		}
		set
		{
			CGMGGKHNBND = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KHOINIIKAMF
	{
		get
		{
			return GPKLKNDFECF;
		}
		set
		{
			GPKLKNDFECF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FFIKCAKIMMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FFIKCAKIMMI);
		}
		MADBOAOBKIJ.WriteTo(ref PIDKCNDGKEF, PMLOHBIFNMM);
		LEFDKDJPAHP.WriteTo(ref PIDKCNDGKEF, JMNHHALNCID);
		if (AEMDKCEOGNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AEMDKCEOGNN);
		}
		if (ABEHCPCHJPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(ABEHCPCHJPL);
		}
		if (KHOINIIKAMF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(KHOINIIKAMF);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FFIKCAKIMMI != 0)
		{
			num ^= FFIKCAKIMMI.GetHashCode();
		}
		num ^= MADBOAOBKIJ.GetHashCode();
		num ^= LEFDKDJPAHP.GetHashCode();
		if (AEMDKCEOGNN != 0)
		{
			num ^= AEMDKCEOGNN.GetHashCode();
		}
		if (ABEHCPCHJPL != 0)
		{
			num ^= ABEHCPCHJPL.GetHashCode();
		}
		if (KHOINIIKAMF != 0)
		{
			num ^= KHOINIIKAMF.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJHFIDMIFDC);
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
				FFIKCAKIMMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				MADBOAOBKIJ.AddEntriesFrom(ref NJLELAOLJLP, PMLOHBIFNMM);
				break;
			case 24u:
			case 26u:
				LEFDKDJPAHP.AddEntriesFrom(ref NJLELAOLJLP, JMNHHALNCID);
				break;
			case 32u:
				AEMDKCEOGNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				ABEHCPCHJPL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				KHOINIIKAMF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJHFIDMIFDC Clone()
	{
		return new OJHFIDMIFDC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OJHFIDMIFDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FFIKCAKIMMI != 0)
			{
				FFIKCAKIMMI = FAGMGGJEEDO.FFIKCAKIMMI;
			}
			MADBOAOBKIJ.Add(FAGMGGJEEDO.MADBOAOBKIJ);
			LEFDKDJPAHP.Add(FAGMGGJEEDO.LEFDKDJPAHP);
			if (FAGMGGJEEDO.AEMDKCEOGNN != 0)
			{
				AEMDKCEOGNN = FAGMGGJEEDO.AEMDKCEOGNN;
			}
			if (FAGMGGJEEDO.ABEHCPCHJPL != 0)
			{
				ABEHCPCHJPL = FAGMGGJEEDO.ABEHCPCHJPL;
			}
			if (FAGMGGJEEDO.KHOINIIKAMF != 0)
			{
				KHOINIIKAMF = FAGMGGJEEDO.KHOINIIKAMF;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJHFIDMIFDC(OJHFIDMIFDC FAGMGGJEEDO)
		: this()
	{
		OFCNBECJFAD = FAGMGGJEEDO.OFCNBECJFAD;
		MADBOAOBKIJ = FAGMGGJEEDO.MADBOAOBKIJ.Clone();
		LEFDKDJPAHP = FAGMGGJEEDO.LEFDKDJPAHP.Clone();
		EACDIIILGGL = FAGMGGJEEDO.EACDIIILGGL;
		CGMGGKHNBND = FAGMGGJEEDO.CGMGGKHNBND;
		GPKLKNDFECF = FAGMGGJEEDO.GPKLKNDFECF;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OJHFIDMIFDC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FFIKCAKIMMI != FAGMGGJEEDO.FFIKCAKIMMI)
		{
			return false;
		}
		if (!MADBOAOBKIJ.Equals(FAGMGGJEEDO.MADBOAOBKIJ))
		{
			return false;
		}
		if (!LEFDKDJPAHP.Equals(FAGMGGJEEDO.LEFDKDJPAHP))
		{
			return false;
		}
		if (AEMDKCEOGNN != FAGMGGJEEDO.AEMDKCEOGNN)
		{
			return false;
		}
		if (ABEHCPCHJPL != FAGMGGJEEDO.ABEHCPCHJPL)
		{
			return false;
		}
		if (KHOINIIKAMF != FAGMGGJEEDO.KHOINIIKAMF)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OJHFIDMIFDC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FFIKCAKIMMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFIKCAKIMMI);
		}
		num += MADBOAOBKIJ.CalculateSize(PMLOHBIFNMM);
		num += LEFDKDJPAHP.CalculateSize(JMNHHALNCID);
		if (AEMDKCEOGNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEMDKCEOGNN);
		}
		if (ABEHCPCHJPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABEHCPCHJPL);
		}
		if (KHOINIIKAMF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHOINIIKAMF);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
