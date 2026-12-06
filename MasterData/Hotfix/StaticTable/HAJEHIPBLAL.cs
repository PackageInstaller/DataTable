using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HAJEHIPBLAL : FNJFJGIKAEC, IMessage<HAJEHIPBLAL>, IMessage, IEquatable<HAJEHIPBLAL>, IDeepCloneable<HAJEHIPBLAL>
{
	private static readonly MessageParser<HAJEHIPBLAL> MMNJJHHIGGP = new MessageParser<HAJEHIPBLAL>(() => new HAJEHIPBLAL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KKJHBHBHHGC = 2;

	private string EJANLFAKBLK = "";

	public const int KMEMGHJLPDE = 3;

	private static readonly FieldCodec<uint> JGBGCGMHCCF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> CNJPDIJFGFK = new RepeatedField<uint>();

	public const int OINIJKCCAOC = 4;

	private uint HGGBCBMHKGE;

	public const int OKNMNKFMHFH = 5;

	private string BBKFGEDMGPH = "";

	public const int FMBNBKGKLOE = 6;

	private uint MLBDKAKFABK;

	public const int JELOKNAMLKP = 7;

	private string JNKPGIMBBOI = "";

	public const int EKLKIBNMHBJ = 8;

	private static readonly FieldCodec<uint> CPCHMFCEBMM = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> PJFGFFECMGP = new RepeatedField<uint>();

	public const int AHKLEECNNNH = 9;

	private uint OOGDOCPKLKA;

	[DebuggerNonUserCode]
	public static MessageParser<HAJEHIPBLAL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BehaviorInteractReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OBMPCABEPHF
	{
		get
		{
			return EJANLFAKBLK;
		}
		set
		{
			EJANLFAKBLK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FOEPGKIDBKC => CNJPDIJFGFK;

	[DebuggerNonUserCode]
	public uint BHHGAOODPKH
	{
		get
		{
			return HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
		}
	}

	[DebuggerNonUserCode]
	public string CBAFEPNOJLD
	{
		get
		{
			return BBKFGEDMGPH;
		}
		set
		{
			BBKFGEDMGPH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint DOEMPDKGHCA
	{
		get
		{
			return MLBDKAKFABK;
		}
		set
		{
			MLBDKAKFABK = value;
		}
	}

	[DebuggerNonUserCode]
	public string BJPEHPBPKOM
	{
		get
		{
			return JNKPGIMBBOI;
		}
		set
		{
			JNKPGIMBBOI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JODGEBBLBDG => PJFGFFECMGP;

	[DebuggerNonUserCode]
	public uint GPDJGDOKBMM
	{
		get
		{
			return OOGDOCPKLKA;
		}
		set
		{
			OOGDOCPKLKA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LCHEENAAGGA => OBMPCABEPHF;

	public RepeatedField<uint> AOHLFNCCMKI => FOEPGKIDBKC;

	public uint EKKHGACDHMG => BHHGAOODPKH;

	public string MMBHGBNCBAK => CBAFEPNOJLD;

	public uint ENDFNJGDEIE => DOEMPDKGHCA;

	public string JCEIECIHNLE => BJPEHPBPKOM;

	public RepeatedField<uint> LHNBEILAOCK => JODGEBBLBDG;

	public uint BNFBGHDLPLD => GPDJGDOKBMM;

	[DebuggerNonUserCode]
	public bool Equals(HAJEHIPBLAL FAGMGGJEEDO)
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
		if (OBMPCABEPHF != FAGMGGJEEDO.OBMPCABEPHF)
		{
			return false;
		}
		if (!CNJPDIJFGFK.Equals(FAGMGGJEEDO.CNJPDIJFGFK))
		{
			return false;
		}
		if (BHHGAOODPKH != FAGMGGJEEDO.BHHGAOODPKH)
		{
			return false;
		}
		if (CBAFEPNOJLD != FAGMGGJEEDO.CBAFEPNOJLD)
		{
			return false;
		}
		if (DOEMPDKGHCA != FAGMGGJEEDO.DOEMPDKGHCA)
		{
			return false;
		}
		if (BJPEHPBPKOM != FAGMGGJEEDO.BJPEHPBPKOM)
		{
			return false;
		}
		if (!PJFGFFECMGP.Equals(FAGMGGJEEDO.PJFGFFECMGP))
		{
			return false;
		}
		if (GPDJGDOKBMM != FAGMGGJEEDO.GPDJGDOKBMM)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HAJEHIPBLAL(HAJEHIPBLAL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EJANLFAKBLK = FAGMGGJEEDO.EJANLFAKBLK;
		CNJPDIJFGFK = FAGMGGJEEDO.CNJPDIJFGFK.Clone();
		HGGBCBMHKGE = FAGMGGJEEDO.HGGBCBMHKGE;
		BBKFGEDMGPH = FAGMGGJEEDO.BBKFGEDMGPH;
		MLBDKAKFABK = FAGMGGJEEDO.MLBDKAKFABK;
		JNKPGIMBBOI = FAGMGGJEEDO.JNKPGIMBBOI;
		PJFGFFECMGP = FAGMGGJEEDO.PJFGFFECMGP.Clone();
		OOGDOCPKLKA = FAGMGGJEEDO.OOGDOCPKLKA;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HAJEHIPBLAL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HAJEHIPBLAL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OBMPCABEPHF.Length != 0)
			{
				OBMPCABEPHF = FAGMGGJEEDO.OBMPCABEPHF;
			}
			CNJPDIJFGFK.Add(FAGMGGJEEDO.CNJPDIJFGFK);
			if (FAGMGGJEEDO.BHHGAOODPKH != 0)
			{
				BHHGAOODPKH = FAGMGGJEEDO.BHHGAOODPKH;
			}
			if (FAGMGGJEEDO.CBAFEPNOJLD.Length != 0)
			{
				CBAFEPNOJLD = FAGMGGJEEDO.CBAFEPNOJLD;
			}
			if (FAGMGGJEEDO.DOEMPDKGHCA != 0)
			{
				DOEMPDKGHCA = FAGMGGJEEDO.DOEMPDKGHCA;
			}
			if (FAGMGGJEEDO.BJPEHPBPKOM.Length != 0)
			{
				BJPEHPBPKOM = FAGMGGJEEDO.BJPEHPBPKOM;
			}
			PJFGFFECMGP.Add(FAGMGGJEEDO.PJFGFFECMGP);
			if (FAGMGGJEEDO.GPDJGDOKBMM != 0)
			{
				GPDJGDOKBMM = FAGMGGJEEDO.GPDJGDOKBMM;
			}
		}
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
			case 18u:
				OBMPCABEPHF = NJLELAOLJLP.ReadString();
				break;
			case 24u:
			case 26u:
				CNJPDIJFGFK.AddEntriesFrom(NJLELAOLJLP, JGBGCGMHCCF);
				break;
			case 32u:
				BHHGAOODPKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				CBAFEPNOJLD = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				DOEMPDKGHCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				BJPEHPBPKOM = NJLELAOLJLP.ReadString();
				break;
			case 64u:
			case 66u:
				PJFGFFECMGP.AddEntriesFrom(NJLELAOLJLP, CPCHMFCEBMM);
				break;
			case 72u:
				GPDJGDOKBMM = NJLELAOLJLP.ReadUInt32();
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
		if (OBMPCABEPHF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBMPCABEPHF);
		}
		num += CNJPDIJFGFK.CalculateSize(JGBGCGMHCCF);
		if (BHHGAOODPKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHHGAOODPKH);
		}
		if (CBAFEPNOJLD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBAFEPNOJLD);
		}
		if (DOEMPDKGHCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOEMPDKGHCA);
		}
		if (BJPEHPBPKOM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJPEHPBPKOM);
		}
		num += PJFGFFECMGP.CalculateSize(CPCHMFCEBMM);
		if (GPDJGDOKBMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPDJGDOKBMM);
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
		if (OBMPCABEPHF.Length != 0)
		{
			num ^= OBMPCABEPHF.GetHashCode();
		}
		num ^= CNJPDIJFGFK.GetHashCode();
		if (BHHGAOODPKH != 0)
		{
			num ^= BHHGAOODPKH.GetHashCode();
		}
		if (CBAFEPNOJLD.Length != 0)
		{
			num ^= CBAFEPNOJLD.GetHashCode();
		}
		if (DOEMPDKGHCA != 0)
		{
			num ^= DOEMPDKGHCA.GetHashCode();
		}
		if (BJPEHPBPKOM.Length != 0)
		{
			num ^= BJPEHPBPKOM.GetHashCode();
		}
		num ^= PJFGFFECMGP.GetHashCode();
		if (GPDJGDOKBMM != 0)
		{
			num ^= GPDJGDOKBMM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HAJEHIPBLAL()
	{
	}

	[DebuggerNonUserCode]
	public HAJEHIPBLAL Clone()
	{
		return new HAJEHIPBLAL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OBMPCABEPHF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OBMPCABEPHF);
		}
		CNJPDIJFGFK.WriteTo(PIDKCNDGKEF, JGBGCGMHCCF);
		if (BHHGAOODPKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BHHGAOODPKH);
		}
		if (CBAFEPNOJLD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CBAFEPNOJLD);
		}
		if (DOEMPDKGHCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(DOEMPDKGHCA);
		}
		if (BJPEHPBPKOM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(BJPEHPBPKOM);
		}
		PJFGFFECMGP.WriteTo(PIDKCNDGKEF, CPCHMFCEBMM);
		if (GPDJGDOKBMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(GPDJGDOKBMM);
		}
	}
}
