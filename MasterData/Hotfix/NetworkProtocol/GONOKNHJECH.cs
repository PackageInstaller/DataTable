using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GONOKNHJECH : IMessage<GONOKNHJECH>, IMessage, IEquatable<GONOKNHJECH>, IDeepCloneable<GONOKNHJECH>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GONOKNHJECH> MMNJJHHIGGP = new MessageParser<GONOKNHJECH>(() => new GONOKNHJECH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IEFJDFIPEJE = 1;

	private static readonly FieldCodec<JOLHHPKIEIJ> CAMAIAFEJCJ = FieldCodec.ForMessage(10u, JOLHHPKIEIJ.IDHIIDONIOL);

	private readonly RepeatedField<JOLHHPKIEIJ> MIPHPFNMFPF = new RepeatedField<JOLHHPKIEIJ>();

	public const int OHLNKPOGMKD = 2;

	private MFFICAMIAOC HOIHACKLBOJ;

	public const int PGDICCPJIMO = 3;

	private uint LEEGEFDPOFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GONOKNHJECH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<JOLHHPKIEIJ> LBPOADKAFHA => MIPHPFNMFPF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MFFICAMIAOC BEHFOALMCCP
	{
		get
		{
			return HOIHACKLBOJ;
		}
		set
		{
			HOIHACKLBOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(GONOKNHJECH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MIPHPFNMFPF.Equals(FAGMGGJEEDO.MIPHPFNMFPF))
		{
			return false;
		}
		if (!object.Equals(BEHFOALMCCP, FAGMGGJEEDO.BEHFOALMCCP))
		{
			return false;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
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
		num += MIPHPFNMFPF.CalculateSize(CAMAIAFEJCJ);
		if (HOIHACKLBOJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEHFOALMCCP);
		}
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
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
				MIPHPFNMFPF.AddEntriesFrom(ref NJLELAOLJLP, CAMAIAFEJCJ);
				break;
			case 18u:
				if (HOIHACKLBOJ == null)
				{
					BEHFOALMCCP = new MFFICAMIAOC();
				}
				NJLELAOLJLP.ReadMessage(BEHFOALMCCP);
				break;
			case 24u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GONOKNHJECH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MIPHPFNMFPF.WriteTo(ref PIDKCNDGKEF, CAMAIAFEJCJ);
		if (HOIHACKLBOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BEHFOALMCCP);
		}
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29606u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GONOKNHJECH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MIPHPFNMFPF.GetHashCode();
		if (HOIHACKLBOJ != null)
		{
			num ^= BEHFOALMCCP.GetHashCode();
		}
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GONOKNHJECH Clone()
	{
		return new GONOKNHJECH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(GONOKNHJECH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		MIPHPFNMFPF.Add(FAGMGGJEEDO.MIPHPFNMFPF);
		if (FAGMGGJEEDO.HOIHACKLBOJ != null)
		{
			if (HOIHACKLBOJ == null)
			{
				BEHFOALMCCP = new MFFICAMIAOC();
			}
			BEHFOALMCCP.MergeFrom(FAGMGGJEEDO.BEHFOALMCCP);
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GONOKNHJECH(GONOKNHJECH FAGMGGJEEDO)
		: this()
	{
		MIPHPFNMFPF = FAGMGGJEEDO.MIPHPFNMFPF.Clone();
		HOIHACKLBOJ = ((FAGMGGJEEDO.HOIHACKLBOJ != null) ? FAGMGGJEEDO.HOIHACKLBOJ.Clone() : null);
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
