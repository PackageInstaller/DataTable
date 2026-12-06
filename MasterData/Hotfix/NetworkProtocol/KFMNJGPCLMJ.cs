using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KFMNJGPCLMJ : IMessage<KFMNJGPCLMJ>, IMessage, IEquatable<KFMNJGPCLMJ>, IDeepCloneable<KFMNJGPCLMJ>, IBufferMessage
{
	private static readonly MessageParser<KFMNJGPCLMJ> MMNJJHHIGGP = new MessageParser<KFMNJGPCLMJ>(() => new KFMNJGPCLMJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNDNFMEAFAB = 1;

	private string NCKJBHCMNFG = "";

	public const int GKNOAIEBKKJ = 2;

	private string KCBCHEDLCHA = "";

	public const int MBIPIEEMAEK = 3;

	private uint NHNNLJCHLHL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KFMNJGPCLMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(79);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string BENKBHDAPIC
	{
		get
		{
			return NCKJBHCMNFG;
		}
		set
		{
			NCKJBHCMNFG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string BEIOOCHKOHA
	{
		get
		{
			return KCBCHEDLCHA;
		}
		set
		{
			KCBCHEDLCHA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMKJGIGGBIF
	{
		get
		{
			return NHNNLJCHLHL;
		}
		set
		{
			NHNNLJCHLHL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BENKBHDAPIC.Length != 0)
		{
			num ^= BENKBHDAPIC.GetHashCode();
		}
		if (BEIOOCHKOHA.Length != 0)
		{
			num ^= BEIOOCHKOHA.GetHashCode();
		}
		if (OMKJGIGGBIF != 0)
		{
			num ^= OMKJGIGGBIF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KFMNJGPCLMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BENKBHDAPIC != FAGMGGJEEDO.BENKBHDAPIC)
		{
			return false;
		}
		if (BEIOOCHKOHA != FAGMGGJEEDO.BEIOOCHKOHA)
		{
			return false;
		}
		if (OMKJGIGGBIF != FAGMGGJEEDO.OMKJGIGGBIF)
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
			case 10u:
				BENKBHDAPIC = NJLELAOLJLP.ReadString();
				break;
			case 18u:
				BEIOOCHKOHA = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				OMKJGIGGBIF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KFMNJGPCLMJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BENKBHDAPIC.Length != 0)
			{
				BENKBHDAPIC = FAGMGGJEEDO.BENKBHDAPIC;
			}
			if (FAGMGGJEEDO.BEIOOCHKOHA.Length != 0)
			{
				BEIOOCHKOHA = FAGMGGJEEDO.BEIOOCHKOHA;
			}
			if (FAGMGGJEEDO.OMKJGIGGBIF != 0)
			{
				OMKJGIGGBIF = FAGMGGJEEDO.OMKJGIGGBIF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMNJGPCLMJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMNJGPCLMJ(KFMNJGPCLMJ FAGMGGJEEDO)
		: this()
	{
		NCKJBHCMNFG = FAGMGGJEEDO.NCKJBHCMNFG;
		KCBCHEDLCHA = FAGMGGJEEDO.KCBCHEDLCHA;
		NHNNLJCHLHL = FAGMGGJEEDO.NHNNLJCHLHL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BENKBHDAPIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BENKBHDAPIC);
		}
		if (BEIOOCHKOHA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BEIOOCHKOHA);
		}
		if (OMKJGIGGBIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMKJGIGGBIF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BENKBHDAPIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteString(BENKBHDAPIC);
		}
		if (BEIOOCHKOHA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BEIOOCHKOHA);
		}
		if (OMKJGIGGBIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMKJGIGGBIF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFMNJGPCLMJ Clone()
	{
		return new KFMNJGPCLMJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFMNJGPCLMJ);
	}
}
