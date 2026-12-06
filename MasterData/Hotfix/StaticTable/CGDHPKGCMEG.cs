using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CGDHPKGCMEG : FNJFJGIKAEC, IMessage<CGDHPKGCMEG>, IMessage, IEquatable<CGDHPKGCMEG>, IDeepCloneable<CGDHPKGCMEG>
{
	private static readonly MessageParser<CGDHPKGCMEG> MMNJJHHIGGP = new MessageParser<CGDHPKGCMEG>(() => new CGDHPKGCMEG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int LAJALFJENKH = 3;

	private uint PIHDDFKBLJN;

	public const int LGJGEALGIBK = 4;

	private int JCGGNJMJEHE;

	public const int PCKADDHIOPD = 5;

	private int AEBKPGKDMMC;

	public const int GPJAEIMEFGG = 6;

	private uint NBNGNDFIMDL;

	public const int HGDPAEDOMCG = 7;

	private uint NPLJLMHKGDE;

	public const int MMHGOPOEOGM = 8;

	private string LJFIHOGODOF = "";

	public const int ENOHJGFBMOJ = 9;

	private JPKBLHJDOAI FIJGNKEPAHO;

	[DebuggerNonUserCode]
	public static MessageParser<CGDHPKGCMEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventRankReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public int OOPCDMFNNIE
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
	public int HKLEHDCGJPI
	{
		get
		{
			return AEBKPGKDMMC;
		}
		set
		{
			AEBKPGKDMMC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIJNBFHEKJB
	{
		get
		{
			return NBNGNDFIMDL;
		}
		set
		{
			NBNGNDFIMDL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public string AKHADBCJLLF
	{
		get
		{
			return LJFIHOGODOF;
		}
		set
		{
			LJFIHOGODOF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LIKDJPIGFAF
	{
		get
		{
			return FIJGNKEPAHO;
		}
		set
		{
			FIJGNKEPAHO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public int CFPDINLKEEA => OOPCDMFNNIE;

	public int MJIAHKDKDDI => HKLEHDCGJPI;

	public uint DAGBJJMCGKH => LIJNBFHEKJB;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public string NGDMHLHCCHF => AKHADBCJLLF;

	public JPKBLHJDOAI HPHDIBDIACK => LIKDJPIGFAF;

	[DebuggerNonUserCode]
	public CGDHPKGCMEG(CGDHPKGCMEG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		AEBKPGKDMMC = FAGMGGJEEDO.AEBKPGKDMMC;
		NBNGNDFIMDL = FAGMGGJEEDO.NBNGNDFIMDL;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		LJFIHOGODOF = FAGMGGJEEDO.LJFIHOGODOF;
		LIKDJPIGFAF = ((FAGMGGJEEDO.FIJGNKEPAHO != null) ? FAGMGGJEEDO.LIKDJPIGFAF.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGDHPKGCMEG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(OOPCDMFNNIE);
		}
		if (HKLEHDCGJPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(HKLEHDCGJPI);
		}
		if (LIJNBFHEKJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LIJNBFHEKJB);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (AKHADBCJLLF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(AKHADBCJLLF);
		}
		if (FIJGNKEPAHO != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(LIKDJPIGFAF);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (HKLEHDCGJPI != 0)
		{
			num ^= HKLEHDCGJPI.GetHashCode();
		}
		if (LIJNBFHEKJB != 0)
		{
			num ^= LIJNBFHEKJB.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (AKHADBCJLLF.Length != 0)
		{
			num ^= AKHADBCJLLF.GetHashCode();
		}
		if (FIJGNKEPAHO != null)
		{
			num ^= LIKDJPIGFAF.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CGDHPKGCMEG Clone()
	{
		return new CGDHPKGCMEG(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CGDHPKGCMEG()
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				HKLEHDCGJPI = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				LIJNBFHEKJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				AKHADBCJLLF = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				if (FIJGNKEPAHO == null)
				{
					FIJGNKEPAHO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FIJGNKEPAHO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CGDHPKGCMEG FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (HKLEHDCGJPI != FAGMGGJEEDO.HKLEHDCGJPI)
		{
			return false;
		}
		if (LIJNBFHEKJB != FAGMGGJEEDO.LIJNBFHEKJB)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (AKHADBCJLLF != FAGMGGJEEDO.AKHADBCJLLF)
		{
			return false;
		}
		if (!object.Equals(LIKDJPIGFAF, FAGMGGJEEDO.LIKDJPIGFAF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGDHPKGCMEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		if (FAGMGGJEEDO.HKLEHDCGJPI != 0)
		{
			HKLEHDCGJPI = FAGMGGJEEDO.HKLEHDCGJPI;
		}
		if (FAGMGGJEEDO.LIJNBFHEKJB != 0)
		{
			LIJNBFHEKJB = FAGMGGJEEDO.LIJNBFHEKJB;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.AKHADBCJLLF.Length != 0)
		{
			AKHADBCJLLF = FAGMGGJEEDO.AKHADBCJLLF;
		}
		if (FAGMGGJEEDO.FIJGNKEPAHO != null)
		{
			if (FIJGNKEPAHO == null)
			{
				FIJGNKEPAHO = new JPKBLHJDOAI();
			}
			LIKDJPIGFAF.MergeFrom(FAGMGGJEEDO.LIKDJPIGFAF);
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OOPCDMFNNIE);
		}
		if (HKLEHDCGJPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HKLEHDCGJPI);
		}
		if (LIJNBFHEKJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIJNBFHEKJB);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (AKHADBCJLLF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AKHADBCJLLF);
		}
		if (FIJGNKEPAHO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LIKDJPIGFAF);
		}
		return num;
	}
}
