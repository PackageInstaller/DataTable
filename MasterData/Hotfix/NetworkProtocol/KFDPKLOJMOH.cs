using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KFDPKLOJMOH : IMessage<KFDPKLOJMOH>, IMessage, IEquatable<KFDPKLOJMOH>, IDeepCloneable<KFDPKLOJMOH>, IBufferMessage
{
	private static readonly MessageParser<KFDPKLOJMOH> MMNJJHHIGGP = new MessageParser<KFDPKLOJMOH>(() => new KFDPKLOJMOH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GMIJBHMMJPH = 2;

	private int JCBGFDPAJJD;

	public const int LBKPOOHMEDI = 3;

	private int CBJNICELMIF;

	public const int KPKNHBOFNKJ = 4;

	private static readonly FieldCodec<int> MDGGMFNOPBC = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> ICBMAKDANBF = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KFDPKLOJMOH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(19);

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
	public int DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KAACOKCAKKA
	{
		get
		{
			return CBJNICELMIF;
		}
		set
		{
			CBJNICELMIF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<int> JJJJFNFNCAI => ICBMAKDANBF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (KAACOKCAKKA != 0)
		{
			num ^= KAACOKCAKKA.GetHashCode();
		}
		num ^= ICBMAKDANBF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				KAACOKCAKKA = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
			case 34u:
				ICBMAKDANBF.AddEntriesFrom(ref NJLELAOLJLP, MDGGMFNOPBC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KFDPKLOJMOH FAGMGGJEEDO)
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
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (KAACOKCAKKA != FAGMGGJEEDO.KAACOKCAKKA)
		{
			return false;
		}
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFDPKLOJMOH Clone()
	{
		return new KFDPKLOJMOH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFDPKLOJMOH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KFDPKLOJMOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			if (FAGMGGJEEDO.KAACOKCAKKA != 0)
			{
				KAACOKCAKKA = FAGMGGJEEDO.KAACOKCAKKA;
			}
			ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(DLNMMODBIIJ);
		}
		if (KAACOKCAKKA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(KAACOKCAKKA);
		}
		ICBMAKDANBF.WriteTo(ref PIDKCNDGKEF, MDGGMFNOPBC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFDPKLOJMOH);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DLNMMODBIIJ);
		}
		if (KAACOKCAKKA != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KAACOKCAKKA);
		}
		num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KFDPKLOJMOH(KFDPKLOJMOH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		CBJNICELMIF = FAGMGGJEEDO.CBJNICELMIF;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
