using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LAONMGCHOKP : IMessage<LAONMGCHOKP>, IMessage, IEquatable<LAONMGCHOKP>, IDeepCloneable<LAONMGCHOKP>, IBufferMessage
{
	private static readonly MessageParser<LAONMGCHOKP> MMNJJHHIGGP = new MessageParser<LAONMGCHOKP>(() => new LAONMGCHOKP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BHBILGCPDOI = 1;

	private uint NFDGNFMNNOJ;

	public const int GFJEJGEJGFG = 2;

	private static readonly FieldCodec<LMNMOFMDKGN> EHGCMINJJDJ = FieldCodec.ForMessage(18u, LMNMOFMDKGN.IDHIIDONIOL);

	private readonly RepeatedField<LMNMOFMDKGN> IKGKKHNMAPP = new RepeatedField<LMNMOFMDKGN>();

	public const int IMKMDIPANIK = 3;

	private CDFOKHHGKIP NNDCCGBBFBC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LAONMGCHOKP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(15);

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
	public RepeatedField<LMNMOFMDKGN> LGGHKAONLII => IKGKKHNMAPP;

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
	public LAONMGCHOKP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAONMGCHOKP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LAONMGCHOKP(LAONMGCHOKP FAGMGGJEEDO)
		: this()
	{
		NFDGNFMNNOJ = FAGMGGJEEDO.NFDGNFMNNOJ;
		IKGKKHNMAPP = FAGMGGJEEDO.IKGKKHNMAPP.Clone();
		NNDCCGBBFBC = ((FAGMGGJEEDO.NNDCCGBBFBC != null) ? FAGMGGJEEDO.NNDCCGBBFBC.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (LPMEMDJCHND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPMEMDJCHND);
		}
		num += IKGKKHNMAPP.CalculateSize(EHGCMINJJDJ);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LAONMGCHOKP Clone()
	{
		return new LAONMGCHOKP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(LAONMGCHOKP FAGMGGJEEDO)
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
		if (!IKGKKHNMAPP.Equals(FAGMGGJEEDO.IKGKKHNMAPP))
		{
			return false;
		}
		if (!object.Equals(MCBFJEEHPMN, FAGMGGJEEDO.MCBFJEEHPMN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(LAONMGCHOKP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LPMEMDJCHND != 0)
		{
			LPMEMDJCHND = FAGMGGJEEDO.LPMEMDJCHND;
		}
		IKGKKHNMAPP.Add(FAGMGGJEEDO.IKGKKHNMAPP);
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
				LPMEMDJCHND = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IKGKKHNMAPP.AddEntriesFrom(ref NJLELAOLJLP, EHGCMINJJDJ);
				break;
			case 26u:
				if (NNDCCGBBFBC == null)
				{
					MCBFJEEHPMN = new CDFOKHHGKIP();
				}
				NJLELAOLJLP.ReadMessage(MCBFJEEHPMN);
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LPMEMDJCHND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LPMEMDJCHND);
		}
		IKGKKHNMAPP.WriteTo(ref PIDKCNDGKEF, EHGCMINJJDJ);
		if (NNDCCGBBFBC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MCBFJEEHPMN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		num ^= IKGKKHNMAPP.GetHashCode();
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
}
