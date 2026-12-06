using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PKMKLOLDCKN : IMessage<PKMKLOLDCKN>, IMessage, IEquatable<PKMKLOLDCKN>, IDeepCloneable<PKMKLOLDCKN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PKMKLOLDCKN> MMNJJHHIGGP = new MessageParser<PKMKLOLDCKN>(() => new PKMKLOLDCKN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EGPHABMCLDI = 1;

	private GOIOOGHDDDJ AIMKLNLMHIL;

	public const int NPGLINNFAPB = 2;

	private static readonly MapField<uint, long>.Codec GNAPPANKOAE = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 18u);

	private readonly MapField<uint, long> BPNHJKBKBDI = new MapField<uint, long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PKMKLOLDCKN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GOIOOGHDDDJ MCKCGJBCPHE
	{
		get
		{
			return AIMKLNLMHIL;
		}
		set
		{
			AIMKLNLMHIL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, long> PFCDBOJMLHB => BPNHJKBKBDI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (AIMKLNLMHIL != null)
		{
			num ^= MCKCGJBCPHE.GetHashCode();
		}
		num ^= PFCDBOJMLHB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (AIMKLNLMHIL != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(MCKCGJBCPHE);
		}
		BPNHJKBKBDI.WriteTo(ref PIDKCNDGKEF, GNAPPANKOAE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PKMKLOLDCKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AIMKLNLMHIL != null)
		{
			if (AIMKLNLMHIL == null)
			{
				MCKCGJBCPHE = new GOIOOGHDDDJ();
			}
			MCKCGJBCPHE.MergeFrom(FAGMGGJEEDO.MCKCGJBCPHE);
		}
		BPNHJKBKBDI.Add(FAGMGGJEEDO.BPNHJKBKBDI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PKMKLOLDCKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(MCKCGJBCPHE, FAGMGGJEEDO.MCKCGJBCPHE))
		{
			return false;
		}
		if (!PFCDBOJMLHB.Equals(FAGMGGJEEDO.PFCDBOJMLHB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKMKLOLDCKN()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 10411u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 10u:
				if (AIMKLNLMHIL == null)
				{
					MCKCGJBCPHE = new GOIOOGHDDDJ();
				}
				NJLELAOLJLP.ReadMessage(MCKCGJBCPHE);
				break;
			case 18u:
				BPNHJKBKBDI.AddEntriesFrom(ref NJLELAOLJLP, GNAPPANKOAE);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKMKLOLDCKN(PKMKLOLDCKN FAGMGGJEEDO)
		: this()
	{
		AIMKLNLMHIL = ((FAGMGGJEEDO.AIMKLNLMHIL != null) ? FAGMGGJEEDO.AIMKLNLMHIL.Clone() : null);
		BPNHJKBKBDI = FAGMGGJEEDO.BPNHJKBKBDI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKMKLOLDCKN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKMKLOLDCKN Clone()
	{
		return new PKMKLOLDCKN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AIMKLNLMHIL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCKCGJBCPHE);
		}
		num += BPNHJKBKBDI.CalculateSize(GNAPPANKOAE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
