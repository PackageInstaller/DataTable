using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LAHOHFOHMII : FNJFJGIKAEC, IMessage<LAHOHFOHMII>, IMessage, IEquatable<LAHOHFOHMII>, IDeepCloneable<LAHOHFOHMII>
{
	private static readonly MessageParser<LAHOHFOHMII> MMNJJHHIGGP = new MessageParser<LAHOHFOHMII>(() => new LAHOHFOHMII());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EECGOGCNEPA = 2;

	private uint IKDCDIHLAOG;

	public const int BNIPBDAPHNK = 3;

	private uint HIGNPBFLPID;

	public const int OHHKMGNDMCF = 4;

	private uint KMJEGIBGAKM;

	public const int OBOKMIDMNPG = 5;

	private uint FJLGPGPDEOK;

	[DebuggerNonUserCode]
	public static MessageParser<LAHOHFOHMII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeOpeningSelectionpoolReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MPBEGGOGKOH
	{
		get
		{
			return HIGNPBFLPID;
		}
		set
		{
			HIGNPBFLPID = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ABDDAFNOMHJ
	{
		get
		{
			return KMJEGIBGAKM;
		}
		set
		{
			KMJEGIBGAKM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NKIOECJDMFF
	{
		get
		{
			return FJLGPGPDEOK;
		}
		set
		{
			FJLGPGPDEOK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LLAKHPFKPCK => GDBJJMKBCGH;

	public uint PLDOCPIKIBF => MPBEGGOGKOH;

	public uint ELGAKMLMMOA => ABDDAFNOMHJ;

	public uint OBKGDHPJEOC => NKIOECJDMFF;

	[DebuggerNonUserCode]
	public void MergeFrom(LAHOHFOHMII FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.MPBEGGOGKOH != 0)
			{
				MPBEGGOGKOH = FAGMGGJEEDO.MPBEGGOGKOH;
			}
			if (FAGMGGJEEDO.ABDDAFNOMHJ != 0)
			{
				ABDDAFNOMHJ = FAGMGGJEEDO.ABDDAFNOMHJ;
			}
			if (FAGMGGJEEDO.NKIOECJDMFF != 0)
			{
				NKIOECJDMFF = FAGMGGJEEDO.NKIOECJDMFF;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LAHOHFOHMII FAGMGGJEEDO)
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
		if (MPBEGGOGKOH != FAGMGGJEEDO.MPBEGGOGKOH)
		{
			return false;
		}
		if (ABDDAFNOMHJ != FAGMGGJEEDO.ABDDAFNOMHJ)
		{
			return false;
		}
		if (NKIOECJDMFF != FAGMGGJEEDO.NKIOECJDMFF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LAHOHFOHMII()
	{
	}

	[DebuggerNonUserCode]
	public LAHOHFOHMII Clone()
	{
		return new LAHOHFOHMII(this);
	}

	[DebuggerNonUserCode]
	public LAHOHFOHMII(LAHOHFOHMII FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IKDCDIHLAOG = FAGMGGJEEDO.IKDCDIHLAOG;
		HIGNPBFLPID = FAGMGGJEEDO.HIGNPBFLPID;
		KMJEGIBGAKM = FAGMGGJEEDO.KMJEGIBGAKM;
		FJLGPGPDEOK = FAGMGGJEEDO.FJLGPGPDEOK;
	}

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LAHOHFOHMII);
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
				MPBEGGOGKOH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ABDDAFNOMHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NKIOECJDMFF = NJLELAOLJLP.ReadUInt32();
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
		if (GDBJJMKBCGH != 0)
		{
			num ^= GDBJJMKBCGH.GetHashCode();
		}
		if (MPBEGGOGKOH != 0)
		{
			num ^= MPBEGGOGKOH.GetHashCode();
		}
		if (ABDDAFNOMHJ != 0)
		{
			num ^= ABDDAFNOMHJ.GetHashCode();
		}
		if (NKIOECJDMFF != 0)
		{
			num ^= NKIOECJDMFF.GetHashCode();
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
		if (GDBJJMKBCGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GDBJJMKBCGH);
		}
		if (MPBEGGOGKOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MPBEGGOGKOH);
		}
		if (ABDDAFNOMHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ABDDAFNOMHJ);
		}
		if (NKIOECJDMFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NKIOECJDMFF);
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
		if (GDBJJMKBCGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDBJJMKBCGH);
		}
		if (MPBEGGOGKOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MPBEGGOGKOH);
		}
		if (ABDDAFNOMHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ABDDAFNOMHJ);
		}
		if (NKIOECJDMFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKIOECJDMFF);
		}
		return num;
	}
}
