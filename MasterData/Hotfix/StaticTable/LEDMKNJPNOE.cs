using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LEDMKNJPNOE : FNJFJGIKAEC, IMessage<LEDMKNJPNOE>, IMessage, IEquatable<LEDMKNJPNOE>, IDeepCloneable<LEDMKNJPNOE>
{
	private static readonly MessageParser<LEDMKNJPNOE> MMNJJHHIGGP = new MessageParser<LEDMKNJPNOE>(() => new LEDMKNJPNOE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KAGMBOHFLKM = 2;

	private uint LOEJOBNMMDF;

	public const int KKFEFFIJGBC = 3;

	private uint KHMAFHGOHMH;

	public const int HFHBDCGAIOI = 4;

	private uint FGJJINKKNDA;

	public const int IMJBPIHPCEE = 5;

	private uint MCKFNNCMCEM;

	[DebuggerNonUserCode]
	public static MessageParser<LEDMKNJPNOE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovWeaponSoundConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LPCJJEMBDLF
	{
		get
		{
			return LOEJOBNMMDF;
		}
		set
		{
			LOEJOBNMMDF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHFBHLCBAEF
	{
		get
		{
			return KHMAFHGOHMH;
		}
		set
		{
			KHMAFHGOHMH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OICCPFOLOOH
	{
		get
		{
			return FGJJINKKNDA;
		}
		set
		{
			FGJJINKKNDA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KCACOICILOO
	{
		get
		{
			return MCKFNNCMCEM;
		}
		set
		{
			MCKFNNCMCEM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IIFBBGKOKOG => LPCJJEMBDLF;

	public uint IBGNBCCNKKH => BHFBHLCBAEF;

	public uint NLCNLCNDGCE => OICCPFOLOOH;

	public uint ENGBAPFCJIJ => KCACOICILOO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LPCJJEMBDLF != 0)
		{
			num ^= LPCJJEMBDLF.GetHashCode();
		}
		if (BHFBHLCBAEF != 0)
		{
			num ^= BHFBHLCBAEF.GetHashCode();
		}
		if (OICCPFOLOOH != 0)
		{
			num ^= OICCPFOLOOH.GetHashCode();
		}
		if (KCACOICILOO != 0)
		{
			num ^= KCACOICILOO.GetHashCode();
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
		if (LPCJJEMBDLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LPCJJEMBDLF);
		}
		if (BHFBHLCBAEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BHFBHLCBAEF);
		}
		if (OICCPFOLOOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OICCPFOLOOH);
		}
		if (KCACOICILOO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KCACOICILOO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEDMKNJPNOE);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LPCJJEMBDLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCJJEMBDLF);
		}
		if (BHFBHLCBAEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHFBHLCBAEF);
		}
		if (OICCPFOLOOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OICCPFOLOOH);
		}
		if (KCACOICILOO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KCACOICILOO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEDMKNJPNOE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LPCJJEMBDLF != 0)
			{
				LPCJJEMBDLF = FAGMGGJEEDO.LPCJJEMBDLF;
			}
			if (FAGMGGJEEDO.BHFBHLCBAEF != 0)
			{
				BHFBHLCBAEF = FAGMGGJEEDO.BHFBHLCBAEF;
			}
			if (FAGMGGJEEDO.OICCPFOLOOH != 0)
			{
				OICCPFOLOOH = FAGMGGJEEDO.OICCPFOLOOH;
			}
			if (FAGMGGJEEDO.KCACOICILOO != 0)
			{
				KCACOICILOO = FAGMGGJEEDO.KCACOICILOO;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LEDMKNJPNOE(LEDMKNJPNOE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LOEJOBNMMDF = FAGMGGJEEDO.LOEJOBNMMDF;
		KHMAFHGOHMH = FAGMGGJEEDO.KHMAFHGOHMH;
		FGJJINKKNDA = FAGMGGJEEDO.FGJJINKKNDA;
		MCKFNNCMCEM = FAGMGGJEEDO.MCKFNNCMCEM;
	}

	[DebuggerNonUserCode]
	public bool Equals(LEDMKNJPNOE FAGMGGJEEDO)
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
		if (LPCJJEMBDLF != FAGMGGJEEDO.LPCJJEMBDLF)
		{
			return false;
		}
		if (BHFBHLCBAEF != FAGMGGJEEDO.BHFBHLCBAEF)
		{
			return false;
		}
		if (OICCPFOLOOH != FAGMGGJEEDO.OICCPFOLOOH)
		{
			return false;
		}
		if (KCACOICILOO != FAGMGGJEEDO.KCACOICILOO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LEDMKNJPNOE()
	{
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
				LPCJJEMBDLF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BHFBHLCBAEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OICCPFOLOOH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KCACOICILOO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LEDMKNJPNOE Clone()
	{
		return new LEDMKNJPNOE(this);
	}
}
