using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class POGCJOPLNGB : IMessage<POGCJOPLNGB>, IMessage, IEquatable<POGCJOPLNGB>, IDeepCloneable<POGCJOPLNGB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<POGCJOPLNGB> MMNJJHHIGGP = new MessageParser<POGCJOPLNGB>(() => new POGCJOPLNGB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PMNJFJBCPOF = 1;

	private static readonly FieldCodec<uint> HAMLOEIKLOK = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> GMAEGAGBNEP = new RepeatedField<uint>();

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int DGPPMNHOCBI = 3;

	private uint MPOAJACGMEL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<POGCJOPLNGB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDishReflection.Descriptor.MessageTypes.get_Item(12);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> GMNOFFPKLPG => GMAEGAGBNEP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IBKNCJOEIAG
	{
		get
		{
			return MPOAJACGMEL;
		}
		set
		{
			MPOAJACGMEL = value;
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
	public POGCJOPLNGB Clone()
	{
		return new POGCJOPLNGB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(POGCJOPLNGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GMAEGAGBNEP.Add(FAGMGGJEEDO.GMAEGAGBNEP);
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.IBKNCJOEIAG != 0)
			{
				IBKNCJOEIAG = FAGMGGJEEDO.IBKNCJOEIAG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POGCJOPLNGB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				GMAEGAGBNEP.AddEntriesFrom(ref NJLELAOLJLP, HAMLOEIKLOK);
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IBKNCJOEIAG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(POGCJOPLNGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GMAEGAGBNEP.Equals(FAGMGGJEEDO.GMAEGAGBNEP))
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (IBKNCJOEIAG != FAGMGGJEEDO.IBKNCJOEIAG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29512u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POGCJOPLNGB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GMAEGAGBNEP.WriteTo(ref PIDKCNDGKEF, HAMLOEIKLOK);
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (IBKNCJOEIAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IBKNCJOEIAG);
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
		num ^= GMAEGAGBNEP.GetHashCode();
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (IBKNCJOEIAG != 0)
		{
			num ^= IBKNCJOEIAG.GetHashCode();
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
		num += GMAEGAGBNEP.CalculateSize(HAMLOEIKLOK);
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (IBKNCJOEIAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IBKNCJOEIAG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POGCJOPLNGB(POGCJOPLNGB FAGMGGJEEDO)
		: this()
	{
		GMAEGAGBNEP = FAGMGGJEEDO.GMAEGAGBNEP.Clone();
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MPOAJACGMEL = FAGMGGJEEDO.MPOAJACGMEL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
