using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class BLECJGJMKMM : IMessage<BLECJGJMKMM>, IMessage, IEquatable<BLECJGJMKMM>, IDeepCloneable<BLECJGJMKMM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BLECJGJMKMM> MMNJJHHIGGP = new MessageParser<BLECJGJMKMM>(() => new BLECJGJMKMM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DGJALFLEICB = 1;

	private static readonly FieldCodec<uint> LDKLIGGMDMM = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> NEHLNGAMIHM = new RepeatedField<uint>();

	public const int OEMNBEAJAHI = 2;

	private uint JIBDBINBDPO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BLECJGJMKMM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(89);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EODKKOCOGDF => NEHLNGAMIHM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BCHKCJMBCJF
	{
		get
		{
			return JIBDBINBDPO;
		}
		set
		{
			JIBDBINBDPO = value;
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
	public void MergeFrom(BLECJGJMKMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NEHLNGAMIHM.Add(FAGMGGJEEDO.NEHLNGAMIHM);
			if (FAGMGGJEEDO.BCHKCJMBCJF != 0)
			{
				BCHKCJMBCJF = FAGMGGJEEDO.BCHKCJMBCJF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10430u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NEHLNGAMIHM.GetHashCode();
		if (BCHKCJMBCJF != 0)
		{
			num ^= BCHKCJMBCJF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NEHLNGAMIHM.WriteTo(ref PIDKCNDGKEF, LDKLIGGMDMM);
		if (BCHKCJMBCJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BCHKCJMBCJF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLECJGJMKMM(BLECJGJMKMM FAGMGGJEEDO)
		: this()
	{
		NEHLNGAMIHM = FAGMGGJEEDO.NEHLNGAMIHM.Clone();
		JIBDBINBDPO = FAGMGGJEEDO.JIBDBINBDPO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLECJGJMKMM Clone()
	{
		return new BLECJGJMKMM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BLECJGJMKMM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BLECJGJMKMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NEHLNGAMIHM.Equals(FAGMGGJEEDO.NEHLNGAMIHM))
		{
			return false;
		}
		if (BCHKCJMBCJF != FAGMGGJEEDO.BCHKCJMBCJF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NEHLNGAMIHM.CalculateSize(LDKLIGGMDMM);
		if (BCHKCJMBCJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCHKCJMBCJF);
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
			case 8u:
			case 10u:
				NEHLNGAMIHM.AddEntriesFrom(ref NJLELAOLJLP, LDKLIGGMDMM);
				break;
			case 16u:
				BCHKCJMBCJF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLECJGJMKMM);
	}
}
