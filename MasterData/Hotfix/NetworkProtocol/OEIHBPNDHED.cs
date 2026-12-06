using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class OEIHBPNDHED : IMessage<OEIHBPNDHED>, IMessage, IEquatable<OEIHBPNDHED>, IDeepCloneable<OEIHBPNDHED>, IBufferMessage
{
	private static readonly MessageParser<OEIHBPNDHED> MMNJJHHIGGP = new MessageParser<OEIHBPNDHED>(() => new OEIHBPNDHED());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LFICDCOHGLF = 2;

	private static readonly FieldCodec<AHKGBCAEBCA> HDALNKPLPJK = FieldCodec.ForMessage(18u, AHKGBCAEBCA.IDHIIDONIOL);

	private readonly RepeatedField<AHKGBCAEBCA> KECKOODOAJP = new RepeatedField<AHKGBCAEBCA>();

	public const int ABEOPJPGCCA = 3;

	private bool MCAPKBKGIOI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OEIHBPNDHED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public RepeatedField<AHKGBCAEBCA> CONMKNPOAPA => KECKOODOAJP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool IHFPCLKLNDO
	{
		get
		{
			return MCAPKBKGIOI;
		}
		set
		{
			MCAPKBKGIOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OEIHBPNDHED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			KECKOODOAJP.Add(FAGMGGJEEDO.KECKOODOAJP);
			if (FAGMGGJEEDO.IHFPCLKLNDO)
			{
				IHFPCLKLNDO = FAGMGGJEEDO.IHFPCLKLNDO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
		num += KECKOODOAJP.CalculateSize(HDALNKPLPJK);
		if (IHFPCLKLNDO)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= KECKOODOAJP.GetHashCode();
		if (IHFPCLKLNDO)
		{
			num ^= IHFPCLKLNDO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEIHBPNDHED Clone()
	{
		return new OEIHBPNDHED(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OEIHBPNDHED FAGMGGJEEDO)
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
		if (!KECKOODOAJP.Equals(FAGMGGJEEDO.KECKOODOAJP))
		{
			return false;
		}
		if (IHFPCLKLNDO != FAGMGGJEEDO.IHFPCLKLNDO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEIHBPNDHED()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OEIHBPNDHED(OEIHBPNDHED FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KECKOODOAJP = FAGMGGJEEDO.KECKOODOAJP.Clone();
		MCAPKBKGIOI = FAGMGGJEEDO.MCAPKBKGIOI;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		KECKOODOAJP.WriteTo(ref PIDKCNDGKEF, HDALNKPLPJK);
		if (IHFPCLKLNDO)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(IHFPCLKLNDO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEIHBPNDHED);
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
			case 18u:
				KECKOODOAJP.AddEntriesFrom(ref NJLELAOLJLP, HDALNKPLPJK);
				break;
			case 24u:
				IHFPCLKLNDO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
