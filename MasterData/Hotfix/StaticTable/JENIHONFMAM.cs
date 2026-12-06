using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JENIHONFMAM : FNJFJGIKAEC, IMessage<JENIHONFMAM>, IMessage, IEquatable<JENIHONFMAM>, IDeepCloneable<JENIHONFMAM>
{
	private static readonly MessageParser<JENIHONFMAM> MMNJJHHIGGP = new MessageParser<JENIHONFMAM>(() => new JENIHONFMAM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NCINFPFKICI = 2;

	private string JIOBJNKOKNA = "";

	public const int PPKNKIPPLAK = 3;

	private uint FNBCFKJJNMA;

	public const int IFHCDNNHEKJ = 4;

	private static readonly FieldCodec<uint> AGOJNFLKFDI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> NKNKAHEPEHE = new RepeatedField<uint>();

	public const int KODPJJEPFAD = 5;

	private uint HKCOBFLGPMC;

	public const int GGBIJGEAJJE = 6;

	private uint FANPCKMOFNK;

	public const int NLMNCJLHAKG = 7;

	private static readonly FieldCodec<uint> DALMNKMOIND = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> PMLAHGJHINK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JENIHONFMAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormCameraReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HLEIIFPKBED
	{
		get
		{
			return FNBCFKJJNMA;
		}
		set
		{
			FNBCFKJJNMA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DGBKBJCLPCA => NKNKAHEPEHE;

	[DebuggerNonUserCode]
	public uint IGANCIMPHNK
	{
		get
		{
			return HKCOBFLGPMC;
		}
		set
		{
			HKCOBFLGPMC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FBNNFCCJGBN
	{
		get
		{
			return FANPCKMOFNK;
		}
		set
		{
			FANPCKMOFNK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HDMLLMKKFJC => PMLAHGJHINK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public uint OOEJOOPOJFE => HLEIIFPKBED;

	public RepeatedField<uint> DFAPMBOOALC => DGBKBJCLPCA;

	public uint FHPEIBHNCNJ => IGANCIMPHNK;

	public uint HEHGOKEBIPF => FBNNFCCJGBN;

	public RepeatedField<uint> EMNNBGHONMP => HDMLLMKKFJC;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (HLEIIFPKBED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLEIIFPKBED);
		}
		num += NKNKAHEPEHE.CalculateSize(AGOJNFLKFDI);
		if (IGANCIMPHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGANCIMPHNK);
		}
		if (FBNNFCCJGBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBNNFCCJGBN);
		}
		return num + PMLAHGJHINK.CalculateSize(DALMNKMOIND);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JENIHONFMAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.HLEIIFPKBED != 0)
			{
				HLEIIFPKBED = FAGMGGJEEDO.HLEIIFPKBED;
			}
			NKNKAHEPEHE.Add(FAGMGGJEEDO.NKNKAHEPEHE);
			if (FAGMGGJEEDO.IGANCIMPHNK != 0)
			{
				IGANCIMPHNK = FAGMGGJEEDO.IGANCIMPHNK;
			}
			if (FAGMGGJEEDO.FBNNFCCJGBN != 0)
			{
				FBNNFCCJGBN = FAGMGGJEEDO.FBNNFCCJGBN;
			}
			PMLAHGJHINK.Add(FAGMGGJEEDO.PMLAHGJHINK);
		}
	}

	[DebuggerNonUserCode]
	public JENIHONFMAM(JENIHONFMAM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		FNBCFKJJNMA = FAGMGGJEEDO.FNBCFKJJNMA;
		NKNKAHEPEHE = FAGMGGJEEDO.NKNKAHEPEHE.Clone();
		HKCOBFLGPMC = FAGMGGJEEDO.HKCOBFLGPMC;
		FANPCKMOFNK = FAGMGGJEEDO.FANPCKMOFNK;
		PMLAHGJHINK = FAGMGGJEEDO.PMLAHGJHINK.Clone();
	}

	[DebuggerNonUserCode]
	public JENIHONFMAM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JENIHONFMAM);
	}

	[DebuggerNonUserCode]
	public JENIHONFMAM Clone()
	{
		return new JENIHONFMAM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JENIHONFMAM FAGMGGJEEDO)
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
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (HLEIIFPKBED != FAGMGGJEEDO.HLEIIFPKBED)
		{
			return false;
		}
		if (!NKNKAHEPEHE.Equals(FAGMGGJEEDO.NKNKAHEPEHE))
		{
			return false;
		}
		if (IGANCIMPHNK != FAGMGGJEEDO.IGANCIMPHNK)
		{
			return false;
		}
		if (FBNNFCCJGBN != FAGMGGJEEDO.FBNNFCCJGBN)
		{
			return false;
		}
		if (!PMLAHGJHINK.Equals(FAGMGGJEEDO.PMLAHGJHINK))
		{
			return false;
		}
		return true;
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
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				HLEIIFPKBED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				NKNKAHEPEHE.AddEntriesFrom(NJLELAOLJLP, AGOJNFLKFDI);
				break;
			case 40u:
				IGANCIMPHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FBNNFCCJGBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				PMLAHGJHINK.AddEntriesFrom(NJLELAOLJLP, DALMNKMOIND);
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
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (HLEIIFPKBED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HLEIIFPKBED);
		}
		NKNKAHEPEHE.WriteTo(PIDKCNDGKEF, AGOJNFLKFDI);
		if (IGANCIMPHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IGANCIMPHNK);
		}
		if (FBNNFCCJGBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FBNNFCCJGBN);
		}
		PMLAHGJHINK.WriteTo(PIDKCNDGKEF, DALMNKMOIND);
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
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (HLEIIFPKBED != 0)
		{
			num ^= HLEIIFPKBED.GetHashCode();
		}
		num ^= NKNKAHEPEHE.GetHashCode();
		if (IGANCIMPHNK != 0)
		{
			num ^= IGANCIMPHNK.GetHashCode();
		}
		if (FBNNFCCJGBN != 0)
		{
			num ^= FBNNFCCJGBN.GetHashCode();
		}
		return num ^ PMLAHGJHINK.GetHashCode();
	}
}
