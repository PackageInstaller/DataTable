using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FECNKACBMPF : IMessage<FECNKACBMPF>, IMessage, IEquatable<FECNKACBMPF>, IDeepCloneable<FECNKACBMPF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FECNKACBMPF> MMNJJHHIGGP = new MessageParser<FECNKACBMPF>(() => new FECNKACBMPF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BJLKPLNFNCF = 1;

	private static readonly FieldCodec<uint> GMMPIFKJNFK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> CHEOGCEDCOC = new RepeatedField<uint>();

	public const int ANCKBDDLBAH = 2;

	private bool HCPDBCCPBPA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FECNKACBMPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(54);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> HLGOBEKGCCA => CHEOGCEDCOC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool PGGIPMNNIKI
	{
		get
		{
			return HCPDBCCPBPA;
		}
		set
		{
			HCPDBCCPBPA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
				CHEOGCEDCOC.AddEntriesFrom(ref NJLELAOLJLP, GMMPIFKJNFK);
				break;
			case 16u:
				PGGIPMNNIKI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FECNKACBMPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CHEOGCEDCOC.Add(FAGMGGJEEDO.CHEOGCEDCOC);
			if (FAGMGGJEEDO.PGGIPMNNIKI)
			{
				PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FECNKACBMPF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FECNKACBMPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CHEOGCEDCOC.Equals(FAGMGGJEEDO.CHEOGCEDCOC))
		{
			return false;
		}
		if (PGGIPMNNIKI != FAGMGGJEEDO.PGGIPMNNIKI)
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

	public uint KGGCAEPMFHB()
	{
		return 10329u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CHEOGCEDCOC.GetHashCode();
		if (PGGIPMNNIKI)
		{
			num ^= PGGIPMNNIKI.GetHashCode();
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
	public FECNKACBMPF()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FECNKACBMPF Clone()
	{
		return new FECNKACBMPF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FECNKACBMPF(FECNKACBMPF FAGMGGJEEDO)
		: this()
	{
		CHEOGCEDCOC = FAGMGGJEEDO.CHEOGCEDCOC.Clone();
		HCPDBCCPBPA = FAGMGGJEEDO.HCPDBCCPBPA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CHEOGCEDCOC.CalculateSize(GMMPIFKJNFK);
		if (PGGIPMNNIKI)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CHEOGCEDCOC.WriteTo(ref PIDKCNDGKEF, GMMPIFKJNFK);
		if (PGGIPMNNIKI)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(PGGIPMNNIKI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
