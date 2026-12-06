using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PLJKGHBCCNC : FNJFJGIKAEC, IMessage<PLJKGHBCCNC>, IMessage, IEquatable<PLJKGHBCCNC>, IDeepCloneable<PLJKGHBCCNC>
{
	private static readonly MessageParser<PLJKGHBCCNC> MMNJJHHIGGP = new MessageParser<PLJKGHBCCNC>(() => new PLJKGHBCCNC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JBNCCODIFNH = 2;

	private JPKBLHJDOAI BBHMOOEIAJB;

	public const int HFNEDOLDPOE = 3;

	private uint JCJCNHJNLHA;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int IIKELDLOOFM = 5;

	private static readonly FieldCodec<uint> NHAOMPPICKB = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> IHHBEMMENOH = new RepeatedField<uint>();

	public const int OBIJNEEFBCA = 6;

	private uint JOOMKMPGJND;

	public const int JJPCGMOCPEN = 7;

	private string HHBILMIFPBH = "";

	public const int OIMJFABDMPM = 8;

	private uint HDGJIGKMDIF;

	public const int ICCIKMAICAD = 9;

	private uint FDPHGCHPHMP;

	public const int PCDFBIBLDLP = 10;

	private uint IOECGDMCNHD;

	public const int BDKMICMLKDN = 11;

	private JPKBLHJDOAI LGAPPBCBGDO;

	[DebuggerNonUserCode]
	public static MessageParser<PLJKGHBCCNC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleMissionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI NMBNMFCPJME
	{
		get
		{
			return BBHMOOEIAJB;
		}
		set
		{
			BBHMOOEIAJB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IDHNKHMOEHN => IHHBEMMENOH;

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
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
	public uint KAOHBOAJADG
	{
		get
		{
			return HDGJIGKMDIF;
		}
		set
		{
			HDGJIGKMDIF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EDMGAFIHKND
	{
		get
		{
			return FDPHGCHPHMP;
		}
		set
		{
			FDPHGCHPHMP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HGCLELENAHD
	{
		get
		{
			return IOECGDMCNHD;
		}
		set
		{
			IOECGDMCNHD = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IALBLGGLJMI
	{
		get
		{
			return LGAPPBCBGDO;
		}
		set
		{
			LGAPPBCBGDO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI GFMKHIGMOAG => NMBNMFCPJME;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> AKJFLNJEBCF => IDHNKHMOEHN;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	public uint BCFIOEGALMB => KAOHBOAJADG;

	public uint GMBGEJMOFAI => EDMGAFIHKND;

	public uint IJPIMDLKPEH => HGCLELENAHD;

	public JPKBLHJDOAI BAKELAAMCOE => IALBLGGLJMI;

	[DebuggerNonUserCode]
	public PLJKGHBCCNC Clone()
	{
		return new PLJKGHBCCNC(this);
	}

	[DebuggerNonUserCode]
	public PLJKGHBCCNC(PLJKGHBCCNC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NMBNMFCPJME = ((FAGMGGJEEDO.BBHMOOEIAJB != null) ? FAGMGGJEEDO.NMBNMFCPJME.Clone() : null);
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH.Clone();
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
		HDGJIGKMDIF = FAGMGGJEEDO.HDGJIGKMDIF;
		FDPHGCHPHMP = FAGMGGJEEDO.FDPHGCHPHMP;
		IOECGDMCNHD = FAGMGGJEEDO.IOECGDMCNHD;
		IALBLGGLJMI = ((FAGMGGJEEDO.LGAPPBCBGDO != null) ? FAGMGGJEEDO.IALBLGGLJMI.Clone() : null);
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
				if (BBHMOOEIAJB == null)
				{
					BBHMOOEIAJB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BBHMOOEIAJB);
				break;
			case 24u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				IHHBEMMENOH.AddEntriesFrom(NJLELAOLJLP, NHAOMPPICKB);
				break;
			case 48u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				KAOHBOAJADG = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				EDMGAFIHKND = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				HGCLELENAHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				if (LGAPPBCBGDO == null)
				{
					LGAPPBCBGDO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LGAPPBCBGDO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(PLJKGHBCCNC FAGMGGJEEDO)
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
		if (!object.Equals(NMBNMFCPJME, FAGMGGJEEDO.NMBNMFCPJME))
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!IHHBEMMENOH.Equals(FAGMGGJEEDO.IHHBEMMENOH))
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		if (KAOHBOAJADG != FAGMGGJEEDO.KAOHBOAJADG)
		{
			return false;
		}
		if (EDMGAFIHKND != FAGMGGJEEDO.EDMGAFIHKND)
		{
			return false;
		}
		if (HGCLELENAHD != FAGMGGJEEDO.HGCLELENAHD)
		{
			return false;
		}
		if (!object.Equals(IALBLGGLJMI, FAGMGGJEEDO.IALBLGGLJMI))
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
		if (BBHMOOEIAJB != null)
		{
			num ^= NMBNMFCPJME.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= IHHBEMMENOH.GetHashCode();
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		if (KAOHBOAJADG != 0)
		{
			num ^= KAOHBOAJADG.GetHashCode();
		}
		if (EDMGAFIHKND != 0)
		{
			num ^= EDMGAFIHKND.GetHashCode();
		}
		if (HGCLELENAHD != 0)
		{
			num ^= HGCLELENAHD.GetHashCode();
		}
		if (LGAPPBCBGDO != null)
		{
			num ^= IALBLGGLJMI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PLJKGHBCCNC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PLJKGHBCCNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BBHMOOEIAJB != null)
		{
			if (BBHMOOEIAJB == null)
			{
				BBHMOOEIAJB = new JPKBLHJDOAI();
			}
			NMBNMFCPJME.MergeFrom(FAGMGGJEEDO.NMBNMFCPJME);
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		IHHBEMMENOH.Add(FAGMGGJEEDO.IHHBEMMENOH);
		if (FAGMGGJEEDO.EAFGFACGJOP != 0)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
		{
			PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
		}
		if (FAGMGGJEEDO.KAOHBOAJADG != 0)
		{
			KAOHBOAJADG = FAGMGGJEEDO.KAOHBOAJADG;
		}
		if (FAGMGGJEEDO.EDMGAFIHKND != 0)
		{
			EDMGAFIHKND = FAGMGGJEEDO.EDMGAFIHKND;
		}
		if (FAGMGGJEEDO.HGCLELENAHD != 0)
		{
			HGCLELENAHD = FAGMGGJEEDO.HGCLELENAHD;
		}
		if (FAGMGGJEEDO.LGAPPBCBGDO != null)
		{
			if (LGAPPBCBGDO == null)
			{
				LGAPPBCBGDO = new JPKBLHJDOAI();
			}
			IALBLGGLJMI.MergeFrom(FAGMGGJEEDO.IALBLGGLJMI);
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
		if (BBHMOOEIAJB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NMBNMFCPJME);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += IHHBEMMENOH.CalculateSize(NHAOMPPICKB);
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		if (KAOHBOAJADG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAOHBOAJADG);
		}
		if (EDMGAFIHKND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDMGAFIHKND);
		}
		if (HGCLELENAHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGCLELENAHD);
		}
		if (LGAPPBCBGDO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IALBLGGLJMI);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLJKGHBCCNC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BBHMOOEIAJB != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NMBNMFCPJME);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		IHHBEMMENOH.WriteTo(PIDKCNDGKEF, NHAOMPPICKB);
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
		if (KAOHBOAJADG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(KAOHBOAJADG);
		}
		if (EDMGAFIHKND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(EDMGAFIHKND);
		}
		if (HGCLELENAHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HGCLELENAHD);
		}
		if (LGAPPBCBGDO != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(IALBLGGLJMI);
		}
	}
}
