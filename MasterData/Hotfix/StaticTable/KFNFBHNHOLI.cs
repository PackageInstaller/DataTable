using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KFNFBHNHOLI : FNJFJGIKAEC, IMessage<KFNFBHNHOLI>, IMessage, IEquatable<KFNFBHNHOLI>, IDeepCloneable<KFNFBHNHOLI>
{
	private static readonly MessageParser<KFNFBHNHOLI> MMNJJHHIGGP = new MessageParser<KFNFBHNHOLI>(() => new KFNFBHNHOLI());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int KONHJCPMPHF = 2;

	private uint LCLLGBJGPEP;

	public const int NMOEAGGDAOF = 3;

	private uint AJNLDAFDDBH;

	public const int IOCNELLALNC = 4;

	private uint DDIBLOLOENA;

	[DebuggerNonUserCode]
	public static MessageParser<KFNFBHNHOLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Dz2SlgIobjConvertReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FMDMDFBKMPH
	{
		get
		{
			return LCLLGBJGPEP;
		}
		set
		{
			LCLLGBJGPEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DBMLMOFPDEF
	{
		get
		{
			return AJNLDAFDDBH;
		}
		set
		{
			AJNLDAFDDBH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OLEEGPFBMAH
	{
		get
		{
			return DDIBLOLOENA;
		}
		set
		{
			DDIBLOLOENA = value;
		}
	}

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public uint MPELJDLMBDI => FMDMDFBKMPH;

	public uint BJGMOMMALMA => DBMLMOFPDEF;

	public uint NDLFGEPCABC => OLEEGPFBMAH;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (FMDMDFBKMPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FMDMDFBKMPH);
		}
		if (DBMLMOFPDEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DBMLMOFPDEF);
		}
		if (OLEEGPFBMAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OLEEGPFBMAH);
		}
	}

	[DebuggerNonUserCode]
	public KFNFBHNHOLI Clone()
	{
		return new KFNFBHNHOLI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (FMDMDFBKMPH != 0)
		{
			num ^= FMDMDFBKMPH.GetHashCode();
		}
		if (DBMLMOFPDEF != 0)
		{
			num ^= DBMLMOFPDEF.GetHashCode();
		}
		if (OLEEGPFBMAH != 0)
		{
			num ^= OLEEGPFBMAH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KFNFBHNHOLI(KFNFBHNHOLI FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		LCLLGBJGPEP = FAGMGGJEEDO.LCLLGBJGPEP;
		AJNLDAFDDBH = FAGMGGJEEDO.AJNLDAFDDBH;
		DDIBLOLOENA = FAGMGGJEEDO.DDIBLOLOENA;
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FMDMDFBKMPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DBMLMOFPDEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OLEEGPFBMAH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KFNFBHNHOLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (FMDMDFBKMPH != FAGMGGJEEDO.FMDMDFBKMPH)
		{
			return false;
		}
		if (DBMLMOFPDEF != FAGMGGJEEDO.DBMLMOFPDEF)
		{
			return false;
		}
		if (OLEEGPFBMAH != FAGMGGJEEDO.OLEEGPFBMAH)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KFNFBHNHOLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.FMDMDFBKMPH != 0)
			{
				FMDMDFBKMPH = FAGMGGJEEDO.FMDMDFBKMPH;
			}
			if (FAGMGGJEEDO.DBMLMOFPDEF != 0)
			{
				DBMLMOFPDEF = FAGMGGJEEDO.DBMLMOFPDEF;
			}
			if (FAGMGGJEEDO.OLEEGPFBMAH != 0)
			{
				OLEEGPFBMAH = FAGMGGJEEDO.OLEEGPFBMAH;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (FMDMDFBKMPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMDMDFBKMPH);
		}
		if (DBMLMOFPDEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DBMLMOFPDEF);
		}
		if (OLEEGPFBMAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OLEEGPFBMAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KFNFBHNHOLI()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFNFBHNHOLI);
	}
}
