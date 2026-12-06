using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FEHENPDAGNH : IMessage<FEHENPDAGNH>, IMessage, IEquatable<FEHENPDAGNH>, IDeepCloneable<FEHENPDAGNH>, IBufferMessage
{
	private static readonly MessageParser<FEHENPDAGNH> MMNJJHHIGGP = new MessageParser<FEHENPDAGNH>(() => new FEHENPDAGNH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OKKNBJAJHGN = 1;

	private static readonly FieldCodec<uint> NMBIGKILGBA = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> MNEONENBHOO = new RepeatedField<uint>();

	public const int JIIMNJLKMGM = 2;

	private static readonly MapField<uint, KJPOBLNMIJL>.Codec CCFGMHNLDIK = new MapField<uint, KJPOBLNMIJL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KJPOBLNMIJL.IDHIIDONIOL), 18u);

	private readonly MapField<uint, KJPOBLNMIJL> ADAJAKHPCCH = new MapField<uint, KJPOBLNMIJL>();

	public const int LHJBCCHLLHB = 3;

	private KKOFEJDEGHD OABFILPBLDD;

	public const int GHBIKNNCIGB = 4;

	private PMIADJBHGDP CNJHONOFOPA;

	public const int IBJILAAOGCB = 5;

	private static readonly FieldCodec<MFFCHPCMCLL> NDBFAHNBKDF = FieldCodec.ForMessage(42u, MFFCHPCMCLL.IDHIIDONIOL);

	private readonly RepeatedField<MFFCHPCMCLL> MDPBEDPHFHI = new RepeatedField<MFFCHPCMCLL>();

	public const int AEJPBJADEGL = 6;

	private static readonly FieldCodec<uint> LLCOBPEILOJ = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> PBIJIJMCLEE = new RepeatedField<uint>();

	public const int PNECKGGNCDF = 8;

	private uint PFLAEFBHHFB;

	public const int CANIKNOEGPI = 9;

	private bool KANPOEFBNOG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FEHENPDAGNH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMaylingStoreReflection.Descriptor.MessageTypes.get_Item(0);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OHKMGMLPMGK => MNEONENBHOO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KJPOBLNMIJL> NPILLEDPDKO => ADAJAKHPCCH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKOFEJDEGHD BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PMIADJBHGDP JCIAPLDKPFJ
	{
		get
		{
			return CNJHONOFOPA;
		}
		set
		{
			CNJHONOFOPA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MFFCHPCMCLL> GDPNDBBMCCC => MDPBEDPHFHI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> KIEACLCKGMG => PBIJIJMCLEE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEFCFMELAHH
	{
		get
		{
			return PFLAEFBHHFB;
		}
		set
		{
			PFLAEFBHHFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MFFBKACMPJA
	{
		get
		{
			return KANPOEFBNOG;
		}
		set
		{
			KANPOEFBNOG = value;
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
			case 8u:
			case 10u:
				MNEONENBHOO.AddEntriesFrom(ref NJLELAOLJLP, NMBIGKILGBA);
				break;
			case 18u:
				ADAJAKHPCCH.AddEntriesFrom(ref NJLELAOLJLP, CCFGMHNLDIK);
				break;
			case 24u:
				BFNMHCFDELN = (KKOFEJDEGHD)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				if (CNJHONOFOPA == null)
				{
					JCIAPLDKPFJ = new PMIADJBHGDP();
				}
				NJLELAOLJLP.ReadMessage(JCIAPLDKPFJ);
				break;
			case 42u:
				MDPBEDPHFHI.AddEntriesFrom(ref NJLELAOLJLP, NDBFAHNBKDF);
				break;
			case 48u:
			case 50u:
				PBIJIJMCLEE.AddEntriesFrom(ref NJLELAOLJLP, LLCOBPEILOJ);
				break;
			case 64u:
				IEFCFMELAHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				MFFBKACMPJA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MNEONENBHOO.WriteTo(ref PIDKCNDGKEF, NMBIGKILGBA);
		ADAJAKHPCCH.WriteTo(ref PIDKCNDGKEF, CCFGMHNLDIK);
		if (BFNMHCFDELN != KKOFEJDEGHD.Close)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)BFNMHCFDELN);
		}
		if (CNJHONOFOPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JCIAPLDKPFJ);
		}
		MDPBEDPHFHI.WriteTo(ref PIDKCNDGKEF, NDBFAHNBKDF);
		PBIJIJMCLEE.WriteTo(ref PIDKCNDGKEF, LLCOBPEILOJ);
		if (IEFCFMELAHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IEFCFMELAHH);
		}
		if (MFFBKACMPJA)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(MFFBKACMPJA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEHENPDAGNH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FEHENPDAGNH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FEHENPDAGNH(FEHENPDAGNH FAGMGGJEEDO)
		: this()
	{
		MNEONENBHOO = FAGMGGJEEDO.MNEONENBHOO.Clone();
		ADAJAKHPCCH = FAGMGGJEEDO.ADAJAKHPCCH.Clone();
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		CNJHONOFOPA = ((FAGMGGJEEDO.CNJHONOFOPA != null) ? FAGMGGJEEDO.CNJHONOFOPA.Clone() : null);
		MDPBEDPHFHI = FAGMGGJEEDO.MDPBEDPHFHI.Clone();
		PBIJIJMCLEE = FAGMGGJEEDO.PBIJIJMCLEE.Clone();
		PFLAEFBHHFB = FAGMGGJEEDO.PFLAEFBHHFB;
		KANPOEFBNOG = FAGMGGJEEDO.KANPOEFBNOG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MNEONENBHOO.CalculateSize(NMBIGKILGBA);
		num += ADAJAKHPCCH.CalculateSize(CCFGMHNLDIK);
		if (BFNMHCFDELN != KKOFEJDEGHD.Close)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BFNMHCFDELN);
		}
		if (CNJHONOFOPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JCIAPLDKPFJ);
		}
		num += MDPBEDPHFHI.CalculateSize(NDBFAHNBKDF);
		num += PBIJIJMCLEE.CalculateSize(LLCOBPEILOJ);
		if (IEFCFMELAHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFCFMELAHH);
		}
		if (MFFBKACMPJA)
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
	public bool Equals(FEHENPDAGNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MNEONENBHOO.Equals(FAGMGGJEEDO.MNEONENBHOO))
		{
			return false;
		}
		if (!NPILLEDPDKO.Equals(FAGMGGJEEDO.NPILLEDPDKO))
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!object.Equals(JCIAPLDKPFJ, FAGMGGJEEDO.JCIAPLDKPFJ))
		{
			return false;
		}
		if (!MDPBEDPHFHI.Equals(FAGMGGJEEDO.MDPBEDPHFHI))
		{
			return false;
		}
		if (!PBIJIJMCLEE.Equals(FAGMGGJEEDO.PBIJIJMCLEE))
		{
			return false;
		}
		if (IEFCFMELAHH != FAGMGGJEEDO.IEFCFMELAHH)
		{
			return false;
		}
		if (MFFBKACMPJA != FAGMGGJEEDO.MFFBKACMPJA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= MNEONENBHOO.GetHashCode();
		num ^= NPILLEDPDKO.GetHashCode();
		if (BFNMHCFDELN != KKOFEJDEGHD.Close)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (CNJHONOFOPA != null)
		{
			num ^= JCIAPLDKPFJ.GetHashCode();
		}
		num ^= MDPBEDPHFHI.GetHashCode();
		num ^= PBIJIJMCLEE.GetHashCode();
		if (IEFCFMELAHH != 0)
		{
			num ^= IEFCFMELAHH.GetHashCode();
		}
		if (MFFBKACMPJA)
		{
			num ^= MFFBKACMPJA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FEHENPDAGNH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		MNEONENBHOO.Add(FAGMGGJEEDO.MNEONENBHOO);
		ADAJAKHPCCH.Add(FAGMGGJEEDO.ADAJAKHPCCH);
		if (FAGMGGJEEDO.BFNMHCFDELN != KKOFEJDEGHD.Close)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		if (FAGMGGJEEDO.CNJHONOFOPA != null)
		{
			if (CNJHONOFOPA == null)
			{
				JCIAPLDKPFJ = new PMIADJBHGDP();
			}
			JCIAPLDKPFJ.MergeFrom(FAGMGGJEEDO.JCIAPLDKPFJ);
		}
		MDPBEDPHFHI.Add(FAGMGGJEEDO.MDPBEDPHFHI);
		PBIJIJMCLEE.Add(FAGMGGJEEDO.PBIJIJMCLEE);
		if (FAGMGGJEEDO.IEFCFMELAHH != 0)
		{
			IEFCFMELAHH = FAGMGGJEEDO.IEFCFMELAHH;
		}
		if (FAGMGGJEEDO.MFFBKACMPJA)
		{
			MFFBKACMPJA = FAGMGGJEEDO.MFFBKACMPJA;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FEHENPDAGNH Clone()
	{
		return new FEHENPDAGNH(this);
	}
}
