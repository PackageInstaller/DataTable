using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PMIADJBHGDP : IMessage<PMIADJBHGDP>, IMessage, IEquatable<PMIADJBHGDP>, IDeepCloneable<PMIADJBHGDP>, IBufferMessage
{
	private static readonly MessageParser<PMIADJBHGDP> MMNJJHHIGGP = new MessageParser<PMIADJBHGDP>(() => new PMIADJBHGDP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HLHIBAOPKNK = 1;

	private static readonly FieldCodec<LDJDJGBGBFJ> OFENEMENBHF = FieldCodec.ForMessage(10u, LDJDJGBGBFJ.IDHIIDONIOL);

	private readonly RepeatedField<LDJDJGBGBFJ> JHDHNBJJBEM = new RepeatedField<LDJDJGBGBFJ>();

	public const int PEHLDKCNBHP = 2;

	private uint JCHHBLDHLGC;

	public const int HCFDGODIDDL = 3;

	private static readonly FieldCodec<uint> GNPENHABDPG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JKOIKMDNEPG = new RepeatedField<uint>();

	public const int JNKAMNGBEOM = 5;

	private bool EKMLNEHOEHA;

	public const int KCEIIAFHJHH = 6;

	private uint BDINHDHEPHH;

	public const int LLPHBAKPMMH = 7;

	private bool AMCEDLFBHMF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PMIADJBHGDP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMaylingStoreReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LDJDJGBGBFJ> MDDECBPDDLI => JHDHNBJJBEM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KAAODJDGJFO
	{
		get
		{
			return JCHHBLDHLGC;
		}
		set
		{
			JCHHBLDHLGC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IAFGCNBFPMI => JKOIKMDNEPG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AEMPELEMMNM
	{
		get
		{
			return EKMLNEHOEHA;
		}
		set
		{
			EKMLNEHOEHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JGOECKFMOCM
	{
		get
		{
			return BDINHDHEPHH;
		}
		set
		{
			BDINHDHEPHH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PCNHMGLPMPO
	{
		get
		{
			return AMCEDLFBHMF;
		}
		set
		{
			AMCEDLFBHMF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PMIADJBHGDP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PMIADJBHGDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JHDHNBJJBEM.Equals(FAGMGGJEEDO.JHDHNBJJBEM))
		{
			return false;
		}
		if (KAAODJDGJFO != FAGMGGJEEDO.KAAODJDGJFO)
		{
			return false;
		}
		if (!JKOIKMDNEPG.Equals(FAGMGGJEEDO.JKOIKMDNEPG))
		{
			return false;
		}
		if (AEMPELEMMNM != FAGMGGJEEDO.AEMPELEMMNM)
		{
			return false;
		}
		if (JGOECKFMOCM != FAGMGGJEEDO.JGOECKFMOCM)
		{
			return false;
		}
		if (PCNHMGLPMPO != FAGMGGJEEDO.PCNHMGLPMPO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMIADJBHGDP Clone()
	{
		return new PMIADJBHGDP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PMIADJBHGDP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JHDHNBJJBEM.Add(FAGMGGJEEDO.JHDHNBJJBEM);
			if (FAGMGGJEEDO.KAAODJDGJFO != 0)
			{
				KAAODJDGJFO = FAGMGGJEEDO.KAAODJDGJFO;
			}
			JKOIKMDNEPG.Add(FAGMGGJEEDO.JKOIKMDNEPG);
			if (FAGMGGJEEDO.AEMPELEMMNM)
			{
				AEMPELEMMNM = FAGMGGJEEDO.AEMPELEMMNM;
			}
			if (FAGMGGJEEDO.JGOECKFMOCM != 0)
			{
				JGOECKFMOCM = FAGMGGJEEDO.JGOECKFMOCM;
			}
			if (FAGMGGJEEDO.PCNHMGLPMPO)
			{
				PCNHMGLPMPO = FAGMGGJEEDO.PCNHMGLPMPO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				JHDHNBJJBEM.AddEntriesFrom(ref NJLELAOLJLP, OFENEMENBHF);
				break;
			case 16u:
				KAAODJDGJFO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				JKOIKMDNEPG.AddEntriesFrom(ref NJLELAOLJLP, GNPENHABDPG);
				break;
			case 40u:
				AEMPELEMMNM = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				JGOECKFMOCM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PCNHMGLPMPO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PMIADJBHGDP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JHDHNBJJBEM.GetHashCode();
		if (KAAODJDGJFO != 0)
		{
			num ^= KAAODJDGJFO.GetHashCode();
		}
		num ^= JKOIKMDNEPG.GetHashCode();
		if (AEMPELEMMNM)
		{
			num ^= AEMPELEMMNM.GetHashCode();
		}
		if (JGOECKFMOCM != 0)
		{
			num ^= JGOECKFMOCM.GetHashCode();
		}
		if (PCNHMGLPMPO)
		{
			num ^= PCNHMGLPMPO.GetHashCode();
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
		num += JHDHNBJJBEM.CalculateSize(OFENEMENBHF);
		if (KAAODJDGJFO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAAODJDGJFO);
		}
		num += JKOIKMDNEPG.CalculateSize(GNPENHABDPG);
		if (AEMPELEMMNM)
		{
			num += 2;
		}
		if (JGOECKFMOCM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JGOECKFMOCM);
		}
		if (PCNHMGLPMPO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JHDHNBJJBEM.WriteTo(ref PIDKCNDGKEF, OFENEMENBHF);
		if (KAAODJDGJFO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KAAODJDGJFO);
		}
		JKOIKMDNEPG.WriteTo(ref PIDKCNDGKEF, GNPENHABDPG);
		if (AEMPELEMMNM)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(AEMPELEMMNM);
		}
		if (JGOECKFMOCM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JGOECKFMOCM);
		}
		if (PCNHMGLPMPO)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(PCNHMGLPMPO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PMIADJBHGDP(PMIADJBHGDP FAGMGGJEEDO)
		: this()
	{
		JHDHNBJJBEM = FAGMGGJEEDO.JHDHNBJJBEM.Clone();
		JCHHBLDHLGC = FAGMGGJEEDO.JCHHBLDHLGC;
		JKOIKMDNEPG = FAGMGGJEEDO.JKOIKMDNEPG.Clone();
		EKMLNEHOEHA = FAGMGGJEEDO.EKMLNEHOEHA;
		BDINHDHEPHH = FAGMGGJEEDO.BDINHDHEPHH;
		AMCEDLFBHMF = FAGMGGJEEDO.AMCEDLFBHMF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
