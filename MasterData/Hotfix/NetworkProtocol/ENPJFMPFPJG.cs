using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class ENPJFMPFPJG : IMessage<ENPJFMPFPJG>, IMessage, IEquatable<ENPJFMPFPJG>, IDeepCloneable<ENPJFMPFPJG>, IBufferMessage
{
	private static readonly MessageParser<ENPJFMPFPJG> MMNJJHHIGGP = new MessageParser<ENPJFMPFPJG>(() => new ENPJFMPFPJG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGOPABOGOMJ = 1;

	private uint EFELPCFJOKN;

	public const int BMBHCNIDLMK = 2;

	private long PEMACJECICJ;

	public const int PMCJCDGEONL = 3;

	private static readonly MapField<uint, JLDOAMFJNKG>.Codec LMHCBPIEMPI = new MapField<uint, JLDOAMFJNKG>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JLDOAMFJNKG.IDHIIDONIOL), 26u);

	private readonly MapField<uint, JLDOAMFJNKG> KMPIAKPNIMF = new MapField<uint, JLDOAMFJNKG>();

	public const int IMKMDIPANIK = 4;

	private CDFOKHHGKIP NNDCCGBBFBC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ENPJFMPFPJG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KJCMEPFCJDE
	{
		get
		{
			return EFELPCFJOKN;
		}
		set
		{
			EFELPCFJOKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KOELLACAGBB
	{
		get
		{
			return PEMACJECICJ;
		}
		set
		{
			PEMACJECICJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JLDOAMFJNKG> MHGAHHKJAFJ => KMPIAKPNIMF;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENPJFMPFPJG(ENPJFMPFPJG FAGMGGJEEDO)
		: this()
	{
		EFELPCFJOKN = FAGMGGJEEDO.EFELPCFJOKN;
		PEMACJECICJ = FAGMGGJEEDO.PEMACJECICJ;
		KMPIAKPNIMF = FAGMGGJEEDO.KMPIAKPNIMF.Clone();
		NNDCCGBBFBC = ((FAGMGGJEEDO.NNDCCGBBFBC != null) ? FAGMGGJEEDO.NNDCCGBBFBC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		return Equals(FAGMGGJEEDO as ENPJFMPFPJG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENPJFMPFPJG Clone()
	{
		return new ENPJFMPFPJG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJCMEPFCJDE != 0)
		{
			num ^= KJCMEPFCJDE.GetHashCode();
		}
		if (KOELLACAGBB != 0L)
		{
			num ^= KOELLACAGBB.GetHashCode();
		}
		num ^= MHGAHHKJAFJ.GetHashCode();
		if (NNDCCGBBFBC != null)
		{
			num ^= MCBFJEEHPMN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENPJFMPFPJG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ENPJFMPFPJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KJCMEPFCJDE != 0)
		{
			KJCMEPFCJDE = FAGMGGJEEDO.KJCMEPFCJDE;
		}
		if (FAGMGGJEEDO.KOELLACAGBB != 0L)
		{
			KOELLACAGBB = FAGMGGJEEDO.KOELLACAGBB;
		}
		KMPIAKPNIMF.Add(FAGMGGJEEDO.KMPIAKPNIMF);
		if (FAGMGGJEEDO.NNDCCGBBFBC != null)
		{
			if (NNDCCGBBFBC == null)
			{
				MCBFJEEHPMN = new CDFOKHHGKIP();
			}
			MCBFJEEHPMN.MergeFrom(FAGMGGJEEDO.MCBFJEEHPMN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KJCMEPFCJDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJCMEPFCJDE);
		}
		if (KOELLACAGBB != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(KOELLACAGBB);
		}
		KMPIAKPNIMF.WriteTo(ref PIDKCNDGKEF, LMHCBPIEMPI);
		if (NNDCCGBBFBC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MCBFJEEHPMN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				KJCMEPFCJDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KOELLACAGBB = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				KMPIAKPNIMF.AddEntriesFrom(ref NJLELAOLJLP, LMHCBPIEMPI);
				break;
			case 34u:
				if (NNDCCGBBFBC == null)
				{
					MCBFJEEHPMN = new CDFOKHHGKIP();
				}
				NJLELAOLJLP.ReadMessage(MCBFJEEHPMN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ENPJFMPFPJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJCMEPFCJDE != FAGMGGJEEDO.KJCMEPFCJDE)
		{
			return false;
		}
		if (KOELLACAGBB != FAGMGGJEEDO.KOELLACAGBB)
		{
			return false;
		}
		if (!MHGAHHKJAFJ.Equals(FAGMGGJEEDO.MHGAHHKJAFJ))
		{
			return false;
		}
		if (!object.Equals(MCBFJEEHPMN, FAGMGGJEEDO.MCBFJEEHPMN))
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
		if (KJCMEPFCJDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCMEPFCJDE);
		}
		if (KOELLACAGBB != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KOELLACAGBB);
		}
		num += KMPIAKPNIMF.CalculateSize(LMHCBPIEMPI);
		if (NNDCCGBBFBC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCBFJEEHPMN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
