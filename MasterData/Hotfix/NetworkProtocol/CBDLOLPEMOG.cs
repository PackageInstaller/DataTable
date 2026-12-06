using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CBDLOLPEMOG : IMessage<CBDLOLPEMOG>, IMessage, IEquatable<CBDLOLPEMOG>, IDeepCloneable<CBDLOLPEMOG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CBDLOLPEMOG> MMNJJHHIGGP = new MessageParser<CBDLOLPEMOG>(() => new CBDLOLPEMOG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNNHCMKOKLM = 1;

	private bool FMEBOCHPAEJ;

	public const int GACMFIOLJJG = 2;

	private static readonly FieldCodec<uint> BLFEGKFOFPB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> IDCJMMDHOOJ = new RepeatedField<uint>();

	public const int NAJLGOEONOL = 3;

	private uint DFOJPCAPHKO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CBDLOLPEMOG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(193);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DFFGJGECAGO
	{
		get
		{
			return FMEBOCHPAEJ;
		}
		set
		{
			FMEBOCHPAEJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CGNPBHKFMIK => IDCJMMDHOOJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NJDKFHALFAA
	{
		get
		{
			return DFOJPCAPHKO;
		}
		set
		{
			DFOJPCAPHKO = value;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CBDLOLPEMOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DFFGJGECAGO)
			{
				DFFGJGECAGO = FAGMGGJEEDO.DFFGJGECAGO;
			}
			IDCJMMDHOOJ.Add(FAGMGGJEEDO.IDCJMMDHOOJ);
			if (FAGMGGJEEDO.NJDKFHALFAA != 0)
			{
				NJDKFHALFAA = FAGMGGJEEDO.NJDKFHALFAA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBDLOLPEMOG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DFFGJGECAGO)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(DFFGJGECAGO);
		}
		IDCJMMDHOOJ.WriteTo(ref PIDKCNDGKEF, BLFEGKFOFPB);
		if (NJDKFHALFAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NJDKFHALFAA);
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
				DFFGJGECAGO = NJLELAOLJLP.ReadBool();
				break;
			case 16u:
			case 18u:
				IDCJMMDHOOJ.AddEntriesFrom(ref NJLELAOLJLP, BLFEGKFOFPB);
				break;
			case 24u:
				NJDKFHALFAA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CBDLOLPEMOG(CBDLOLPEMOG FAGMGGJEEDO)
		: this()
	{
		FMEBOCHPAEJ = FAGMGGJEEDO.FMEBOCHPAEJ;
		IDCJMMDHOOJ = FAGMGGJEEDO.IDCJMMDHOOJ.Clone();
		DFOJPCAPHKO = FAGMGGJEEDO.DFOJPCAPHKO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DFFGJGECAGO)
		{
			num ^= DFFGJGECAGO.GetHashCode();
		}
		num ^= IDCJMMDHOOJ.GetHashCode();
		if (NJDKFHALFAA != 0)
		{
			num ^= NJDKFHALFAA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CBDLOLPEMOG Clone()
	{
		return new CBDLOLPEMOG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CBDLOLPEMOG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DFFGJGECAGO != FAGMGGJEEDO.DFFGJGECAGO)
		{
			return false;
		}
		if (!IDCJMMDHOOJ.Equals(FAGMGGJEEDO.IDCJMMDHOOJ))
		{
			return false;
		}
		if (NJDKFHALFAA != FAGMGGJEEDO.NJDKFHALFAA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29198u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBDLOLPEMOG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DFFGJGECAGO)
		{
			num += 2;
		}
		num += IDCJMMDHOOJ.CalculateSize(BLFEGKFOFPB);
		if (NJDKFHALFAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJDKFHALFAA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
