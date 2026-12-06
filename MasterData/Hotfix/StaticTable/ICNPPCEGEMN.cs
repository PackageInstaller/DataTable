using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ICNPPCEGEMN : FNJFJGIKAEC, IMessage<ICNPPCEGEMN>, IMessage, IEquatable<ICNPPCEGEMN>, IDeepCloneable<ICNPPCEGEMN>
{
	private static readonly MessageParser<ICNPPCEGEMN> MMNJJHHIGGP = new MessageParser<ICNPPCEGEMN>(() => new ICNPPCEGEMN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJPCGMOCPEN = 2;

	private string HHBILMIFPBH = "";

	public const int JLAMFEMCEMI = 3;

	private uint INMOPNMNPNJ;

	public const int FPPNJKAJLMN = 4;

	private string PJCNNICIAKA = "";

	public const int IBDANEAIKPI = 5;

	private double JFCMEMECAFO;

	[DebuggerNonUserCode]
	public static MessageParser<ICNPPCEGEMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MapSceneReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DNLEFCAKDHH
	{
		get
		{
			return INMOPNMNPNJ;
		}
		set
		{
			INMOPNMNPNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GFAMLAGOGII
	{
		get
		{
			return PJCNNICIAKA;
		}
		set
		{
			PJCNNICIAKA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	public uint KFBIOCCCCND => DNLEFCAKDHH;

	public string NLHLEEJHFGL => GFAMLAGOGII;

	public double GMLNMKJCLGK => JENMMJFKBCO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ICNPPCEGEMN FAGMGGJEEDO)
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
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		if (DNLEFCAKDHH != FAGMGGJEEDO.DNLEFCAKDHH)
		{
			return false;
		}
		if (GFAMLAGOGII != FAGMGGJEEDO.GFAMLAGOGII)
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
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
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		if (DNLEFCAKDHH != 0)
		{
			num ^= DNLEFCAKDHH.GetHashCode();
		}
		if (GFAMLAGOGII.Length != 0)
		{
			num ^= GFAMLAGOGII.GetHashCode();
		}
		if (JENMMJFKBCO != 0.0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICNPPCEGEMN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		if (DNLEFCAKDHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNLEFCAKDHH);
		}
		if (GFAMLAGOGII.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GFAMLAGOGII);
		}
		if (JENMMJFKBCO != 0.0)
		{
			num += 9;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ICNPPCEGEMN Clone()
	{
		return new ICNPPCEGEMN(this);
	}

	[DebuggerNonUserCode]
	public ICNPPCEGEMN(ICNPPCEGEMN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
		INMOPNMNPNJ = FAGMGGJEEDO.INMOPNMNPNJ;
		PJCNNICIAKA = FAGMGGJEEDO.PJCNNICIAKA;
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
	}

	[DebuggerNonUserCode]
	public ICNPPCEGEMN()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
		if (DNLEFCAKDHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DNLEFCAKDHH);
		}
		if (GFAMLAGOGII.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GFAMLAGOGII);
		}
		if (JENMMJFKBCO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(JENMMJFKBCO);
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
			case 18u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				DNLEFCAKDHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				GFAMLAGOGII = NJLELAOLJLP.ReadString();
				break;
			case 41u:
				JENMMJFKBCO = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ICNPPCEGEMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
			{
				PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
			}
			if (FAGMGGJEEDO.DNLEFCAKDHH != 0)
			{
				DNLEFCAKDHH = FAGMGGJEEDO.DNLEFCAKDHH;
			}
			if (FAGMGGJEEDO.GFAMLAGOGII.Length != 0)
			{
				GFAMLAGOGII = FAGMGGJEEDO.GFAMLAGOGII;
			}
			if (FAGMGGJEEDO.JENMMJFKBCO != 0.0)
			{
				JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
			}
		}
	}
}
