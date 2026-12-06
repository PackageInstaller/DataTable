using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PEKEBCBCFBB : IMessage<PEKEBCBCFBB>, IMessage, IEquatable<PEKEBCBCFBB>, IDeepCloneable<PEKEBCBCFBB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PEKEBCBCFBB> MMNJJHHIGGP = new MessageParser<PEKEBCBCFBB>(() => new PEKEBCBCFBB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHIFMDKICNB = 1;

	private uint NEBEOEIEGAI;

	public const int MJJJHLEMMKO = 2;

	private uint GHNMADNKKGI;

	public const int FBOAPIEAGBB = 3;

	private static readonly FieldCodec<uint> OIFDBMGKEOL = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DDPFEBKLNBL = new RepeatedField<uint>();

	public const int PAOPEBLLPMM = 4;

	private double AENPELCAKEJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PEKEBCBCFBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => KittycafeV2Reflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IJAGBLAGNNJ
	{
		get
		{
			return GHNMADNKKGI;
		}
		set
		{
			GHNMADNKKGI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GINMNHLIDDD => DDPFEBKLNBL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double BAJAODKNKLN
	{
		get
		{
			return AENPELCAKEJ;
		}
		set
		{
			AENPELCAKEJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PEKEBCBCFBB(PEKEBCBCFBB FAGMGGJEEDO)
		: this()
	{
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		GHNMADNKKGI = FAGMGGJEEDO.GHNMADNKKGI;
		DDPFEBKLNBL = FAGMGGJEEDO.DDPFEBKLNBL.Clone();
		AENPELCAKEJ = FAGMGGJEEDO.AENPELCAKEJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PEKEBCBCFBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (IJAGBLAGNNJ != FAGMGGJEEDO.IJAGBLAGNNJ)
		{
			return false;
		}
		if (!DDPFEBKLNBL.Equals(FAGMGGJEEDO.DDPFEBKLNBL))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(BAJAODKNKLN, FAGMGGJEEDO.BAJAODKNKLN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IJAGBLAGNNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				DDPFEBKLNBL.AddEntriesFrom(ref NJLELAOLJLP, OIFDBMGKEOL);
				break;
			case 33u:
				BAJAODKNKLN = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		if (IJAGBLAGNNJ != 0)
		{
			num ^= IJAGBLAGNNJ.GetHashCode();
		}
		num ^= DDPFEBKLNBL.GetHashCode();
		if (BAJAODKNKLN != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(BAJAODKNKLN);
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEKEBCBCFBB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PEKEBCBCFBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
			{
				FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
			}
			if (FAGMGGJEEDO.IJAGBLAGNNJ != 0)
			{
				IJAGBLAGNNJ = FAGMGGJEEDO.IJAGBLAGNNJ;
			}
			DDPFEBKLNBL.Add(FAGMGGJEEDO.DDPFEBKLNBL);
			if (FAGMGGJEEDO.BAJAODKNKLN != 0.0)
			{
				BAJAODKNKLN = FAGMGGJEEDO.BAJAODKNKLN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEKEBCBCFBB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEKEBCBCFBB Clone()
	{
		return new PEKEBCBCFBB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 23152u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (IJAGBLAGNNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IJAGBLAGNNJ);
		}
		DDPFEBKLNBL.WriteTo(ref PIDKCNDGKEF, OIFDBMGKEOL);
		if (BAJAODKNKLN != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(BAJAODKNKLN);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FHIJJKLFAHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		if (IJAGBLAGNNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJAGBLAGNNJ);
		}
		num += DDPFEBKLNBL.CalculateSize(OIFDBMGKEOL);
		if (BAJAODKNKLN != 0.0)
		{
			num += 9;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
