using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IPEIBEDHNIB : FNJFJGIKAEC, IMessage<IPEIBEDHNIB>, IMessage, IEquatable<IPEIBEDHNIB>, IDeepCloneable<IPEIBEDHNIB>
{
	private static readonly MessageParser<IPEIBEDHNIB> MMNJJHHIGGP = new MessageParser<IPEIBEDHNIB>(() => new IPEIBEDHNIB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DCNILFMJKJN = 2;

	private string LBMHDAOMMEB = "";

	public const int FBIOEEDHCCA = 3;

	private uint ANJANGGFHBD;

	public const int IFDGBIKAIDP = 4;

	private uint ECGNGHNHPJI;

	public const int PBANLOLIHBA = 5;

	private uint DDPIBCGKNPO;

	public const int LKMFBFFEDAK = 6;

	private uint JIBLHLBHOCC;

	[DebuggerNonUserCode]
	public static MessageParser<IPEIBEDHNIB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UnlockSkillReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JPAKIMLEGHO
	{
		get
		{
			return ANJANGGFHBD;
		}
		set
		{
			ANJANGGFHBD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIIDPALFCAF
	{
		get
		{
			return DDPIBCGKNPO;
		}
		set
		{
			DDPIBCGKNPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string JNKJGPLPKNN => CBKAMNBKFLA;

	public uint IMHEEMOMFHG => JPAKIMLEGHO;

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	public uint HKPKIHEIFDO => LIIDPALFCAF;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	[DebuggerNonUserCode]
	public bool Equals(IPEIBEDHNIB FAGMGGJEEDO)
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
		if (CBKAMNBKFLA != FAGMGGJEEDO.CBKAMNBKFLA)
		{
			return false;
		}
		if (JPAKIMLEGHO != FAGMGGJEEDO.JPAKIMLEGHO)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (LIIDPALFCAF != FAGMGGJEEDO.LIIDPALFCAF)
		{
			return false;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPEIBEDHNIB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBKAMNBKFLA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(CBKAMNBKFLA);
		}
		if (JPAKIMLEGHO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(JPAKIMLEGHO);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (LIIDPALFCAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LIIDPALFCAF);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPEIBEDHNIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CBKAMNBKFLA.Length != 0)
			{
				CBKAMNBKFLA = FAGMGGJEEDO.CBKAMNBKFLA;
			}
			if (FAGMGGJEEDO.JPAKIMLEGHO != 0)
			{
				JPAKIMLEGHO = FAGMGGJEEDO.JPAKIMLEGHO;
			}
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.LIIDPALFCAF != 0)
			{
				LIIDPALFCAF = FAGMGGJEEDO.LIIDPALFCAF;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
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
		if (CBKAMNBKFLA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CBKAMNBKFLA);
		}
		if (JPAKIMLEGHO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JPAKIMLEGHO);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (LIIDPALFCAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIIDPALFCAF);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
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
			case 18u:
				CBKAMNBKFLA = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				JPAKIMLEGHO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LIIDPALFCAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (CBKAMNBKFLA.Length != 0)
		{
			num ^= CBKAMNBKFLA.GetHashCode();
		}
		if (JPAKIMLEGHO != 0)
		{
			num ^= JPAKIMLEGHO.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (LIIDPALFCAF != 0)
		{
			num ^= LIIDPALFCAF.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IPEIBEDHNIB()
	{
	}

	[DebuggerNonUserCode]
	public IPEIBEDHNIB Clone()
	{
		return new IPEIBEDHNIB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IPEIBEDHNIB(IPEIBEDHNIB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LBMHDAOMMEB = FAGMGGJEEDO.LBMHDAOMMEB;
		ANJANGGFHBD = FAGMGGJEEDO.ANJANGGFHBD;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		DDPIBCGKNPO = FAGMGGJEEDO.DDPIBCGKNPO;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
	}
}
