using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PJPMDHKFKGI : IMessage<PJPMDHKFKGI>, IMessage, IEquatable<PJPMDHKFKGI>, IDeepCloneable<PJPMDHKFKGI>, IBufferMessage
{
	private static readonly MessageParser<PJPMDHKFKGI> MMNJJHHIGGP = new MessageParser<PJPMDHKFKGI>(() => new PJPMDHKFKGI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JEJOFPHOHPK = 1;

	private static readonly FieldCodec<LBLBDBAFGHJ> CDAAMHDFHCH = FieldCodec.ForMessage(10u, LBLBDBAFGHJ.IDHIIDONIOL);

	private readonly RepeatedField<LBLBDBAFGHJ> MKOEDNIJMPJ = new RepeatedField<LBLBDBAFGHJ>();

	public const int KJFOOKFFDFD = 3;

	private static readonly FieldCodec<JBMJMNPPDMM> JGADCGNOBCP = FieldCodec.ForMessage(26u, JBMJMNPPDMM.IDHIIDONIOL);

	private readonly RepeatedField<JBMJMNPPDMM> OAMMFNMAGOM = new RepeatedField<JBMJMNPPDMM>();

	public const int ILOJLGNHEMD = 4;

	private uint FFCBAHGMLBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PJPMDHKFKGI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<LBLBDBAFGHJ> ALDJHHFBDJF => MKOEDNIJMPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JBMJMNPPDMM> FIJJLHMMFCD => OAMMFNMAGOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DKNDMDDOHPM
	{
		get
		{
			return FFCBAHGMLBB;
		}
		set
		{
			FFCBAHGMLBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MKOEDNIJMPJ.GetHashCode();
		num ^= OAMMFNMAGOM.GetHashCode();
		if (DKNDMDDOHPM != 0)
		{
			num ^= DKNDMDDOHPM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PJPMDHKFKGI Clone()
	{
		return new PJPMDHKFKGI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MKOEDNIJMPJ.CalculateSize(CDAAMHDFHCH);
		num += OAMMFNMAGOM.CalculateSize(JGADCGNOBCP);
		if (DKNDMDDOHPM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DKNDMDDOHPM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				MKOEDNIJMPJ.AddEntriesFrom(ref NJLELAOLJLP, CDAAMHDFHCH);
				break;
			case 26u:
				OAMMFNMAGOM.AddEntriesFrom(ref NJLELAOLJLP, JGADCGNOBCP);
				break;
			case 32u:
				DKNDMDDOHPM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MKOEDNIJMPJ.WriteTo(ref PIDKCNDGKEF, CDAAMHDFHCH);
		OAMMFNMAGOM.WriteTo(ref PIDKCNDGKEF, JGADCGNOBCP);
		if (DKNDMDDOHPM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DKNDMDDOHPM);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PJPMDHKFKGI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PJPMDHKFKGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MKOEDNIJMPJ.Equals(FAGMGGJEEDO.MKOEDNIJMPJ))
		{
			return false;
		}
		if (!OAMMFNMAGOM.Equals(FAGMGGJEEDO.OAMMFNMAGOM))
		{
			return false;
		}
		if (DKNDMDDOHPM != FAGMGGJEEDO.DKNDMDDOHPM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PJPMDHKFKGI(PJPMDHKFKGI FAGMGGJEEDO)
		: this()
	{
		MKOEDNIJMPJ = FAGMGGJEEDO.MKOEDNIJMPJ.Clone();
		OAMMFNMAGOM = FAGMGGJEEDO.OAMMFNMAGOM.Clone();
		FFCBAHGMLBB = FAGMGGJEEDO.FFCBAHGMLBB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PJPMDHKFKGI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PJPMDHKFKGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MKOEDNIJMPJ.Add(FAGMGGJEEDO.MKOEDNIJMPJ);
			OAMMFNMAGOM.Add(FAGMGGJEEDO.OAMMFNMAGOM);
			if (FAGMGGJEEDO.DKNDMDDOHPM != 0)
			{
				DKNDMDDOHPM = FAGMGGJEEDO.DKNDMDDOHPM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
