using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DJIDBDIINMN : IMessage<DJIDBDIINMN>, IMessage, IEquatable<DJIDBDIINMN>, IDeepCloneable<DJIDBDIINMN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DJIDBDIINMN> MMNJJHHIGGP = new MessageParser<DJIDBDIINMN>(() => new DJIDBDIINMN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CEGGAMCNOOM = 2;

	private static readonly FieldCodec<uint> LJONJOPCAEB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PLKLDBONGMB = new RepeatedField<uint>();

	public const int DJPPGGMDMHA = 3;

	private bool PPAMPHFJKEE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DJIDBDIINMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CDOBFIIKILP => PLKLDBONGMB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool JMGBPHJKAFO
	{
		get
		{
			return PPAMPHFJKEE;
		}
		set
		{
			PPAMPHFJKEE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		PLKLDBONGMB.WriteTo(ref PIDKCNDGKEF, LJONJOPCAEB);
		if (JMGBPHJKAFO)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(JMGBPHJKAFO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= PLKLDBONGMB.GetHashCode();
		if (JMGBPHJKAFO)
		{
			num ^= JMGBPHJKAFO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += PLKLDBONGMB.CalculateSize(LJONJOPCAEB);
		if (JMGBPHJKAFO)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DJIDBDIINMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!PLKLDBONGMB.Equals(FAGMGGJEEDO.PLKLDBONGMB))
		{
			return false;
		}
		if (JMGBPHJKAFO != FAGMGGJEEDO.JMGBPHJKAFO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22064u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJIDBDIINMN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DJIDBDIINMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			PLKLDBONGMB.Add(FAGMGGJEEDO.PLKLDBONGMB);
			if (FAGMGGJEEDO.JMGBPHJKAFO)
			{
				JMGBPHJKAFO = FAGMGGJEEDO.JMGBPHJKAFO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PLKLDBONGMB.AddEntriesFrom(ref NJLELAOLJLP, LJONJOPCAEB);
				break;
			case 24u:
				JMGBPHJKAFO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJIDBDIINMN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DJIDBDIINMN Clone()
	{
		return new DJIDBDIINMN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DJIDBDIINMN(DJIDBDIINMN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PLKLDBONGMB = FAGMGGJEEDO.PLKLDBONGMB.Clone();
		PPAMPHFJKEE = FAGMGGJEEDO.PPAMPHFJKEE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
