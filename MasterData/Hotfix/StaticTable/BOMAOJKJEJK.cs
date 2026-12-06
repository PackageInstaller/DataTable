using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BOMAOJKJEJK : FNJFJGIKAEC, IMessage<BOMAOJKJEJK>, IMessage, IEquatable<BOMAOJKJEJK>, IDeepCloneable<BOMAOJKJEJK>
{
	private static readonly MessageParser<BOMAOJKJEJK> MMNJJHHIGGP = new MessageParser<BOMAOJKJEJK>(() => new BOMAOJKJEJK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LNCPDMMJGDK = 2;

	private uint HDHFNLJMNMO;

	public const int MDLGBJKNMMK = 3;

	private uint COJCBFKACCD;

	public const int KLMCDPGCOHD = 4;

	private uint EMKPNAFLBDK;

	public const int BDCHKBEELKJ = 5;

	private bool BANADICKAFH;

	public const int NCINFPFKICI = 6;

	private static readonly FieldCodec<int> IPCOLLPEHEB = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> JIOBJNKOKNA = new RepeatedField<int>();

	public const int ADECOLDLOMN = 7;

	private uint APOHHJLIOFL;

	public const int HOPMFCAPIDP = 8;

	private string HJBFAHCMIJH = "";

	public const int FENJFOCJPEK = 9;

	private string PNGLKCFCABA = "";

	public const int HEMCNJCPGBK = 10;

	private string HLAEPBCHFMP = "";

	public const int OEEOKNIGEJO = 11;

	private string GDJFLFEPBLO = "";

	public const int ICHKDELEKHM = 12;

	private static readonly FieldCodec<uint> CKOBNACIIAD = FieldCodec.ForUInt32(98u);

	private readonly RepeatedField<uint> NGIOIKMLLBE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BOMAOJKJEJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzCartpointDepotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GACNGCCMGKC
	{
		get
		{
			return HDHFNLJMNMO;
		}
		set
		{
			HDHFNLJMNMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AFCKCGOPEPP
	{
		get
		{
			return COJCBFKACCD;
		}
		set
		{
			COJCBFKACCD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CMIGLFEPOPP
	{
		get
		{
			return EMKPNAFLBDK;
		}
		set
		{
			EMKPNAFLBDK = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NKFLBLPGBGH
	{
		get
		{
			return BANADICKAFH;
		}
		set
		{
			BANADICKAFH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> BMPKMJAHGJB => JIOBJNKOKNA;

	[DebuggerNonUserCode]
	public uint FNAPKPEHCGE
	{
		get
		{
			return APOHHJLIOFL;
		}
		set
		{
			APOHHJLIOFL = value;
		}
	}

	[DebuggerNonUserCode]
	public string BJHGAJJCCJB
	{
		get
		{
			return HJBFAHCMIJH;
		}
		set
		{
			HJBFAHCMIJH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LIAGGGHDDPG
	{
		get
		{
			return PNGLKCFCABA;
		}
		set
		{
			PNGLKCFCABA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AMECEFACHGL
	{
		get
		{
			return HLAEPBCHFMP;
		}
		set
		{
			HLAEPBCHFMP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string JBPMBMKKKAI
	{
		get
		{
			return GDJFLFEPBLO;
		}
		set
		{
			GDJFLFEPBLO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IFEECAHLMCF => NGIOIKMLLBE;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CCPHJHDAEJA => GACNGCCMGKC;

	public uint AFIBIPACKNA => AFCKCGOPEPP;

	public uint FJNEBEOBLNL => CMIGLFEPOPP;

	public bool ANPPCAEEICO => NKFLBLPGBGH;

	public RepeatedField<int> OPADFCOKLIM => BMPKMJAHGJB;

	public uint ILIPPPDCIBN => FNAPKPEHCGE;

	public string FOBJNGDGMON => BJHGAJJCCJB;

	public string LDHAJNLDGHF => LIAGGGHDDPG;

	public string ONOPILJLNFG => AMECEFACHGL;

	public string ODONEHNOPDO => JBPMBMKKKAI;

	public RepeatedField<uint> HLJLFIJJNDI => IFEECAHLMCF;

	[DebuggerNonUserCode]
	public void MergeFrom(BOMAOJKJEJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GACNGCCMGKC != 0)
			{
				GACNGCCMGKC = FAGMGGJEEDO.GACNGCCMGKC;
			}
			if (FAGMGGJEEDO.AFCKCGOPEPP != 0)
			{
				AFCKCGOPEPP = FAGMGGJEEDO.AFCKCGOPEPP;
			}
			if (FAGMGGJEEDO.CMIGLFEPOPP != 0)
			{
				CMIGLFEPOPP = FAGMGGJEEDO.CMIGLFEPOPP;
			}
			if (FAGMGGJEEDO.NKFLBLPGBGH)
			{
				NKFLBLPGBGH = FAGMGGJEEDO.NKFLBLPGBGH;
			}
			JIOBJNKOKNA.Add(FAGMGGJEEDO.JIOBJNKOKNA);
			if (FAGMGGJEEDO.FNAPKPEHCGE != 0)
			{
				FNAPKPEHCGE = FAGMGGJEEDO.FNAPKPEHCGE;
			}
			if (FAGMGGJEEDO.BJHGAJJCCJB.Length != 0)
			{
				BJHGAJJCCJB = FAGMGGJEEDO.BJHGAJJCCJB;
			}
			if (FAGMGGJEEDO.LIAGGGHDDPG.Length != 0)
			{
				LIAGGGHDDPG = FAGMGGJEEDO.LIAGGGHDDPG;
			}
			if (FAGMGGJEEDO.AMECEFACHGL.Length != 0)
			{
				AMECEFACHGL = FAGMGGJEEDO.AMECEFACHGL;
			}
			if (FAGMGGJEEDO.JBPMBMKKKAI.Length != 0)
			{
				JBPMBMKKKAI = FAGMGGJEEDO.JBPMBMKKKAI;
			}
			NGIOIKMLLBE.Add(FAGMGGJEEDO.NGIOIKMLLBE);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BOMAOJKJEJK);
	}

	[DebuggerNonUserCode]
	public BOMAOJKJEJK Clone()
	{
		return new BOMAOJKJEJK(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				GACNGCCMGKC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AFCKCGOPEPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CMIGLFEPOPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NKFLBLPGBGH = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
			case 50u:
				JIOBJNKOKNA.AddEntriesFrom(NJLELAOLJLP, IPCOLLPEHEB);
				break;
			case 56u:
				FNAPKPEHCGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				BJHGAJJCCJB = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				LIAGGGHDDPG = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				AMECEFACHGL = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				JBPMBMKKKAI = NJLELAOLJLP.ReadString();
				break;
			case 96u:
			case 98u:
				NGIOIKMLLBE.AddEntriesFrom(NJLELAOLJLP, CKOBNACIIAD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BOMAOJKJEJK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BOMAOJKJEJK FAGMGGJEEDO)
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
		if (GACNGCCMGKC != FAGMGGJEEDO.GACNGCCMGKC)
		{
			return false;
		}
		if (AFCKCGOPEPP != FAGMGGJEEDO.AFCKCGOPEPP)
		{
			return false;
		}
		if (CMIGLFEPOPP != FAGMGGJEEDO.CMIGLFEPOPP)
		{
			return false;
		}
		if (NKFLBLPGBGH != FAGMGGJEEDO.NKFLBLPGBGH)
		{
			return false;
		}
		if (!JIOBJNKOKNA.Equals(FAGMGGJEEDO.JIOBJNKOKNA))
		{
			return false;
		}
		if (FNAPKPEHCGE != FAGMGGJEEDO.FNAPKPEHCGE)
		{
			return false;
		}
		if (BJHGAJJCCJB != FAGMGGJEEDO.BJHGAJJCCJB)
		{
			return false;
		}
		if (LIAGGGHDDPG != FAGMGGJEEDO.LIAGGGHDDPG)
		{
			return false;
		}
		if (AMECEFACHGL != FAGMGGJEEDO.AMECEFACHGL)
		{
			return false;
		}
		if (JBPMBMKKKAI != FAGMGGJEEDO.JBPMBMKKKAI)
		{
			return false;
		}
		if (!NGIOIKMLLBE.Equals(FAGMGGJEEDO.NGIOIKMLLBE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GACNGCCMGKC != 0)
		{
			num ^= GACNGCCMGKC.GetHashCode();
		}
		if (AFCKCGOPEPP != 0)
		{
			num ^= AFCKCGOPEPP.GetHashCode();
		}
		if (CMIGLFEPOPP != 0)
		{
			num ^= CMIGLFEPOPP.GetHashCode();
		}
		if (NKFLBLPGBGH)
		{
			num ^= NKFLBLPGBGH.GetHashCode();
		}
		num ^= JIOBJNKOKNA.GetHashCode();
		if (FNAPKPEHCGE != 0)
		{
			num ^= FNAPKPEHCGE.GetHashCode();
		}
		if (BJHGAJJCCJB.Length != 0)
		{
			num ^= BJHGAJJCCJB.GetHashCode();
		}
		if (LIAGGGHDDPG.Length != 0)
		{
			num ^= LIAGGGHDDPG.GetHashCode();
		}
		if (AMECEFACHGL.Length != 0)
		{
			num ^= AMECEFACHGL.GetHashCode();
		}
		if (JBPMBMKKKAI.Length != 0)
		{
			num ^= JBPMBMKKKAI.GetHashCode();
		}
		return num ^ NGIOIKMLLBE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GACNGCCMGKC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GACNGCCMGKC);
		}
		if (AFCKCGOPEPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AFCKCGOPEPP);
		}
		if (CMIGLFEPOPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CMIGLFEPOPP);
		}
		if (NKFLBLPGBGH)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(NKFLBLPGBGH);
		}
		JIOBJNKOKNA.WriteTo(PIDKCNDGKEF, IPCOLLPEHEB);
		if (FNAPKPEHCGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(FNAPKPEHCGE);
		}
		if (BJHGAJJCCJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(BJHGAJJCCJB);
		}
		if (LIAGGGHDDPG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(LIAGGGHDDPG);
		}
		if (AMECEFACHGL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(AMECEFACHGL);
		}
		if (JBPMBMKKKAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(JBPMBMKKKAI);
		}
		NGIOIKMLLBE.WriteTo(PIDKCNDGKEF, CKOBNACIIAD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GACNGCCMGKC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GACNGCCMGKC);
		}
		if (AFCKCGOPEPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AFCKCGOPEPP);
		}
		if (CMIGLFEPOPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMIGLFEPOPP);
		}
		if (NKFLBLPGBGH)
		{
			num += 2;
		}
		num += JIOBJNKOKNA.CalculateSize(IPCOLLPEHEB);
		if (FNAPKPEHCGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNAPKPEHCGE);
		}
		if (BJHGAJJCCJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJHGAJJCCJB);
		}
		if (LIAGGGHDDPG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LIAGGGHDDPG);
		}
		if (AMECEFACHGL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AMECEFACHGL);
		}
		if (JBPMBMKKKAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JBPMBMKKKAI);
		}
		return num + NGIOIKMLLBE.CalculateSize(CKOBNACIIAD);
	}

	[DebuggerNonUserCode]
	public BOMAOJKJEJK(BOMAOJKJEJK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HDHFNLJMNMO = FAGMGGJEEDO.HDHFNLJMNMO;
		COJCBFKACCD = FAGMGGJEEDO.COJCBFKACCD;
		EMKPNAFLBDK = FAGMGGJEEDO.EMKPNAFLBDK;
		BANADICKAFH = FAGMGGJEEDO.BANADICKAFH;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA.Clone();
		APOHHJLIOFL = FAGMGGJEEDO.APOHHJLIOFL;
		HJBFAHCMIJH = FAGMGGJEEDO.HJBFAHCMIJH;
		PNGLKCFCABA = FAGMGGJEEDO.PNGLKCFCABA;
		HLAEPBCHFMP = FAGMGGJEEDO.HLAEPBCHFMP;
		GDJFLFEPBLO = FAGMGGJEEDO.GDJFLFEPBLO;
		NGIOIKMLLBE = FAGMGGJEEDO.NGIOIKMLLBE.Clone();
	}
}
