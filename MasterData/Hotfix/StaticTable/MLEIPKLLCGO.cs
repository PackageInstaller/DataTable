using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MLEIPKLLCGO : FNJFJGIKAEC, IMessage<MLEIPKLLCGO>, IMessage, IEquatable<MLEIPKLLCGO>, IDeepCloneable<MLEIPKLLCGO>
{
	private static readonly MessageParser<MLEIPKLLCGO> MMNJJHHIGGP = new MessageParser<MLEIPKLLCGO>(() => new MLEIPKLLCGO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GIIILNOFOLF = 2;

	private string KDGNEHEFOGL = "";

	public const int IDOFOFMFHMA = 3;

	private string IGCBKOMMENK = "";

	public const int GLEIOEHFPNB = 4;

	private string CGDFNJBBJHE = "";

	public const int KMKBFCJHGDG = 5;

	private string IKLEOEIDGFI = "";

	[DebuggerNonUserCode]
	public static MessageParser<MLEIPKLLCGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleClothesReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string FHONAJCPMJE
	{
		get
		{
			return KDGNEHEFOGL;
		}
		set
		{
			KDGNEHEFOGL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CIOLJELCCPD
	{
		get
		{
			return IGCBKOMMENK;
		}
		set
		{
			IGCBKOMMENK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MGCCDLCBDKF
	{
		get
		{
			return CGDFNJBBJHE;
		}
		set
		{
			CGDFNJBBJHE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BIHIHDJIMNC
	{
		get
		{
			return IKLEOEIDGFI;
		}
		set
		{
			IKLEOEIDGFI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string KLDKNABOGDF => FHONAJCPMJE;

	public string HACANAMJBIG => CIOLJELCCPD;

	public string AHHNJJOFANE => MGCCDLCBDKF;

	public string BNFPNHFLGDP => BIHIHDJIMNC;

	[DebuggerNonUserCode]
	public void MergeFrom(MLEIPKLLCGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FHONAJCPMJE.Length != 0)
			{
				FHONAJCPMJE = FAGMGGJEEDO.FHONAJCPMJE;
			}
			if (FAGMGGJEEDO.CIOLJELCCPD.Length != 0)
			{
				CIOLJELCCPD = FAGMGGJEEDO.CIOLJELCCPD;
			}
			if (FAGMGGJEEDO.MGCCDLCBDKF.Length != 0)
			{
				MGCCDLCBDKF = FAGMGGJEEDO.MGCCDLCBDKF;
			}
			if (FAGMGGJEEDO.BIHIHDJIMNC.Length != 0)
			{
				BIHIHDJIMNC = FAGMGGJEEDO.BIHIHDJIMNC;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MLEIPKLLCGO()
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
			case 18u:
				FHONAJCPMJE = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				CIOLJELCCPD = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MGCCDLCBDKF = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BIHIHDJIMNC = NJLELAOLJLP.ReadString();
				break;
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
		if (FHONAJCPMJE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FHONAJCPMJE);
		}
		if (CIOLJELCCPD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CIOLJELCCPD);
		}
		if (MGCCDLCBDKF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MGCCDLCBDKF);
		}
		if (BIHIHDJIMNC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BIHIHDJIMNC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MLEIPKLLCGO FAGMGGJEEDO)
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
		if (FHONAJCPMJE != FAGMGGJEEDO.FHONAJCPMJE)
		{
			return false;
		}
		if (CIOLJELCCPD != FAGMGGJEEDO.CIOLJELCCPD)
		{
			return false;
		}
		if (MGCCDLCBDKF != FAGMGGJEEDO.MGCCDLCBDKF)
		{
			return false;
		}
		if (BIHIHDJIMNC != FAGMGGJEEDO.BIHIHDJIMNC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MLEIPKLLCGO Clone()
	{
		return new MLEIPKLLCGO(this);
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
		if (FHONAJCPMJE.Length != 0)
		{
			num ^= FHONAJCPMJE.GetHashCode();
		}
		if (CIOLJELCCPD.Length != 0)
		{
			num ^= CIOLJELCCPD.GetHashCode();
		}
		if (MGCCDLCBDKF.Length != 0)
		{
			num ^= MGCCDLCBDKF.GetHashCode();
		}
		if (BIHIHDJIMNC.Length != 0)
		{
			num ^= BIHIHDJIMNC.GetHashCode();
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
		if (FHONAJCPMJE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(FHONAJCPMJE);
		}
		if (CIOLJELCCPD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CIOLJELCCPD);
		}
		if (MGCCDLCBDKF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MGCCDLCBDKF);
		}
		if (BIHIHDJIMNC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BIHIHDJIMNC);
		}
	}

	[DebuggerNonUserCode]
	public MLEIPKLLCGO(MLEIPKLLCGO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KDGNEHEFOGL = FAGMGGJEEDO.KDGNEHEFOGL;
		IGCBKOMMENK = FAGMGGJEEDO.IGCBKOMMENK;
		CGDFNJBBJHE = FAGMGGJEEDO.CGDFNJBBJHE;
		IKLEOEIDGFI = FAGMGGJEEDO.IKLEOEIDGFI;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLEIPKLLCGO);
	}
}
