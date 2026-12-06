using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OEOFILIOLAJ : FNJFJGIKAEC, IMessage<OEOFILIOLAJ>, IMessage, IEquatable<OEOFILIOLAJ>, IDeepCloneable<OEOFILIOLAJ>, OCKHJIPBLAO
{
	public enum JCPDEMINFMN
	{
		eNone,
		eCutScene,
		eCamera
	}

	private static readonly MessageParser<OEOFILIOLAJ> MMNJJHHIGGP = new MessageParser<OEOFILIOLAJ>(() => new OEOFILIOLAJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private int GCMIOPOCHGH;

	public const int LBICIGNHIBH = 3;

	private string ALLMGIDJLCH = "";

	public const int ABLDFIEIKBF = 4;

	private double GEPIEPMGGIN;

	public const int FPGEPJHKAPA = 5;

	private double LDKOEDEFFOO;

	[DebuggerNonUserCode]
	public static MessageParser<OEOFILIOLAJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SpawnCutsceneReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NLCEOGLCJCH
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
	public string NFMKHIJPCDB
	{
		get
		{
			return ALLMGIDJLCH;
		}
		set
		{
			ALLMGIDJLCH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double JILALHOBKMI
	{
		get
		{
			return GEPIEPMGGIN;
		}
		set
		{
			GEPIEPMGGIN = value;
		}
	}

	[DebuggerNonUserCode]
	public double FJPMAMJAADJ
	{
		get
		{
			return LDKOEDEFFOO;
		}
		set
		{
			LDKOEDEFFOO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public string GMPKEEBHKDF => NFMKHIJPCDB;

	public double DAIKDIAMEJK => JILALHOBKMI;

	public double JJJPJFJOMFK => FJPMAMJAADJ;

	public bool OMLACGNJFDD => (PAPJDGEPNMB & 1) != 0;

	public bool CMBILGOGLEI => (PAPJDGEPNMB & 2) != 0;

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
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				NFMKHIJPCDB = NJLELAOLJLP.ReadString();
				break;
			case 33u:
				JILALHOBKMI = NJLELAOLJLP.ReadDouble();
				break;
			case 41u:
				FJPMAMJAADJ = NJLELAOLJLP.ReadDouble();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OEOFILIOLAJ(OEOFILIOLAJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		ALLMGIDJLCH = FAGMGGJEEDO.ALLMGIDJLCH;
		GEPIEPMGGIN = FAGMGGJEEDO.GEPIEPMGGIN;
		LDKOEDEFFOO = FAGMGGJEEDO.LDKOEDEFFOO;
	}

	[DebuggerNonUserCode]
	public OEOFILIOLAJ Clone()
	{
		return new OEOFILIOLAJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OEOFILIOLAJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.NFMKHIJPCDB.Length != 0)
			{
				NFMKHIJPCDB = FAGMGGJEEDO.NFMKHIJPCDB;
			}
			if (FAGMGGJEEDO.JILALHOBKMI != 0.0)
			{
				JILALHOBKMI = FAGMGGJEEDO.JILALHOBKMI;
			}
			if (FAGMGGJEEDO.FJPMAMJAADJ != 0.0)
			{
				FJPMAMJAADJ = FAGMGGJEEDO.FJPMAMJAADJ;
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		if (NFMKHIJPCDB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NFMKHIJPCDB);
		}
		if (JILALHOBKMI != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(JILALHOBKMI);
		}
		if (FJPMAMJAADJ != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(FJPMAMJAADJ);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OEOFILIOLAJ FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (NFMKHIJPCDB != FAGMGGJEEDO.NFMKHIJPCDB)
		{
			return false;
		}
		if (JILALHOBKMI != FAGMGGJEEDO.JILALHOBKMI)
		{
			return false;
		}
		if (FJPMAMJAADJ != FAGMGGJEEDO.FJPMAMJAADJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEOFILIOLAJ);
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
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (NFMKHIJPCDB.Length != 0)
		{
			num ^= NFMKHIJPCDB.GetHashCode();
		}
		if (JILALHOBKMI != 0.0)
		{
			num ^= JILALHOBKMI.GetHashCode();
		}
		if (FJPMAMJAADJ != 0.0)
		{
			num ^= FJPMAMJAADJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OEOFILIOLAJ()
	{
	}

	public void Init()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		if (NFMKHIJPCDB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NFMKHIJPCDB);
		}
		if (JILALHOBKMI != 0.0)
		{
			num += 9;
		}
		if (FJPMAMJAADJ != 0.0)
		{
			num += 9;
		}
		return num;
	}
}
