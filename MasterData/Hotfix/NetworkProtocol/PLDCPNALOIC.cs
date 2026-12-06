using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PLDCPNALOIC : IMessage<PLDCPNALOIC>, IMessage, IEquatable<PLDCPNALOIC>, IDeepCloneable<PLDCPNALOIC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PLDCPNALOIC> MMNJJHHIGGP = new MessageParser<PLDCPNALOIC>(() => new PLDCPNALOIC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ACKJICCBIIE = 1;

	private uint AAKBLGINDPN;

	public const int EDEPKCKJCJC = 2;

	private static readonly FieldCodec<uint> HCHCJNCPIOD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CJHLLCFFFDP = new RepeatedField<uint>();

	public const int IDDDHOIHOJJ = 3;

	private bool JOJAMBBNKKG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<PLDCPNALOIC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(32);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OIICIOBFDIN
	{
		get
		{
			return AAKBLGINDPN;
		}
		set
		{
			AAKBLGINDPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AILLJFKNAEJ => CJHLLCFFFDP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GMAAODLDPNI
	{
		get
		{
			return JOJAMBBNKKG;
		}
		set
		{
			JOJAMBBNKKG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIICIOBFDIN != 0)
		{
			num ^= OIICIOBFDIN.GetHashCode();
		}
		num ^= CJHLLCFFFDP.GetHashCode();
		if (GMAAODLDPNI)
		{
			num ^= GMAAODLDPNI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22072u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(PLDCPNALOIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIICIOBFDIN != FAGMGGJEEDO.OIICIOBFDIN)
		{
			return false;
		}
		if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
		{
			return false;
		}
		if (GMAAODLDPNI != FAGMGGJEEDO.GMAAODLDPNI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLDCPNALOIC Clone()
	{
		return new PLDCPNALOIC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OIICIOBFDIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIICIOBFDIN);
		}
		num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
		if (GMAAODLDPNI)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLDCPNALOIC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PLDCPNALOIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OIICIOBFDIN != 0)
			{
				OIICIOBFDIN = FAGMGGJEEDO.OIICIOBFDIN;
			}
			CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
			if (FAGMGGJEEDO.GMAAODLDPNI)
			{
				GMAAODLDPNI = FAGMGGJEEDO.GMAAODLDPNI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLDCPNALOIC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLDCPNALOIC(PLDCPNALOIC FAGMGGJEEDO)
		: this()
	{
		AAKBLGINDPN = FAGMGGJEEDO.AAKBLGINDPN;
		CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
		JOJAMBBNKKG = FAGMGGJEEDO.JOJAMBBNKKG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OIICIOBFDIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIICIOBFDIN);
		}
		CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
		if (GMAAODLDPNI)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(GMAAODLDPNI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				OIICIOBFDIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
				break;
			case 24u:
				GMAAODLDPNI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
