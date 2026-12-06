using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BBDLKMLNKJF : IMessage<BBDLKMLNKJF>, IMessage, IEquatable<BBDLKMLNKJF>, IDeepCloneable<BBDLKMLNKJF>, IBufferMessage
{
	private static readonly MessageParser<BBDLKMLNKJF> MMNJJHHIGGP = new MessageParser<BBDLKMLNKJF>(() => new BBDLKMLNKJF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IDHPGLBODDO = 1;

	private uint BMOIDHJEPOD;

	public const int APMDLJMAECB = 2;

	private uint MMEMPNAOEON;

	public const int OACLHDKMCDJ = 3;

	private static readonly FieldCodec<uint> FKFBHKMOJOK = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HJJNPMCDJCE = new RepeatedField<uint>();

	public const int LNHOCAACAFP = 4;

	private bool CIPIGEEDOFA;

	public const int BBJFGMFKLDG = 5;

	private static readonly MapField<uint, uint>.Codec EHCADOMHAEN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> DECJCGHFIAA = new MapField<uint, uint>();

	public const int KDBNANLFFFC = 6;

	private static readonly MapField<uint, uint>.Codec BEDMPDDDKEC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> HGCAAPDODEP = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BBDLKMLNKJF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(35);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DMBONGBCKOO => HJJNPMCDJCE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CBGPBGDJGCK
	{
		get
		{
			return CIPIGEEDOFA;
		}
		set
		{
			CIPIGEEDOFA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> MAJIGHLDOIA => DECJCGHFIAA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> ELPBECKJGBF => HGCAAPDODEP;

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
		if (CBGPBGDJGCK)
		{
			num += 2;
		}
		num += DECJCGHFIAA.CalculateSize(EHCADOMHAEN);
		num += HGCAAPDODEP.CalculateSize(BEDMPDDDKEC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBDLKMLNKJF(BBDLKMLNKJF FAGMGGJEEDO)
		: this()
	{
		BMOIDHJEPOD = FAGMGGJEEDO.BMOIDHJEPOD;
		MMEMPNAOEON = FAGMGGJEEDO.MMEMPNAOEON;
		HJJNPMCDJCE = FAGMGGJEEDO.HJJNPMCDJCE.Clone();
		CIPIGEEDOFA = FAGMGGJEEDO.CIPIGEEDOFA;
		DECJCGHFIAA = FAGMGGJEEDO.DECJCGHFIAA.Clone();
		HGCAAPDODEP = FAGMGGJEEDO.HGCAAPDODEP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBDLKMLNKJF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BBDLKMLNKJF FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.CBGPBGDJGCK)
			{
				CBGPBGDJGCK = FAGMGGJEEDO.CBGPBGDJGCK;
			}
			DECJCGHFIAA.Add(FAGMGGJEEDO.DECJCGHFIAA);
			HGCAAPDODEP.Add(FAGMGGJEEDO.HGCAAPDODEP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (CBGPBGDJGCK)
		{
			num ^= CBGPBGDJGCK.GetHashCode();
		}
		num ^= MAJIGHLDOIA.GetHashCode();
		num ^= ELPBECKJGBF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (CBGPBGDJGCK)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(CBGPBGDJGCK);
		}
		DECJCGHFIAA.WriteTo(ref PIDKCNDGKEF, EHCADOMHAEN);
		HGCAAPDODEP.WriteTo(ref PIDKCNDGKEF, BEDMPDDDKEC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBDLKMLNKJF Clone()
	{
		return new BBDLKMLNKJF(this);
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
			case 32u:
				CBGPBGDJGCK = NJLELAOLJLP.ReadBool();
				break;
			case 42u:
				DECJCGHFIAA.AddEntriesFrom(ref NJLELAOLJLP, EHCADOMHAEN);
				break;
			case 50u:
				HGCAAPDODEP.AddEntriesFrom(ref NJLELAOLJLP, BEDMPDDDKEC);
				break;
			}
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
	public bool Equals(BBDLKMLNKJF FAGMGGJEEDO)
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
		if (CBGPBGDJGCK != FAGMGGJEEDO.CBGPBGDJGCK)
		{
			return false;
		}
		if (!MAJIGHLDOIA.Equals(FAGMGGJEEDO.MAJIGHLDOIA))
		{
			return false;
		}
		if (!ELPBECKJGBF.Equals(FAGMGGJEEDO.ELPBECKJGBF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBDLKMLNKJF()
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
	public override string ToString()
	{
		return string.Empty;
	}
}
