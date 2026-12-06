using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BDKIJFDBPLK : IMessage<BDKIJFDBPLK>, IMessage, IEquatable<BDKIJFDBPLK>, IDeepCloneable<BDKIJFDBPLK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BDKIJFDBPLK> MMNJJHHIGGP = new MessageParser<BDKIJFDBPLK>(() => new BDKIJFDBPLK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HNBACMEKJNK = 1;

	private GDMJGFANEAM HEFJJNCLMCC;

	public const int BADHNPBLCED = 2;

	private uint LJCIAGCAIDH;

	public const int EKKDKBDEMCM = 3;

	private uint GFILHINHPKD;

	public const int LGNNCMDMNOJ = 4;

	private static readonly FieldCodec<uint> DAMMPOBILNA = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PIIDICCOOMI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BDKIJFDBPLK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDMJGFANEAM LKFDNAABKHC
	{
		get
		{
			return HEFJJNCLMCC;
		}
		set
		{
			HEFJJNCLMCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KCLNHFELMPA
	{
		get
		{
			return LJCIAGCAIDH;
		}
		set
		{
			LJCIAGCAIDH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KAAJGHLDADN
	{
		get
		{
			return GFILHINHPKD;
		}
		set
		{
			GFILHINHPKD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FGJEIPOIONN => PIIDICCOOMI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HEFJJNCLMCC != null)
		{
			num ^= LKFDNAABKHC.GetHashCode();
		}
		if (KCLNHFELMPA != 0)
		{
			num ^= KCLNHFELMPA.GetHashCode();
		}
		if (KAAJGHLDADN != 0)
		{
			num ^= KAAJGHLDADN.GetHashCode();
		}
		num ^= PIIDICCOOMI.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BDKIJFDBPLK Clone()
	{
		return new BDKIJFDBPLK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDKIJFDBPLK(BDKIJFDBPLK FAGMGGJEEDO)
		: this()
	{
		HEFJJNCLMCC = ((FAGMGGJEEDO.HEFJJNCLMCC != null) ? FAGMGGJEEDO.HEFJJNCLMCC.Clone() : null);
		LJCIAGCAIDH = FAGMGGJEEDO.LJCIAGCAIDH;
		GFILHINHPKD = FAGMGGJEEDO.GFILHINHPKD;
		PIIDICCOOMI = FAGMGGJEEDO.PIIDICCOOMI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HEFJJNCLMCC != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(LKFDNAABKHC);
		}
		if (KCLNHFELMPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KCLNHFELMPA);
		}
		if (KAAJGHLDADN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KAAJGHLDADN);
		}
		PIIDICCOOMI.WriteTo(ref PIDKCNDGKEF, DAMMPOBILNA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HEFJJNCLMCC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LKFDNAABKHC);
		}
		if (KCLNHFELMPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCLNHFELMPA);
		}
		if (KAAJGHLDADN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAAJGHLDADN);
		}
		num += PIIDICCOOMI.CalculateSize(DAMMPOBILNA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BDKIJFDBPLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HEFJJNCLMCC != null)
		{
			if (HEFJJNCLMCC == null)
			{
				LKFDNAABKHC = new GDMJGFANEAM();
			}
			LKFDNAABKHC.MergeFrom(FAGMGGJEEDO.LKFDNAABKHC);
		}
		if (FAGMGGJEEDO.KCLNHFELMPA != 0)
		{
			KCLNHFELMPA = FAGMGGJEEDO.KCLNHFELMPA;
		}
		if (FAGMGGJEEDO.KAAJGHLDADN != 0)
		{
			KAAJGHLDADN = FAGMGGJEEDO.KAAJGHLDADN;
		}
		PIIDICCOOMI.Add(FAGMGGJEEDO.PIIDICCOOMI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDKIJFDBPLK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BDKIJFDBPLK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(LKFDNAABKHC, FAGMGGJEEDO.LKFDNAABKHC))
		{
			return false;
		}
		if (KCLNHFELMPA != FAGMGGJEEDO.KCLNHFELMPA)
		{
			return false;
		}
		if (KAAJGHLDADN != FAGMGGJEEDO.KAAJGHLDADN)
		{
			return false;
		}
		if (!PIIDICCOOMI.Equals(FAGMGGJEEDO.PIIDICCOOMI))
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
			case 10u:
				if (HEFJJNCLMCC == null)
				{
					LKFDNAABKHC = new GDMJGFANEAM();
				}
				NJLELAOLJLP.ReadMessage(LKFDNAABKHC);
				break;
			case 16u:
				KCLNHFELMPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KAAJGHLDADN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				PIIDICCOOMI.AddEntriesFrom(ref NJLELAOLJLP, DAMMPOBILNA);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 26007u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BDKIJFDBPLK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
