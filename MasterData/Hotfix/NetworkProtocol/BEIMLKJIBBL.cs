using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BEIMLKJIBBL : IMessage<BEIMLKJIBBL>, IMessage, IEquatable<BEIMLKJIBBL>, IDeepCloneable<BEIMLKJIBBL>, IBufferMessage
{
	private static readonly MessageParser<BEIMLKJIBBL> MMNJJHHIGGP = new MessageParser<BEIMLKJIBBL>(() => new BEIMLKJIBBL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KEOIKNKOFNC = 1;

	private ulong FNPMLEMHJGL;

	public const int ENGEFBLEPOA = 2;

	private uint GGFMOJOJDPO;

	public const int LGJGEALGIBK = 3;

	private uint JCGGNJMJEHE;

	public const int OAGMJJIGLHF = 4;

	private uint EMPOALIKOMG;

	public const int PDCMFOGFFMG = 5;

	private long FCJGJEGHJEF;

	public const int PAIMCPPOHAI = 6;

	private ulong BCMPLBCHPBF;

	public const int OLFJFEPIEDJ = 7;

	private static readonly FieldCodec<JMNEHMAMKNE> KMHKJILKGAG = FieldCodec.ForMessage(58u, JMNEHMAMKNE.IDHIIDONIOL);

	private readonly RepeatedField<JMNEHMAMKNE> ACJEFEGGNED = new RepeatedField<JMNEHMAMKNE>();

	public const int KFFMBDJNKKP = 8;

	private uint EACCAJKCJAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BEIMLKJIBBL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IEPCHPLIGJL
	{
		get
		{
			return FNPMLEMHJGL;
		}
		set
		{
			FNPMLEMHJGL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MFLABPHCKND
	{
		get
		{
			return GGFMOJOJDPO;
		}
		set
		{
			GGFMOJOJDPO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KBHCBAHHAOO
	{
		get
		{
			return FCJGJEGHJEF;
		}
		set
		{
			FCJGJEGHJEF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JMNEHMAMKNE> AIHNOHMJAKL => ACJEFEGGNED;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BEIMLKJIBBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IEPCHPLIGJL != 0L)
			{
				IEPCHPLIGJL = FAGMGGJEEDO.IEPCHPLIGJL;
			}
			if (FAGMGGJEEDO.MFLABPHCKND != 0)
			{
				MFLABPHCKND = FAGMGGJEEDO.MFLABPHCKND;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.KBHCBAHHAOO != 0L)
			{
				KBHCBAHHAOO = FAGMGGJEEDO.KBHCBAHHAOO;
			}
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEIMLKJIBBL Clone()
	{
		return new BEIMLKJIBBL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				IEPCHPLIGJL = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MFLABPHCKND = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KBHCBAHHAOO = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 58u:
				ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
				break;
			case 64u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BEIMLKJIBBL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IEPCHPLIGJL != FAGMGGJEEDO.IEPCHPLIGJL)
		{
			return false;
		}
		if (MFLABPHCKND != FAGMGGJEEDO.MFLABPHCKND)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (KBHCBAHHAOO != FAGMGGJEEDO.KBHCBAHHAOO)
		{
			return false;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IEPCHPLIGJL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IEPCHPLIGJL);
		}
		if (MFLABPHCKND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFLABPHCKND);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (KBHCBAHHAOO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KBHCBAHHAOO);
		}
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BEIMLKJIBBL(BEIMLKJIBBL FAGMGGJEEDO)
		: this()
	{
		FNPMLEMHJGL = FAGMGGJEEDO.FNPMLEMHJGL;
		GGFMOJOJDPO = FAGMGGJEEDO.GGFMOJOJDPO;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		FCJGJEGHJEF = FAGMGGJEEDO.FCJGJEGHJEF;
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BEIMLKJIBBL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BEIMLKJIBBL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IEPCHPLIGJL != 0L)
		{
			num ^= IEPCHPLIGJL.GetHashCode();
		}
		if (MFLABPHCKND != 0)
		{
			num ^= MFLABPHCKND.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (KBHCBAHHAOO != 0L)
		{
			num ^= KBHCBAHHAOO.GetHashCode();
		}
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		num ^= ACJEFEGGNED.GetHashCode();
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IEPCHPLIGJL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(IEPCHPLIGJL);
		}
		if (MFLABPHCKND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MFLABPHCKND);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (KBHCBAHHAOO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(KBHCBAHHAOO);
		}
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
