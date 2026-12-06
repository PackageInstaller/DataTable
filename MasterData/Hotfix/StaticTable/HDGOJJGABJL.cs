using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HDGOJJGABJL : FNJFJGIKAEC, IMessage<HDGOJJGABJL>, IMessage, IEquatable<HDGOJJGABJL>, IDeepCloneable<HDGOJJGABJL>, OCKHJIPBLAO
{
	private static readonly MessageParser<HDGOJJGABJL> MMNJJHHIGGP = new MessageParser<HDGOJJGABJL>(() => new HDGOJJGABJL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JJLMDDNPIKG = 2;

	private uint IGPBMCCLFOI;

	public const int BIMIDHAJBJG = 3;

	private uint CNKANCCBBFM;

	public const int LGJAHHIAPNM = 4;

	private string JPKGONIFPKH = "";

	public const int DCNILFMJKJN = 5;

	private string LBMHDAOMMEB = "";

	public const int LGNIPLPEOFN = 6;

	private string MFGDBMLIPBP = "";

	public List<PBJAJBIMAAO> JDOBEOKLFNI = new List<PBJAJBIMAAO>();

	public List<PBJAJBIMAAO> OCGIJBHKOCA = new List<PBJAJBIMAAO>();

	[DebuggerNonUserCode]
	public static MessageParser<HDGOJJGABJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSubEventReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BHJJHABHLIL
	{
		get
		{
			return IGPBMCCLFOI;
		}
		set
		{
			IGPBMCCLFOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HNPNFENGHJB
	{
		get
		{
			return CNKANCCBBFM;
		}
		set
		{
			CNKANCCBBFM = value;
		}
	}

	[DebuggerNonUserCode]
	public string CCCILKMGBBF
	{
		get
		{
			return JPKGONIFPKH;
		}
		set
		{
			JPKGONIFPKH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FMPCCNKGMIK
	{
		get
		{
			return MFGDBMLIPBP;
		}
		set
		{
			MFGDBMLIPBP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint MGECHKNIMJO => BHJJHABHLIL;

	public uint LJKFNICPEAB => HNPNFENGHJB;

	public string HAGEJNDEMIA => CCCILKMGBBF;

	public string JNKJGPLPKNN => CBKAMNBKFLA;

	public string NMONMJPICGM => FMPCCNKGMIK;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDGOJJGABJL);
	}

	[DebuggerNonUserCode]
	public HDGOJJGABJL Clone()
	{
		return new HDGOJJGABJL(this);
	}

	[DebuggerNonUserCode]
	public HDGOJJGABJL(HDGOJJGABJL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IGPBMCCLFOI = FAGMGGJEEDO.IGPBMCCLFOI;
		CNKANCCBBFM = FAGMGGJEEDO.CNKANCCBBFM;
		JPKGONIFPKH = FAGMGGJEEDO.JPKGONIFPKH;
		LBMHDAOMMEB = FAGMGGJEEDO.LBMHDAOMMEB;
		MFGDBMLIPBP = FAGMGGJEEDO.MFGDBMLIPBP;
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
		if (BHJJHABHLIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHJJHABHLIL);
		}
		if (HNPNFENGHJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HNPNFENGHJB);
		}
		if (CCCILKMGBBF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CCCILKMGBBF);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKAMNBKFLA);
		}
		if (FMPCCNKGMIK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FMPCCNKGMIK);
		}
		return num;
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
		if (BHJJHABHLIL != 0)
		{
			num ^= BHJJHABHLIL.GetHashCode();
		}
		if (HNPNFENGHJB != 0)
		{
			num ^= HNPNFENGHJB.GetHashCode();
		}
		if (CCCILKMGBBF.Length != 0)
		{
			num ^= CCCILKMGBBF.GetHashCode();
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (FMPCCNKGMIK.Length != 0)
		{
			num ^= FMPCCNKGMIK.GetHashCode();
		}
		return num;
	}

	private void CBAHMFMLGPD(string MLNNMODCLFF, List<PBJAJBIMAAO> KGNMBIOBCLO)
	{
		string[] array = MLNNMODCLFF.DJBJBDBOEHC(FOLNGIKNDAM.DLOCGCPIOLD);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].DJBJBDBOEHC(FOLNGIKNDAM.GLJPJKMCGDD);
			switch (array2[0].CDDOOMEOCPC<AMDOJEEFOOJ>())
			{
			case AMDOJEEFOOJ.None:
			case AMDOJEEFOOJ.Ability:
			{
				FJBMFBOHJKF fJBMFBOHJKF = new FJBMFBOHJKF();
				fJBMFBOHJKF.NPDMGKJOMDO(array2);
				KGNMBIOBCLO.Add(fJBMFBOHJKF);
				break;
			}
			case AMDOJEEFOOJ.Summon:
			{
				CIMAAOEKIAA cIMAAOEKIAA = new CIMAAOEKIAA();
				cIMAAOEKIAA.NPDMGKJOMDO(array2);
				KGNMBIOBCLO.Add(cIMAAOEKIAA);
				break;
			}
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
		if (BHJJHABHLIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BHJJHABHLIL);
		}
		if (HNPNFENGHJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HNPNFENGHJB);
		}
		if (CCCILKMGBBF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(CCCILKMGBBF);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(CBKAMNBKFLA);
		}
		if (FMPCCNKGMIK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(FMPCCNKGMIK);
		}
	}

	[DebuggerNonUserCode]
	public HDGOJJGABJL()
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
				BHJJHABHLIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HNPNFENGHJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				CCCILKMGBBF = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				CBKAMNBKFLA = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				FMPCCNKGMIK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HDGOJJGABJL FAGMGGJEEDO)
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
		if (BHJJHABHLIL != FAGMGGJEEDO.BHJJHABHLIL)
		{
			return false;
		}
		if (HNPNFENGHJB != FAGMGGJEEDO.HNPNFENGHJB)
		{
			return false;
		}
		if (CCCILKMGBBF != FAGMGGJEEDO.CCCILKMGBBF)
		{
			return false;
		}
		if (CBKAMNBKFLA != FAGMGGJEEDO.CBKAMNBKFLA)
		{
			return false;
		}
		if (FMPCCNKGMIK != FAGMGGJEEDO.FMPCCNKGMIK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDGOJJGABJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BHJJHABHLIL != 0)
			{
				BHJJHABHLIL = FAGMGGJEEDO.BHJJHABHLIL;
			}
			if (FAGMGGJEEDO.HNPNFENGHJB != 0)
			{
				HNPNFENGHJB = FAGMGGJEEDO.HNPNFENGHJB;
			}
			if (FAGMGGJEEDO.CCCILKMGBBF.Length != 0)
			{
				CCCILKMGBBF = FAGMGGJEEDO.CCCILKMGBBF;
			}
			if (FAGMGGJEEDO.CBKAMNBKFLA.Length != 0)
			{
				CBKAMNBKFLA = FAGMGGJEEDO.CBKAMNBKFLA;
			}
			if (FAGMGGJEEDO.FMPCCNKGMIK.Length != 0)
			{
				FMPCCNKGMIK = FAGMGGJEEDO.FMPCCNKGMIK;
			}
		}
	}

	public void Init()
	{
		CBAHMFMLGPD(CCCILKMGBBF, JDOBEOKLFNI);
		CBAHMFMLGPD(FMPCCNKGMIK, OCGIJBHKOCA);
	}
}
