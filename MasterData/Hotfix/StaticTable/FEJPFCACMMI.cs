using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FEJPFCACMMI : FNJFJGIKAEC, IMessage<FEJPFCACMMI>, IMessage, IEquatable<FEJPFCACMMI>, IDeepCloneable<FEJPFCACMMI>
{
	private static readonly MessageParser<FEJPFCACMMI> MMNJJHHIGGP = new MessageParser<FEJPFCACMMI>(() => new FEJPFCACMMI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int HAGDKDMGICA = 4;

	private uint BJIEDCLHDDC;

	public const int HIJAMNLAPBE = 5;

	private bool HLEAGKGMBGB;

	public const int BOHAFFCNBCF = 6;

	private static readonly FieldCodec<uint> EBIKMLAMCEN = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> BIFPFNPPNEE = new RepeatedField<uint>();

	public const int BPCCFGGLABF = 7;

	private JPKBLHJDOAI LFAIGIKPJHJ;

	public const int DFANBHCBACN = 8;

	private string AJNDMHMKELE = "";

	public const int CKKJNFPOIEF = 9;

	private static readonly FieldCodec<uint> PPBOGNKIBCN = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> DEMNKNDBLGH = new RepeatedField<uint>();

	public const int DELKKHBCMAP = 10;

	private uint GOHLAMOLACA;

	[DebuggerNonUserCode]
	public static MessageParser<FEJPFCACMMI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupplyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JKIMHFBAMFF
	{
		get
		{
			return BJIEDCLHDDC;
		}
		set
		{
			BJIEDCLHDDC = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MMLHNPDFMOJ
	{
		get
		{
			return HLEAGKGMBGB;
		}
		set
		{
			HLEAGKGMBGB = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AOFEHLCNBNJ => BIFPFNPPNEE;

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JMJKJBKJKFD
	{
		get
		{
			return LFAIGIKPJHJ;
		}
		set
		{
			LFAIGIKPJHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string GCHBLPNDOLC
	{
		get
		{
			return AJNDMHMKELE;
		}
		set
		{
			AJNDMHMKELE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AMAINBNGKAK => DEMNKNDBLGH;

	[DebuggerNonUserCode]
	public uint DLJDAGICBAK
	{
		get
		{
			return GOHLAMOLACA;
		}
		set
		{
			GOHLAMOLACA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint FBBNCLHOPCN => JKIMHFBAMFF;

	public bool IDLBBPIBMEO => MMLHNPDFMOJ;

	public RepeatedField<uint> MIHJJHAAOAD => AOFEHLCNBNJ;

	public JPKBLHJDOAI EDGEAJMFEFM => JMJKJBKJKFD;

	public string DMLMEKCKICG => GCHBLPNDOLC;

	public RepeatedField<uint> FJPEDDJOIPP => AMAINBNGKAK;

	public uint HPJOOPMNBHB => DLJDAGICBAK;

	[DebuggerNonUserCode]
	public bool Equals(FEJPFCACMMI FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (JKIMHFBAMFF != FAGMGGJEEDO.JKIMHFBAMFF)
		{
			return false;
		}
		if (MMLHNPDFMOJ != FAGMGGJEEDO.MMLHNPDFMOJ)
		{
			return false;
		}
		if (!BIFPFNPPNEE.Equals(FAGMGGJEEDO.BIFPFNPPNEE))
		{
			return false;
		}
		if (!object.Equals(JMJKJBKJKFD, FAGMGGJEEDO.JMJKJBKJKFD))
		{
			return false;
		}
		if (GCHBLPNDOLC != FAGMGGJEEDO.GCHBLPNDOLC)
		{
			return false;
		}
		if (!DEMNKNDBLGH.Equals(FAGMGGJEEDO.DEMNKNDBLGH))
		{
			return false;
		}
		if (DLJDAGICBAK != FAGMGGJEEDO.DLJDAGICBAK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FEJPFCACMMI Clone()
	{
		return new FEJPFCACMMI(this);
	}

	[DebuggerNonUserCode]
	public FEJPFCACMMI(FEJPFCACMMI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BJIEDCLHDDC = FAGMGGJEEDO.BJIEDCLHDDC;
		HLEAGKGMBGB = FAGMGGJEEDO.HLEAGKGMBGB;
		BIFPFNPPNEE = FAGMGGJEEDO.BIFPFNPPNEE.Clone();
		JMJKJBKJKFD = ((FAGMGGJEEDO.LFAIGIKPJHJ != null) ? FAGMGGJEEDO.JMJKJBKJKFD.Clone() : null);
		AJNDMHMKELE = FAGMGGJEEDO.AJNDMHMKELE;
		DEMNKNDBLGH = FAGMGGJEEDO.DEMNKNDBLGH.Clone();
		GOHLAMOLACA = FAGMGGJEEDO.GOHLAMOLACA;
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
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JKIMHFBAMFF = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MMLHNPDFMOJ = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
			case 50u:
				BIFPFNPPNEE.AddEntriesFrom(NJLELAOLJLP, EBIKMLAMCEN);
				break;
			case 58u:
				if (LFAIGIKPJHJ == null)
				{
					LFAIGIKPJHJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LFAIGIKPJHJ);
				break;
			case 66u:
				GCHBLPNDOLC = NJLELAOLJLP.ReadString();
				break;
			case 72u:
			case 74u:
				DEMNKNDBLGH.AddEntriesFrom(NJLELAOLJLP, PPBOGNKIBCN);
				break;
			case 80u:
				DLJDAGICBAK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FEJPFCACMMI()
	{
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (JKIMHFBAMFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKIMHFBAMFF);
		}
		if (MMLHNPDFMOJ)
		{
			num += 2;
		}
		num += BIFPFNPPNEE.CalculateSize(EBIKMLAMCEN);
		if (LFAIGIKPJHJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JMJKJBKJKFD);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GCHBLPNDOLC);
		}
		num += DEMNKNDBLGH.CalculateSize(PPBOGNKIBCN);
		if (DLJDAGICBAK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLJDAGICBAK);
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (JKIMHFBAMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JKIMHFBAMFF);
		}
		if (MMLHNPDFMOJ)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(MMLHNPDFMOJ);
		}
		BIFPFNPPNEE.WriteTo(PIDKCNDGKEF, EBIKMLAMCEN);
		if (LFAIGIKPJHJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(JMJKJBKJKFD);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(GCHBLPNDOLC);
		}
		DEMNKNDBLGH.WriteTo(PIDKCNDGKEF, PPBOGNKIBCN);
		if (DLJDAGICBAK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DLJDAGICBAK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FEJPFCACMMI FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.JKIMHFBAMFF != 0)
		{
			JKIMHFBAMFF = FAGMGGJEEDO.JKIMHFBAMFF;
		}
		if (FAGMGGJEEDO.MMLHNPDFMOJ)
		{
			MMLHNPDFMOJ = FAGMGGJEEDO.MMLHNPDFMOJ;
		}
		BIFPFNPPNEE.Add(FAGMGGJEEDO.BIFPFNPPNEE);
		if (FAGMGGJEEDO.LFAIGIKPJHJ != null)
		{
			if (LFAIGIKPJHJ == null)
			{
				LFAIGIKPJHJ = new JPKBLHJDOAI();
			}
			JMJKJBKJKFD.MergeFrom(FAGMGGJEEDO.JMJKJBKJKFD);
		}
		if (FAGMGGJEEDO.GCHBLPNDOLC.Length != 0)
		{
			GCHBLPNDOLC = FAGMGGJEEDO.GCHBLPNDOLC;
		}
		DEMNKNDBLGH.Add(FAGMGGJEEDO.DEMNKNDBLGH);
		if (FAGMGGJEEDO.DLJDAGICBAK != 0)
		{
			DLJDAGICBAK = FAGMGGJEEDO.DLJDAGICBAK;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (JKIMHFBAMFF != 0)
		{
			num ^= JKIMHFBAMFF.GetHashCode();
		}
		if (MMLHNPDFMOJ)
		{
			num ^= MMLHNPDFMOJ.GetHashCode();
		}
		num ^= BIFPFNPPNEE.GetHashCode();
		if (LFAIGIKPJHJ != null)
		{
			num ^= JMJKJBKJKFD.GetHashCode();
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num ^= GCHBLPNDOLC.GetHashCode();
		}
		num ^= DEMNKNDBLGH.GetHashCode();
		if (DLJDAGICBAK != 0)
		{
			num ^= DLJDAGICBAK.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FEJPFCACMMI);
	}
}
