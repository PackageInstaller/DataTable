using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KIGAJFGFHCJ : FNJFJGIKAEC, IMessage<KIGAJFGFHCJ>, IMessage, IEquatable<KIGAJFGFHCJ>, IDeepCloneable<KIGAJFGFHCJ>
{
	private static readonly MessageParser<KIGAJFGFHCJ> MMNJJHHIGGP = new MessageParser<KIGAJFGFHCJ>(() => new KIGAJFGFHCJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GKENLLFCAKE = 2;

	private uint FPLMBOGHIBO;

	public const int DKMFJFMMKGD = 3;

	private JPKBLHJDOAI FBHBGNNACAH;

	public const int PHEKCHBNKJJ = 4;

	private JPKBLHJDOAI BDGGNBNNKLI;

	[DebuggerNonUserCode]
	public static MessageParser<KIGAJFGFHCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeMapNameReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LAGMHNMEDPF
	{
		get
		{
			return FPLMBOGHIBO;
		}
		set
		{
			FPLMBOGHIBO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CNKGAEKJDPM
	{
		get
		{
			return FBHBGNNACAH;
		}
		set
		{
			FBHBGNNACAH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GLOIELAHGPN
	{
		get
		{
			return BDGGNBNNKLI;
		}
		set
		{
			BDGGNBNNKLI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ICNDEIKBNGG => LAGMHNMEDPF;

	public JPKBLHJDOAI BDABKPENNAG => CNKGAEKJDPM;

	public JPKBLHJDOAI EKOGNHCMOMA => GLOIELAHGPN;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIGAJFGFHCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.LAGMHNMEDPF != 0)
		{
			LAGMHNMEDPF = FAGMGGJEEDO.LAGMHNMEDPF;
		}
		if (FAGMGGJEEDO.FBHBGNNACAH != null)
		{
			if (FBHBGNNACAH == null)
			{
				FBHBGNNACAH = new JPKBLHJDOAI();
			}
			CNKGAEKJDPM.MergeFrom(FAGMGGJEEDO.CNKGAEKJDPM);
		}
		if (FAGMGGJEEDO.BDGGNBNNKLI != null)
		{
			if (BDGGNBNNKLI == null)
			{
				BDGGNBNNKLI = new JPKBLHJDOAI();
			}
			GLOIELAHGPN.MergeFrom(FAGMGGJEEDO.GLOIELAHGPN);
		}
	}

	[DebuggerNonUserCode]
	public KIGAJFGFHCJ Clone()
	{
		return new KIGAJFGFHCJ(this);
	}

	[DebuggerNonUserCode]
	public KIGAJFGFHCJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KIGAJFGFHCJ FAGMGGJEEDO)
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
		if (LAGMHNMEDPF != FAGMGGJEEDO.LAGMHNMEDPF)
		{
			return false;
		}
		if (!object.Equals(CNKGAEKJDPM, FAGMGGJEEDO.CNKGAEKJDPM))
		{
			return false;
		}
		if (!object.Equals(GLOIELAHGPN, FAGMGGJEEDO.GLOIELAHGPN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KIGAJFGFHCJ(KIGAJFGFHCJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FPLMBOGHIBO = FAGMGGJEEDO.FPLMBOGHIBO;
		CNKGAEKJDPM = ((FAGMGGJEEDO.FBHBGNNACAH != null) ? FAGMGGJEEDO.CNKGAEKJDPM.Clone() : null);
		GLOIELAHGPN = ((FAGMGGJEEDO.BDGGNBNNKLI != null) ? FAGMGGJEEDO.GLOIELAHGPN.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LAGMHNMEDPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAGMHNMEDPF);
		}
		if (FBHBGNNACAH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CNKGAEKJDPM);
		}
		if (BDGGNBNNKLI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GLOIELAHGPN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LAGMHNMEDPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LAGMHNMEDPF);
		}
		if (FBHBGNNACAH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(CNKGAEKJDPM);
		}
		if (BDGGNBNNKLI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GLOIELAHGPN);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIGAJFGFHCJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LAGMHNMEDPF != 0)
		{
			num ^= LAGMHNMEDPF.GetHashCode();
		}
		if (FBHBGNNACAH != null)
		{
			num ^= CNKGAEKJDPM.GetHashCode();
		}
		if (BDGGNBNNKLI != null)
		{
			num ^= GLOIELAHGPN.GetHashCode();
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
				LAGMHNMEDPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (FBHBGNNACAH == null)
				{
					FBHBGNNACAH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FBHBGNNACAH);
				break;
			case 34u:
				if (BDGGNBNNKLI == null)
				{
					BDGGNBNNKLI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BDGGNBNNKLI);
				break;
			}
		}
	}
}
