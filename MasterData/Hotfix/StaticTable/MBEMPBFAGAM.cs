using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MBEMPBFAGAM : FNJFJGIKAEC, IMessage<MBEMPBFAGAM>, IMessage, IEquatable<MBEMPBFAGAM>, IDeepCloneable<MBEMPBFAGAM>
{
	private static readonly MessageParser<MBEMPBFAGAM> MMNJJHHIGGP = new MessageParser<MBEMPBFAGAM>(() => new MBEMPBFAGAM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AFMGCGHNBNM = 2;

	private uint MFIBODAELMF;

	public const int BJGMBKNHGMA = 3;

	private uint DPGBOBOLFMH;

	public const int FMODMPHJAOC = 4;

	private uint ADKMBAGLHNJ;

	public const int ABAFNKLDHBA = 5;

	private uint NOINJAEKDNP;

	[DebuggerNonUserCode]
	public static MessageParser<MBEMPBFAGAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventShopReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IAMFHLFFAJN
	{
		get
		{
			return MFIBODAELMF;
		}
		set
		{
			MFIBODAELMF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FGGEABAEABB
	{
		get
		{
			return DPGBOBOLFMH;
		}
		set
		{
			DPGBOBOLFMH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KCMANICCLMJ
	{
		get
		{
			return ADKMBAGLHNJ;
		}
		set
		{
			ADKMBAGLHNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIHAIAPLGMA
	{
		get
		{
			return NOINJAEKDNP;
		}
		set
		{
			NOINJAEKDNP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KABLHEGEBKO => IAMFHLFFAJN;

	public uint OPLJGDLKKGL => FGGEABAEABB;

	public uint FGINKEDHBPC => KCMANICCLMJ;

	public uint DLDPNDMADOL => LIHAIAPLGMA;

	[DebuggerNonUserCode]
	public MBEMPBFAGAM(MBEMPBFAGAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MFIBODAELMF = FAGMGGJEEDO.MFIBODAELMF;
		DPGBOBOLFMH = FAGMGGJEEDO.DPGBOBOLFMH;
		ADKMBAGLHNJ = FAGMGGJEEDO.ADKMBAGLHNJ;
		NOINJAEKDNP = FAGMGGJEEDO.NOINJAEKDNP;
	}

	[DebuggerNonUserCode]
	public MBEMPBFAGAM Clone()
	{
		return new MBEMPBFAGAM(this);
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
				IAMFHLFFAJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FGGEABAEABB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KCMANICCLMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LIHAIAPLGMA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MBEMPBFAGAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IAMFHLFFAJN != 0)
			{
				IAMFHLFFAJN = FAGMGGJEEDO.IAMFHLFFAJN;
			}
			if (FAGMGGJEEDO.FGGEABAEABB != 0)
			{
				FGGEABAEABB = FAGMGGJEEDO.FGGEABAEABB;
			}
			if (FAGMGGJEEDO.KCMANICCLMJ != 0)
			{
				KCMANICCLMJ = FAGMGGJEEDO.KCMANICCLMJ;
			}
			if (FAGMGGJEEDO.LIHAIAPLGMA != 0)
			{
				LIHAIAPLGMA = FAGMGGJEEDO.LIHAIAPLGMA;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MBEMPBFAGAM FAGMGGJEEDO)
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
		if (IAMFHLFFAJN != FAGMGGJEEDO.IAMFHLFFAJN)
		{
			return false;
		}
		if (FGGEABAEABB != FAGMGGJEEDO.FGGEABAEABB)
		{
			return false;
		}
		if (KCMANICCLMJ != FAGMGGJEEDO.KCMANICCLMJ)
		{
			return false;
		}
		if (LIHAIAPLGMA != FAGMGGJEEDO.LIHAIAPLGMA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MBEMPBFAGAM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBEMPBFAGAM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IAMFHLFFAJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAMFHLFFAJN);
		}
		if (FGGEABAEABB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGGEABAEABB);
		}
		if (KCMANICCLMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCMANICCLMJ);
		}
		if (LIHAIAPLGMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIHAIAPLGMA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IAMFHLFFAJN != 0)
		{
			num ^= IAMFHLFFAJN.GetHashCode();
		}
		if (FGGEABAEABB != 0)
		{
			num ^= FGGEABAEABB.GetHashCode();
		}
		if (KCMANICCLMJ != 0)
		{
			num ^= KCMANICCLMJ.GetHashCode();
		}
		if (LIHAIAPLGMA != 0)
		{
			num ^= LIHAIAPLGMA.GetHashCode();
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
		if (IAMFHLFFAJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IAMFHLFFAJN);
		}
		if (FGGEABAEABB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FGGEABAEABB);
		}
		if (KCMANICCLMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KCMANICCLMJ);
		}
		if (LIHAIAPLGMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LIHAIAPLGMA);
		}
	}
}
