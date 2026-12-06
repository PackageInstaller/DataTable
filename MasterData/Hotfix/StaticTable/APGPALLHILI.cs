using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class APGPALLHILI : FNJFJGIKAEC, IMessage<APGPALLHILI>, IMessage, IEquatable<APGPALLHILI>, IDeepCloneable<APGPALLHILI>
{
	private static readonly MessageParser<APGPALLHILI> MMNJJHHIGGP = new MessageParser<APGPALLHILI>(() => new APGPALLHILI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HIMPMFHIGOA = 2;

	private uint EEPJEONBCLO;

	public const int KFFMBDJNKKP = 3;

	private uint EACCAJKCJAG;

	public const int IBBIHMDJMON = 4;

	private static readonly MapField<uint, uint>.Codec JNHJACGIBHD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> PCFPMIJGFPO = new MapField<uint, uint>();

	public const int PHHGGAEKHJA = 5;

	private static readonly MapField<uint, uint>.Codec PGIGGPEDPCC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 42u);

	private readonly MapField<uint, uint> HFBGDFGHJGL = new MapField<uint, uint>();

	public const int OIACHKLOIMP = 6;

	private uint KNPIOKBIEJD;

	public const int DMBLANODMLL = 7;

	private static readonly MapField<uint, uint>.Codec HMGPNFJPKEB = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> AKOBLLEIPPI = new MapField<uint, uint>();

	public const int MBOHKGECFDH = 8;

	private uint PKCIIBMAHFP;

	public const int CHDNMLDBLOC = 9;

	private static readonly FieldCodec<uint> AJIGKEKPGDI = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> HMOBFOEIENF = new RepeatedField<uint>();

	public const int PEIPGGBGBIG = 10;

	private JPKBLHJDOAI PPAPHABJIJL;

	public const int LIJKCACCFCP = 11;

	private uint NJGEHGGPOOM;

	public const int PDIOHJPAEPH = 12;

	private JPKBLHJDOAI KKHOEKAKDPJ;

	public const int COKEFKMAEED = 13;

	private string INHKHJHLFGH = "";

	[DebuggerNonUserCode]
	public static MessageParser<APGPALLHILI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeTalentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MEHKCJEJPLI
	{
		get
		{
			return EEPJEONBCLO;
		}
		set
		{
			EEPJEONBCLO = value;
		}
	}

	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	public MapField<uint, uint> NJAPFKJDJBP => PCFPMIJGFPO;

	[DebuggerNonUserCode]
	public MapField<uint, uint> MJCPBNAFPCH => HFBGDFGHJGL;

	[DebuggerNonUserCode]
	public uint DJNGLPLAJHI
	{
		get
		{
			return KNPIOKBIEJD;
		}
		set
		{
			KNPIOKBIEJD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MBDABOECGJH => AKOBLLEIPPI;

	[DebuggerNonUserCode]
	public uint EFCLLHGDKHF
	{
		get
		{
			return PKCIIBMAHFP;
		}
		set
		{
			PKCIIBMAHFP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OPHHLFEIINH => HMOBFOEIENF;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FFADPDLCOCH
	{
		get
		{
			return PPAPHABJIJL;
		}
		set
		{
			PPAPHABJIJL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OHCDDHKABLP
	{
		get
		{
			return NJGEHGGPOOM;
		}
		set
		{
			NJGEHGGPOOM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BDHCGOJKEEE
	{
		get
		{
			return KKHOEKAKDPJ;
		}
		set
		{
			KKHOEKAKDPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string EKKGFNKMKEH
	{
		get
		{
			return INHKHJHLFGH;
		}
		set
		{
			INHKHJHLFGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GNHLOGBGEIM => MEHKCJEJPLI;

	public uint DJGPNFNMKKD => NEHAAJCANMG;

	public MapField<uint, uint> FOFDDIEMHCJ => NJAPFKJDJBP;

	public MapField<uint, uint> PNOLOPIJJNI => MJCPBNAFPCH;

	public uint KOIJJDKOLDK => DJNGLPLAJHI;

	public MapField<uint, uint> KPLBBCMGMKJ => MBDABOECGJH;

	public uint FFJDLCIDHGC => EFCLLHGDKHF;

	public RepeatedField<uint> JHKALBHFGFN => OPHHLFEIINH;

	public JPKBLHJDOAI NEPIAEBJNJE => FFADPDLCOCH;

	public uint ACFCFDPDKEH => OHCDDHKABLP;

	public JPKBLHJDOAI HKOPECDCAHK => BDHCGOJKEEE;

	public string AEBKKCMDGII => EKKGFNKMKEH;

	[DebuggerNonUserCode]
	public void MergeFrom(APGPALLHILI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MEHKCJEJPLI != 0)
		{
			MEHKCJEJPLI = FAGMGGJEEDO.MEHKCJEJPLI;
		}
		if (FAGMGGJEEDO.NEHAAJCANMG != 0)
		{
			NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
		}
		PCFPMIJGFPO.Add(FAGMGGJEEDO.PCFPMIJGFPO);
		HFBGDFGHJGL.Add(FAGMGGJEEDO.HFBGDFGHJGL);
		if (FAGMGGJEEDO.DJNGLPLAJHI != 0)
		{
			DJNGLPLAJHI = FAGMGGJEEDO.DJNGLPLAJHI;
		}
		AKOBLLEIPPI.Add(FAGMGGJEEDO.AKOBLLEIPPI);
		if (FAGMGGJEEDO.EFCLLHGDKHF != 0)
		{
			EFCLLHGDKHF = FAGMGGJEEDO.EFCLLHGDKHF;
		}
		HMOBFOEIENF.Add(FAGMGGJEEDO.HMOBFOEIENF);
		if (FAGMGGJEEDO.PPAPHABJIJL != null)
		{
			if (PPAPHABJIJL == null)
			{
				PPAPHABJIJL = new JPKBLHJDOAI();
			}
			FFADPDLCOCH.MergeFrom(FAGMGGJEEDO.FFADPDLCOCH);
		}
		if (FAGMGGJEEDO.OHCDDHKABLP != 0)
		{
			OHCDDHKABLP = FAGMGGJEEDO.OHCDDHKABLP;
		}
		if (FAGMGGJEEDO.KKHOEKAKDPJ != null)
		{
			if (KKHOEKAKDPJ == null)
			{
				KKHOEKAKDPJ = new JPKBLHJDOAI();
			}
			BDHCGOJKEEE.MergeFrom(FAGMGGJEEDO.BDHCGOJKEEE);
		}
		if (FAGMGGJEEDO.EKKGFNKMKEH.Length != 0)
		{
			EKKGFNKMKEH = FAGMGGJEEDO.EKKGFNKMKEH;
		}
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
				MEHKCJEJPLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				PCFPMIJGFPO.AddEntriesFrom(NJLELAOLJLP, JNHJACGIBHD);
				break;
			case 42u:
				HFBGDFGHJGL.AddEntriesFrom(NJLELAOLJLP, PGIGGPEDPCC);
				break;
			case 48u:
				DJNGLPLAJHI = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				AKOBLLEIPPI.AddEntriesFrom(NJLELAOLJLP, HMGPNFJPKEB);
				break;
			case 64u:
				EFCLLHGDKHF = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				HMOBFOEIENF.AddEntriesFrom(NJLELAOLJLP, AJIGKEKPGDI);
				break;
			case 82u:
				if (PPAPHABJIJL == null)
				{
					PPAPHABJIJL = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PPAPHABJIJL);
				break;
			case 88u:
				OHCDDHKABLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 98u:
				if (KKHOEKAKDPJ == null)
				{
					KKHOEKAKDPJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KKHOEKAKDPJ);
				break;
			case 106u:
				EKKGFNKMKEH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MEHKCJEJPLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEHKCJEJPLI);
		}
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		num += PCFPMIJGFPO.CalculateSize(JNHJACGIBHD);
		num += HFBGDFGHJGL.CalculateSize(PGIGGPEDPCC);
		if (DJNGLPLAJHI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJNGLPLAJHI);
		}
		num += AKOBLLEIPPI.CalculateSize(HMGPNFJPKEB);
		if (EFCLLHGDKHF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EFCLLHGDKHF);
		}
		num += HMOBFOEIENF.CalculateSize(AJIGKEKPGDI);
		if (PPAPHABJIJL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFADPDLCOCH);
		}
		if (OHCDDHKABLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHCDDHKABLP);
		}
		if (KKHOEKAKDPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BDHCGOJKEEE);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EKKGFNKMKEH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public APGPALLHILI()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MEHKCJEJPLI != 0)
		{
			num ^= MEHKCJEJPLI.GetHashCode();
		}
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		num ^= NJAPFKJDJBP.GetHashCode();
		num ^= MJCPBNAFPCH.GetHashCode();
		if (DJNGLPLAJHI != 0)
		{
			num ^= DJNGLPLAJHI.GetHashCode();
		}
		num ^= MBDABOECGJH.GetHashCode();
		if (EFCLLHGDKHF != 0)
		{
			num ^= EFCLLHGDKHF.GetHashCode();
		}
		num ^= HMOBFOEIENF.GetHashCode();
		if (PPAPHABJIJL != null)
		{
			num ^= FFADPDLCOCH.GetHashCode();
		}
		if (OHCDDHKABLP != 0)
		{
			num ^= OHCDDHKABLP.GetHashCode();
		}
		if (KKHOEKAKDPJ != null)
		{
			num ^= BDHCGOJKEEE.GetHashCode();
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			num ^= EKKGFNKMKEH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(APGPALLHILI FAGMGGJEEDO)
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
		if (MEHKCJEJPLI != FAGMGGJEEDO.MEHKCJEJPLI)
		{
			return false;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (!NJAPFKJDJBP.Equals(FAGMGGJEEDO.NJAPFKJDJBP))
		{
			return false;
		}
		if (!MJCPBNAFPCH.Equals(FAGMGGJEEDO.MJCPBNAFPCH))
		{
			return false;
		}
		if (DJNGLPLAJHI != FAGMGGJEEDO.DJNGLPLAJHI)
		{
			return false;
		}
		if (!MBDABOECGJH.Equals(FAGMGGJEEDO.MBDABOECGJH))
		{
			return false;
		}
		if (EFCLLHGDKHF != FAGMGGJEEDO.EFCLLHGDKHF)
		{
			return false;
		}
		if (!HMOBFOEIENF.Equals(FAGMGGJEEDO.HMOBFOEIENF))
		{
			return false;
		}
		if (!object.Equals(FFADPDLCOCH, FAGMGGJEEDO.FFADPDLCOCH))
		{
			return false;
		}
		if (OHCDDHKABLP != FAGMGGJEEDO.OHCDDHKABLP)
		{
			return false;
		}
		if (!object.Equals(BDHCGOJKEEE, FAGMGGJEEDO.BDHCGOJKEEE))
		{
			return false;
		}
		if (EKKGFNKMKEH != FAGMGGJEEDO.EKKGFNKMKEH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as APGPALLHILI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MEHKCJEJPLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MEHKCJEJPLI);
		}
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		PCFPMIJGFPO.WriteTo(PIDKCNDGKEF, JNHJACGIBHD);
		HFBGDFGHJGL.WriteTo(PIDKCNDGKEF, PGIGGPEDPCC);
		if (DJNGLPLAJHI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DJNGLPLAJHI);
		}
		AKOBLLEIPPI.WriteTo(PIDKCNDGKEF, HMGPNFJPKEB);
		if (EFCLLHGDKHF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EFCLLHGDKHF);
		}
		HMOBFOEIENF.WriteTo(PIDKCNDGKEF, AJIGKEKPGDI);
		if (PPAPHABJIJL != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(FFADPDLCOCH);
		}
		if (OHCDDHKABLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(OHCDDHKABLP);
		}
		if (KKHOEKAKDPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(BDHCGOJKEEE);
		}
		if (EKKGFNKMKEH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(EKKGFNKMKEH);
		}
	}

	[DebuggerNonUserCode]
	public APGPALLHILI(APGPALLHILI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EEPJEONBCLO = FAGMGGJEEDO.EEPJEONBCLO;
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO.Clone();
		HFBGDFGHJGL = FAGMGGJEEDO.HFBGDFGHJGL.Clone();
		KNPIOKBIEJD = FAGMGGJEEDO.KNPIOKBIEJD;
		AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI.Clone();
		PKCIIBMAHFP = FAGMGGJEEDO.PKCIIBMAHFP;
		HMOBFOEIENF = FAGMGGJEEDO.HMOBFOEIENF.Clone();
		FFADPDLCOCH = ((FAGMGGJEEDO.PPAPHABJIJL != null) ? FAGMGGJEEDO.FFADPDLCOCH.Clone() : null);
		NJGEHGGPOOM = FAGMGGJEEDO.NJGEHGGPOOM;
		BDHCGOJKEEE = ((FAGMGGJEEDO.KKHOEKAKDPJ != null) ? FAGMGGJEEDO.BDHCGOJKEEE.Clone() : null);
		INHKHJHLFGH = FAGMGGJEEDO.INHKHJHLFGH;
	}

	[DebuggerNonUserCode]
	public APGPALLHILI Clone()
	{
		return new APGPALLHILI(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
