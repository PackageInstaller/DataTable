using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ODNPKGAOBJL : FNJFJGIKAEC, IMessage<ODNPKGAOBJL>, IMessage, IEquatable<ODNPKGAOBJL>, IDeepCloneable<ODNPKGAOBJL>
{
	private static readonly MessageParser<ODNPKGAOBJL> MMNJJHHIGGP = new MessageParser<ODNPKGAOBJL>(() => new ODNPKGAOBJL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OBIJNEEFBCA = 2;

	private long JOOMKMPGJND;

	public const int BGJGNDJACND = 3;

	private string MLKDFCNMOEK = "";

	public const int GKHLJLJLIAF = 4;

	private uint FHFKGJMCLHD;

	[DebuggerNonUserCode]
	public static MessageParser<ODNPKGAOBJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SeasonRepositoryReflection.Descriptor.MessageTypes.get_Item(0);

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
	public long EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public string HNABDENGKDE
	{
		get
		{
			return MLKDFCNMOEK;
		}
		set
		{
			MLKDFCNMOEK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint GHKCDCAHFHJ
	{
		get
		{
			return FHFKGJMCLHD;
		}
		set
		{
			FHFKGJMCLHD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public long AONOBFFFPFK => EAFGFACGJOP;

	public string CFMMMKMPPAE => HNABDENGKDE;

	public uint LKONFFNODHD => GHKCDCAHFHJ;

	[DebuggerNonUserCode]
	public ODNPKGAOBJL Clone()
	{
		return new ODNPKGAOBJL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EAFGFACGJOP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EAFGFACGJOP);
		}
		if (HNABDENGKDE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNABDENGKDE);
		}
		if (GHKCDCAHFHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHKCDCAHFHJ);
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
				EAFGFACGJOP = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				HNABDENGKDE = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				GHKCDCAHFHJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODNPKGAOBJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EAFGFACGJOP != 0L)
			{
				EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
			}
			if (FAGMGGJEEDO.HNABDENGKDE.Length != 0)
			{
				HNABDENGKDE = FAGMGGJEEDO.HNABDENGKDE;
			}
			if (FAGMGGJEEDO.GHKCDCAHFHJ != 0)
			{
				GHKCDCAHFHJ = FAGMGGJEEDO.GHKCDCAHFHJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODNPKGAOBJL);
	}

	[DebuggerNonUserCode]
	public ODNPKGAOBJL(ODNPKGAOBJL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		MLKDFCNMOEK = FAGMGGJEEDO.MLKDFCNMOEK;
		FHFKGJMCLHD = FAGMGGJEEDO.FHFKGJMCLHD;
	}

	[DebuggerNonUserCode]
	public ODNPKGAOBJL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EAFGFACGJOP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(EAFGFACGJOP);
		}
		if (HNABDENGKDE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(HNABDENGKDE);
		}
		if (GHKCDCAHFHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GHKCDCAHFHJ);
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
		if (EAFGFACGJOP != 0L)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (HNABDENGKDE.Length != 0)
		{
			num ^= HNABDENGKDE.GetHashCode();
		}
		if (GHKCDCAHFHJ != 0)
		{
			num ^= GHKCDCAHFHJ.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(ODNPKGAOBJL FAGMGGJEEDO)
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
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (HNABDENGKDE != FAGMGGJEEDO.HNABDENGKDE)
		{
			return false;
		}
		if (GHKCDCAHFHJ != FAGMGGJEEDO.GHKCDCAHFHJ)
		{
			return false;
		}
		return true;
	}
}
