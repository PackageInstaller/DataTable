using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENFFKNKIJEO : FNJFJGIKAEC, IMessage<ENFFKNKIJEO>, IMessage, IEquatable<ENFFKNKIJEO>, IDeepCloneable<ENFFKNKIJEO>
{
	private static readonly MessageParser<ENFFKNKIJEO> MMNJJHHIGGP = new MessageParser<ENFFKNKIJEO>(() => new ENFFKNKIJEO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LGJGEALGIBK = 2;

	private uint JCGGNJMJEHE;

	public const int EEJIAIANDCM = 3;

	private uint OFIIOLANOMP;

	public const int JANKECPFPMJ = 4;

	private static readonly FieldCodec<int> HIGLCCNLJMN = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> FNPOFBIJFEI = new RepeatedField<int>();

	public const int NCJKKIPKHHO = 5;

	private static readonly FieldCodec<int> KDKIGONBJBD = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> IDLPCFJMHGB = new RepeatedField<int>();

	public const int HIOPIGANBJC = 6;

	private static readonly FieldCodec<int> DHBKBNFFANL = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> IINFMCGLMOC = new RepeatedField<int>();

	public const int GGOECJMOCLC = 7;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 8;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int GJCIILHKIBM = 9;

	private JPKBLHJDOAI NNJHGKKHAPA;

	public const int LPDMKABEHLJ = 10;

	private uint PPEKMLDDNND;

	public const int AJMGBPBOJID = 11;

	private string BMACJBCEGDD = "";

	[DebuggerNonUserCode]
	public static MessageParser<ENFFKNKIJEO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittyCafeCatReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IGMMJGIAPCA
	{
		get
		{
			return OFIIOLANOMP;
		}
		set
		{
			OFIIOLANOMP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> EBJEIPFAGED => FNPOFBIJFEI;

	[DebuggerNonUserCode]
	public RepeatedField<int> CGCMNHEMJLI => IDLPCFJMHGB;

	[DebuggerNonUserCode]
	public RepeatedField<int> AGPEINOMNOO => IINFMCGLMOC;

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
	public JPKBLHJDOAI JEHAHBOCHJD
	{
		get
		{
			return NNJHGKKHAPA;
		}
		set
		{
			NNJHGKKHAPA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public string DGGFIGIHFLK
	{
		get
		{
			return BMACJBCEGDD;
		}
		set
		{
			BMACJBCEGDD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public uint MFMILBNKCPM => IGMMJGIAPCA;

	public RepeatedField<int> GHJOINCOHGI => EBJEIPFAGED;

	public RepeatedField<int> KEOEOLOKNAP => CGCMNHEMJLI;

	public RepeatedField<int> NEOCDIHLECA => AGPEINOMNOO;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public JPKBLHJDOAI AOJGLKKNDAL => JEHAHBOCHJD;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public string OGLCAFBABKI => DGGFIGIHFLK;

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
			case 16u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IGMMJGIAPCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				FNPOFBIJFEI.AddEntriesFrom(NJLELAOLJLP, HIGLCCNLJMN);
				break;
			case 40u:
			case 42u:
				IDLPCFJMHGB.AddEntriesFrom(NJLELAOLJLP, KDKIGONBJBD);
				break;
			case 48u:
			case 50u:
				IINFMCGLMOC.AddEntriesFrom(NJLELAOLJLP, DHBKBNFFANL);
				break;
			case 58u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 66u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 74u:
				if (NNJHGKKHAPA == null)
				{
					NNJHGKKHAPA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NNJHGKKHAPA);
				break;
			case 80u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				DGGFIGIHFLK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENFFKNKIJEO);
	}

	[DebuggerNonUserCode]
	public ENFFKNKIJEO(ENFFKNKIJEO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		OFIIOLANOMP = FAGMGGJEEDO.OFIIOLANOMP;
		FNPOFBIJFEI = FAGMGGJEEDO.FNPOFBIJFEI.Clone();
		IDLPCFJMHGB = FAGMGGJEEDO.IDLPCFJMHGB.Clone();
		IINFMCGLMOC = FAGMGGJEEDO.IINFMCGLMOC.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		JEHAHBOCHJD = ((FAGMGGJEEDO.NNJHGKKHAPA != null) ? FAGMGGJEEDO.JEHAHBOCHJD.Clone() : null);
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		BMACJBCEGDD = FAGMGGJEEDO.BMACJBCEGDD;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ENFFKNKIJEO Clone()
	{
		return new ENFFKNKIJEO(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (IGMMJGIAPCA != 0)
		{
			num ^= IGMMJGIAPCA.GetHashCode();
		}
		num ^= FNPOFBIJFEI.GetHashCode();
		num ^= IDLPCFJMHGB.GetHashCode();
		num ^= IINFMCGLMOC.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (NNJHGKKHAPA != null)
		{
			num ^= JEHAHBOCHJD.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (DGGFIGIHFLK.Length != 0)
		{
			num ^= DGGFIGIHFLK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ENFFKNKIJEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		if (FAGMGGJEEDO.IGMMJGIAPCA != 0)
		{
			IGMMJGIAPCA = FAGMGGJEEDO.IGMMJGIAPCA;
		}
		FNPOFBIJFEI.Add(FAGMGGJEEDO.FNPOFBIJFEI);
		IDLPCFJMHGB.Add(FAGMGGJEEDO.IDLPCFJMHGB);
		IINFMCGLMOC.Add(FAGMGGJEEDO.IINFMCGLMOC);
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
		if (FAGMGGJEEDO.NNJHGKKHAPA != null)
		{
			if (NNJHGKKHAPA == null)
			{
				NNJHGKKHAPA = new JPKBLHJDOAI();
			}
			JEHAHBOCHJD.MergeFrom(FAGMGGJEEDO.JEHAHBOCHJD);
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.DGGFIGIHFLK.Length != 0)
		{
			DGGFIGIHFLK = FAGMGGJEEDO.DGGFIGIHFLK;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ENFFKNKIJEO FAGMGGJEEDO)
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
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (IGMMJGIAPCA != FAGMGGJEEDO.IGMMJGIAPCA)
		{
			return false;
		}
		if (!FNPOFBIJFEI.Equals(FAGMGGJEEDO.FNPOFBIJFEI))
		{
			return false;
		}
		if (!IDLPCFJMHGB.Equals(FAGMGGJEEDO.IDLPCFJMHGB))
		{
			return false;
		}
		if (!IINFMCGLMOC.Equals(FAGMGGJEEDO.IINFMCGLMOC))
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
		if (!object.Equals(JEHAHBOCHJD, FAGMGGJEEDO.JEHAHBOCHJD))
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (DGGFIGIHFLK != FAGMGGJEEDO.DGGFIGIHFLK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (IGMMJGIAPCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IGMMJGIAPCA);
		}
		FNPOFBIJFEI.WriteTo(PIDKCNDGKEF, HIGLCCNLJMN);
		IDLPCFJMHGB.WriteTo(PIDKCNDGKEF, KDKIGONBJBD);
		IINFMCGLMOC.WriteTo(PIDKCNDGKEF, DHBKBNFFANL);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (NNJHGKKHAPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(JEHAHBOCHJD);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (DGGFIGIHFLK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(DGGFIGIHFLK);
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
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (IGMMJGIAPCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGMMJGIAPCA);
		}
		num += FNPOFBIJFEI.CalculateSize(HIGLCCNLJMN);
		num += IDLPCFJMHGB.CalculateSize(KDKIGONBJBD);
		num += IINFMCGLMOC.CalculateSize(DHBKBNFFANL);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (NNJHGKKHAPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JEHAHBOCHJD);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (DGGFIGIHFLK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DGGFIGIHFLK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ENFFKNKIJEO()
	{
	}
}
