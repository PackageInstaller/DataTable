using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ANIIJFHEGGK : FNJFJGIKAEC, IMessage<ANIIJFHEGGK>, IMessage, IEquatable<ANIIJFHEGGK>, IDeepCloneable<ANIIJFHEGGK>
{
	private static readonly MessageParser<ANIIJFHEGGK> MMNJJHHIGGP = new MessageParser<ANIIJFHEGGK>(() => new ANIIJFHEGGK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EECGOGCNEPA = 2;

	private uint IKDCDIHLAOG;

	public const int JKHLCNLABKP = 3;

	private uint MMPPKJJGPGD;

	public const int HGDPAEDOMCG = 4;

	private uint NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<ANIIJFHEGGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeSelectionPoolReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GDBJJMKBCGH
	{
		get
		{
			return IKDCDIHLAOG;
		}
		set
		{
			IKDCDIHLAOG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IKNGINLPPFH
	{
		get
		{
			return MMPPKJJGPGD;
		}
		set
		{
			MMPPKJJGPGD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LLAKHPFKPCK => GDBJJMKBCGH;

	public uint JLILBNILPOL => IKNGINLPPFH;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANIIJFHEGGK);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GDBJJMKBCGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDBJJMKBCGH);
		}
		if (IKNGINLPPFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKNGINLPPFH);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ANIIJFHEGGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GDBJJMKBCGH != 0)
			{
				GDBJJMKBCGH = FAGMGGJEEDO.GDBJJMKBCGH;
			}
			if (FAGMGGJEEDO.IKNGINLPPFH != 0)
			{
				IKNGINLPPFH = FAGMGGJEEDO.IKNGINLPPFH;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
		}
	}

	[DebuggerNonUserCode]
	public ANIIJFHEGGK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ANIIJFHEGGK FAGMGGJEEDO)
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
		if (GDBJJMKBCGH != FAGMGGJEEDO.GDBJJMKBCGH)
		{
			return false;
		}
		if (IKNGINLPPFH != FAGMGGJEEDO.IKNGINLPPFH)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GDBJJMKBCGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GDBJJMKBCGH);
		}
		if (IKNGINLPPFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IKNGINLPPFH);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public ANIIJFHEGGK Clone()
	{
		return new ANIIJFHEGGK(this);
	}

	[DebuggerNonUserCode]
	public ANIIJFHEGGK(ANIIJFHEGGK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IKDCDIHLAOG = FAGMGGJEEDO.IKDCDIHLAOG;
		MMPPKJJGPGD = FAGMGGJEEDO.MMPPKJJGPGD;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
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
				GDBJJMKBCGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IKNGINLPPFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GDBJJMKBCGH != 0)
		{
			num ^= GDBJJMKBCGH.GetHashCode();
		}
		if (IKNGINLPPFH != 0)
		{
			num ^= IKNGINLPPFH.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}
}
