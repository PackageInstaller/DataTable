using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GJEIOACLKKK : FNJFJGIKAEC, IMessage<GJEIOACLKKK>, IMessage, IEquatable<GJEIOACLKKK>, IDeepCloneable<GJEIOACLKKK>
{
	private static readonly MessageParser<GJEIOACLKKK> MMNJJHHIGGP = new MessageParser<GJEIOACLKKK>(() => new GJEIOACLKKK());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int KIMGIBOPKNH = 2;

	private uint IAFEAACLHCK;

	public const int OBIJNEEFBCA = 3;

	private long JOOMKMPGJND;

	public const int KCHOHIOIEMK = 4;

	private uint JNGMPMPOBIA;

	public const int GGOECJMOCLC = 5;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 6;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int CKKJNFPOIEF = 7;

	private JPKBLHJDOAI DEMNKNDBLGH;

	public const int JDJELBIMBJE = 8;

	private JPKBLHJDOAI OALENHILCDC;

	public const int OKEOGPEJMCE = 9;

	private JPKBLHJDOAI JIKOODMFNDF;

	public const int OMGIHBDPKLA = 10;

	private string HNJNDOOFJEO = "";

	public const int FNCINACCABK = 11;

	private string PLOEECJCBLJ = "";

	public const int MKMKALLBAIN = 12;

	private uint HCHBGCDOMCH;

	public const int JANEJALHEBH = 13;

	private string GJKPLIHBDDO = "";

	[DebuggerNonUserCode]
	public static MessageParser<GJEIOACLKKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IwannaStageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint EKHBJHLEMNL
	{
		get
		{
			return IAFEAACLHCK;
		}
		set
		{
			IAFEAACLHCK = value;
		}
	}

	[DebuggerNonUserCode]
	public long EAFGFACGJOP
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
	public uint CPNDFIDKOMJ
	{
		get
		{
			return JNGMPMPOBIA;
		}
		set
		{
			JNGMPMPOBIA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AMAINBNGKAK
	{
		get
		{
			return DEMNKNDBLGH;
		}
		set
		{
			DEMNKNDBLGH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EODCAOFMCJG
	{
		get
		{
			return OALENHILCDC;
		}
		set
		{
			OALENHILCDC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NDFCCEHOJFB
	{
		get
		{
			return JIKOODMFNDF;
		}
		set
		{
			JIKOODMFNDF = value;
		}
	}

	[DebuggerNonUserCode]
	public string PEJHJCMIFHL
	{
		get
		{
			return HNJNDOOFJEO;
		}
		set
		{
			HNJNDOOFJEO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BKFDOAHJLAO
	{
		get
		{
			return PLOEECJCBLJ;
		}
		set
		{
			PLOEECJCBLJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint AIALGKPJEBM
	{
		get
		{
			return HCHBGCDOMCH;
		}
		set
		{
			HCHBGCDOMCH = value;
		}
	}

	[DebuggerNonUserCode]
	public string GBMFGLEIGAA
	{
		get
		{
			return GJKPLIHBDDO;
		}
		set
		{
			GJKPLIHBDDO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint MGKMNPILIHJ => EKHBJHLEMNL;

	public long AONOBFFFPFK => EAFGFACGJOP;

	public uint IMAICEODEPA => CPNDFIDKOMJ;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public JPKBLHJDOAI FJPEDDJOIPP => AMAINBNGKAK;

	public JPKBLHJDOAI LNFEBCEMPOK => EODCAOFMCJG;

	public JPKBLHJDOAI DLDMGBKLODO => NDFCCEHOJFB;

	public string ENLMGGLOEFO => PEJHJCMIFHL;

	public string GNAJKHKAIKG => BKFDOAHJLAO;

	public uint GLFKENBOMFA => AIALGKPJEBM;

	public string FNKKNMFJNKB => GBMFGLEIGAA;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (EKHBJHLEMNL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKHBJHLEMNL);
		}
		if (EAFGFACGJOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EAFGFACGJOP);
		}
		if (CPNDFIDKOMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPNDFIDKOMJ);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (DEMNKNDBLGH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AMAINBNGKAK);
		}
		if (OALENHILCDC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EODCAOFMCJG);
		}
		if (JIKOODMFNDF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NDFCCEHOJFB);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEJHJCMIFHL);
		}
		if (BKFDOAHJLAO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BKFDOAHJLAO);
		}
		if (AIALGKPJEBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AIALGKPJEBM);
		}
		if (GBMFGLEIGAA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GBMFGLEIGAA);
		}
		return num;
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				EKHBJHLEMNL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EAFGFACGJOP = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				CPNDFIDKOMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 50u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 58u:
				if (DEMNKNDBLGH == null)
				{
					DEMNKNDBLGH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DEMNKNDBLGH);
				break;
			case 66u:
				if (OALENHILCDC == null)
				{
					OALENHILCDC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OALENHILCDC);
				break;
			case 74u:
				if (JIKOODMFNDF == null)
				{
					JIKOODMFNDF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JIKOODMFNDF);
				break;
			case 82u:
				PEJHJCMIFHL = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				BKFDOAHJLAO = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				AIALGKPJEBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				GBMFGLEIGAA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJEIOACLKKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.EKHBJHLEMNL != 0)
		{
			EKHBJHLEMNL = FAGMGGJEEDO.EKHBJHLEMNL;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0L)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.CPNDFIDKOMJ != 0)
		{
			CPNDFIDKOMJ = FAGMGGJEEDO.CPNDFIDKOMJ;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.DEMNKNDBLGH != null)
		{
			if (DEMNKNDBLGH == null)
			{
				DEMNKNDBLGH = new JPKBLHJDOAI();
			}
			AMAINBNGKAK.MergeFrom(FAGMGGJEEDO.AMAINBNGKAK);
		}
		if (FAGMGGJEEDO.OALENHILCDC != null)
		{
			if (OALENHILCDC == null)
			{
				OALENHILCDC = new JPKBLHJDOAI();
			}
			EODCAOFMCJG.MergeFrom(FAGMGGJEEDO.EODCAOFMCJG);
		}
		if (FAGMGGJEEDO.JIKOODMFNDF != null)
		{
			if (JIKOODMFNDF == null)
			{
				JIKOODMFNDF = new JPKBLHJDOAI();
			}
			NDFCCEHOJFB.MergeFrom(FAGMGGJEEDO.NDFCCEHOJFB);
		}
		if (FAGMGGJEEDO.PEJHJCMIFHL.Length != 0)
		{
			PEJHJCMIFHL = FAGMGGJEEDO.PEJHJCMIFHL;
		}
		if (FAGMGGJEEDO.BKFDOAHJLAO.Length != 0)
		{
			BKFDOAHJLAO = FAGMGGJEEDO.BKFDOAHJLAO;
		}
		if (FAGMGGJEEDO.AIALGKPJEBM != 0)
		{
			AIALGKPJEBM = FAGMGGJEEDO.AIALGKPJEBM;
		}
		if (FAGMGGJEEDO.GBMFGLEIGAA.Length != 0)
		{
			GBMFGLEIGAA = FAGMGGJEEDO.GBMFGLEIGAA;
		}
	}

	[DebuggerNonUserCode]
	public GJEIOACLKKK Clone()
	{
		return new GJEIOACLKKK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJEIOACLKKK);
	}

	[DebuggerNonUserCode]
	public GJEIOACLKKK(GJEIOACLKKK FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		IAFEAACLHCK = FAGMGGJEEDO.IAFEAACLHCK;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		AMAINBNGKAK = ((FAGMGGJEEDO.DEMNKNDBLGH != null) ? FAGMGGJEEDO.AMAINBNGKAK.Clone() : null);
		EODCAOFMCJG = ((FAGMGGJEEDO.OALENHILCDC != null) ? FAGMGGJEEDO.EODCAOFMCJG.Clone() : null);
		NDFCCEHOJFB = ((FAGMGGJEEDO.JIKOODMFNDF != null) ? FAGMGGJEEDO.NDFCCEHOJFB.Clone() : null);
		HNJNDOOFJEO = FAGMGGJEEDO.HNJNDOOFJEO;
		PLOEECJCBLJ = FAGMGGJEEDO.PLOEECJCBLJ;
		HCHBGCDOMCH = FAGMGGJEEDO.HCHBGCDOMCH;
		GJKPLIHBDDO = FAGMGGJEEDO.GJKPLIHBDDO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (EKHBJHLEMNL != 0)
		{
			num ^= EKHBJHLEMNL.GetHashCode();
		}
		if (EAFGFACGJOP != 0L)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (CPNDFIDKOMJ != 0)
		{
			num ^= CPNDFIDKOMJ.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (DEMNKNDBLGH != null)
		{
			num ^= AMAINBNGKAK.GetHashCode();
		}
		if (OALENHILCDC != null)
		{
			num ^= EODCAOFMCJG.GetHashCode();
		}
		if (JIKOODMFNDF != null)
		{
			num ^= NDFCCEHOJFB.GetHashCode();
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			num ^= PEJHJCMIFHL.GetHashCode();
		}
		if (BKFDOAHJLAO.Length != 0)
		{
			num ^= BKFDOAHJLAO.GetHashCode();
		}
		if (AIALGKPJEBM != 0)
		{
			num ^= AIALGKPJEBM.GetHashCode();
		}
		if (GBMFGLEIGAA.Length != 0)
		{
			num ^= GBMFGLEIGAA.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public GJEIOACLKKK()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(GJEIOACLKKK FAGMGGJEEDO)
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
		if (EKHBJHLEMNL != FAGMGGJEEDO.EKHBJHLEMNL)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (CPNDFIDKOMJ != FAGMGGJEEDO.CPNDFIDKOMJ)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (!object.Equals(AMAINBNGKAK, FAGMGGJEEDO.AMAINBNGKAK))
		{
			return false;
		}
		if (!object.Equals(EODCAOFMCJG, FAGMGGJEEDO.EODCAOFMCJG))
		{
			return false;
		}
		if (!object.Equals(NDFCCEHOJFB, FAGMGGJEEDO.NDFCCEHOJFB))
		{
			return false;
		}
		if (PEJHJCMIFHL != FAGMGGJEEDO.PEJHJCMIFHL)
		{
			return false;
		}
		if (BKFDOAHJLAO != FAGMGGJEEDO.BKFDOAHJLAO)
		{
			return false;
		}
		if (AIALGKPJEBM != FAGMGGJEEDO.AIALGKPJEBM)
		{
			return false;
		}
		if (GBMFGLEIGAA != FAGMGGJEEDO.GBMFGLEIGAA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (EKHBJHLEMNL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EKHBJHLEMNL);
		}
		if (EAFGFACGJOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(EAFGFACGJOP);
		}
		if (CPNDFIDKOMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CPNDFIDKOMJ);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (DEMNKNDBLGH != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(AMAINBNGKAK);
		}
		if (OALENHILCDC != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(EODCAOFMCJG);
		}
		if (JIKOODMFNDF != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(NDFCCEHOJFB);
		}
		if (PEJHJCMIFHL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(PEJHJCMIFHL);
		}
		if (BKFDOAHJLAO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(BKFDOAHJLAO);
		}
		if (AIALGKPJEBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(AIALGKPJEBM);
		}
		if (GBMFGLEIGAA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(GBMFGLEIGAA);
		}
	}
}
