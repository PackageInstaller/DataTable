using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IPMNEIJKAON : FNJFJGIKAEC, IMessage<IPMNEIJKAON>, IMessage, IEquatable<IPMNEIJKAON>, IDeepCloneable<IPMNEIJKAON>
{
	private static readonly MessageParser<IPMNEIJKAON> MMNJJHHIGGP = new MessageParser<IPMNEIJKAON>(() => new IPMNEIJKAON());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int EKKDKBDEMCM = 3;

	private string GFILHINHPKD = "";

	public const int PGMKJJLIDKN = 4;

	private string NCMKPEIOGBH = "";

	public const int IGGPEIOCPJB = 5;

	private string FPICONDFAPN = "";

	[DebuggerNonUserCode]
	public static MessageParser<IPMNEIJKAON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoungeStoreBillboardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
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
	public string KAAJGHLDADN
	{
		get
		{
			return GFILHINHPKD;
		}
		set
		{
			GFILHINHPKD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ONICPOLHFEP
	{
		get
		{
			return NCMKPEIOGBH;
		}
		set
		{
			NCMKPEIOGBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GHLPPBHLIGE
	{
		get
		{
			return FPICONDFAPN;
		}
		set
		{
			FPICONDFAPN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string MNHAHNPNCGH => KAAJGHLDADN;

	public string DPNEGCDHJHI => ONICPOLHFEP;

	public string OICAANHBKII => GHLPPBHLIGE;

	[DebuggerNonUserCode]
	public bool Equals(IPMNEIJKAON FAGMGGJEEDO)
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
		if (KAAJGHLDADN != FAGMGGJEEDO.KAAJGHLDADN)
		{
			return false;
		}
		if (ONICPOLHFEP != FAGMGGJEEDO.ONICPOLHFEP)
		{
			return false;
		}
		if (GHLPPBHLIGE != FAGMGGJEEDO.GHLPPBHLIGE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPMNEIJKAON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.KAAJGHLDADN.Length != 0)
			{
				KAAJGHLDADN = FAGMGGJEEDO.KAAJGHLDADN;
			}
			if (FAGMGGJEEDO.ONICPOLHFEP.Length != 0)
			{
				ONICPOLHFEP = FAGMGGJEEDO.ONICPOLHFEP;
			}
			if (FAGMGGJEEDO.GHLPPBHLIGE.Length != 0)
			{
				GHLPPBHLIGE = FAGMGGJEEDO.GHLPPBHLIGE;
			}
		}
	}

	[DebuggerNonUserCode]
	public IPMNEIJKAON(IPMNEIJKAON FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		GFILHINHPKD = FAGMGGJEEDO.GFILHINHPKD;
		NCMKPEIOGBH = FAGMGGJEEDO.NCMKPEIOGBH;
		FPICONDFAPN = FAGMGGJEEDO.FPICONDFAPN;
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				KAAJGHLDADN = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				ONICPOLHFEP = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				GHLPPBHLIGE = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPMNEIJKAON);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (KAAJGHLDADN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KAAJGHLDADN);
		}
		if (ONICPOLHFEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ONICPOLHFEP);
		}
		if (GHLPPBHLIGE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(GHLPPBHLIGE);
		}
	}

	[DebuggerNonUserCode]
	public IPMNEIJKAON Clone()
	{
		return new IPMNEIJKAON(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (KAAJGHLDADN.Length != 0)
		{
			num ^= KAAJGHLDADN.GetHashCode();
		}
		if (ONICPOLHFEP.Length != 0)
		{
			num ^= ONICPOLHFEP.GetHashCode();
		}
		if (GHLPPBHLIGE.Length != 0)
		{
			num ^= GHLPPBHLIGE.GetHashCode();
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (KAAJGHLDADN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KAAJGHLDADN);
		}
		if (ONICPOLHFEP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ONICPOLHFEP);
		}
		if (GHLPPBHLIGE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHLPPBHLIGE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IPMNEIJKAON()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
