using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class BBMLOHHJAGK : IMessage<BBMLOHHJAGK>, IMessage, IEquatable<BBMLOHHJAGK>, IDeepCloneable<BBMLOHHJAGK>, IBufferMessage
{
	private static readonly MessageParser<BBMLOHHJAGK> MMNJJHHIGGP = new MessageParser<BBMLOHHJAGK>(() => new BBMLOHHJAGK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNIGCPIIAPP = 1;

	private uint LBFFAHGBKLB;

	public const int HLEHKFDMELJ = 2;

	private uint GOBBBNPFPHG;

	public const int BIEOJOFPEEH = 3;

	private static readonly MapField<uint, uint>.Codec KHJFDIIEKON = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> MJOHDLJGANJ = new MapField<uint, uint>();

	public const int JLHLCGJMKFP = 4;

	private static readonly FieldCodec<uint> LBOJOIICKGI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HALFAGNFJNI = new RepeatedField<uint>();

	public const int FNIJAKGEILA = 6;

	private static readonly FieldCodec<uint> MFJCJLCOHBA = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> IKLNKDDCIFI = new RepeatedField<uint>();

	public const int LDHHPJDJBHG = 8;

	private static readonly MapField<uint, InheritProperty>.Codec DPCCKLOMOGE = new MapField<uint, InheritProperty>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, InheritProperty.Parser), 66u);

	private readonly MapField<uint, InheritProperty> JCDNMKALBGP = new MapField<uint, InheritProperty>();

	public const int CHAHPAIDOAG = 9;

	private LAIGLNOJPMP LPPDNEFBFHA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BBMLOHHJAGK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public MapField<uint, uint> DIKIAIPKKEG => MJOHDLJGANJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JMJPONBPNFN => HALFAGNFJNI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> HCINLKJOOBH => IKLNKDDCIFI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, InheritProperty> GKKILNPNIFD => JCDNMKALBGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public BBMLOHHJAGK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BBMLOHHJAGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NJJJDBMOLJG != 0)
			{
				NJJJDBMOLJG = FAGMGGJEEDO.NJJJDBMOLJG;
			}
			if (FAGMGGJEEDO.DHDLIOAEMIJ != 0)
			{
				DHDLIOAEMIJ = FAGMGGJEEDO.DHDLIOAEMIJ;
			}
			MJOHDLJGANJ.Add(FAGMGGJEEDO.MJOHDLJGANJ);
			HALFAGNFJNI.Add(FAGMGGJEEDO.HALFAGNFJNI);
			IKLNKDDCIFI.Add(FAGMGGJEEDO.IKLNKDDCIFI);
			JCDNMKALBGP.Add(FAGMGGJEEDO.JCDNMKALBGP);
			if (FAGMGGJEEDO.BFPDEPBEOAK != LAIGLNOJPMP.Simple)
			{
				BFPDEPBEOAK = FAGMGGJEEDO.BFPDEPBEOAK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBMLOHHJAGK(BBMLOHHJAGK FAGMGGJEEDO)
		: this()
	{
		LBFFAHGBKLB = FAGMGGJEEDO.LBFFAHGBKLB;
		GOBBBNPFPHG = FAGMGGJEEDO.GOBBBNPFPHG;
		MJOHDLJGANJ = FAGMGGJEEDO.MJOHDLJGANJ.Clone();
		HALFAGNFJNI = FAGMGGJEEDO.HALFAGNFJNI.Clone();
		IKLNKDDCIFI = FAGMGGJEEDO.IKLNKDDCIFI.Clone();
		JCDNMKALBGP = FAGMGGJEEDO.JCDNMKALBGP.Clone();
		LPPDNEFBFHA = FAGMGGJEEDO.LPPDNEFBFHA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BBMLOHHJAGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NJJJDBMOLJG != FAGMGGJEEDO.NJJJDBMOLJG)
		{
			return false;
		}
		if (DHDLIOAEMIJ != FAGMGGJEEDO.DHDLIOAEMIJ)
		{
			return false;
		}
		if (!DIKIAIPKKEG.Equals(FAGMGGJEEDO.DIKIAIPKKEG))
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
		if (!GKKILNPNIFD.Equals(FAGMGGJEEDO.GKKILNPNIFD))
		{
			return false;
		}
		if (BFPDEPBEOAK != FAGMGGJEEDO.BFPDEPBEOAK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NJJJDBMOLJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NJJJDBMOLJG);
		}
		if (DHDLIOAEMIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DHDLIOAEMIJ);
		}
		MJOHDLJGANJ.WriteTo(ref PIDKCNDGKEF, KHJFDIIEKON);
		HALFAGNFJNI.WriteTo(ref PIDKCNDGKEF, LBOJOIICKGI);
		IKLNKDDCIFI.WriteTo(ref PIDKCNDGKEF, MFJCJLCOHBA);
		JCDNMKALBGP.WriteTo(ref PIDKCNDGKEF, DPCCKLOMOGE);
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteEnum((int)BFPDEPBEOAK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NJJJDBMOLJG != 0)
		{
			num ^= NJJJDBMOLJG.GetHashCode();
		}
		if (DHDLIOAEMIJ != 0)
		{
			num ^= DHDLIOAEMIJ.GetHashCode();
		}
		num ^= DIKIAIPKKEG.GetHashCode();
		num ^= HALFAGNFJNI.GetHashCode();
		num ^= IKLNKDDCIFI.GetHashCode();
		num ^= GKKILNPNIFD.GetHashCode();
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num ^= BFPDEPBEOAK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NJJJDBMOLJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJJJDBMOLJG);
		}
		if (DHDLIOAEMIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHDLIOAEMIJ);
		}
		num += MJOHDLJGANJ.CalculateSize(KHJFDIIEKON);
		num += HALFAGNFJNI.CalculateSize(LBOJOIICKGI);
		num += IKLNKDDCIFI.CalculateSize(MFJCJLCOHBA);
		num += JCDNMKALBGP.CalculateSize(DPCCKLOMOGE);
		if (BFPDEPBEOAK != LAIGLNOJPMP.Simple)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFPDEPBEOAK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BBMLOHHJAGK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BBMLOHHJAGK Clone()
	{
		return new BBMLOHHJAGK(this);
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
				NJJJDBMOLJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DHDLIOAEMIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MJOHDLJGANJ.AddEntriesFrom(ref NJLELAOLJLP, KHJFDIIEKON);
				break;
			case 32u:
			case 34u:
				HALFAGNFJNI.AddEntriesFrom(ref NJLELAOLJLP, LBOJOIICKGI);
				break;
			case 48u:
			case 50u:
				IKLNKDDCIFI.AddEntriesFrom(ref NJLELAOLJLP, MFJCJLCOHBA);
				break;
			case 66u:
				JCDNMKALBGP.AddEntriesFrom(ref NJLELAOLJLP, DPCCKLOMOGE);
				break;
			case 72u:
				BFPDEPBEOAK = (LAIGLNOJPMP)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}
}
