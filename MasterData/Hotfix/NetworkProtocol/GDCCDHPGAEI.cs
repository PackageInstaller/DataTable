using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GDCCDHPGAEI : IMessage<GDCCDHPGAEI>, IMessage, IEquatable<GDCCDHPGAEI>, IDeepCloneable<GDCCDHPGAEI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GDCCDHPGAEI> MMNJJHHIGGP = new MessageParser<GDCCDHPGAEI>(() => new GDCCDHPGAEI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IDHPGLBODDO = 1;

	private uint BMOIDHJEPOD;

	public const int APMDLJMAECB = 2;

	private uint MMEMPNAOEON;

	public const int OACLHDKMCDJ = 3;

	private static readonly FieldCodec<uint> FKFBHKMOJOK = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HJJNPMCDJCE = new RepeatedField<uint>();

	public const int BBJFGMFKLDG = 4;

	private static readonly MapField<uint, uint>.Codec EHCADOMHAEN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> DECJCGHFIAA = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GDCCDHPGAEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(77);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DDBFNFMKLKJ
	{
		get
		{
			return BMOIDHJEPOD;
		}
		set
		{
			BMOIDHJEPOD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint APPDANDKMMN
	{
		get
		{
			return MMEMPNAOEON;
		}
		set
		{
			MMEMPNAOEON = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DMBONGBCKOO => HJJNPMCDJCE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> MAJIGHLDOIA => DECJCGHFIAA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDCCDHPGAEI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GDCCDHPGAEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DDBFNFMKLKJ != 0)
			{
				DDBFNFMKLKJ = FAGMGGJEEDO.DDBFNFMKLKJ;
			}
			if (FAGMGGJEEDO.APPDANDKMMN != 0)
			{
				APPDANDKMMN = FAGMGGJEEDO.APPDANDKMMN;
			}
			HJJNPMCDJCE.Add(FAGMGGJEEDO.HJJNPMCDJCE);
			DECJCGHFIAA.Add(FAGMGGJEEDO.DECJCGHFIAA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DDBFNFMKLKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDBFNFMKLKJ);
		}
		if (APPDANDKMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APPDANDKMMN);
		}
		num += HJJNPMCDJCE.CalculateSize(FKFBHKMOJOK);
		num += DECJCGHFIAA.CalculateSize(EHCADOMHAEN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GDCCDHPGAEI Clone()
	{
		return new GDCCDHPGAEI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GDCCDHPGAEI(GDCCDHPGAEI FAGMGGJEEDO)
		: this()
	{
		BMOIDHJEPOD = FAGMGGJEEDO.BMOIDHJEPOD;
		MMEMPNAOEON = FAGMGGJEEDO.MMEMPNAOEON;
		HJJNPMCDJCE = FAGMGGJEEDO.HJJNPMCDJCE.Clone();
		DECJCGHFIAA = FAGMGGJEEDO.DECJCGHFIAA.Clone();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GDCCDHPGAEI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DDBFNFMKLKJ != 0)
		{
			num ^= DDBFNFMKLKJ.GetHashCode();
		}
		if (APPDANDKMMN != 0)
		{
			num ^= APPDANDKMMN.GetHashCode();
		}
		num ^= HJJNPMCDJCE.GetHashCode();
		num ^= MAJIGHLDOIA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				DDBFNFMKLKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				APPDANDKMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				HJJNPMCDJCE.AddEntriesFrom(ref NJLELAOLJLP, FKFBHKMOJOK);
				break;
			case 34u:
				DECJCGHFIAA.AddEntriesFrom(ref NJLELAOLJLP, EHCADOMHAEN);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GDCCDHPGAEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DDBFNFMKLKJ != FAGMGGJEEDO.DDBFNFMKLKJ)
		{
			return false;
		}
		if (APPDANDKMMN != FAGMGGJEEDO.APPDANDKMMN)
		{
			return false;
		}
		if (!HJJNPMCDJCE.Equals(FAGMGGJEEDO.HJJNPMCDJCE))
		{
			return false;
		}
		if (!MAJIGHLDOIA.Equals(FAGMGGJEEDO.MAJIGHLDOIA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29025u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DDBFNFMKLKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DDBFNFMKLKJ);
		}
		if (APPDANDKMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(APPDANDKMMN);
		}
		HJJNPMCDJCE.WriteTo(ref PIDKCNDGKEF, FKFBHKMOJOK);
		DECJCGHFIAA.WriteTo(ref PIDKCNDGKEF, EHCADOMHAEN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
