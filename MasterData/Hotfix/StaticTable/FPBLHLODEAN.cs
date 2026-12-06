using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FPBLHLODEAN : FNJFJGIKAEC, IMessage<FPBLHLODEAN>, IMessage, IEquatable<FPBLHLODEAN>, IDeepCloneable<FPBLHLODEAN>
{
	private static readonly MessageParser<FPBLHLODEAN> MMNJJHHIGGP = new MessageParser<FPBLHLODEAN>(() => new FPBLHLODEAN());

	public const int PFEDNPDDONI = 1;

	private int BEJAKKGHFCO;

	public const int ANKNAHIACMH = 2;

	private double IELMBGCLMJK;

	public const int NNONGKNEDGJ = 3;

	private static readonly FieldCodec<int> ENEBIAGILMA = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> PNIHLHHMAKK = new RepeatedField<int>();

	public const int GGGLMGOINDG = 4;

	private int IEFIMGHPNOG;

	public const int FICNPBDHFFP = 5;

	private string FKNOBACMKPE = "";

	public const int KHFHBKKAOFC = 6;

	private int POHKJPKLMMP;

	public const int CAIOCONLHOL = 7;

	private static readonly FieldCodec<int> LMOGIIPBAIN = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> LEBPGMDPBGF = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<FPBLHLODEAN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspSettingReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int IMHAGAPJHCN
	{
		get
		{
			return BEJAKKGHFCO;
		}
		set
		{
			BEJAKKGHFCO = value;
		}
	}

	[DebuggerNonUserCode]
	public double BKIMBEIOEEO
	{
		get
		{
			return IELMBGCLMJK;
		}
		set
		{
			IELMBGCLMJK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DOGIECOLNDA => PNIHLHHMAKK;

	[DebuggerNonUserCode]
	public int AFAFJLFCGKK
	{
		get
		{
			return IEFIMGHPNOG;
		}
		set
		{
			IEFIMGHPNOG = value;
		}
	}

	[DebuggerNonUserCode]
	public string HAADIOCLEDP
	{
		get
		{
			return FKNOBACMKPE;
		}
		set
		{
			FKNOBACMKPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int PHGPIAOJIEN
	{
		get
		{
			return POHKJPKLMMP;
		}
		set
		{
			POHKJPKLMMP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CKLNJODLDLC => LEBPGMDPBGF;

	[DebuggerNonUserCode]
	public FPBLHLODEAN Clone()
	{
		return new FPBLHLODEAN(this);
	}

	[DebuggerNonUserCode]
	public FPBLHLODEAN(FPBLHLODEAN FAGMGGJEEDO)
		: this()
	{
		BEJAKKGHFCO = FAGMGGJEEDO.BEJAKKGHFCO;
		IELMBGCLMJK = FAGMGGJEEDO.IELMBGCLMJK;
		PNIHLHHMAKK = FAGMGGJEEDO.PNIHLHHMAKK.Clone();
		IEFIMGHPNOG = FAGMGGJEEDO.IEFIMGHPNOG;
		FKNOBACMKPE = FAGMGGJEEDO.FKNOBACMKPE;
		POHKJPKLMMP = FAGMGGJEEDO.POHKJPKLMMP;
		LEBPGMDPBGF = FAGMGGJEEDO.LEBPGMDPBGF.Clone();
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
				IMHAGAPJHCN = NJLELAOLJLP.ReadInt32();
				break;
			case 17u:
				BKIMBEIOEEO = NJLELAOLJLP.ReadDouble();
				break;
			case 24u:
			case 26u:
				PNIHLHHMAKK.AddEntriesFrom(NJLELAOLJLP, ENEBIAGILMA);
				break;
			case 32u:
				AFAFJLFCGKK = NJLELAOLJLP.ReadInt32();
				break;
			case 42u:
				HAADIOCLEDP = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				PHGPIAOJIEN = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
			case 58u:
				LEBPGMDPBGF.AddEntriesFrom(NJLELAOLJLP, LMOGIIPBAIN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FPBLHLODEAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IMHAGAPJHCN != 0)
			{
				IMHAGAPJHCN = FAGMGGJEEDO.IMHAGAPJHCN;
			}
			if (FAGMGGJEEDO.BKIMBEIOEEO != 0.0)
			{
				BKIMBEIOEEO = FAGMGGJEEDO.BKIMBEIOEEO;
			}
			PNIHLHHMAKK.Add(FAGMGGJEEDO.PNIHLHHMAKK);
			if (FAGMGGJEEDO.AFAFJLFCGKK != 0)
			{
				AFAFJLFCGKK = FAGMGGJEEDO.AFAFJLFCGKK;
			}
			if (FAGMGGJEEDO.HAADIOCLEDP.Length != 0)
			{
				HAADIOCLEDP = FAGMGGJEEDO.HAADIOCLEDP;
			}
			if (FAGMGGJEEDO.PHGPIAOJIEN != 0)
			{
				PHGPIAOJIEN = FAGMGGJEEDO.PHGPIAOJIEN;
			}
			LEBPGMDPBGF.Add(FAGMGGJEEDO.LEBPGMDPBGF);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IMHAGAPJHCN != 0)
		{
			num ^= IMHAGAPJHCN.GetHashCode();
		}
		if (BKIMBEIOEEO != 0.0)
		{
			num ^= BKIMBEIOEEO.GetHashCode();
		}
		num ^= PNIHLHHMAKK.GetHashCode();
		if (AFAFJLFCGKK != 0)
		{
			num ^= AFAFJLFCGKK.GetHashCode();
		}
		if (HAADIOCLEDP.Length != 0)
		{
			num ^= HAADIOCLEDP.GetHashCode();
		}
		if (PHGPIAOJIEN != 0)
		{
			num ^= PHGPIAOJIEN.GetHashCode();
		}
		return num ^ LEBPGMDPBGF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPBLHLODEAN);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IMHAGAPJHCN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(IMHAGAPJHCN);
		}
		if (BKIMBEIOEEO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(BKIMBEIOEEO);
		}
		PNIHLHHMAKK.WriteTo(PIDKCNDGKEF, ENEBIAGILMA);
		if (AFAFJLFCGKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(AFAFJLFCGKK);
		}
		if (HAADIOCLEDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(HAADIOCLEDP);
		}
		if (PHGPIAOJIEN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(PHGPIAOJIEN);
		}
		LEBPGMDPBGF.WriteTo(PIDKCNDGKEF, LMOGIIPBAIN);
	}

	[DebuggerNonUserCode]
	public bool Equals(FPBLHLODEAN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IMHAGAPJHCN != FAGMGGJEEDO.IMHAGAPJHCN)
		{
			return false;
		}
		if (BKIMBEIOEEO != FAGMGGJEEDO.BKIMBEIOEEO)
		{
			return false;
		}
		if (!PNIHLHHMAKK.Equals(FAGMGGJEEDO.PNIHLHHMAKK))
		{
			return false;
		}
		if (AFAFJLFCGKK != FAGMGGJEEDO.AFAFJLFCGKK)
		{
			return false;
		}
		if (HAADIOCLEDP != FAGMGGJEEDO.HAADIOCLEDP)
		{
			return false;
		}
		if (PHGPIAOJIEN != FAGMGGJEEDO.PHGPIAOJIEN)
		{
			return false;
		}
		if (!LEBPGMDPBGF.Equals(FAGMGGJEEDO.LEBPGMDPBGF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FPBLHLODEAN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IMHAGAPJHCN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IMHAGAPJHCN);
		}
		if (BKIMBEIOEEO != 0.0)
		{
			num += 9;
		}
		num += PNIHLHHMAKK.CalculateSize(ENEBIAGILMA);
		if (AFAFJLFCGKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AFAFJLFCGKK);
		}
		if (HAADIOCLEDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HAADIOCLEDP);
		}
		if (PHGPIAOJIEN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PHGPIAOJIEN);
		}
		return num + LEBPGMDPBGF.CalculateSize(LMOGIIPBAIN);
	}

	public override long GetID()
	{
		return 0L;
	}
}
