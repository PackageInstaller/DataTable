using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IMNMPNCHLBG : IMessage<IMNMPNCHLBG>, IMessage, IEquatable<IMNMPNCHLBG>, IDeepCloneable<IMNMPNCHLBG>, IBufferMessage
{
	private static readonly MessageParser<IMNMPNCHLBG> MMNJJHHIGGP = new MessageParser<IMNMPNCHLBG>(() => new IMNMPNCHLBG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LAJALFJENKH = 1;

	private uint PIHDDFKBLJN;

	public const int NBEDJHGLICA = 2;

	private CAEGLBFAMDG AKMCAOAKOPC;

	public const int JAKMNIPIOBC = 3;

	private static readonly FieldCodec<GBFPBLJIDCP> AKPHDJALOPN = FieldCodec.ForMessage(26u, GBFPBLJIDCP.IDHIIDONIOL);

	private readonly RepeatedField<GBFPBLJIDCP> BHEGPHHJNPP = new RepeatedField<GBFPBLJIDCP>();

	public const int JCPFIHABGJF = 4;

	private long EBCFFIJJPBG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IMNMPNCHLBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => HighPvpReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAEGLBFAMDG DLKHDPHKFON
	{
		get
		{
			return AKMCAOAKOPC;
		}
		set
		{
			AKMCAOAKOPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GBFPBLJIDCP> LGCHOCFKNFG => BHEGPHHJNPP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IMNMPNCHLBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (!object.Equals(DLKHDPHKFON, FAGMGGJEEDO.DLKHDPHKFON))
		{
			return false;
		}
		if (!BHEGPHHJNPP.Equals(FAGMGGJEEDO.BHEGPHHJNPP))
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (AKMCAOAKOPC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DLKHDPHKFON);
		}
		BHEGPHHJNPP.WriteTo(ref PIDKCNDGKEF, AKPHDJALOPN);
		if (FMGBEOFMIDM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(FMGBEOFMIDM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMNMPNCHLBG Clone()
	{
		return new IMNMPNCHLBG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IMNMPNCHLBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.AKMCAOAKOPC != null)
		{
			if (AKMCAOAKOPC == null)
			{
				DLKHDPHKFON = new CAEGLBFAMDG();
			}
			DLKHDPHKFON.MergeFrom(FAGMGGJEEDO.DLKHDPHKFON);
		}
		BHEGPHHJNPP.Add(FAGMGGJEEDO.BHEGPHHJNPP);
		if (FAGMGGJEEDO.FMGBEOFMIDM != 0L)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IMNMPNCHLBG(IMNMPNCHLBG FAGMGGJEEDO)
		: this()
	{
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		AKMCAOAKOPC = ((FAGMGGJEEDO.AKMCAOAKOPC != null) ? FAGMGGJEEDO.AKMCAOAKOPC.Clone() : null);
		BHEGPHHJNPP = FAGMGGJEEDO.BHEGPHHJNPP.Clone();
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (AKMCAOAKOPC == null)
				{
					DLKHDPHKFON = new CAEGLBFAMDG();
				}
				NJLELAOLJLP.ReadMessage(DLKHDPHKFON);
				break;
			case 26u:
				BHEGPHHJNPP.AddEntriesFrom(ref NJLELAOLJLP, AKPHDJALOPN);
				break;
			case 32u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IMNMPNCHLBG()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMNMPNCHLBG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (AKMCAOAKOPC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLKHDPHKFON);
		}
		num += BHEGPHHJNPP.CalculateSize(AKPHDJALOPN);
		if (FMGBEOFMIDM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FMGBEOFMIDM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (AKMCAOAKOPC != null)
		{
			num ^= DLKHDPHKFON.GetHashCode();
		}
		num ^= BHEGPHHJNPP.GetHashCode();
		if (FMGBEOFMIDM != 0L)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
