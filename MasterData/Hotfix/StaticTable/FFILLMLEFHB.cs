using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FFILLMLEFHB : FNJFJGIKAEC, IMessage<FFILLMLEFHB>, IMessage, IEquatable<FFILLMLEFHB>, IDeepCloneable<FFILLMLEFHB>
{
	private static readonly MessageParser<FFILLMLEFHB> MMNJJHHIGGP = new MessageParser<FFILLMLEFHB>(() => new FFILLMLEFHB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GBPPCMNCNOP = 2;

	private uint LEGCHPKNKEK;

	public const int EECGOGCNEPA = 3;

	private uint IKDCDIHLAOG;

	public const int HGDPAEDOMCG = 4;

	private uint NPLJLMHKGDE;

	public const int AODDFNEHMJA = 5;

	private JPKBLHJDOAI MANKAIOAGDI;

	public const int OEEJEGADOIC = 6;

	private JPKBLHJDOAI DNBLEPBABOO;

	public const int HBGOFNHFGNK = 7;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<FFILLMLEFHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeOpeningSelectionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ALNJKDJBCDK
	{
		get
		{
			return LEGCHPKNKEK;
		}
		set
		{
			LEGCHPKNKEK = value;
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

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ALJMOCPFFMD
	{
		get
		{
			return MANKAIOAGDI;
		}
		set
		{
			MANKAIOAGDI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ODHLGHINHGL
	{
		get
		{
			return DNBLEPBABOO;
		}
		set
		{
			DNBLEPBABOO = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IBMNDLJCNPC => ALNJKDJBCDK;

	public uint LLAKHPFKPCK => GDBJJMKBCGH;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public JPKBLHJDOAI PMMJGAJAOOM => ALJMOCPFFMD;

	public JPKBLHJDOAI OLDKIIDFMDC => ODHLGHINHGL;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ALNJKDJBCDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ALNJKDJBCDK);
		}
		if (GDBJJMKBCGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GDBJJMKBCGH);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (MANKAIOAGDI != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(ALJMOCPFFMD);
		}
		if (DNBLEPBABOO != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(ODHLGHINHGL);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FFILLMLEFHB FAGMGGJEEDO)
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
		if (ALNJKDJBCDK != FAGMGGJEEDO.ALNJKDJBCDK)
		{
			return false;
		}
		if (GDBJJMKBCGH != FAGMGGJEEDO.GDBJJMKBCGH)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (!object.Equals(ALJMOCPFFMD, FAGMGGJEEDO.ALJMOCPFFMD))
		{
			return false;
		}
		if (!object.Equals(ODHLGHINHGL, FAGMGGJEEDO.ODHLGHINHGL))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FFILLMLEFHB Clone()
	{
		return new FFILLMLEFHB(this);
	}

	[DebuggerNonUserCode]
	public FFILLMLEFHB(FFILLMLEFHB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LEGCHPKNKEK = FAGMGGJEEDO.LEGCHPKNKEK;
		IKDCDIHLAOG = FAGMGGJEEDO.IKDCDIHLAOG;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		ALJMOCPFFMD = ((FAGMGGJEEDO.MANKAIOAGDI != null) ? FAGMGGJEEDO.ALJMOCPFFMD.Clone() : null);
		ODHLGHINHGL = ((FAGMGGJEEDO.DNBLEPBABOO != null) ? FAGMGGJEEDO.ODHLGHINHGL.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFILLMLEFHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ALNJKDJBCDK != 0)
		{
			ALNJKDJBCDK = FAGMGGJEEDO.ALNJKDJBCDK;
		}
		if (FAGMGGJEEDO.GDBJJMKBCGH != 0)
		{
			GDBJJMKBCGH = FAGMGGJEEDO.GDBJJMKBCGH;
		}
		if (FAGMGGJEEDO.OIHOGHDOJED != 0)
		{
			OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
		}
		if (FAGMGGJEEDO.MANKAIOAGDI != null)
		{
			if (MANKAIOAGDI == null)
			{
				MANKAIOAGDI = new JPKBLHJDOAI();
			}
			ALJMOCPFFMD.MergeFrom(FAGMGGJEEDO.ALJMOCPFFMD);
		}
		if (FAGMGGJEEDO.DNBLEPBABOO != null)
		{
			if (DNBLEPBABOO == null)
			{
				DNBLEPBABOO = new JPKBLHJDOAI();
			}
			ODHLGHINHGL.MergeFrom(FAGMGGJEEDO.ODHLGHINHGL);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ALNJKDJBCDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ALNJKDJBCDK);
		}
		if (GDBJJMKBCGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDBJJMKBCGH);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (MANKAIOAGDI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ALJMOCPFFMD);
		}
		if (DNBLEPBABOO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ODHLGHINHGL);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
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
		if (ALNJKDJBCDK != 0)
		{
			num ^= ALNJKDJBCDK.GetHashCode();
		}
		if (GDBJJMKBCGH != 0)
		{
			num ^= GDBJJMKBCGH.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (MANKAIOAGDI != null)
		{
			num ^= ALJMOCPFFMD.GetHashCode();
		}
		if (DNBLEPBABOO != null)
		{
			num ^= ODHLGHINHGL.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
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
				ALNJKDJBCDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GDBJJMKBCGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (MANKAIOAGDI == null)
				{
					MANKAIOAGDI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MANKAIOAGDI);
				break;
			case 50u:
				if (DNBLEPBABOO == null)
				{
					DNBLEPBABOO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DNBLEPBABOO);
				break;
			case 58u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FFILLMLEFHB()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFILLMLEFHB);
	}
}
