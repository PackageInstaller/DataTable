using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MEJMCFHGCKC : FNJFJGIKAEC, IMessage<MEJMCFHGCKC>, IMessage, IEquatable<MEJMCFHGCKC>, IDeepCloneable<MEJMCFHGCKC>
{
	private static readonly MessageParser<MEJMCFHGCKC> MMNJJHHIGGP = new MessageParser<MEJMCFHGCKC>(() => new MEJMCFHGCKC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PIIEBEMDEMH = 2;

	private uint EGPFIMGONIF;

	public const int NCINFPFKICI = 3;

	private string JIOBJNKOKNA = "";

	public const int BGKOLIOFAJK = 4;

	private string LFNJFGIMFHM = "";

	public const int DLIDOPPJGDH = 5;

	private string HCBJODBMHIK = "";

	public const int MBKDANLEPDK = 6;

	private string GCMIOPOCHGH = "";

	[DebuggerNonUserCode]
	public static MessageParser<MEJMCFHGCKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsIobjDepotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PLELINGNBKM
	{
		get
		{
			return EGPFIMGONIF;
		}
		set
		{
			EGPFIMGONIF = value;
		}
	}

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MBBACMGANGM
	{
		get
		{
			return LFNJFGIMFHM;
		}
		set
		{
			LFNJFGIMFHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GLIHMAIJMIF => PLELINGNBKM;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public string LLKOLAIIBDB => MBBACMGANGM;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public string PAPJDGEPNMB => NLCEOGLCJCH;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PLELINGNBKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PLELINGNBKM);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (MBBACMGANGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MBBACMGANGM);
		}
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(NLCEOGLCJCH);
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
		if (PLELINGNBKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLELINGNBKM);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (MBBACMGANGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBBACMGANGM);
		}
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLCEOGLCJCH);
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
		if (PLELINGNBKM != 0)
		{
			num ^= PLELINGNBKM.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (MBBACMGANGM.Length != 0)
		{
			num ^= MBBACMGANGM.GetHashCode();
		}
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MEJMCFHGCKC()
	{
	}

	[DebuggerNonUserCode]
	public MEJMCFHGCKC(MEJMCFHGCKC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EGPFIMGONIF = FAGMGGJEEDO.EGPFIMGONIF;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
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
				PLELINGNBKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MBBACMGANGM = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MEJMCFHGCKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PLELINGNBKM != 0)
			{
				PLELINGNBKM = FAGMGGJEEDO.PLELINGNBKM;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.MBBACMGANGM.Length != 0)
			{
				MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
			}
			if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH.Length != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
		}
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
		return Equals(FAGMGGJEEDO as MEJMCFHGCKC);
	}

	[DebuggerNonUserCode]
	public bool Equals(MEJMCFHGCKC FAGMGGJEEDO)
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
		if (PLELINGNBKM != FAGMGGJEEDO.PLELINGNBKM)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MEJMCFHGCKC Clone()
	{
		return new MEJMCFHGCKC(this);
	}
}
