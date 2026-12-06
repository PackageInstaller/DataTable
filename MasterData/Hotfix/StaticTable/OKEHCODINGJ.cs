using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKEHCODINGJ : FNJFJGIKAEC, IMessage<OKEHCODINGJ>, IMessage, IEquatable<OKEHCODINGJ>, IDeepCloneable<OKEHCODINGJ>
{
	private static readonly MessageParser<OKEHCODINGJ> MMNJJHHIGGP = new MessageParser<OKEHCODINGJ>(() => new OKEHCODINGJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DPFNGLHHHJG = 2;

	private string FABMOHGKGPP = "";

	public const int DCIBKFKCBMK = 3;

	private string CDBGFHKHBPO = "";

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int BJLKPLNFNCF = 5;

	private static readonly FieldCodec<uint> GMMPIFKJNFK = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CHEOGCEDCOC = new RepeatedField<uint>();

	public const int FFOCCEGHLCB = 6;

	private static readonly FieldCodec<uint> IFIPDMNBOBN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> KAPJLKLAOFJ = new RepeatedField<uint>();

	public const int KHJLDEGMBPK = 7;

	private uint NONADLJIBJH;

	public const int MBKDANLEPDK = 8;

	private uint GCMIOPOCHGH;

	public const int DOBONPOHPKE = 9;

	private long OLGEKMIJDJJ;

	public const int LIJHINFLEMJ = 10;

	private long ECIPABADPCL;

	[DebuggerNonUserCode]
	public static MessageParser<OKEHCODINGJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ArtsresourceDownloadReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string DNLGNKBDJHM
	{
		get
		{
			return FABMOHGKGPP;
		}
		set
		{
			FABMOHGKGPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KDJJNMCPAAN
	{
		get
		{
			return CDBGFHKHBPO;
		}
		set
		{
			CDBGFHKHBPO = ProtoPreconditions.CheckNotNull(value, "value");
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
	public RepeatedField<uint> HLGOBEKGCCA => CHEOGCEDCOC;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MBGCGHNLCCB => KAPJLKLAOFJ;

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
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

	public string DOBALGKGNCM => DNLGNKBDJHM;

	public string OFEDDAGDKCK => KDJJNMCPAAN;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> KHGIFNELEKF => HLGOBEKGCCA;

	public RepeatedField<uint> OJKIBICLLHK => MBGCGHNLCCB;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long EIDLLAIHCCC => JIPCEGJDGIF;

	[DebuggerNonUserCode]
	public OKEHCODINGJ()
	{
	}

	[DebuggerNonUserCode]
	public OKEHCODINGJ(OKEHCODINGJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FABMOHGKGPP = FAGMGGJEEDO.FABMOHGKGPP;
		CDBGFHKHBPO = FAGMGGJEEDO.CDBGFHKHBPO;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CHEOGCEDCOC = FAGMGGJEEDO.CHEOGCEDCOC.Clone();
		KAPJLKLAOFJ = FAGMGGJEEDO.KAPJLKLAOFJ.Clone();
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		ECIPABADPCL = FAGMGGJEEDO.ECIPABADPCL;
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
				DNLGNKBDJHM = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				KDJJNMCPAAN = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 40u:
			case 42u:
				CHEOGCEDCOC.AddEntriesFrom(NJLELAOLJLP, GMMPIFKJNFK);
				break;
			case 48u:
			case 50u:
				KAPJLKLAOFJ.AddEntriesFrom(NJLELAOLJLP, IFIPDMNBOBN);
				break;
			case 56u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 80u:
				JIPCEGJDGIF = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DNLGNKBDJHM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DNLGNKBDJHM);
		}
		if (KDJJNMCPAAN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KDJJNMCPAAN);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += CHEOGCEDCOC.CalculateSize(GMMPIFKJNFK);
		num += KAPJLKLAOFJ.CalculateSize(IFIPDMNBOBN);
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DNLGNKBDJHM.Length != 0)
		{
			num ^= DNLGNKBDJHM.GetHashCode();
		}
		if (KDJJNMCPAAN.Length != 0)
		{
			num ^= KDJJNMCPAAN.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= CHEOGCEDCOC.GetHashCode();
		num ^= KAPJLKLAOFJ.GetHashCode();
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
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
	public bool Equals(OKEHCODINGJ FAGMGGJEEDO)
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
		if (DNLGNKBDJHM != FAGMGGJEEDO.DNLGNKBDJHM)
		{
			return false;
		}
		if (KDJJNMCPAAN != FAGMGGJEEDO.KDJJNMCPAAN)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!CHEOGCEDCOC.Equals(FAGMGGJEEDO.CHEOGCEDCOC))
		{
			return false;
		}
		if (!KAPJLKLAOFJ.Equals(FAGMGGJEEDO.KAPJLKLAOFJ))
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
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
	public void MergeFrom(OKEHCODINGJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DNLGNKBDJHM.Length != 0)
		{
			DNLGNKBDJHM = FAGMGGJEEDO.DNLGNKBDJHM;
		}
		if (FAGMGGJEEDO.KDJJNMCPAAN.Length != 0)
		{
			KDJJNMCPAAN = FAGMGGJEEDO.KDJJNMCPAAN;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		CHEOGCEDCOC.Add(FAGMGGJEEDO.CHEOGCEDCOC);
		KAPJLKLAOFJ.Add(FAGMGGJEEDO.KAPJLKLAOFJ);
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKEHCODINGJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DNLGNKBDJHM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(DNLGNKBDJHM);
		}
		if (KDJJNMCPAAN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KDJJNMCPAAN);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		CHEOGCEDCOC.WriteTo(PIDKCNDGKEF, GMMPIFKJNFK);
		KAPJLKLAOFJ.WriteTo(PIDKCNDGKEF, IFIPDMNBOBN);
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteInt64(JIPCEGJDGIF);
		}
	}

	[DebuggerNonUserCode]
	public OKEHCODINGJ Clone()
	{
		return new OKEHCODINGJ(this);
	}
}
