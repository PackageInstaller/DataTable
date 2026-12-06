using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JKONGOLJKAG : FNJFJGIKAEC, IMessage<JKONGOLJKAG>, IMessage, IEquatable<JKONGOLJKAG>, IDeepCloneable<JKONGOLJKAG>
{
	private static readonly MessageParser<JKONGOLJKAG> MMNJJHHIGGP = new MessageParser<JKONGOLJKAG>(() => new JKONGOLJKAG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private string GCMIOPOCHGH = "";

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int JOGMAPECBPI = 4;

	private string ADILGLJIKOL = "";

	public const int JKMLMIGICCK = 5;

	private string EDHHOHIPDEH = "";

	[DebuggerNonUserCode]
	public static MessageParser<JKONGOLJKAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GmMacroReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = ProtoPreconditions.CheckNotNull(value, "value");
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
	public string MCIGDBDIPKC
	{
		get
		{
			return ADILGLJIKOL;
		}
		set
		{
			ADILGLJIKOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IJHGJHBKACH
	{
		get
		{
			return EDHHOHIPDEH;
		}
		set
		{
			EDHHOHIPDEH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PAPJDGEPNMB => NLCEOGLCJCH;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string CHLOOJCBMLD => MCIGDBDIPKC;

	public string CAOFBOCOPKF => IJHGJHBKACH;

	[DebuggerNonUserCode]
	public bool Equals(JKONGOLJKAG FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (MCIGDBDIPKC != FAGMGGJEEDO.MCIGDBDIPKC)
		{
			return false;
		}
		if (IJHGJHBKACH != FAGMGGJEEDO.IJHGJHBKACH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKONGOLJKAG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NLCEOGLCJCH);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (MCIGDBDIPKC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MCIGDBDIPKC);
		}
		if (IJHGJHBKACH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(IJHGJHBKACH);
		}
	}

	[DebuggerNonUserCode]
	public JKONGOLJKAG(JKONGOLJKAG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		ADILGLJIKOL = FAGMGGJEEDO.ADILGLJIKOL;
		EDHHOHIPDEH = FAGMGGJEEDO.EDHHOHIPDEH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKONGOLJKAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH.Length != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.MCIGDBDIPKC.Length != 0)
			{
				MCIGDBDIPKC = FAGMGGJEEDO.MCIGDBDIPKC;
			}
			if (FAGMGGJEEDO.IJHGJHBKACH.Length != 0)
			{
				IJHGJHBKACH = FAGMGGJEEDO.IJHGJHBKACH;
			}
		}
	}

	[DebuggerNonUserCode]
	public JKONGOLJKAG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (MCIGDBDIPKC.Length != 0)
		{
			num ^= MCIGDBDIPKC.GetHashCode();
		}
		if (IJHGJHBKACH.Length != 0)
		{
			num ^= IJHGJHBKACH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLCEOGLCJCH);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (MCIGDBDIPKC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MCIGDBDIPKC);
		}
		if (IJHGJHBKACH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IJHGJHBKACH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JKONGOLJKAG Clone()
	{
		return new JKONGOLJKAG(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MCIGDBDIPKC = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				IJHGJHBKACH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
