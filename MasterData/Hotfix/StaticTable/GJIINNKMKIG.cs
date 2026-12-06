using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GJIINNKMKIG : FNJFJGIKAEC, IMessage<GJIINNKMKIG>, IMessage, IEquatable<GJIINNKMKIG>, IDeepCloneable<GJIINNKMKIG>, OCKHJIPBLAO
{
	private static readonly MessageParser<GJIINNKMKIG> MMNJJHHIGGP = new MessageParser<GJIINNKMKIG>(() => new GJIINNKMKIG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BJDGGEFLBFF = 2;

	private uint AMNPIGBKFCJ;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int KPKNHBOFNKJ = 4;

	private string ICBMAKDANBF = "";

	[CompilerGenerated]
	private CBDCEHEAAPJ OCKLKFGBAFJ__BackingField;

	[CompilerGenerated]
	private PBDACMJBHDP LADIFBOMLMJ__BackingField;

	[CompilerGenerated]
	private MNJIKGPPPCG ALDHJJFHOEE__BackingField;

	[CompilerGenerated]
	private HLBCECPGEDF PFKEDIHOEJO__BackingField;

	[CompilerGenerated]
	private CEMBAJAKNKC MAEECLCAHMG__BackingField;

	[CompilerGenerated]
	private FPGLIKOEJNO KFNIHOKENIC__BackingField;

	[DebuggerNonUserCode]
	public static MessageParser<GJIINNKMKIG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageAdditionalGridReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BHHDFGNPJGE
	{
		get
		{
			return AMNPIGBKFCJ;
		}
		set
		{
			AMNPIGBKFCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JCMPGFFGENB => BHHDFGNPJGE;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	public CBDCEHEAAPJ PHDEKDDONAF
	{
		[CompilerGenerated]
		get
		{
			return OCKLKFGBAFJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OCKLKFGBAFJ__BackingField = value;
		}
	}

	public PBDACMJBHDP MGOLBGDBMJH
	{
		[CompilerGenerated]
		get
		{
			return LADIFBOMLMJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LADIFBOMLMJ__BackingField = value;
		}
	}

	public MNJIKGPPPCG IJCAMLKGIBI
	{
		[CompilerGenerated]
		get
		{
			return ALDHJJFHOEE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ALDHJJFHOEE__BackingField = value;
		}
	}

	public HLBCECPGEDF NIIIHHIHCNI
	{
		[CompilerGenerated]
		get
		{
			return PFKEDIHOEJO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PFKEDIHOEJO__BackingField = value;
		}
	}

	public CEMBAJAKNKC FHLAPELBAFM
	{
		[CompilerGenerated]
		get
		{
			return MAEECLCAHMG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MAEECLCAHMG__BackingField = value;
		}
	}

	public FPGLIKOEJNO AHJEKLOLLEG
	{
		[CompilerGenerated]
		get
		{
			return KFNIHOKENIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFNIHOKENIC__BackingField = value;
		}
	}

	[DebuggerNonUserCode]
	public GJIINNKMKIG Clone()
	{
		return new GJIINNKMKIG(this);
	}

	[DebuggerNonUserCode]
	public GJIINNKMKIG(GJIINNKMKIG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		AMNPIGBKFCJ = FAGMGGJEEDO.AMNPIGBKFCJ;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJIINNKMKIG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BHHDFGNPJGE != 0)
			{
				BHHDFGNPJGE = FAGMGGJEEDO.BHHDFGNPJGE;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
			}
		}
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
				BHHDFGNPJGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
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
		if (BHHDFGNPJGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BHHDFGNPJGE);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BHHDFGNPJGE != 0)
		{
			num ^= BHHDFGNPJGE.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GJIINNKMKIG FAGMGGJEEDO)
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
		if (BHHDFGNPJGE != FAGMGGJEEDO.BHHDFGNPJGE)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		return true;
	}

	public void Init()
	{
		if (NLCEOGLCJCH == 1)
		{
			PHDEKDDONAF = new CBDCEHEAAPJ(JJJJFNFNCAI);
		}
		else if (NLCEOGLCJCH == 2)
		{
			MGOLBGDBMJH = new PBDACMJBHDP(JJJJFNFNCAI);
		}
		else if (NLCEOGLCJCH == 3)
		{
			IJCAMLKGIBI = new MNJIKGPPPCG(JJJJFNFNCAI);
		}
		else if (NLCEOGLCJCH == 4)
		{
			NIIIHHIHCNI = new HLBCECPGEDF(FJOHFBDLKDH);
		}
		else if (NLCEOGLCJCH == 5)
		{
			FHLAPELBAFM = new CEMBAJAKNKC(JJJJFNFNCAI);
		}
		else if (NLCEOGLCJCH == 6)
		{
			AHJEKLOLLEG = new FPGLIKOEJNO(JJJJFNFNCAI);
		}
	}

	[DebuggerNonUserCode]
	public GJIINNKMKIG()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJIINNKMKIG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BHHDFGNPJGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHHDFGNPJGE);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		return num;
	}
}
