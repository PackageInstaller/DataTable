using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KJGJNJCAAPF : FNJFJGIKAEC, IMessage<KJGJNJCAAPF>, IMessage, IEquatable<KJGJNJCAAPF>, IDeepCloneable<KJGJNJCAAPF>
{
	private static readonly MessageParser<KJGJNJCAAPF> MMNJJHHIGGP = new MessageParser<KJGJNJCAAPF>(() => new KJGJNJCAAPF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CILIMEJFIJD = 2;

	private uint GLIELKLMPMO;

	public const int DDDIBKOKHKK = 3;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int HBGOFNHFGNK = 4;

	private string IJLNFFBALJC = "";

	public const int IIKELDLOOFM = 5;

	private int IHHBEMMENOH;

	public const int KICGFFCCOKJ = 6;

	private static readonly MapField<uint, uint>.Codec DONLFHOGIGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> NLBCGEAAFKB = new MapField<uint, uint>();

	public const int KPFPKKIKNKA = 7;

	private static readonly FieldCodec<uint> HGABFOCDGNJ = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> CGFKEOCDFIE = new RepeatedField<uint>();

	public const int FMGHIKFGDFI = 8;

	private uint JIPPHHAKLNE;

	public const int BHPFJFFPECJ = 9;

	private static readonly FieldCodec<uint> MCDIKALDJOO = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> PKMBFANCHGJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KJGJNJCAAPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RepositoryTagReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> PGKJBONHNNF => NLBCGEAAFKB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> GBKPDCPIKLK => CGFKEOCDFIE;

	[DebuggerNonUserCode]
	public uint AABJCILCDJO
	{
		get
		{
			return JIPPHHAKLNE;
		}
		set
		{
			JIPPHHAKLNE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OLDFGCILFKA => PKMBFANCHGJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CKGCAOMHEGM => EJINJNLEOFD;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public string HJANMMINPGN => GPCAEFFCAME;

	public int AKJFLNJEBCF => IDHNKHMOEHN;

	public MapField<uint, uint> MJILKNNBMHD => PGKJBONHNNF;

	public RepeatedField<uint> HAPEDGAIAMF => GBKPDCPIKLK;

	public uint DGHCCLHKGGA => AABJCILCDJO;

	public RepeatedField<uint> PFGLOFAEPCB => OLDFGCILFKA;

	[DebuggerNonUserCode]
	public KJGJNJCAAPF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EJINJNLEOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 34u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadInt32();
				break;
			case 50u:
				NLBCGEAAFKB.AddEntriesFrom(NJLELAOLJLP, DONLFHOGIGK);
				break;
			case 56u:
			case 58u:
				CGFKEOCDFIE.AddEntriesFrom(NJLELAOLJLP, HGABFOCDGNJ);
				break;
			case 64u:
				AABJCILCDJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				PKMBFANCHGJ.AddEntriesFrom(NJLELAOLJLP, MCDIKALDJOO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KJGJNJCAAPF(KJGJNJCAAPF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		NLBCGEAAFKB = FAGMGGJEEDO.NLBCGEAAFKB.Clone();
		CGFKEOCDFIE = FAGMGGJEEDO.CGFKEOCDFIE.Clone();
		JIPPHHAKLNE = FAGMGGJEEDO.JIPPHHAKLNE;
		PKMBFANCHGJ = FAGMGGJEEDO.PKMBFANCHGJ.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EJINJNLEOFD != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		num ^= PGKJBONHNNF.GetHashCode();
		num ^= CGFKEOCDFIE.GetHashCode();
		if (AABJCILCDJO != 0)
		{
			num ^= AABJCILCDJO.GetHashCode();
		}
		return num ^ PKMBFANCHGJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EJINJNLEOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJINJNLEOFD);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDHNKHMOEHN);
		}
		num += NLBCGEAAFKB.CalculateSize(DONLFHOGIGK);
		num += CGFKEOCDFIE.CalculateSize(HGABFOCDGNJ);
		if (AABJCILCDJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AABJCILCDJO);
		}
		return num + PKMBFANCHGJ.CalculateSize(MCDIKALDJOO);
	}

	[DebuggerNonUserCode]
	public bool Equals(KJGJNJCAAPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (!PGKJBONHNNF.Equals(FAGMGGJEEDO.PGKJBONHNNF))
		{
			return false;
		}
		if (!CGFKEOCDFIE.Equals(FAGMGGJEEDO.CGFKEOCDFIE))
		{
			return false;
		}
		if (AABJCILCDJO != FAGMGGJEEDO.AABJCILCDJO)
		{
			return false;
		}
		if (!PKMBFANCHGJ.Equals(FAGMGGJEEDO.PKMBFANCHGJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJGJNJCAAPF);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KJGJNJCAAPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EJINJNLEOFD != 0)
		{
			EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		NLBCGEAAFKB.Add(FAGMGGJEEDO.NLBCGEAAFKB);
		CGFKEOCDFIE.Add(FAGMGGJEEDO.CGFKEOCDFIE);
		if (FAGMGGJEEDO.AABJCILCDJO != 0)
		{
			AABJCILCDJO = FAGMGGJEEDO.AABJCILCDJO;
		}
		PKMBFANCHGJ.Add(FAGMGGJEEDO.PKMBFANCHGJ);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KJGJNJCAAPF Clone()
	{
		return new KJGJNJCAAPF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EJINJNLEOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EJINJNLEOFD);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(IDHNKHMOEHN);
		}
		NLBCGEAAFKB.WriteTo(PIDKCNDGKEF, DONLFHOGIGK);
		CGFKEOCDFIE.WriteTo(PIDKCNDGKEF, HGABFOCDGNJ);
		if (AABJCILCDJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AABJCILCDJO);
		}
		PKMBFANCHGJ.WriteTo(PIDKCNDGKEF, MCDIKALDJOO);
	}
}
