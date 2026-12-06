using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FADCCCMEAGF : FNJFJGIKAEC, IMessage<FADCCCMEAGF>, IMessage, IEquatable<FADCCCMEAGF>, IDeepCloneable<FADCCCMEAGF>
{
	private static readonly MessageParser<FADCCCMEAGF> MMNJJHHIGGP = new MessageParser<FADCCCMEAGF>(() => new FADCCCMEAGF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DCNILFMJKJN = 3;

	private JPKBLHJDOAI LBMHDAOMMEB;

	public const int DFANBHCBACN = 4;

	private string AJNDMHMKELE = "";

	public const int BDNJJFGEBEI = 5;

	private bool CIOPIJIBJKO;

	public const int CJDGLJPKHCO = 6;

	private string IHOELHJMGMG = "";

	[DebuggerNonUserCode]
	public static MessageParser<FADCCCMEAGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HandmadeWallReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI CBKAMNBKFLA
	{
		get
		{
			return LBMHDAOMMEB;
		}
		set
		{
			LBMHDAOMMEB = value;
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
	public bool ENKJJKDMDHD
	{
		get
		{
			return CIOPIJIBJKO;
		}
		set
		{
			CIOPIJIBJKO = value;
		}
	}

	[DebuggerNonUserCode]
	public string BDFLHEIEAPP
	{
		get
		{
			return IHOELHJMGMG;
		}
		set
		{
			IHOELHJMGMG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI JNKJGPLPKNN => CBKAMNBKFLA;

	public string DMLMEKCKICG => GCHBLPNDOLC;

	public bool BMICABLKPGK => ENKJJKDMDHD;

	public string KFEDMEIDALM => BDFLHEIEAPP;

	[DebuggerNonUserCode]
	public FADCCCMEAGF Clone()
	{
		return new FADCCCMEAGF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FADCCCMEAGF FAGMGGJEEDO)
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
		if (!object.Equals(CBKAMNBKFLA, FAGMGGJEEDO.CBKAMNBKFLA))
		{
			return false;
		}
		if (GCHBLPNDOLC != FAGMGGJEEDO.GCHBLPNDOLC)
		{
			return false;
		}
		if (ENKJJKDMDHD != FAGMGGJEEDO.ENKJJKDMDHD)
		{
			return false;
		}
		if (BDFLHEIEAPP != FAGMGGJEEDO.BDFLHEIEAPP)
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
		if (LBMHDAOMMEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CBKAMNBKFLA);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GCHBLPNDOLC);
		}
		if (ENKJJKDMDHD)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(ENKJJKDMDHD);
		}
		if (BDFLHEIEAPP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BDFLHEIEAPP);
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (LBMHDAOMMEB != null)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num ^= GCHBLPNDOLC.GetHashCode();
		}
		if (ENKJJKDMDHD)
		{
			num ^= ENKJJKDMDHD.GetHashCode();
		}
		if (BDFLHEIEAPP.Length != 0)
		{
			num ^= BDFLHEIEAPP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FADCCCMEAGF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FADCCCMEAGF);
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
				if (LBMHDAOMMEB == null)
				{
					LBMHDAOMMEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LBMHDAOMMEB);
				break;
			case 34u:
				GCHBLPNDOLC = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				ENKJJKDMDHD = NJLELAOLJLP.ReadBool();
				break;
			case 50u:
				BDFLHEIEAPP = NJLELAOLJLP.ReadString();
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
	public FADCCCMEAGF(FADCCCMEAGF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		CBKAMNBKFLA = ((FAGMGGJEEDO.LBMHDAOMMEB != null) ? FAGMGGJEEDO.CBKAMNBKFLA.Clone() : null);
		AJNDMHMKELE = FAGMGGJEEDO.AJNDMHMKELE;
		CIOPIJIBJKO = FAGMGGJEEDO.CIOPIJIBJKO;
		IHOELHJMGMG = FAGMGGJEEDO.IHOELHJMGMG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FADCCCMEAGF FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.LBMHDAOMMEB != null)
		{
			if (LBMHDAOMMEB == null)
			{
				LBMHDAOMMEB = new JPKBLHJDOAI();
			}
			CBKAMNBKFLA.MergeFrom(FAGMGGJEEDO.CBKAMNBKFLA);
		}
		if (FAGMGGJEEDO.GCHBLPNDOLC.Length != 0)
		{
			GCHBLPNDOLC = FAGMGGJEEDO.GCHBLPNDOLC;
		}
		if (FAGMGGJEEDO.ENKJJKDMDHD)
		{
			ENKJJKDMDHD = FAGMGGJEEDO.ENKJJKDMDHD;
		}
		if (FAGMGGJEEDO.BDFLHEIEAPP.Length != 0)
		{
			BDFLHEIEAPP = FAGMGGJEEDO.BDFLHEIEAPP;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (LBMHDAOMMEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBKAMNBKFLA);
		}
		if (GCHBLPNDOLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GCHBLPNDOLC);
		}
		if (ENKJJKDMDHD)
		{
			num += 2;
		}
		if (BDFLHEIEAPP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BDFLHEIEAPP);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
