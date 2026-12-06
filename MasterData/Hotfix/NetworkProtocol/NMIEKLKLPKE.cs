using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMIEKLKLPKE : IMessage<NMIEKLKLPKE>, IMessage, IEquatable<NMIEKLKLPKE>, IDeepCloneable<NMIEKLKLPKE>, IBufferMessage
{
	private static readonly MessageParser<NMIEKLKLPKE> MMNJJHHIGGP = new MessageParser<NMIEKLKLPKE>(() => new NMIEKLKLPKE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NBOOAHDCEKD = 1;

	private long EHCKIMFKAOK;

	public const int FJFBCCLKIKD = 2;

	private long BHFDGMMPJKP;

	public const int COFFFPCLGCA = 3;

	private static readonly MapField<int, int>.Codec AMICJBCLENF = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> NPDMFMCJHKN = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NMIEKLKLPKE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HBLLANIANHO
	{
		get
		{
			return EHCKIMFKAOK;
		}
		set
		{
			EHCKIMFKAOK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long CJBNJKDEBMC
	{
		get
		{
			return BHFDGMMPJKP;
		}
		set
		{
			BHFDGMMPJKP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> GBKDNNODHLH => NPDMFMCJHKN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMIEKLKLPKE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NMIEKLKLPKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HBLLANIANHO != FAGMGGJEEDO.HBLLANIANHO)
		{
			return false;
		}
		if (CJBNJKDEBMC != FAGMGGJEEDO.CJBNJKDEBMC)
		{
			return false;
		}
		if (!GBKDNNODHLH.Equals(FAGMGGJEEDO.GBKDNNODHLH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HBLLANIANHO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HBLLANIANHO);
		}
		if (CJBNJKDEBMC != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CJBNJKDEBMC);
		}
		num += NPDMFMCJHKN.CalculateSize(AMICJBCLENF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HBLLANIANHO != 0L)
		{
			num ^= HBLLANIANHO.GetHashCode();
		}
		if (CJBNJKDEBMC != 0L)
		{
			num ^= CJBNJKDEBMC.GetHashCode();
		}
		num ^= GBKDNNODHLH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NMIEKLKLPKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HBLLANIANHO != 0L)
			{
				HBLLANIANHO = FAGMGGJEEDO.HBLLANIANHO;
			}
			if (FAGMGGJEEDO.CJBNJKDEBMC != 0L)
			{
				CJBNJKDEBMC = FAGMGGJEEDO.CJBNJKDEBMC;
			}
			NPDMFMCJHKN.Add(FAGMGGJEEDO.NPDMFMCJHKN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMIEKLKLPKE Clone()
	{
		return new NMIEKLKLPKE(this);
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
				HBLLANIANHO = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				CJBNJKDEBMC = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				NPDMFMCJHKN.AddEntriesFrom(ref NJLELAOLJLP, AMICJBCLENF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMIEKLKLPKE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMIEKLKLPKE(NMIEKLKLPKE FAGMGGJEEDO)
		: this()
	{
		EHCKIMFKAOK = FAGMGGJEEDO.EHCKIMFKAOK;
		BHFDGMMPJKP = FAGMGGJEEDO.BHFDGMMPJKP;
		NPDMFMCJHKN = FAGMGGJEEDO.NPDMFMCJHKN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HBLLANIANHO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(HBLLANIANHO);
		}
		if (CJBNJKDEBMC != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(CJBNJKDEBMC);
		}
		NPDMFMCJHKN.WriteTo(ref PIDKCNDGKEF, AMICJBCLENF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
