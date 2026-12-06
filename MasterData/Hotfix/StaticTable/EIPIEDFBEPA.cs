using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EIPIEDFBEPA : FNJFJGIKAEC, IMessage<EIPIEDFBEPA>, IMessage, IEquatable<EIPIEDFBEPA>, IDeepCloneable<EIPIEDFBEPA>
{
	private static readonly MessageParser<EIPIEDFBEPA> MMNJJHHIGGP = new MessageParser<EIPIEDFBEPA>(() => new EIPIEDFBEPA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int JCPFIHABGJF = 4;

	private uint EBCFFIJJPBG;

	public const int JHNFLJGMLJN = 5;

	private uint OCCELBOOKHD;

	public const int KDNDIOKOEIB = 6;

	private JHCFGJPMEPJ CCBJIGCMCBH;

	public const int LOCMOHGACPG = 7;

	private static readonly MapField<uint, uint>.Codec HGAGHCODCDM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 58u);

	private readonly MapField<uint, uint> CKJMOLECGHP = new MapField<uint, uint>();

	public const int NODIBHABPIB = 8;

	private uint DBBPLDENIFI;

	public const int IGDFNKPADKF = 9;

	private uint PCAADHDGDDA;

	public const int MFPBJLEMJIF = 10;

	private uint PHNJEADPCFH;

	[DebuggerNonUserCode]
	public static MessageParser<EIPIEDFBEPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SandboxContractReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ NLDIEBOKMDP
	{
		get
		{
			return CCBJIGCMCBH;
		}
		set
		{
			CCBJIGCMCBH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> EFEMIKDICGH => CKJMOLECGHP;

	[DebuggerNonUserCode]
	public uint GEGCENDGNCE
	{
		get
		{
			return DBBPLDENIFI;
		}
		set
		{
			DBBPLDENIFI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LOHGMHOMCDJ
	{
		get
		{
			return PCAADHDGDDA;
		}
		set
		{
			PCAADHDGDDA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ONGNMMMMDEJ
	{
		get
		{
			return PHNJEADPCFH;
		}
		set
		{
			PHNJEADPCFH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	public uint MKLGCENPBKL => FHGFCABIMMN;

	public JHCFGJPMEPJ AGIAEBKPEIM => NLDIEBOKMDP;

	public MapField<uint, uint> JPMLMKPOENN => EFEMIKDICGH;

	public uint DDBNJBLNOEB => GEGCENDGNCE;

	public uint OLJMMFBMHLO => LOHGMHOMCDJ;

	public uint KMCHGLOHIPB => ONGNMMMMDEJ;

	[DebuggerNonUserCode]
	public bool Equals(EIPIEDFBEPA FAGMGGJEEDO)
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
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (!object.Equals(NLDIEBOKMDP, FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!EFEMIKDICGH.Equals(FAGMGGJEEDO.EFEMIKDICGH))
		{
			return false;
		}
		if (GEGCENDGNCE != FAGMGGJEEDO.GEGCENDGNCE)
		{
			return false;
		}
		if (LOHGMHOMCDJ != FAGMGGJEEDO.LOHGMHOMCDJ)
		{
			return false;
		}
		if (ONGNMMMMDEJ != FAGMGGJEEDO.ONGNMMMMDEJ)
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
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (CCBJIGCMCBH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NLDIEBOKMDP);
		}
		CKJMOLECGHP.WriteTo(PIDKCNDGKEF, HGAGHCODCDM);
		if (GEGCENDGNCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GEGCENDGNCE);
		}
		if (LOHGMHOMCDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(LOHGMHOMCDJ);
		}
		if (ONGNMMMMDEJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ONGNMMMMDEJ);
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 32u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (CCBJIGCMCBH == null)
				{
					CCBJIGCMCBH = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(CCBJIGCMCBH);
				break;
			case 58u:
				CKJMOLECGHP.AddEntriesFrom(NJLELAOLJLP, HGAGHCODCDM);
				break;
			case 64u:
				GEGCENDGNCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				LOHGMHOMCDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				ONGNMMMMDEJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EIPIEDFBEPA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EIPIEDFBEPA(EIPIEDFBEPA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		NLDIEBOKMDP = ((FAGMGGJEEDO.CCBJIGCMCBH != null) ? FAGMGGJEEDO.NLDIEBOKMDP.Clone() : null);
		CKJMOLECGHP = FAGMGGJEEDO.CKJMOLECGHP.Clone();
		DBBPLDENIFI = FAGMGGJEEDO.DBBPLDENIFI;
		PCAADHDGDDA = FAGMGGJEEDO.PCAADHDGDDA;
		PHNJEADPCFH = FAGMGGJEEDO.PHNJEADPCFH;
	}

	[DebuggerNonUserCode]
	public EIPIEDFBEPA Clone()
	{
		return new EIPIEDFBEPA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EIPIEDFBEPA FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
		{
			FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
		}
		if (FAGMGGJEEDO.FHGFCABIMMN != 0)
		{
			FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
		}
		if (FAGMGGJEEDO.CCBJIGCMCBH != null)
		{
			if (CCBJIGCMCBH == null)
			{
				CCBJIGCMCBH = new JHCFGJPMEPJ();
			}
			NLDIEBOKMDP.MergeFrom(FAGMGGJEEDO.NLDIEBOKMDP);
		}
		CKJMOLECGHP.Add(FAGMGGJEEDO.CKJMOLECGHP);
		if (FAGMGGJEEDO.GEGCENDGNCE != 0)
		{
			GEGCENDGNCE = FAGMGGJEEDO.GEGCENDGNCE;
		}
		if (FAGMGGJEEDO.LOHGMHOMCDJ != 0)
		{
			LOHGMHOMCDJ = FAGMGGJEEDO.LOHGMHOMCDJ;
		}
		if (FAGMGGJEEDO.ONGNMMMMDEJ != 0)
		{
			ONGNMMMMDEJ = FAGMGGJEEDO.ONGNMMMMDEJ;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIPIEDFBEPA);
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
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (CCBJIGCMCBH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NLDIEBOKMDP);
		}
		num += CKJMOLECGHP.CalculateSize(HGAGHCODCDM);
		if (GEGCENDGNCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEGCENDGNCE);
		}
		if (LOHGMHOMCDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LOHGMHOMCDJ);
		}
		if (ONGNMMMMDEJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONGNMMMMDEJ);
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (CCBJIGCMCBH != null)
		{
			num ^= NLDIEBOKMDP.GetHashCode();
		}
		num ^= EFEMIKDICGH.GetHashCode();
		if (GEGCENDGNCE != 0)
		{
			num ^= GEGCENDGNCE.GetHashCode();
		}
		if (LOHGMHOMCDJ != 0)
		{
			num ^= LOHGMHOMCDJ.GetHashCode();
		}
		if (ONGNMMMMDEJ != 0)
		{
			num ^= ONGNMMMMDEJ.GetHashCode();
		}
		return num;
	}
}
