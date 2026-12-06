using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PDGNAHOECIL : FNJFJGIKAEC, IMessage<PDGNAHOECIL>, IMessage, IEquatable<PDGNAHOECIL>, IDeepCloneable<PDGNAHOECIL>
{
	private static readonly MessageParser<PDGNAHOECIL> MMNJJHHIGGP = new MessageParser<PDGNAHOECIL>(() => new PDGNAHOECIL());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int ENKEAJJFBOI = 2;

	private string LMEHGECIPPP = "";

	public const int DLIDOPPJGDH = 3;

	private string HCBJODBMHIK = "";

	public const int OJNDPJGIAGH = 4;

	private string BIBNCFILIKI = "";

	[DebuggerNonUserCode]
	public static MessageParser<PDGNAHOECIL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessCalculateReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MFOJLLIMNIN
	{
		get
		{
			return BIBNCFILIKI;
		}
		set
		{
			BIBNCFILIKI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public string AJKMGHMPGPO => MFOJLLIMNIN;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MFOJLLIMNIN);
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
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			num ^= MFOJLLIMNIN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PDGNAHOECIL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
			{
				LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
			}
			if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			if (FAGMGGJEEDO.MFOJLLIMNIN.Length != 0)
			{
				MFOJLLIMNIN = FAGMGGJEEDO.MFOJLLIMNIN;
			}
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MFOJLLIMNIN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PDGNAHOECIL()
	{
	}

	[DebuggerNonUserCode]
	public PDGNAHOECIL(PDGNAHOECIL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		BIBNCFILIKI = FAGMGGJEEDO.BIBNCFILIKI;
	}

	[DebuggerNonUserCode]
	public PDGNAHOECIL Clone()
	{
		return new PDGNAHOECIL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PDGNAHOECIL FAGMGGJEEDO)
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
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (MFOJLLIMNIN != FAGMGGJEEDO.MFOJLLIMNIN)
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
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (MFOJLLIMNIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MFOJLLIMNIN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PDGNAHOECIL);
	}
}
