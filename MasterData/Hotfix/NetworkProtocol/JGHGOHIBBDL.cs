using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JGHGOHIBBDL : IMessage<JGHGOHIBBDL>, IMessage, IEquatable<JGHGOHIBBDL>, IDeepCloneable<JGHGOHIBBDL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JGHGOHIBBDL> MMNJJHHIGGP = new MessageParser<JGHGOHIBBDL>(() => new JGHGOHIBBDL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int BKMJPKFBMHM = 2;

	private static readonly FieldCodec<uint> GEHEKIGBFEF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> EJDIIPHGEJD = new RepeatedField<uint>();

	public const int NNJKPJKPNOC = 3;

	private static readonly MapField<uint, CEAEFDODDFO>.Codec KPNBLIFNDAL = new MapField<uint, CEAEFDODDFO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CEAEFDODDFO.IDHIIDONIOL), 26u);

	private readonly MapField<uint, CEAEFDODDFO> EIDJDBKMGAN = new MapField<uint, CEAEFDODDFO>();

	public const int CILIMEJFIJD = 4;

	private static readonly FieldCodec<uint> GJMKPOMPMBP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GLIELKLMPMO = new RepeatedField<uint>();

	public const int IDMHGACILLN = 5;

	private static readonly FieldCodec<uint> PGBCHMCJLMH = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> JPBHCHCJNFH = new RepeatedField<uint>();

	public const int KAHAECKDBNF = 6;

	private uint CBBCBFILOBB;

	public const int BBMKPLJIKFM = 7;

	private KDLFDPBJKBH CLNEGIAHEBI;

	public const int IHPAJKJELAL = 8;

	private PEGMCKGFJHN JHFGEKGIPPI;

	public const int LIMODGMMPME = 9;

	private uint APKNCDMPKAB;

	public const int BCAGMBNHOFL = 10;

	private uint ELBJDDJNDPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JGHGOHIBBDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(40);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MOJENHHBOMH => EJDIIPHGEJD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, CEAEFDODDFO> OCAHJKLPGKK => EIDJDBKMGAN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EJINJNLEOFD => GLIELKLMPMO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> ADFFFMHNKHN => JPBHCHCJNFH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OPDMFEDMGIP
	{
		get
		{
			return CBBCBFILOBB;
		}
		set
		{
			CBBCBFILOBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDLFDPBJKBH CJKPLMIEDIO
	{
		get
		{
			return CLNEGIAHEBI;
		}
		set
		{
			CLNEGIAHEBI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PEGMCKGFJHN NPEBCGMOLHB
	{
		get
		{
			return JHFGEKGIPPI;
		}
		set
		{
			JHFGEKGIPPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LHPCJAELCBK
	{
		get
		{
			return APKNCDMPKAB;
		}
		set
		{
			APKNCDMPKAB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HMLOCELPAKD
	{
		get
		{
			return ELBJDDJNDPJ;
		}
		set
		{
			ELBJDDJNDPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGHGOHIBBDL Clone()
	{
		return new JGHGOHIBBDL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		EJDIIPHGEJD.WriteTo(ref PIDKCNDGKEF, GEHEKIGBFEF);
		EIDJDBKMGAN.WriteTo(ref PIDKCNDGKEF, KPNBLIFNDAL);
		GLIELKLMPMO.WriteTo(ref PIDKCNDGKEF, GJMKPOMPMBP);
		JPBHCHCJNFH.WriteTo(ref PIDKCNDGKEF, PGBCHMCJLMH);
		if (OPDMFEDMGIP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OPDMFEDMGIP);
		}
		if (CLNEGIAHEBI != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(CJKPLMIEDIO);
		}
		if (JHFGEKGIPPI != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(NPEBCGMOLHB);
		}
		if (LHPCJAELCBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LHPCJAELCBK);
		}
		if (HMLOCELPAKD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HMLOCELPAKD);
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
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		num ^= EJDIIPHGEJD.GetHashCode();
		num ^= OCAHJKLPGKK.GetHashCode();
		num ^= GLIELKLMPMO.GetHashCode();
		num ^= JPBHCHCJNFH.GetHashCode();
		if (OPDMFEDMGIP != 0)
		{
			num ^= OPDMFEDMGIP.GetHashCode();
		}
		if (CLNEGIAHEBI != null)
		{
			num ^= CJKPLMIEDIO.GetHashCode();
		}
		if (JHFGEKGIPPI != null)
		{
			num ^= NPEBCGMOLHB.GetHashCode();
		}
		if (LHPCJAELCBK != 0)
		{
			num ^= LHPCJAELCBK.GetHashCode();
		}
		if (HMLOCELPAKD != 0)
		{
			num ^= HMLOCELPAKD.GetHashCode();
		}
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGHGOHIBBDL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		num += EJDIIPHGEJD.CalculateSize(GEHEKIGBFEF);
		num += EIDJDBKMGAN.CalculateSize(KPNBLIFNDAL);
		num += GLIELKLMPMO.CalculateSize(GJMKPOMPMBP);
		num += JPBHCHCJNFH.CalculateSize(PGBCHMCJLMH);
		if (OPDMFEDMGIP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OPDMFEDMGIP);
		}
		if (CLNEGIAHEBI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CJKPLMIEDIO);
		}
		if (JHFGEKGIPPI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NPEBCGMOLHB);
		}
		if (LHPCJAELCBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHPCJAELCBK);
		}
		if (HMLOCELPAKD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMLOCELPAKD);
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

	public uint KGGCAEPMFHB()
	{
		return 10301u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JGHGOHIBBDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		EJDIIPHGEJD.Add(FAGMGGJEEDO.EJDIIPHGEJD);
		EIDJDBKMGAN.Add(FAGMGGJEEDO.EIDJDBKMGAN);
		GLIELKLMPMO.Add(FAGMGGJEEDO.GLIELKLMPMO);
		JPBHCHCJNFH.Add(FAGMGGJEEDO.JPBHCHCJNFH);
		if (FAGMGGJEEDO.OPDMFEDMGIP != 0)
		{
			OPDMFEDMGIP = FAGMGGJEEDO.OPDMFEDMGIP;
		}
		if (FAGMGGJEEDO.CLNEGIAHEBI != null)
		{
			if (CLNEGIAHEBI == null)
			{
				CJKPLMIEDIO = new KDLFDPBJKBH();
			}
			CJKPLMIEDIO.MergeFrom(FAGMGGJEEDO.CJKPLMIEDIO);
		}
		if (FAGMGGJEEDO.JHFGEKGIPPI != null)
		{
			if (JHFGEKGIPPI == null)
			{
				NPEBCGMOLHB = new PEGMCKGFJHN();
			}
			NPEBCGMOLHB.MergeFrom(FAGMGGJEEDO.NPEBCGMOLHB);
		}
		if (FAGMGGJEEDO.LHPCJAELCBK != 0)
		{
			LHPCJAELCBK = FAGMGGJEEDO.LHPCJAELCBK;
		}
		if (FAGMGGJEEDO.HMLOCELPAKD != 0)
		{
			HMLOCELPAKD = FAGMGGJEEDO.HMLOCELPAKD;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGHGOHIBBDL(JGHGOHIBBDL FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		EJDIIPHGEJD = FAGMGGJEEDO.EJDIIPHGEJD.Clone();
		EIDJDBKMGAN = FAGMGGJEEDO.EIDJDBKMGAN.Clone();
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO.Clone();
		JPBHCHCJNFH = FAGMGGJEEDO.JPBHCHCJNFH.Clone();
		CBBCBFILOBB = FAGMGGJEEDO.CBBCBFILOBB;
		CLNEGIAHEBI = ((FAGMGGJEEDO.CLNEGIAHEBI != null) ? FAGMGGJEEDO.CLNEGIAHEBI.Clone() : null);
		JHFGEKGIPPI = ((FAGMGGJEEDO.JHFGEKGIPPI != null) ? FAGMGGJEEDO.JHFGEKGIPPI.Clone() : null);
		APKNCDMPKAB = FAGMGGJEEDO.APKNCDMPKAB;
		ELBJDDJNDPJ = FAGMGGJEEDO.ELBJDDJNDPJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				EJDIIPHGEJD.AddEntriesFrom(ref NJLELAOLJLP, GEHEKIGBFEF);
				break;
			case 26u:
				EIDJDBKMGAN.AddEntriesFrom(ref NJLELAOLJLP, KPNBLIFNDAL);
				break;
			case 32u:
			case 34u:
				GLIELKLMPMO.AddEntriesFrom(ref NJLELAOLJLP, GJMKPOMPMBP);
				break;
			case 40u:
			case 42u:
				JPBHCHCJNFH.AddEntriesFrom(ref NJLELAOLJLP, PGBCHMCJLMH);
				break;
			case 48u:
				OPDMFEDMGIP = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (CLNEGIAHEBI == null)
				{
					CJKPLMIEDIO = new KDLFDPBJKBH();
				}
				NJLELAOLJLP.ReadMessage(CJKPLMIEDIO);
				break;
			case 66u:
				if (JHFGEKGIPPI == null)
				{
					NPEBCGMOLHB = new PEGMCKGFJHN();
				}
				NJLELAOLJLP.ReadMessage(NPEBCGMOLHB);
				break;
			case 72u:
				LHPCJAELCBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				HMLOCELPAKD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JGHGOHIBBDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!EJDIIPHGEJD.Equals(FAGMGGJEEDO.EJDIIPHGEJD))
		{
			return false;
		}
		if (!OCAHJKLPGKK.Equals(FAGMGGJEEDO.OCAHJKLPGKK))
		{
			return false;
		}
		if (!GLIELKLMPMO.Equals(FAGMGGJEEDO.GLIELKLMPMO))
		{
			return false;
		}
		if (!JPBHCHCJNFH.Equals(FAGMGGJEEDO.JPBHCHCJNFH))
		{
			return false;
		}
		if (OPDMFEDMGIP != FAGMGGJEEDO.OPDMFEDMGIP)
		{
			return false;
		}
		if (!object.Equals(CJKPLMIEDIO, FAGMGGJEEDO.CJKPLMIEDIO))
		{
			return false;
		}
		if (!object.Equals(NPEBCGMOLHB, FAGMGGJEEDO.NPEBCGMOLHB))
		{
			return false;
		}
		if (LHPCJAELCBK != FAGMGGJEEDO.LHPCJAELCBK)
		{
			return false;
		}
		if (HMLOCELPAKD != FAGMGGJEEDO.HMLOCELPAKD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGHGOHIBBDL()
	{
	}
}
