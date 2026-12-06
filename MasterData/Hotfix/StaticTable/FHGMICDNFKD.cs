using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FHGMICDNFKD : FNJFJGIKAEC, IMessage<FHGMICDNFKD>, IMessage, IEquatable<FHGMICDNFKD>, IDeepCloneable<FHGMICDNFKD>
{
	private static readonly MessageParser<FHGMICDNFKD> MMNJJHHIGGP = new MessageParser<FHGMICDNFKD>(() => new FHGMICDNFKD());

	public const int BAAJGPILNCH = 1;

	private uint MJDJLFIDMBP;

	public const int HLGAGHIPPCL = 2;

	private uint OCBBKIHMJFH;

	public const int BOMOMDNPKJA = 3;

	private uint FIMIDEKKMHP;

	[DebuggerNonUserCode]
	public static MessageParser<FHGMICDNFKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittycafePlayerReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FNLOAIOBFKJ
	{
		get
		{
			return MJDJLFIDMBP;
		}
		set
		{
			MJDJLFIDMBP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NEOOJHBPGCN
	{
		get
		{
			return OCBBKIHMJFH;
		}
		set
		{
			OCBBKIHMJFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HEAHIMPLKFB
	{
		get
		{
			return FIMIDEKKMHP;
		}
		set
		{
			FIMIDEKKMHP = value;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FNLOAIOBFKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLOAIOBFKJ);
		}
		if (NEOOJHBPGCN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEOOJHBPGCN);
		}
		if (HEAHIMPLKFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEAHIMPLKFB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHGMICDNFKD);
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
				FNLOAIOBFKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NEOOJHBPGCN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HEAHIMPLKFB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHGMICDNFKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FNLOAIOBFKJ != 0)
			{
				FNLOAIOBFKJ = FAGMGGJEEDO.FNLOAIOBFKJ;
			}
			if (FAGMGGJEEDO.NEOOJHBPGCN != 0)
			{
				NEOOJHBPGCN = FAGMGGJEEDO.NEOOJHBPGCN;
			}
			if (FAGMGGJEEDO.HEAHIMPLKFB != 0)
			{
				HEAHIMPLKFB = FAGMGGJEEDO.HEAHIMPLKFB;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FNLOAIOBFKJ != 0)
		{
			num ^= FNLOAIOBFKJ.GetHashCode();
		}
		if (NEOOJHBPGCN != 0)
		{
			num ^= NEOOJHBPGCN.GetHashCode();
		}
		if (HEAHIMPLKFB != 0)
		{
			num ^= HEAHIMPLKFB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FHGMICDNFKD Clone()
	{
		return new FHGMICDNFKD(this);
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public FHGMICDNFKD()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FNLOAIOBFKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FNLOAIOBFKJ);
		}
		if (NEOOJHBPGCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NEOOJHBPGCN);
		}
		if (HEAHIMPLKFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HEAHIMPLKFB);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FHGMICDNFKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FNLOAIOBFKJ != FAGMGGJEEDO.FNLOAIOBFKJ)
		{
			return false;
		}
		if (NEOOJHBPGCN != FAGMGGJEEDO.NEOOJHBPGCN)
		{
			return false;
		}
		if (HEAHIMPLKFB != FAGMGGJEEDO.HEAHIMPLKFB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FHGMICDNFKD(FHGMICDNFKD FAGMGGJEEDO)
		: this()
	{
		MJDJLFIDMBP = FAGMGGJEEDO.MJDJLFIDMBP;
		OCBBKIHMJFH = FAGMGGJEEDO.OCBBKIHMJFH;
		FIMIDEKKMHP = FAGMGGJEEDO.FIMIDEKKMHP;
	}
}
