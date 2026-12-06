using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BELNHMPKJFP : IMessage<BELNHMPKJFP>, IMessage, IEquatable<BELNHMPKJFP>, IDeepCloneable<BELNHMPKJFP>, IBufferMessage
{
	private static readonly MessageParser<BELNHMPKJFP> MMNJJHHIGGP = new MessageParser<BELNHMPKJFP>(() => new BELNHMPKJFP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BHBILGCPDOI = 1;

	private uint NFDGNFMNNOJ;

	public const int PFLHKMKEIPJ = 2;

	private static readonly FieldCodec<LIPICCADAFM> EICDNHIGGNL = FieldCodec.ForMessage(18u, LIPICCADAFM.IDHIIDONIOL);

	private readonly RepeatedField<LIPICCADAFM> NIHGCGJIOPB = new RepeatedField<LIPICCADAFM>();

	public const int IMKMDIPANIK = 3;

	private CDFOKHHGKIP NNDCCGBBFBC;

	public const int EMDADINIINC = 4;

	private uint OIFPENGBOMD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BELNHMPKJFP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LPMEMDJCHND
	{
		get
		{
			return NFDGNFMNNOJ;
		}
		set
		{
			NFDGNFMNNOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LIPICCADAFM> NMDEIGADJOP => NIHGCGJIOPB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CDFOKHHGKIP MCBFJEEHPMN
	{
		get
		{
			return NNDCCGBBFBC;
		}
		set
		{
			NNDCCGBBFBC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GACJKHJPMAC
	{
		get
		{
			return OIFPENGBOMD;
		}
		set
		{
			OIFPENGBOMD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BELNHMPKJFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LPMEMDJCHND != 0)
		{
			LPMEMDJCHND = FAGMGGJEEDO.LPMEMDJCHND;
		}
		NIHGCGJIOPB.Add(FAGMGGJEEDO.NIHGCGJIOPB);
		if (FAGMGGJEEDO.NNDCCGBBFBC != null)
		{
			if (NNDCCGBBFBC == null)
			{
				MCBFJEEHPMN = new CDFOKHHGKIP();
			}
			MCBFJEEHPMN.MergeFrom(FAGMGGJEEDO.MCBFJEEHPMN);
		}
		if (FAGMGGJEEDO.GACJKHJPMAC != 0)
		{
			GACJKHJPMAC = FAGMGGJEEDO.GACJKHJPMAC;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BELNHMPKJFP Clone()
	{
		return new BELNHMPKJFP(this);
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
				LPMEMDJCHND = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NIHGCGJIOPB.AddEntriesFrom(ref NJLELAOLJLP, EICDNHIGGNL);
				break;
			case 26u:
				if (NNDCCGBBFBC == null)
				{
					MCBFJEEHPMN = new CDFOKHHGKIP();
				}
				NJLELAOLJLP.ReadMessage(MCBFJEEHPMN);
				break;
			case 32u:
				GACJKHJPMAC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LPMEMDJCHND != 0)
		{
			num ^= LPMEMDJCHND.GetHashCode();
		}
		num ^= NIHGCGJIOPB.GetHashCode();
		if (NNDCCGBBFBC != null)
		{
			num ^= MCBFJEEHPMN.GetHashCode();
		}
		if (GACJKHJPMAC != 0)
		{
			num ^= GACJKHJPMAC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BELNHMPKJFP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPMEMDJCHND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LPMEMDJCHND);
		}
		NIHGCGJIOPB.WriteTo(ref PIDKCNDGKEF, EICDNHIGGNL);
		if (NNDCCGBBFBC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MCBFJEEHPMN);
		}
		if (GACJKHJPMAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GACJKHJPMAC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BELNHMPKJFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LPMEMDJCHND != FAGMGGJEEDO.LPMEMDJCHND)
		{
			return false;
		}
		if (!NIHGCGJIOPB.Equals(FAGMGGJEEDO.NIHGCGJIOPB))
		{
			return false;
		}
		if (!object.Equals(MCBFJEEHPMN, FAGMGGJEEDO.MCBFJEEHPMN))
		{
			return false;
		}
		if (GACJKHJPMAC != FAGMGGJEEDO.GACJKHJPMAC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BELNHMPKJFP(BELNHMPKJFP FAGMGGJEEDO)
		: this()
	{
		NFDGNFMNNOJ = FAGMGGJEEDO.NFDGNFMNNOJ;
		NIHGCGJIOPB = FAGMGGJEEDO.NIHGCGJIOPB.Clone();
		NNDCCGBBFBC = ((FAGMGGJEEDO.NNDCCGBBFBC != null) ? FAGMGGJEEDO.NNDCCGBBFBC.Clone() : null);
		OIFPENGBOMD = FAGMGGJEEDO.OIFPENGBOMD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LPMEMDJCHND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPMEMDJCHND);
		}
		num += NIHGCGJIOPB.CalculateSize(EICDNHIGGNL);
		if (NNDCCGBBFBC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCBFJEEHPMN);
		}
		if (GACJKHJPMAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GACJKHJPMAC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BELNHMPKJFP()
	{
	}
}
