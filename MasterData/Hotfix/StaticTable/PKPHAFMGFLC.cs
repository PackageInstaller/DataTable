using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PKPHAFMGFLC : FNJFJGIKAEC, IMessage<PKPHAFMGFLC>, IMessage, IEquatable<PKPHAFMGFLC>, IDeepCloneable<PKPHAFMGFLC>
{
	private static readonly MessageParser<PKPHAFMGFLC> MMNJJHHIGGP = new MessageParser<PKPHAFMGFLC>(() => new PKPHAFMGFLC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int CHEMMFPMLIG = 3;

	private string BMGJPDNILIE = "";

	public const int MHEACAKFIHM = 4;

	private int ODEECECKGDO;

	public const int HBGOFNHFGNK = 5;

	private string IJLNFFBALJC = "";

	public const int LNNNGJILAIM = 6;

	private string LAKIAJLNELF = "";

	public const int MBKDANLEPDK = 7;

	private EJOLJOPPKKH GCMIOPOCHGH;

	public const int IIKELDLOOFM = 8;

	private uint IHHBEMMENOH;

	public const int JLLCBNKIDIF = 9;

	private bool GPKBMNKMJLJ;

	public const int MPBIDOBGFDF = 10;

	private uint HJBBMOGMLPC;

	public const int NKDBCPNADEE = 11;

	private string BPHJKJKBFKC = "";

	public const int DOBONPOHPKE = 12;

	private long OLGEKMIJDJJ;

	public const int LIJHINFLEMJ = 13;

	private long ECIPABADPCL;

	[DebuggerNonUserCode]
	public static MessageParser<PKPHAFMGFLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreTagReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NKAJHELIJLJ
	{
		get
		{
			return BMGJPDNILIE;
		}
		set
		{
			BMGJPDNILIE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int LCPGFHHBFPC
	{
		get
		{
			return ODEECECKGDO;
		}
		set
		{
			ODEECECKGDO = value;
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
	public string KEGFPAKKDAL
	{
		get
		{
			return LAKIAJLNELF;
		}
		set
		{
			LAKIAJLNELF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public EJOLJOPPKKH NLCEOGLCJCH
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
	public uint IDHNKHMOEHN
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
	public bool GJIJILIEBID
	{
		get
		{
			return GPKBMNKMJLJ;
		}
		set
		{
			GPKBMNKMJLJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HEONJDOOOHC
	{
		get
		{
			return HJBBMOGMLPC;
		}
		set
		{
			HJBBMOGMLPC = value;
		}
	}

	[DebuggerNonUserCode]
	public string IHBFJJMOFCH
	{
		get
		{
			return BPHJKJKBFKC;
		}
		set
		{
			BPHJKJKBFKC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public long JIPCEGJDGIF
	{
		get
		{
			return ECIPABADPCL;
		}
		set
		{
			ECIPABADPCL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string NMGFOJMLKGO => NKAJHELIJLJ;

	public int ACNPBMDHHGP => LCPGFHHBFPC;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string FGOJAPFIHAG => KEGFPAKKDAL;

	public EJOLJOPPKKH PAPJDGEPNMB => NLCEOGLCJCH;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public bool HDAKBGCHKAJ => GJIJILIEBID;

	public uint NHFOACPMCEN => HEONJDOOOHC;

	public string DONFOKAMABH => IHBFJJMOFCH;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long EIDLLAIHCCC => JIPCEGJDGIF;

	[DebuggerNonUserCode]
	public PKPHAFMGFLC(PKPHAFMGFLC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		BMGJPDNILIE = FAGMGGJEEDO.BMGJPDNILIE;
		ODEECECKGDO = FAGMGGJEEDO.ODEECECKGDO;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		LAKIAJLNELF = FAGMGGJEEDO.LAKIAJLNELF;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		GPKBMNKMJLJ = FAGMGGJEEDO.GPKBMNKMJLJ;
		HJBBMOGMLPC = FAGMGGJEEDO.HJBBMOGMLPC;
		BPHJKJKBFKC = FAGMGGJEEDO.BPHJKJKBFKC;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		ECIPABADPCL = FAGMGGJEEDO.ECIPABADPCL;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				NKAJHELIJLJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				LCPGFHHBFPC = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				KEGFPAKKDAL = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				GCMIOPOCHGH = (EJOLJOPPKKH)NJLELAOLJLP.ReadEnum();
				break;
			case 64u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				GJIJILIEBID = NJLELAOLJLP.ReadBool();
				break;
			case 80u:
				HEONJDOOOHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				IHBFJJMOFCH = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 104u:
				JIPCEGJDGIF = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKPHAFMGFLC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (NKAJHELIJLJ.Length != 0)
		{
			num ^= NKAJHELIJLJ.GetHashCode();
		}
		if (LCPGFHHBFPC != 0)
		{
			num ^= LCPGFHHBFPC.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (KEGFPAKKDAL.Length != 0)
		{
			num ^= KEGFPAKKDAL.GetHashCode();
		}
		if (NLCEOGLCJCH != EJOLJOPPKKH.Disable)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (GJIJILIEBID)
		{
			num ^= GJIJILIEBID.GetHashCode();
		}
		if (HEONJDOOOHC != 0)
		{
			num ^= HEONJDOOOHC.GetHashCode();
		}
		if (IHBFJJMOFCH.Length != 0)
		{
			num ^= IHBFJJMOFCH.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (JIPCEGJDGIF != 0L)
		{
			num ^= JIPCEGJDGIF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PKPHAFMGFLC FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (NKAJHELIJLJ != FAGMGGJEEDO.NKAJHELIJLJ)
		{
			return false;
		}
		if (LCPGFHHBFPC != FAGMGGJEEDO.LCPGFHHBFPC)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (KEGFPAKKDAL != FAGMGGJEEDO.KEGFPAKKDAL)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (GJIJILIEBID != FAGMGGJEEDO.GJIJILIEBID)
		{
			return false;
		}
		if (HEONJDOOOHC != FAGMGGJEEDO.HEONJDOOOHC)
		{
			return false;
		}
		if (IHBFJJMOFCH != FAGMGGJEEDO.IHBFJJMOFCH)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (JIPCEGJDGIF != FAGMGGJEEDO.JIPCEGJDGIF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (NKAJHELIJLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NKAJHELIJLJ);
		}
		if (LCPGFHHBFPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LCPGFHHBFPC);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (KEGFPAKKDAL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KEGFPAKKDAL);
		}
		if (NLCEOGLCJCH != EJOLJOPPKKH.Disable)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (GJIJILIEBID)
		{
			num += 2;
		}
		if (HEONJDOOOHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEONJDOOOHC);
		}
		if (IHBFJJMOFCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IHBFJJMOFCH);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JIPCEGJDGIF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (NKAJHELIJLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NKAJHELIJLJ);
		}
		if (LCPGFHHBFPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(LCPGFHHBFPC);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (KEGFPAKKDAL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(KEGFPAKKDAL);
		}
		if (NLCEOGLCJCH != EJOLJOPPKKH.Disable)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (GJIJILIEBID)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteBool(GJIJILIEBID);
		}
		if (HEONJDOOOHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(HEONJDOOOHC);
		}
		if (IHBFJJMOFCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(IHBFJJMOFCH);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt64(JIPCEGJDGIF);
		}
	}

	[DebuggerNonUserCode]
	public PKPHAFMGFLC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKPHAFMGFLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.NKAJHELIJLJ.Length != 0)
		{
			NKAJHELIJLJ = FAGMGGJEEDO.NKAJHELIJLJ;
		}
		if (FAGMGGJEEDO.LCPGFHHBFPC != 0)
		{
			LCPGFHHBFPC = FAGMGGJEEDO.LCPGFHHBFPC;
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.KEGFPAKKDAL.Length != 0)
		{
			KEGFPAKKDAL = FAGMGGJEEDO.KEGFPAKKDAL;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != EJOLJOPPKKH.Disable)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.GJIJILIEBID)
		{
			GJIJILIEBID = FAGMGGJEEDO.GJIJILIEBID;
		}
		if (FAGMGGJEEDO.HEONJDOOOHC != 0)
		{
			HEONJDOOOHC = FAGMGGJEEDO.HEONJDOOOHC;
		}
		if (FAGMGGJEEDO.IHBFJJMOFCH.Length != 0)
		{
			IHBFJJMOFCH = FAGMGGJEEDO.IHBFJJMOFCH;
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.JIPCEGJDGIF != 0L)
		{
			JIPCEGJDGIF = FAGMGGJEEDO.JIPCEGJDGIF;
		}
	}

	[DebuggerNonUserCode]
	public PKPHAFMGFLC Clone()
	{
		return new PKPHAFMGFLC(this);
	}
}
