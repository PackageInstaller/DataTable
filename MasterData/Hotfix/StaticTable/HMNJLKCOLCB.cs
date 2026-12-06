using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HMNJLKCOLCB : FNJFJGIKAEC, IMessage<HMNJLKCOLCB>, IMessage, IEquatable<HMNJLKCOLCB>, IDeepCloneable<HMNJLKCOLCB>
{
	private static readonly MessageParser<HMNJLKCOLCB> MMNJJHHIGGP = new MessageParser<HMNJLKCOLCB>(() => new HMNJLKCOLCB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private JKAHBMPACIL GCMIOPOCHGH;

	public const int JKIDFOLKBGK = 3;

	private string JAFNBDLMEOB = "";

	public const int GGOECJMOCLC = 4;

	private string BIEBIKNGKIC = "";

	public const int CHBGNCLIIPG = 5;

	private bool FAGICACLFGG;

	[DebuggerNonUserCode]
	public static MessageParser<HMNJLKCOLCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActionObjectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JKAHBMPACIL NLCEOGLCJCH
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
	public string JKODFIMPDLM
	{
		get
		{
			return JAFNBDLMEOB;
		}
		set
		{
			JAFNBDLMEOB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool PHNNPEPJKEF
	{
		get
		{
			return FAGICACLFGG;
		}
		set
		{
			FAGICACLFGG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JKAHBMPACIL PAPJDGEPNMB => NLCEOGLCJCH;

	public string OLCNLADJFEK => JKODFIMPDLM;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public bool MPCKMCNKPOI => PHNNPEPJKEF;

	[DebuggerNonUserCode]
	public HMNJLKCOLCB Clone()
	{
		return new HMNJLKCOLCB(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != JKAHBMPACIL.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (JKODFIMPDLM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(JKODFIMPDLM);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (PHNNPEPJKEF)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(PHNNPEPJKEF);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HMNJLKCOLCB FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (JKODFIMPDLM != FAGMGGJEEDO.JKODFIMPDLM)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (PHNNPEPJKEF != FAGMGGJEEDO.PHNNPEPJKEF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMNJLKCOLCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != JKAHBMPACIL.None)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.JKODFIMPDLM.Length != 0)
			{
				JKODFIMPDLM = FAGMGGJEEDO.JKODFIMPDLM;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.PHNNPEPJKEF)
			{
				PHNNPEPJKEF = FAGMGGJEEDO.PHNNPEPJKEF;
			}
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
		if (NLCEOGLCJCH != JKAHBMPACIL.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (JKODFIMPDLM.Length != 0)
		{
			num ^= JKODFIMPDLM.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (PHNNPEPJKEF)
		{
			num ^= PHNNPEPJKEF.GetHashCode();
		}
		return num;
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
			case 16u:
				GCMIOPOCHGH = (JKAHBMPACIL)NJLELAOLJLP.ReadEnum();
				break;
			case 26u:
				JKODFIMPDLM = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				PHNNPEPJKEF = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HMNJLKCOLCB()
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
		if (NLCEOGLCJCH != JKAHBMPACIL.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (JKODFIMPDLM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JKODFIMPDLM);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (PHNNPEPJKEF)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMNJLKCOLCB);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HMNJLKCOLCB(HMNJLKCOLCB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		JAFNBDLMEOB = FAGMGGJEEDO.JAFNBDLMEOB;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		FAGICACLFGG = FAGMGGJEEDO.FAGICACLFGG;
	}
}
