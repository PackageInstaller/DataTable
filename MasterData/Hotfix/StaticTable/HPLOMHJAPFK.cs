using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HPLOMHJAPFK : FNJFJGIKAEC, IMessage<HPLOMHJAPFK>, IMessage, IEquatable<HPLOMHJAPFK>, IDeepCloneable<HPLOMHJAPFK>
{
	private static readonly MessageParser<HPLOMHJAPFK> MMNJJHHIGGP = new MessageParser<HPLOMHJAPFK>(() => new HPLOMHJAPFK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int NIJFHADPINM = 3;

	private string HDLACLDIIAA = "";

	public const int AGFKIFBJOCC = 4;

	private uint FCOMIPIMIEJ;

	public const int BAJFOLJNOLP = 5;

	private uint OEOPNNGFNKD;

	public const int MHHFMIDKFEO = 6;

	private uint LMOAPDIOMCF;

	[DebuggerNonUserCode]
	public static MessageParser<HPLOMHJAPFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LevelPressReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string FIIHJNIAPEL
	{
		get
		{
			return HDLACLDIIAA;
		}
		set
		{
			HDLACLDIIAA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JEIIEMIMDII
	{
		get
		{
			return FCOMIPIMIEJ;
		}
		set
		{
			FCOMIPIMIEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IPCMNDPHIIM
	{
		get
		{
			return OEOPNNGFNKD;
		}
		set
		{
			OEOPNNGFNKD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HANNHCHBJGF
	{
		get
		{
			return LMOAPDIOMCF;
		}
		set
		{
			LMOAPDIOMCF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string EGPGCKBIHLM => FIIHJNIAPEL;

	public uint ENOLEGKMPOD => JEIIEMIMDII;

	public uint EOKIBOLCNMN => IPCMNDPHIIM;

	public uint GDDGHPHAMBJ => HANNHCHBJGF;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HPLOMHJAPFK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HPLOMHJAPFK FAGMGGJEEDO)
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
		if (FIIHJNIAPEL != FAGMGGJEEDO.FIIHJNIAPEL)
		{
			return false;
		}
		if (JEIIEMIMDII != FAGMGGJEEDO.JEIIEMIMDII)
		{
			return false;
		}
		if (IPCMNDPHIIM != FAGMGGJEEDO.IPCMNDPHIIM)
		{
			return false;
		}
		if (HANNHCHBJGF != FAGMGGJEEDO.HANNHCHBJGF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HPLOMHJAPFK FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.FIIHJNIAPEL.Length != 0)
			{
				FIIHJNIAPEL = FAGMGGJEEDO.FIIHJNIAPEL;
			}
			if (FAGMGGJEEDO.JEIIEMIMDII != 0)
			{
				JEIIEMIMDII = FAGMGGJEEDO.JEIIEMIMDII;
			}
			if (FAGMGGJEEDO.IPCMNDPHIIM != 0)
			{
				IPCMNDPHIIM = FAGMGGJEEDO.IPCMNDPHIIM;
			}
			if (FAGMGGJEEDO.HANNHCHBJGF != 0)
			{
				HANNHCHBJGF = FAGMGGJEEDO.HANNHCHBJGF;
			}
		}
	}

	[DebuggerNonUserCode]
	public HPLOMHJAPFK Clone()
	{
		return new HPLOMHJAPFK(this);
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
		if (FIIHJNIAPEL.Length != 0)
		{
			num ^= FIIHJNIAPEL.GetHashCode();
		}
		if (JEIIEMIMDII != 0)
		{
			num ^= JEIIEMIMDII.GetHashCode();
		}
		if (IPCMNDPHIIM != 0)
		{
			num ^= IPCMNDPHIIM.GetHashCode();
		}
		if (HANNHCHBJGF != 0)
		{
			num ^= HANNHCHBJGF.GetHashCode();
		}
		return num;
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
				FIIHJNIAPEL = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				JEIIEMIMDII = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IPCMNDPHIIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HANNHCHBJGF = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HPLOMHJAPFK(HPLOMHJAPFK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HDLACLDIIAA = FAGMGGJEEDO.HDLACLDIIAA;
		FCOMIPIMIEJ = FAGMGGJEEDO.FCOMIPIMIEJ;
		OEOPNNGFNKD = FAGMGGJEEDO.OEOPNNGFNKD;
		LMOAPDIOMCF = FAGMGGJEEDO.LMOAPDIOMCF;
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
		if (FIIHJNIAPEL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FIIHJNIAPEL);
		}
		if (JEIIEMIMDII != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JEIIEMIMDII);
		}
		if (IPCMNDPHIIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPCMNDPHIIM);
		}
		if (HANNHCHBJGF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HANNHCHBJGF);
		}
		return num;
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
		if (FIIHJNIAPEL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(FIIHJNIAPEL);
		}
		if (JEIIEMIMDII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JEIIEMIMDII);
		}
		if (IPCMNDPHIIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IPCMNDPHIIM);
		}
		if (HANNHCHBJGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HANNHCHBJGF);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HPLOMHJAPFK);
	}
}
