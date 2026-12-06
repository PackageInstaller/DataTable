using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FENHIAIDINA : FNJFJGIKAEC, IMessage<FENHIAIDINA>, IMessage, IEquatable<FENHIAIDINA>, IDeepCloneable<FENHIAIDINA>
{
	private static readonly MessageParser<FENHIAIDINA> MMNJJHHIGGP = new MessageParser<FENHIAIDINA>(() => new FENHIAIDINA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int HOHPHHBGKMC = 3;

	private uint JDJDNMGBIGL;

	public const int MDMOPCMHNHG = 4;

	private string GGJJCMNIADO = "";

	public const int LLHCFJGPGPN = 5;

	private string HBINKLABKIG = "";

	public const int AEIPHGFFHMC = 6;

	private string OECEJEKBLOI = "";

	public const int EKFCIDHCCCH = 7;

	private int ECEJDDPEIPD;

	[DebuggerNonUserCode]
	public static MessageParser<FENHIAIDINA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSpecialCameraReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGGEICGJACC
	{
		get
		{
			return JDJDNMGBIGL;
		}
		set
		{
			JDJDNMGBIGL = value;
		}
	}

	[DebuggerNonUserCode]
	public string GHPOHJKBHEJ
	{
		get
		{
			return GGJJCMNIADO;
		}
		set
		{
			GGJJCMNIADO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KNJOJIPPCEP
	{
		get
		{
			return HBINKLABKIG;
		}
		set
		{
			HBINKLABKIG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OEEMCFIKHOM
	{
		get
		{
			return OECEJEKBLOI;
		}
		set
		{
			OECEJEKBLOI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int KEBKEMLGMJG
	{
		get
		{
			return ECEJDDPEIPD;
		}
		set
		{
			ECEJDDPEIPD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint NKICGHKAPFF => OGGEICGJACC;

	public string FPMDJCJLLFN => GHPOHJKBHEJ;

	public string EBPCPPNNFLF => KNJOJIPPCEP;

	public string DJKMEPDLHDA => OEEMCFIKHOM;

	public int HNAMPHKLAMB => KEBKEMLGMJG;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FENHIAIDINA);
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
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OGGEICGJACC != 0)
		{
			num ^= OGGEICGJACC.GetHashCode();
		}
		if (GHPOHJKBHEJ.Length != 0)
		{
			num ^= GHPOHJKBHEJ.GetHashCode();
		}
		if (KNJOJIPPCEP.Length != 0)
		{
			num ^= KNJOJIPPCEP.GetHashCode();
		}
		if (OEEMCFIKHOM.Length != 0)
		{
			num ^= OEEMCFIKHOM.GetHashCode();
		}
		if (KEBKEMLGMJG != 0)
		{
			num ^= KEBKEMLGMJG.GetHashCode();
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OGGEICGJACC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				GHPOHJKBHEJ = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				KNJOJIPPCEP = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				OEEMCFIKHOM = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				KEBKEMLGMJG = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FENHIAIDINA Clone()
	{
		return new FENHIAIDINA(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FENHIAIDINA()
	{
	}

	[DebuggerNonUserCode]
	public FENHIAIDINA(FENHIAIDINA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		JDJDNMGBIGL = FAGMGGJEEDO.JDJDNMGBIGL;
		GGJJCMNIADO = FAGMGGJEEDO.GGJJCMNIADO;
		HBINKLABKIG = FAGMGGJEEDO.HBINKLABKIG;
		OECEJEKBLOI = FAGMGGJEEDO.OECEJEKBLOI;
		ECEJDDPEIPD = FAGMGGJEEDO.ECEJDDPEIPD;
	}

	[DebuggerNonUserCode]
	public bool Equals(FENHIAIDINA FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OGGEICGJACC != FAGMGGJEEDO.OGGEICGJACC)
		{
			return false;
		}
		if (GHPOHJKBHEJ != FAGMGGJEEDO.GHPOHJKBHEJ)
		{
			return false;
		}
		if (KNJOJIPPCEP != FAGMGGJEEDO.KNJOJIPPCEP)
		{
			return false;
		}
		if (OEEMCFIKHOM != FAGMGGJEEDO.OEEMCFIKHOM)
		{
			return false;
		}
		if (KEBKEMLGMJG != FAGMGGJEEDO.KEBKEMLGMJG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OGGEICGJACC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGGEICGJACC);
		}
		if (GHPOHJKBHEJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHPOHJKBHEJ);
		}
		if (KNJOJIPPCEP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNJOJIPPCEP);
		}
		if (OEEMCFIKHOM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OEEMCFIKHOM);
		}
		if (KEBKEMLGMJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KEBKEMLGMJG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FENHIAIDINA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.OGGEICGJACC != 0)
			{
				OGGEICGJACC = FAGMGGJEEDO.OGGEICGJACC;
			}
			if (FAGMGGJEEDO.GHPOHJKBHEJ.Length != 0)
			{
				GHPOHJKBHEJ = FAGMGGJEEDO.GHPOHJKBHEJ;
			}
			if (FAGMGGJEEDO.KNJOJIPPCEP.Length != 0)
			{
				KNJOJIPPCEP = FAGMGGJEEDO.KNJOJIPPCEP;
			}
			if (FAGMGGJEEDO.OEEMCFIKHOM.Length != 0)
			{
				OEEMCFIKHOM = FAGMGGJEEDO.OEEMCFIKHOM;
			}
			if (FAGMGGJEEDO.KEBKEMLGMJG != 0)
			{
				KEBKEMLGMJG = FAGMGGJEEDO.KEBKEMLGMJG;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OGGEICGJACC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OGGEICGJACC);
		}
		if (GHPOHJKBHEJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(GHPOHJKBHEJ);
		}
		if (KNJOJIPPCEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KNJOJIPPCEP);
		}
		if (OEEMCFIKHOM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OEEMCFIKHOM);
		}
		if (KEBKEMLGMJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(KEBKEMLGMJG);
		}
	}
}
