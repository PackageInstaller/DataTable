using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNJHIMEKCFO : IMessage<BNJHIMEKCFO>, IMessage, IEquatable<BNJHIMEKCFO>, IDeepCloneable<BNJHIMEKCFO>, IBufferMessage
{
	private static readonly MessageParser<BNJHIMEKCFO> MMNJJHHIGGP = new MessageParser<BNJHIMEKCFO>(() => new BNJHIMEKCFO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAHOEIPAONE = 1;

	private static readonly FieldCodec<MEBAPJKDDCG> BIDFDCHFHDP = FieldCodec.ForMessage(10u, MEBAPJKDDCG.IDHIIDONIOL);

	private readonly RepeatedField<MEBAPJKDDCG> NHJMHOBNBMB = new RepeatedField<MEBAPJKDDCG>();

	public const int KDIHGFACMAK = 3;

	private uint CJHPPBBPNHN;

	public const int CBKCEJAHAMC = 4;

	private float AEMFMNFPEJO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BNJHIMEKCFO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => NNINJKGIHNM.AJBGJDMNCDO.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MEBAPJKDDCG> NBEKOOOAADI => NHJMHOBNBMB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LCEHLMPDAAI
	{
		get
		{
			return CJHPPBBPNHN;
		}
		set
		{
			CJHPPBBPNHN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AOIMEDNJOKN
	{
		get
		{
			return AEMFMNFPEJO;
		}
		set
		{
			AEMFMNFPEJO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NHJMHOBNBMB.WriteTo(ref PIDKCNDGKEF, BIDFDCHFHDP);
		if (LCEHLMPDAAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LCEHLMPDAAI);
		}
		if (AOIMEDNJOKN != 0f)
		{
			PIDKCNDGKEF.WriteRawTag(37);
			PIDKCNDGKEF.WriteFloat(AOIMEDNJOKN);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BNJHIMEKCFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NHJMHOBNBMB.Equals(FAGMGGJEEDO.NHJMHOBNBMB))
		{
			return false;
		}
		if (LCEHLMPDAAI != FAGMGGJEEDO.LCEHLMPDAAI)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AOIMEDNJOKN, FAGMGGJEEDO.AOIMEDNJOKN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNJHIMEKCFO Clone()
	{
		return new BNJHIMEKCFO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BNJHIMEKCFO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NHJMHOBNBMB.Add(FAGMGGJEEDO.NHJMHOBNBMB);
			if (FAGMGGJEEDO.LCEHLMPDAAI != 0)
			{
				LCEHLMPDAAI = FAGMGGJEEDO.LCEHLMPDAAI;
			}
			if (FAGMGGJEEDO.AOIMEDNJOKN != 0f)
			{
				AOIMEDNJOKN = FAGMGGJEEDO.AOIMEDNJOKN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNJHIMEKCFO(BNJHIMEKCFO FAGMGGJEEDO)
		: this()
	{
		NHJMHOBNBMB = FAGMGGJEEDO.NHJMHOBNBMB.Clone();
		CJHPPBBPNHN = FAGMGGJEEDO.CJHPPBBPNHN;
		AEMFMNFPEJO = FAGMGGJEEDO.AEMFMNFPEJO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NHJMHOBNBMB.AddEntriesFrom(ref NJLELAOLJLP, BIDFDCHFHDP);
				break;
			case 24u:
				LCEHLMPDAAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 37u:
				AOIMEDNJOKN = NJLELAOLJLP.ReadFloat();
				break;
			}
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
	public BNJHIMEKCFO()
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NHJMHOBNBMB.GetHashCode();
		if (LCEHLMPDAAI != 0)
		{
			num ^= LCEHLMPDAAI.GetHashCode();
		}
		if (AOIMEDNJOKN != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AOIMEDNJOKN);
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNJHIMEKCFO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += NHJMHOBNBMB.CalculateSize(BIDFDCHFHDP);
		if (LCEHLMPDAAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCEHLMPDAAI);
		}
		if (AOIMEDNJOKN != 0f)
		{
			num += 5;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
