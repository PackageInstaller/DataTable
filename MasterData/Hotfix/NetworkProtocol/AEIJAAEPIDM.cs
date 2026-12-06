using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class AEIJAAEPIDM : IMessage<AEIJAAEPIDM>, IMessage, IEquatable<AEIJAAEPIDM>, IDeepCloneable<AEIJAAEPIDM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AEIJAAEPIDM> MMNJJHHIGGP = new MessageParser<AEIJAAEPIDM>(() => new AEIJAAEPIDM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CHAHPAIDOAG = 1;

	private LAIGLNOJPMP LPPDNEFBFHA;

	public const int PNIGCPIIAPP = 2;

	private uint LBFFAHGBKLB;

	public const int HLEHKFDMELJ = 3;

	private uint GOBBBNPFPHG;

	public const int JLHLCGJMKFP = 4;

	private static readonly FieldCodec<uint> LBOJOIICKGI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HALFAGNFJNI = new RepeatedField<uint>();

	public const int FNIJAKGEILA = 5;

	private static readonly FieldCodec<uint> MFJCJLCOHBA = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IKLNKDDCIFI = new RepeatedField<uint>();

	public const int CDFNIDPAPDL = 6;

	private uint AODNGPBGACD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AEIJAAEPIDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LAIGLNOJPMP BFPDEPBEOAK
	{
		get
		{
			return LPPDNEFBFHA;
		}
		set
		{
			LPPDNEFBFHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NJJJDBMOLJG
	{
		get
		{
			return LBFFAHGBKLB;
		}
		set
		{
			LBFFAHGBKLB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHDLIOAEMIJ
	{
		get
		{
			return GOBBBNPFPHG;
		}
		set
		{
			GOBBBNPFPHG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JMJPONBPNFN => HALFAGNFJNI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> HCINLKJOOBH => IKLNKDDCIFI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MNOELMCCAJK
	{
		get
		{
			return AODNGPBGACD;
		}
		set
		{
			AODNGPBGACD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEIJAAEPIDM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AEIJAAEPIDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BFPDEPBEOAK != FAGMGGJEEDO.BFPDEPBEOAK)
		{
			return false;
		}
		if (NJJJDBMOLJG != FAGMGGJEEDO.NJJJDBMOLJG)
		{
			return false;
		}
		if (DHDLIOAEMIJ != FAGMGGJEEDO.DHDLIOAEMIJ)
		{
			return false;
		}
		if (!HALFAGNFJNI.Equals(FAGMGGJEEDO.HALFAGNFJNI))
		{
			return false;
		}
		if (!IKLNKDDCIFI.Equals(FAGMGGJEEDO.IKLNKDDCIFI))
		{
			return false;
		}
		if (MNOELMCCAJK != FAGMGGJEEDO.MNOELMCCAJK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEIJAAEPIDM Clone()
	{
		return new AEIJAAEPIDM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num ^= BFPDEPBEOAK.GetHashCode();
		}
		if (NJJJDBMOLJG != 0)
		{
			num ^= NJJJDBMOLJG.GetHashCode();
		}
		if (DHDLIOAEMIJ != 0)
		{
			num ^= DHDLIOAEMIJ.GetHashCode();
		}
		num ^= HALFAGNFJNI.GetHashCode();
		num ^= IKLNKDDCIFI.GetHashCode();
		if (MNOELMCCAJK != 0)
		{
			num ^= MNOELMCCAJK.GetHashCode();
		}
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
				BFPDEPBEOAK = (LAIGLNOJPMP)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				NJJJDBMOLJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DHDLIOAEMIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				HALFAGNFJNI.AddEntriesFrom(ref NJLELAOLJLP, LBOJOIICKGI);
				break;
			case 40u:
			case 42u:
				IKLNKDDCIFI.AddEntriesFrom(ref NJLELAOLJLP, MFJCJLCOHBA);
				break;
			case 48u:
				MNOELMCCAJK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AEIJAAEPIDM(AEIJAAEPIDM FAGMGGJEEDO)
		: this()
	{
		LPPDNEFBFHA = FAGMGGJEEDO.LPPDNEFBFHA;
		LBFFAHGBKLB = FAGMGGJEEDO.LBFFAHGBKLB;
		GOBBBNPFPHG = FAGMGGJEEDO.GOBBBNPFPHG;
		HALFAGNFJNI = FAGMGGJEEDO.HALFAGNFJNI.Clone();
		IKLNKDDCIFI = FAGMGGJEEDO.IKLNKDDCIFI.Clone();
		AODNGPBGACD = FAGMGGJEEDO.AODNGPBGACD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AEIJAAEPIDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BFPDEPBEOAK != LAIGLNOJPMP.Simple)
			{
				BFPDEPBEOAK = FAGMGGJEEDO.BFPDEPBEOAK;
			}
			if (FAGMGGJEEDO.NJJJDBMOLJG != 0)
			{
				NJJJDBMOLJG = FAGMGGJEEDO.NJJJDBMOLJG;
			}
			if (FAGMGGJEEDO.DHDLIOAEMIJ != 0)
			{
				DHDLIOAEMIJ = FAGMGGJEEDO.DHDLIOAEMIJ;
			}
			HALFAGNFJNI.Add(FAGMGGJEEDO.HALFAGNFJNI);
			IKLNKDDCIFI.Add(FAGMGGJEEDO.IKLNKDDCIFI);
			if (FAGMGGJEEDO.MNOELMCCAJK != 0)
			{
				MNOELMCCAJK = FAGMGGJEEDO.MNOELMCCAJK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11860u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFPDEPBEOAK);
		}
		if (NJJJDBMOLJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJJJDBMOLJG);
		}
		if (DHDLIOAEMIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHDLIOAEMIJ);
		}
		num += HALFAGNFJNI.CalculateSize(LBOJOIICKGI);
		num += IKLNKDDCIFI.CalculateSize(MFJCJLCOHBA);
		if (MNOELMCCAJK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MNOELMCCAJK);
		}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BFPDEPBEOAK);
		}
		if (NJJJDBMOLJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NJJJDBMOLJG);
		}
		if (DHDLIOAEMIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DHDLIOAEMIJ);
		}
		HALFAGNFJNI.WriteTo(ref PIDKCNDGKEF, LBOJOIICKGI);
		IKLNKDDCIFI.WriteTo(ref PIDKCNDGKEF, MFJCJLCOHBA);
		if (MNOELMCCAJK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MNOELMCCAJK);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEIJAAEPIDM);
	}
}
