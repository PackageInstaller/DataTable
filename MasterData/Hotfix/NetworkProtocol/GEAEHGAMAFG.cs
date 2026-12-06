using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GEAEHGAMAFG : IMessage<GEAEHGAMAFG>, IMessage, IEquatable<GEAEHGAMAFG>, IDeepCloneable<GEAEHGAMAFG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GEAEHGAMAFG> MMNJJHHIGGP = new MessageParser<GEAEHGAMAFG>(() => new GEAEHGAMAFG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int LHIFNNNOGNE = 2;

	private static readonly FieldCodec<uint> JGHEJGBHOFF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PLNLFFCOFFC = new RepeatedField<uint>();

	public const int PEIDPKFMIFN = 3;

	private uint PBPEKFJFPPA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GEAEHGAMAFG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FNBBNBMIJLN => PLNLFFCOFFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ANJCNFKHFHD
	{
		get
		{
			return PBPEKFJFPPA;
		}
		set
		{
			PBPEKFJFPPA = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 21989u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		num ^= PLNLFFCOFFC.GetHashCode();
		if (ANJCNFKHFHD != 0)
		{
			num ^= ANJCNFKHFHD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEAEHGAMAFG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEAEHGAMAFG(GEAEHGAMAFG FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		PLNLFFCOFFC = FAGMGGJEEDO.PLNLFFCOFFC.Clone();
		PBPEKFJFPPA = FAGMGGJEEDO.PBPEKFJFPPA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEAEHGAMAFG Clone()
	{
		return new GEAEHGAMAFG(this);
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PLNLFFCOFFC.AddEntriesFrom(ref NJLELAOLJLP, JGHEJGBHOFF);
				break;
			case 24u:
				ANJCNFKHFHD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		PLNLFFCOFFC.WriteTo(ref PIDKCNDGKEF, JGHEJGBHOFF);
		if (ANJCNFKHFHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ANJCNFKHFHD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GEAEHGAMAFG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		num += PLNLFFCOFFC.CalculateSize(JGHEJGBHOFF);
		if (ANJCNFKHFHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ANJCNFKHFHD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public void MergeFrom(GEAEHGAMAFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			PLNLFFCOFFC.Add(FAGMGGJEEDO.PLNLFFCOFFC);
			if (FAGMGGJEEDO.ANJCNFKHFHD != 0)
			{
				ANJCNFKHFHD = FAGMGGJEEDO.ANJCNFKHFHD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GEAEHGAMAFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (!PLNLFFCOFFC.Equals(FAGMGGJEEDO.PLNLFFCOFFC))
		{
			return false;
		}
		if (ANJCNFKHFHD != FAGMGGJEEDO.ANJCNFKHFHD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
