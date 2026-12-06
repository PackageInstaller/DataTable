using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MFFCHPCMCLL : IMessage<MFFCHPCMCLL>, IMessage, IEquatable<MFFCHPCMCLL>, IDeepCloneable<MFFCHPCMCLL>, IBufferMessage
{
	private static readonly MessageParser<MFFCHPCMCLL> MMNJJHHIGGP = new MessageParser<MFFCHPCMCLL>(() => new MFFCHPCMCLL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGBFLPDBPHA = 1;

	private static readonly FieldCodec<FCIOCBNNOFP> HOIADHPIAIH = FieldCodec.ForMessage(10u, FCIOCBNNOFP.IDHIIDONIOL);

	private readonly RepeatedField<FCIOCBNNOFP> DAEEHDJCFCF = new RepeatedField<FCIOCBNNOFP>();

	public const int HCFDGODIDDL = 2;

	private static readonly FieldCodec<uint> GNPENHABDPG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JKOIKMDNEPG = new RepeatedField<uint>();

	public const int ECKECIBJHCI = 3;

	private long BJDMHGMOCKL;

	public const int LNKMEFAJMGG = 4;

	private static readonly FieldCodec<uint> ADGFMPHOPCB = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CFECHJBPPKP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MFFCHPCMCLL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMaylingStoreReflection.Descriptor.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FCIOCBNNOFP> NNNAJKNNEBI => DAEEHDJCFCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IAFGCNBFPMI => JKOIKMDNEPG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IHHDDDEGOLG => CFECHJBPPKP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DAEEHDJCFCF.GetHashCode();
		num ^= JKOIKMDNEPG.GetHashCode();
		if (FJGEBJEBPJG != 0L)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		num ^= CFECHJBPPKP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFFCHPCMCLL(MFFCHPCMCLL FAGMGGJEEDO)
		: this()
	{
		DAEEHDJCFCF = FAGMGGJEEDO.DAEEHDJCFCF.Clone();
		JKOIKMDNEPG = FAGMGGJEEDO.JKOIKMDNEPG.Clone();
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		CFECHJBPPKP = FAGMGGJEEDO.CFECHJBPPKP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public bool Equals(MFFCHPCMCLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DAEEHDJCFCF.Equals(FAGMGGJEEDO.DAEEHDJCFCF))
		{
			return false;
		}
		if (!JKOIKMDNEPG.Equals(FAGMGGJEEDO.JKOIKMDNEPG))
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (!CFECHJBPPKP.Equals(FAGMGGJEEDO.CFECHJBPPKP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DAEEHDJCFCF.CalculateSize(HOIADHPIAIH);
		num += JKOIKMDNEPG.CalculateSize(GNPENHABDPG);
		if (FJGEBJEBPJG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FJGEBJEBPJG);
		}
		num += CFECHJBPPKP.CalculateSize(ADGFMPHOPCB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
			case 10u:
				DAEEHDJCFCF.AddEntriesFrom(ref NJLELAOLJLP, HOIADHPIAIH);
				break;
			case 16u:
			case 18u:
				JKOIKMDNEPG.AddEntriesFrom(ref NJLELAOLJLP, GNPENHABDPG);
				break;
			case 24u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
			case 34u:
				CFECHJBPPKP.AddEntriesFrom(ref NJLELAOLJLP, ADGFMPHOPCB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFFCHPCMCLL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFFCHPCMCLL Clone()
	{
		return new MFFCHPCMCLL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DAEEHDJCFCF.WriteTo(ref PIDKCNDGKEF, HOIADHPIAIH);
		JKOIKMDNEPG.WriteTo(ref PIDKCNDGKEF, GNPENHABDPG);
		if (FJGEBJEBPJG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(FJGEBJEBPJG);
		}
		CFECHJBPPKP.WriteTo(ref PIDKCNDGKEF, ADGFMPHOPCB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFFCHPCMCLL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MFFCHPCMCLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DAEEHDJCFCF.Add(FAGMGGJEEDO.DAEEHDJCFCF);
			JKOIKMDNEPG.Add(FAGMGGJEEDO.JKOIKMDNEPG);
			if (FAGMGGJEEDO.FJGEBJEBPJG != 0L)
			{
				FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
			}
			CFECHJBPPKP.Add(FAGMGGJEEDO.CFECHJBPPKP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
