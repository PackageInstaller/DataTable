using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KEHMDGJBNCC : IMessage<KEHMDGJBNCC>, IMessage, IEquatable<KEHMDGJBNCC>, IDeepCloneable<KEHMDGJBNCC>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KEHMDGJBNCC> MMNJJHHIGGP = new MessageParser<KEHMDGJBNCC>(() => new KEHMDGJBNCC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OEMNBEAJAHI = 3;

	private uint JIBDBINBDPO;

	public const int AOMFEELIAMI = 2;

	private FGCFFBEKBKG JOAMJMMGLNE;

	public const int GJEINLEGGCH = 1;

	private static readonly FieldCodec<PGCEMCDNEJI> PBFIEJOEFPK = FieldCodec.ForMessage(10u, PGCEMCDNEJI.IDHIIDONIOL);

	private readonly RepeatedField<PGCEMCDNEJI> LCMECKLNNCK = new RepeatedField<PGCEMCDNEJI>();

	public const int LOCMOCGIOHA = 5;

	private FLCDGBIOPLE HKIFKEJBCBM;

	public const int IPBKKHDCNCK = 4;

	private uint JCELIGKOEOH;

	public const int PNECKGGNCDF = 6;

	private static readonly MapField<uint, uint>.Codec GGEJPMDIHML = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> PFLAEFBHHFB = new MapField<uint, uint>();

	public const int FBLPAFFGIAA = 7;

	private uint OEILNAJJNAK;

	public const int OEEGAOILAAM = 8;

	private bool GEADGINIMKC;

	public const int AMOBJKMFENB = 9;

	private PGBKJMJHMEG APNNEMIJFAC;

	public const int EDGHIKFNPAG = 10;

	private static readonly FieldCodec<uint> BFFBFJDHALM = FieldCodec.ForUInt32(82u);

	private readonly RepeatedField<uint> EFDGFGFINIF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KEHMDGJBNCC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BCHKCJMBCJF
	{
		get
		{
			return JIBDBINBDPO;
		}
		set
		{
			JIBDBINBDPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGCFFBEKBKG DPKKCNDIHKI
	{
		get
		{
			return JOAMJMMGLNE;
		}
		set
		{
			JOAMJMMGLNE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<PGCEMCDNEJI> BGOBEEDFHOL => LCMECKLNNCK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FLCDGBIOPLE HMNKDBFJBOF
	{
		get
		{
			return HKIFKEJBCBM;
		}
		set
		{
			HKIFKEJBCBM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GOHDCAIMNLO
	{
		get
		{
			return JCELIGKOEOH;
		}
		set
		{
			JCELIGKOEOH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> IEFCFMELAHH => PFLAEFBHHFB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PEOLAACDBOE
	{
		get
		{
			return OEILNAJJNAK;
		}
		set
		{
			OEILNAJJNAK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FDDLILPKBME
	{
		get
		{
			return GEADGINIMKC;
		}
		set
		{
			GEADGINIMKC = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PGBKJMJHMEG CDIMMLAGOKL
	{
		get
		{
			return APNNEMIJFAC;
		}
		set
		{
			APNNEMIJFAC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FALNDIIHIIK => EFDGFGFINIF;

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
				LCMECKLNNCK.AddEntriesFrom(ref NJLELAOLJLP, PBFIEJOEFPK);
				break;
			case 18u:
				if (JOAMJMMGLNE == null)
				{
					DPKKCNDIHKI = new FGCFFBEKBKG();
				}
				NJLELAOLJLP.ReadMessage(DPKKCNDIHKI);
				break;
			case 24u:
				BCHKCJMBCJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GOHDCAIMNLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (HKIFKEJBCBM == null)
				{
					HMNKDBFJBOF = new FLCDGBIOPLE();
				}
				NJLELAOLJLP.ReadMessage(HMNKDBFJBOF);
				break;
			case 50u:
				PFLAEFBHHFB.AddEntriesFrom(ref NJLELAOLJLP, GGEJPMDIHML);
				break;
			case 56u:
				PEOLAACDBOE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				FDDLILPKBME = NJLELAOLJLP.ReadBool();
				break;
			case 74u:
				if (APNNEMIJFAC == null)
				{
					CDIMMLAGOKL = new PGBKJMJHMEG();
				}
				NJLELAOLJLP.ReadMessage(CDIMMLAGOKL);
				break;
			case 80u:
			case 82u:
				EFDGFGFINIF.AddEntriesFrom(ref NJLELAOLJLP, BFFBFJDHALM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KEHMDGJBNCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BCHKCJMBCJF != FAGMGGJEEDO.BCHKCJMBCJF)
		{
			return false;
		}
		if (!object.Equals(DPKKCNDIHKI, FAGMGGJEEDO.DPKKCNDIHKI))
		{
			return false;
		}
		if (!LCMECKLNNCK.Equals(FAGMGGJEEDO.LCMECKLNNCK))
		{
			return false;
		}
		if (!object.Equals(HMNKDBFJBOF, FAGMGGJEEDO.HMNKDBFJBOF))
		{
			return false;
		}
		if (GOHDCAIMNLO != FAGMGGJEEDO.GOHDCAIMNLO)
		{
			return false;
		}
		if (!IEFCFMELAHH.Equals(FAGMGGJEEDO.IEFCFMELAHH))
		{
			return false;
		}
		if (PEOLAACDBOE != FAGMGGJEEDO.PEOLAACDBOE)
		{
			return false;
		}
		if (FDDLILPKBME != FAGMGGJEEDO.FDDLILPKBME)
		{
			return false;
		}
		if (!object.Equals(CDIMMLAGOKL, FAGMGGJEEDO.CDIMMLAGOKL))
		{
			return false;
		}
		if (!EFDGFGFINIF.Equals(FAGMGGJEEDO.EFDGFGFINIF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KEHMDGJBNCC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BCHKCJMBCJF != 0)
		{
			BCHKCJMBCJF = FAGMGGJEEDO.BCHKCJMBCJF;
		}
		if (FAGMGGJEEDO.JOAMJMMGLNE != null)
		{
			if (JOAMJMMGLNE == null)
			{
				DPKKCNDIHKI = new FGCFFBEKBKG();
			}
			DPKKCNDIHKI.MergeFrom(FAGMGGJEEDO.DPKKCNDIHKI);
		}
		LCMECKLNNCK.Add(FAGMGGJEEDO.LCMECKLNNCK);
		if (FAGMGGJEEDO.HKIFKEJBCBM != null)
		{
			if (HKIFKEJBCBM == null)
			{
				HMNKDBFJBOF = new FLCDGBIOPLE();
			}
			HMNKDBFJBOF.MergeFrom(FAGMGGJEEDO.HMNKDBFJBOF);
		}
		if (FAGMGGJEEDO.GOHDCAIMNLO != 0)
		{
			GOHDCAIMNLO = FAGMGGJEEDO.GOHDCAIMNLO;
		}
		PFLAEFBHHFB.Add(FAGMGGJEEDO.PFLAEFBHHFB);
		if (FAGMGGJEEDO.PEOLAACDBOE != 0)
		{
			PEOLAACDBOE = FAGMGGJEEDO.PEOLAACDBOE;
		}
		if (FAGMGGJEEDO.FDDLILPKBME)
		{
			FDDLILPKBME = FAGMGGJEEDO.FDDLILPKBME;
		}
		if (FAGMGGJEEDO.APNNEMIJFAC != null)
		{
			if (APNNEMIJFAC == null)
			{
				CDIMMLAGOKL = new PGBKJMJHMEG();
			}
			CDIMMLAGOKL.MergeFrom(FAGMGGJEEDO.CDIMMLAGOKL);
		}
		EFDGFGFINIF.Add(FAGMGGJEEDO.EFDGFGFINIF);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KEHMDGJBNCC);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BCHKCJMBCJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCHKCJMBCJF);
		}
		if (JOAMJMMGLNE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DPKKCNDIHKI);
		}
		num += LCMECKLNNCK.CalculateSize(PBFIEJOEFPK);
		if (HKIFKEJBCBM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HMNKDBFJBOF);
		}
		if (GOHDCAIMNLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOHDCAIMNLO);
		}
		num += PFLAEFBHHFB.CalculateSize(GGEJPMDIHML);
		if (PEOLAACDBOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEOLAACDBOE);
		}
		if (FDDLILPKBME)
		{
			num += 2;
		}
		if (APNNEMIJFAC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CDIMMLAGOKL);
		}
		num += EFDGFGFINIF.CalculateSize(BFFBFJDHALM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCMECKLNNCK.WriteTo(ref PIDKCNDGKEF, PBFIEJOEFPK);
		if (JOAMJMMGLNE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(DPKKCNDIHKI);
		}
		if (BCHKCJMBCJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BCHKCJMBCJF);
		}
		if (GOHDCAIMNLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GOHDCAIMNLO);
		}
		if (HKIFKEJBCBM != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HMNKDBFJBOF);
		}
		PFLAEFBHHFB.WriteTo(ref PIDKCNDGKEF, GGEJPMDIHML);
		if (PEOLAACDBOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PEOLAACDBOE);
		}
		if (FDDLILPKBME)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(FDDLILPKBME);
		}
		if (APNNEMIJFAC != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(CDIMMLAGOKL);
		}
		EFDGFGFINIF.WriteTo(ref PIDKCNDGKEF, BFFBFJDHALM);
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
	public KEHMDGJBNCC(KEHMDGJBNCC FAGMGGJEEDO)
		: this()
	{
		JIBDBINBDPO = FAGMGGJEEDO.JIBDBINBDPO;
		JOAMJMMGLNE = ((FAGMGGJEEDO.JOAMJMMGLNE != null) ? FAGMGGJEEDO.JOAMJMMGLNE.Clone() : null);
		LCMECKLNNCK = FAGMGGJEEDO.LCMECKLNNCK.Clone();
		HKIFKEJBCBM = ((FAGMGGJEEDO.HKIFKEJBCBM != null) ? FAGMGGJEEDO.HKIFKEJBCBM.Clone() : null);
		JCELIGKOEOH = FAGMGGJEEDO.JCELIGKOEOH;
		PFLAEFBHHFB = FAGMGGJEEDO.PFLAEFBHHFB.Clone();
		OEILNAJJNAK = FAGMGGJEEDO.OEILNAJJNAK;
		GEADGINIMKC = FAGMGGJEEDO.GEADGINIMKC;
		APNNEMIJFAC = ((FAGMGGJEEDO.APNNEMIJFAC != null) ? FAGMGGJEEDO.APNNEMIJFAC.Clone() : null);
		EFDGFGFINIF = FAGMGGJEEDO.EFDGFGFINIF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEHMDGJBNCC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BCHKCJMBCJF != 0)
		{
			num ^= BCHKCJMBCJF.GetHashCode();
		}
		if (JOAMJMMGLNE != null)
		{
			num ^= DPKKCNDIHKI.GetHashCode();
		}
		num ^= LCMECKLNNCK.GetHashCode();
		if (HKIFKEJBCBM != null)
		{
			num ^= HMNKDBFJBOF.GetHashCode();
		}
		if (GOHDCAIMNLO != 0)
		{
			num ^= GOHDCAIMNLO.GetHashCode();
		}
		num ^= IEFCFMELAHH.GetHashCode();
		if (PEOLAACDBOE != 0)
		{
			num ^= PEOLAACDBOE.GetHashCode();
		}
		if (FDDLILPKBME)
		{
			num ^= FDDLILPKBME.GetHashCode();
		}
		if (APNNEMIJFAC != null)
		{
			num ^= CDIMMLAGOKL.GetHashCode();
		}
		num ^= EFDGFGFINIF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KEHMDGJBNCC Clone()
	{
		return new KEHMDGJBNCC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	public uint KGGCAEPMFHB()
	{
		return 10402u;
	}
}
