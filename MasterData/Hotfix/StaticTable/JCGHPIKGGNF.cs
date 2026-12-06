using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JCGHPIKGGNF : FNJFJGIKAEC, IMessage<JCGHPIKGGNF>, IMessage, IEquatable<JCGHPIKGGNF>, IDeepCloneable<JCGHPIKGGNF>
{
	private static readonly MessageParser<JCGHPIKGGNF> MMNJJHHIGGP = new MessageParser<JCGHPIKGGNF>(() => new JCGHPIKGGNF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PIIEBEMDEMH = 2;

	private uint EGPFIMGONIF;

	public const int NCINFPFKICI = 3;

	private string JIOBJNKOKNA = "";

	public const int BGKOLIOFAJK = 4;

	private string LFNJFGIMFHM = "";

	public const int BJJEOJJOPFA = 5;

	private string GFNNAJFHEPI = "";

	public const int DIHLDIJBCHJ = 6;

	private string FFEELNDFJDA = "";

	[DebuggerNonUserCode]
	public static MessageParser<JCGHPIKGGNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsNpcDepotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PPANAODJOAE
	{
		get
		{
			return GFNNAJFHEPI;
		}
		set
		{
			GFNNAJFHEPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DEEAIMMGHKF
	{
		get
		{
			return FFEELNDFJDA;
		}
		set
		{
			FFEELNDFJDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GLIHMAIJMIF => PLELINGNBKM;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public string LLKOLAIIBDB => MBBACMGANGM;

	public string BDPHGJHJDIA => PPANAODJOAE;

	public string MIPIEKOMDPF => DEEAIMMGHKF;

	[DebuggerNonUserCode]
	public void MergeFrom(JCGHPIKGGNF FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.PPANAODJOAE.Length != 0)
			{
				PPANAODJOAE = FAGMGGJEEDO.PPANAODJOAE;
			}
			if (FAGMGGJEEDO.DEEAIMMGHKF.Length != 0)
			{
				DEEAIMMGHKF = FAGMGGJEEDO.DEEAIMMGHKF;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JCGHPIKGGNF FAGMGGJEEDO)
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
		if (PPANAODJOAE != FAGMGGJEEDO.PPANAODJOAE)
		{
			return false;
		}
		if (DEEAIMMGHKF != FAGMGGJEEDO.DEEAIMMGHKF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public JCGHPIKGGNF(JCGHPIKGGNF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EGPFIMGONIF = FAGMGGJEEDO.EGPFIMGONIF;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
		GFNNAJFHEPI = FAGMGGJEEDO.GFNNAJFHEPI;
		FFEELNDFJDA = FAGMGGJEEDO.FFEELNDFJDA;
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
				PPANAODJOAE = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				DEEAIMMGHKF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCGHPIKGGNF);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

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
		if (PPANAODJOAE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(PPANAODJOAE);
		}
		if (DEEAIMMGHKF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(DEEAIMMGHKF);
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
		if (PPANAODJOAE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPANAODJOAE);
		}
		if (DEEAIMMGHKF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DEEAIMMGHKF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JCGHPIKGGNF Clone()
	{
		return new JCGHPIKGGNF(this);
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
		if (PPANAODJOAE.Length != 0)
		{
			num ^= PPANAODJOAE.GetHashCode();
		}
		if (DEEAIMMGHKF.Length != 0)
		{
			num ^= DEEAIMMGHKF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JCGHPIKGGNF()
	{
	}
}
