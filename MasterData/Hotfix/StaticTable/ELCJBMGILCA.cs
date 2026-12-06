using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ELCJBMGILCA : FNJFJGIKAEC, IMessage<ELCJBMGILCA>, IMessage, IEquatable<ELCJBMGILCA>, IDeepCloneable<ELCJBMGILCA>, OCKHJIPBLAO
{
	private static readonly MessageParser<ELCJBMGILCA> MMNJJHHIGGP = new MessageParser<ELCJBMGILCA>(() => new ELCJBMGILCA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OBKLCNDHEBC = 2;

	private uint AFDAKIJFIGB;

	public const int BGKOLIOFAJK = 3;

	private string LFNJFGIMFHM = "";

	public const int OLJBIAPFKBN = 4;

	private static readonly FieldCodec<uint> IHLLNEEAKPH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> BJBOCDKNOON = new RepeatedField<uint>();

	public const int EGGIFLBPGBG = 5;

	private bool GGPKKEAFFPH;

	public const int OALCJMILGGB = 6;

	private static readonly FieldCodec<uint> AKGNAGAHJCB = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> HABMFGIPOMP = new RepeatedField<uint>();

	public const int CNBIMKIHOKP = 7;

	private bool NOKKOLHDFKN;

	public const int KEFAENENPAM = 8;

	private uint JHCFDGELPMO;

	public const int KPKNHBOFNKJ = 9;

	private static readonly FieldCodec<string> MDGGMFNOPBC = FieldCodec.ForString(74u);

	private readonly RepeatedField<string> ICBMAKDANBF = new RepeatedField<string>();

	public const int LNILAGEGIAK = 10;

	private uint LHDILPBIHMI;

	public const int ANNCBBKDJBH = 11;

	private bool OCFPNAGOFLK;

	public const int IOGHPLJOGHK = 12;

	private int HFEHLDAEBPB;

	public const int NGAPEJGADBA = 13;

	private int PONMBMGDOIN;

	public const int DNBEMJFHGLB = 14;

	private uint EJNLGPOEKDO;

	public const int FCGKIHBDJPE = 15;

	private bool GGHNMNEIIKD;

	public const int MJCPPAFDDNO = 16;

	private bool ACINKDIBMNF;

	public uint MCFEDAEHDGI;

	public bool JMEBDAEDDAG;

	public EEBMLCMEKLA NOLNOABOKDD;

	public bool AJKFHCPKDPE;

	public List<uint> DEILGHIOEHB = new List<uint>();

	public List<int> FNHIKEKKGHL = new List<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ELCJBMGILCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageEnemyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JMMBCAFFMFE
	{
		get
		{
			return AFDAKIJFIGB;
		}
		set
		{
			AFDAKIJFIGB = value;
		}
	}

	[DebuggerNonUserCode]
	public string MBBACMGANGM
	{
		get
		{
			return LFNJFGIMFHM;
		}
		set
		{
			LFNJFGIMFHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JDGAIIGCKAL => BJBOCDKNOON;

	[DebuggerNonUserCode]
	public bool EOIAFBCKJLF
	{
		get
		{
			return GGPKKEAFFPH;
		}
		set
		{
			GGPKKEAFFPH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NIIEFMOCNDK => HABMFGIPOMP;

	[DebuggerNonUserCode]
	public bool EMAAAFGJBHO
	{
		get
		{
			return NOKKOLHDFKN;
		}
		set
		{
			NOKKOLHDFKN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BCGPELFIKIG
	{
		get
		{
			return JHCFDGELPMO;
		}
		set
		{
			JHCFDGELPMO = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> JJJJFNFNCAI => ICBMAKDANBF;

	[DebuggerNonUserCode]
	public uint DEGIHLKPONG
	{
		get
		{
			return LHDILPBIHMI;
		}
		set
		{
			LHDILPBIHMI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NOGLJMFNOCE
	{
		get
		{
			return OCFPNAGOFLK;
		}
		set
		{
			OCFPNAGOFLK = value;
		}
	}

	[DebuggerNonUserCode]
	public int BGJPIDCBOME
	{
		get
		{
			return HFEHLDAEBPB;
		}
		set
		{
			HFEHLDAEBPB = value;
		}
	}

	[DebuggerNonUserCode]
	public int MPNDMDMFELG
	{
		get
		{
			return PONMBMGDOIN;
		}
		set
		{
			PONMBMGDOIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HMBAIKJEIPK
	{
		get
		{
			return EJNLGPOEKDO;
		}
		set
		{
			EJNLGPOEKDO = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GCEOPGPOOMF
	{
		get
		{
			return GGHNMNEIIKD;
		}
		set
		{
			GGHNMNEIIKD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JDAHIPLOJPH
	{
		get
		{
			return ACINKDIBMNF;
		}
		set
		{
			ACINKDIBMNF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GEEGCDFMLFE => JMMBCAFFMFE;

	public string LLKOLAIIBDB => MBBACMGANGM;

	public RepeatedField<uint> OFGOLHHNPDF => JDGAIIGCKAL;

	public bool DDBCONFJPPG => EOIAFBCKJLF;

	public RepeatedField<uint> ICMLLCFKEPC => NIIEFMOCNDK;

	public bool GNEHFEIKKEK => EMAAAFGJBHO;

	public uint KAFGIBBJCFC => BCGPELFIKIG;

	public RepeatedField<string> FJOHFBDLKDH => JJJJFNFNCAI;

	public uint AIGHFDINNGE => DEGIHLKPONG;

	public bool OHGBBGADECF => NOGLJMFNOCE;

	public int HNMJDHNAJHL => BGJPIDCBOME;

	public int GDLKGHJPIIO => MPNDMDMFELG;

	public uint PLPJIDFANEB => HMBAIKJEIPK;

	public bool IELIIFJMJFI => GCEOPGPOOMF;

	public bool OBNPECCOIDD => JDAHIPLOJPH;

	public bool IJBEOCDCMFB => NOLNOABOKDD == EEBMLCMEKLA.ShowEnemyCri;

	[DebuggerNonUserCode]
	public ELCJBMGILCA()
	{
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
				JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				MBBACMGANGM = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				BJBOCDKNOON.AddEntriesFrom(NJLELAOLJLP, IHLLNEEAKPH);
				break;
			case 40u:
				EOIAFBCKJLF = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
			case 50u:
				HABMFGIPOMP.AddEntriesFrom(NJLELAOLJLP, AKGNAGAHJCB);
				break;
			case 56u:
				EMAAAFGJBHO = NJLELAOLJLP.ReadBool();
				break;
			case 64u:
				BCGPELFIKIG = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				ICBMAKDANBF.AddEntriesFrom(NJLELAOLJLP, MDGGMFNOPBC);
				break;
			case 80u:
				DEGIHLKPONG = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				NOGLJMFNOCE = NJLELAOLJLP.ReadBool();
				break;
			case 96u:
				BGJPIDCBOME = NJLELAOLJLP.ReadInt32();
				break;
			case 104u:
				MPNDMDMFELG = NJLELAOLJLP.ReadInt32();
				break;
			case 112u:
				HMBAIKJEIPK = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				GCEOPGPOOMF = NJLELAOLJLP.ReadBool();
				break;
			case 128u:
				JDAHIPLOJPH = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JMMBCAFFMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
		}
		if (MBBACMGANGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MBBACMGANGM);
		}
		BJBOCDKNOON.WriteTo(PIDKCNDGKEF, IHLLNEEAKPH);
		if (EOIAFBCKJLF)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(EOIAFBCKJLF);
		}
		HABMFGIPOMP.WriteTo(PIDKCNDGKEF, AKGNAGAHJCB);
		if (EMAAAFGJBHO)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(EMAAAFGJBHO);
		}
		if (BCGPELFIKIG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BCGPELFIKIG);
		}
		ICBMAKDANBF.WriteTo(PIDKCNDGKEF, MDGGMFNOPBC);
		if (DEGIHLKPONG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DEGIHLKPONG);
		}
		if (NOGLJMFNOCE)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(NOGLJMFNOCE);
		}
		if (BGJPIDCBOME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(BGJPIDCBOME);
		}
		if (MPNDMDMFELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteInt32(MPNDMDMFELG);
		}
		if (HMBAIKJEIPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(HMBAIKJEIPK);
		}
		if (GCEOPGPOOMF)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteBool(GCEOPGPOOMF);
		}
		if (JDAHIPLOJPH)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteBool(JDAHIPLOJPH);
		}
	}

	[DebuggerNonUserCode]
	public ELCJBMGILCA(ELCJBMGILCA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
		BJBOCDKNOON = FAGMGGJEEDO.BJBOCDKNOON.Clone();
		GGPKKEAFFPH = FAGMGGJEEDO.GGPKKEAFFPH;
		HABMFGIPOMP = FAGMGGJEEDO.HABMFGIPOMP.Clone();
		NOKKOLHDFKN = FAGMGGJEEDO.NOKKOLHDFKN;
		JHCFDGELPMO = FAGMGGJEEDO.JHCFDGELPMO;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		LHDILPBIHMI = FAGMGGJEEDO.LHDILPBIHMI;
		OCFPNAGOFLK = FAGMGGJEEDO.OCFPNAGOFLK;
		HFEHLDAEBPB = FAGMGGJEEDO.HFEHLDAEBPB;
		PONMBMGDOIN = FAGMGGJEEDO.PONMBMGDOIN;
		EJNLGPOEKDO = FAGMGGJEEDO.EJNLGPOEKDO;
		GGHNMNEIIKD = FAGMGGJEEDO.GGHNMNEIIKD;
		ACINKDIBMNF = FAGMGGJEEDO.ACINKDIBMNF;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (JMMBCAFFMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
		}
		if (MBBACMGANGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBBACMGANGM);
		}
		num += BJBOCDKNOON.CalculateSize(IHLLNEEAKPH);
		if (EOIAFBCKJLF)
		{
			num += 2;
		}
		num += HABMFGIPOMP.CalculateSize(AKGNAGAHJCB);
		if (EMAAAFGJBHO)
		{
			num += 2;
		}
		if (BCGPELFIKIG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCGPELFIKIG);
		}
		num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
		if (DEGIHLKPONG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DEGIHLKPONG);
		}
		if (NOGLJMFNOCE)
		{
			num += 2;
		}
		if (BGJPIDCBOME != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BGJPIDCBOME);
		}
		if (MPNDMDMFELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MPNDMDMFELG);
		}
		if (HMBAIKJEIPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMBAIKJEIPK);
		}
		if (GCEOPGPOOMF)
		{
			num += 2;
		}
		if (JDAHIPLOJPH)
		{
			num += 3;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ELCJBMGILCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
			{
				JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
			}
			if (FAGMGGJEEDO.MBBACMGANGM.Length != 0)
			{
				MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
			}
			BJBOCDKNOON.Add(FAGMGGJEEDO.BJBOCDKNOON);
			if (FAGMGGJEEDO.EOIAFBCKJLF)
			{
				EOIAFBCKJLF = FAGMGGJEEDO.EOIAFBCKJLF;
			}
			HABMFGIPOMP.Add(FAGMGGJEEDO.HABMFGIPOMP);
			if (FAGMGGJEEDO.EMAAAFGJBHO)
			{
				EMAAAFGJBHO = FAGMGGJEEDO.EMAAAFGJBHO;
			}
			if (FAGMGGJEEDO.BCGPELFIKIG != 0)
			{
				BCGPELFIKIG = FAGMGGJEEDO.BCGPELFIKIG;
			}
			ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
			if (FAGMGGJEEDO.DEGIHLKPONG != 0)
			{
				DEGIHLKPONG = FAGMGGJEEDO.DEGIHLKPONG;
			}
			if (FAGMGGJEEDO.NOGLJMFNOCE)
			{
				NOGLJMFNOCE = FAGMGGJEEDO.NOGLJMFNOCE;
			}
			if (FAGMGGJEEDO.BGJPIDCBOME != 0)
			{
				BGJPIDCBOME = FAGMGGJEEDO.BGJPIDCBOME;
			}
			if (FAGMGGJEEDO.MPNDMDMFELG != 0)
			{
				MPNDMDMFELG = FAGMGGJEEDO.MPNDMDMFELG;
			}
			if (FAGMGGJEEDO.HMBAIKJEIPK != 0)
			{
				HMBAIKJEIPK = FAGMGGJEEDO.HMBAIKJEIPK;
			}
			if (FAGMGGJEEDO.GCEOPGPOOMF)
			{
				GCEOPGPOOMF = FAGMGGJEEDO.GCEOPGPOOMF;
			}
			if (FAGMGGJEEDO.JDAHIPLOJPH)
			{
				JDAHIPLOJPH = FAGMGGJEEDO.JDAHIPLOJPH;
			}
		}
	}

	[DebuggerNonUserCode]
	public ELCJBMGILCA Clone()
	{
		return new ELCJBMGILCA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JMMBCAFFMFE != 0)
		{
			num ^= JMMBCAFFMFE.GetHashCode();
		}
		if (MBBACMGANGM.Length != 0)
		{
			num ^= MBBACMGANGM.GetHashCode();
		}
		num ^= BJBOCDKNOON.GetHashCode();
		if (EOIAFBCKJLF)
		{
			num ^= EOIAFBCKJLF.GetHashCode();
		}
		num ^= HABMFGIPOMP.GetHashCode();
		if (EMAAAFGJBHO)
		{
			num ^= EMAAAFGJBHO.GetHashCode();
		}
		if (BCGPELFIKIG != 0)
		{
			num ^= BCGPELFIKIG.GetHashCode();
		}
		num ^= ICBMAKDANBF.GetHashCode();
		if (DEGIHLKPONG != 0)
		{
			num ^= DEGIHLKPONG.GetHashCode();
		}
		if (NOGLJMFNOCE)
		{
			num ^= NOGLJMFNOCE.GetHashCode();
		}
		if (BGJPIDCBOME != 0)
		{
			num ^= BGJPIDCBOME.GetHashCode();
		}
		if (MPNDMDMFELG != 0)
		{
			num ^= MPNDMDMFELG.GetHashCode();
		}
		if (HMBAIKJEIPK != 0)
		{
			num ^= HMBAIKJEIPK.GetHashCode();
		}
		if (GCEOPGPOOMF)
		{
			num ^= GCEOPGPOOMF.GetHashCode();
		}
		if (JDAHIPLOJPH)
		{
			num ^= JDAHIPLOJPH.GetHashCode();
		}
		return num;
	}

	public void Init()
	{
		int length = FJOHFBDLKDH.Length;
		if (length >= 1)
		{
			uint.TryParse(FJOHFBDLKDH[0], out MCFEDAEHDGI);
		}
		if (length >= 2)
		{
			bool.TryParse(FJOHFBDLKDH[1], out JMEBDAEDDAG);
		}
		if (length >= 3)
		{
			if (bool.TryParse(FJOHFBDLKDH[2], out var result))
			{
				NOLNOABOKDD = (result ? EEBMLCMEKLA.ShowEnemyCri : EEBMLCMEKLA.None);
			}
			else
			{
				Enum.TryParse<EEBMLCMEKLA>(FJOHFBDLKDH[2], out NOLNOABOKDD);
			}
		}
		if (length >= 4)
		{
			bool.TryParse(FJOHFBDLKDH[3], out AJKFHCPKDPE);
		}
		if (AJKFHCPKDPE && FJOHFBDLKDH.Length > 4)
		{
			string[] array = FJOHFBDLKDH[4].Split(FOLNGIKNDAM.BMJKGGMKMKC);
			foreach (string s in array)
			{
				DEILGHIOEHB.Add(uint.Parse(s));
			}
		}
		if (AJKFHCPKDPE && FJOHFBDLKDH.Length > 5)
		{
			string[] array = FJOHFBDLKDH[5].Split(FOLNGIKNDAM.BMJKGGMKMKC);
			foreach (string s2 in array)
			{
				FNHIKEKKGHL.Add(int.Parse(s2));
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELCJBMGILCA);
	}

	[DebuggerNonUserCode]
	public bool Equals(ELCJBMGILCA FAGMGGJEEDO)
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
		if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
		{
			return false;
		}
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		if (!BJBOCDKNOON.Equals(FAGMGGJEEDO.BJBOCDKNOON))
		{
			return false;
		}
		if (EOIAFBCKJLF != FAGMGGJEEDO.EOIAFBCKJLF)
		{
			return false;
		}
		if (!HABMFGIPOMP.Equals(FAGMGGJEEDO.HABMFGIPOMP))
		{
			return false;
		}
		if (EMAAAFGJBHO != FAGMGGJEEDO.EMAAAFGJBHO)
		{
			return false;
		}
		if (BCGPELFIKIG != FAGMGGJEEDO.BCGPELFIKIG)
		{
			return false;
		}
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
		{
			return false;
		}
		if (DEGIHLKPONG != FAGMGGJEEDO.DEGIHLKPONG)
		{
			return false;
		}
		if (NOGLJMFNOCE != FAGMGGJEEDO.NOGLJMFNOCE)
		{
			return false;
		}
		if (BGJPIDCBOME != FAGMGGJEEDO.BGJPIDCBOME)
		{
			return false;
		}
		if (MPNDMDMFELG != FAGMGGJEEDO.MPNDMDMFELG)
		{
			return false;
		}
		if (HMBAIKJEIPK != FAGMGGJEEDO.HMBAIKJEIPK)
		{
			return false;
		}
		if (GCEOPGPOOMF != FAGMGGJEEDO.GCEOPGPOOMF)
		{
			return false;
		}
		if (JDAHIPLOJPH != FAGMGGJEEDO.JDAHIPLOJPH)
		{
			return false;
		}
		return true;
	}
}
