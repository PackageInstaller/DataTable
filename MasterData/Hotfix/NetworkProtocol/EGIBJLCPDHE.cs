using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EGIBJLCPDHE : IMessage<EGIBJLCPDHE>, IMessage, IEquatable<EGIBJLCPDHE>, IDeepCloneable<EGIBJLCPDHE>, IBufferMessage
{
	private static readonly MessageParser<EGIBJLCPDHE> MMNJJHHIGGP = new MessageParser<EGIBJLCPDHE>(() => new EGIBJLCPDHE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPGLOHMMIII = 1;

	private uint PCOKJCMEKPM;

	public const int FGMOKHLPGAN = 2;

	private uint NPHOLCKDGAI;

	public const int PNCNHFMCDKE = 3;

	private static readonly FieldCodec<uint> ALMPACKNBLG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OCILGLAKACH = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EGIBJLCPDHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MPBGKOFLLMF.AJBGJDMNCDO.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BDECDKOIEJO
	{
		get
		{
			return PCOKJCMEKPM;
		}
		set
		{
			PCOKJCMEKPM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JBFFFHKHABL
	{
		get
		{
			return NPHOLCKDGAI;
		}
		set
		{
			NPHOLCKDGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> HKIFHPOCONP => OCILGLAKACH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EGIBJLCPDHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
		{
			return false;
		}
		if (JBFFFHKHABL != FAGMGGJEEDO.JBFFFHKHABL)
		{
			return false;
		}
		if (!OCILGLAKACH.Equals(FAGMGGJEEDO.OCILGLAKACH))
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
			case 8u:
				BDECDKOIEJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JBFFFHKHABL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				OCILGLAKACH.AddEntriesFrom(ref NJLELAOLJLP, ALMPACKNBLG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGIBJLCPDHE(EGIBJLCPDHE FAGMGGJEEDO)
		: this()
	{
		PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
		NPHOLCKDGAI = FAGMGGJEEDO.NPHOLCKDGAI;
		OCILGLAKACH = FAGMGGJEEDO.OCILGLAKACH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EGIBJLCPDHE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGIBJLCPDHE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EGIBJLCPDHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDECDKOIEJO != 0)
			{
				BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
			}
			if (FAGMGGJEEDO.JBFFFHKHABL != 0)
			{
				JBFFFHKHABL = FAGMGGJEEDO.JBFFFHKHABL;
			}
			OCILGLAKACH.Add(FAGMGGJEEDO.OCILGLAKACH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BDECDKOIEJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDECDKOIEJO);
		}
		if (JBFFFHKHABL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JBFFFHKHABL);
		}
		num += OCILGLAKACH.CalculateSize(ALMPACKNBLG);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EGIBJLCPDHE Clone()
	{
		return new EGIBJLCPDHE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BDECDKOIEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BDECDKOIEJO);
		}
		if (JBFFFHKHABL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JBFFFHKHABL);
		}
		OCILGLAKACH.WriteTo(ref PIDKCNDGKEF, ALMPACKNBLG);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BDECDKOIEJO != 0)
		{
			num ^= BDECDKOIEJO.GetHashCode();
		}
		if (JBFFFHKHABL != 0)
		{
			num ^= JBFFFHKHABL.GetHashCode();
		}
		num ^= OCILGLAKACH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
