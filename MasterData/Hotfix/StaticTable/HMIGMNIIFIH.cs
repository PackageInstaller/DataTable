using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMIGMNIIFIH : FNJFJGIKAEC, IMessage<HMIGMNIIFIH>, IMessage, IEquatable<HMIGMNIIFIH>, IDeepCloneable<HMIGMNIIFIH>
{
	private static readonly MessageParser<HMIGMNIIFIH> MMNJJHHIGGP = new MessageParser<HMIGMNIIFIH>(() => new HMIGMNIIFIH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFJJDDOEBAP = 2;

	private uint HJPHIGGLCOB;

	public const int KODPJJEPFAD = 3;

	private uint HKCOBFLGPMC;

	public const int LAIKNCMKGMK = 4;

	private static readonly FieldCodec<uint> EIKABMJIFKF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HACLEDCHPON = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HMIGMNIIFIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormWalkReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BANDPFPIJAN
	{
		get
		{
			return HJPHIGGLCOB;
		}
		set
		{
			HJPHIGGLCOB = value;
		}
	}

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
	public RepeatedField<uint> JGFNBAAPBBO => HACLEDCHPON;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HDBIFGGEIDB => BANDPFPIJAN;

	public uint FHPEIBHNCNJ => IGANCIMPHNK;

	public RepeatedField<uint> ACPLCDEHKFG => JGFNBAAPBBO;

	[DebuggerNonUserCode]
	public HMIGMNIIFIH(HMIGMNIIFIH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HJPHIGGLCOB = FAGMGGJEEDO.HJPHIGGLCOB;
		HKCOBFLGPMC = FAGMGGJEEDO.HKCOBFLGPMC;
		HACLEDCHPON = FAGMGGJEEDO.HACLEDCHPON.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMIGMNIIFIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BANDPFPIJAN != 0)
			{
				BANDPFPIJAN = FAGMGGJEEDO.BANDPFPIJAN;
			}
			if (FAGMGGJEEDO.IGANCIMPHNK != 0)
			{
				IGANCIMPHNK = FAGMGGJEEDO.IGANCIMPHNK;
			}
			HACLEDCHPON.Add(FAGMGGJEEDO.HACLEDCHPON);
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
		if (BANDPFPIJAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BANDPFPIJAN);
		}
		if (IGANCIMPHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGANCIMPHNK);
		}
		return num + HACLEDCHPON.CalculateSize(EIKABMJIFKF);
	}

	[DebuggerNonUserCode]
	public HMIGMNIIFIH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BANDPFPIJAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BANDPFPIJAN);
		}
		if (IGANCIMPHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IGANCIMPHNK);
		}
		HACLEDCHPON.WriteTo(PIDKCNDGKEF, EIKABMJIFKF);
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
				BANDPFPIJAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IGANCIMPHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				HACLEDCHPON.AddEntriesFrom(NJLELAOLJLP, EIKABMJIFKF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HMIGMNIIFIH Clone()
	{
		return new HMIGMNIIFIH(this);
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
		if (BANDPFPIJAN != 0)
		{
			num ^= BANDPFPIJAN.GetHashCode();
		}
		if (IGANCIMPHNK != 0)
		{
			num ^= IGANCIMPHNK.GetHashCode();
		}
		return num ^ HACLEDCHPON.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMIGMNIIFIH);
	}

	[DebuggerNonUserCode]
	public bool Equals(HMIGMNIIFIH FAGMGGJEEDO)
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
		if (BANDPFPIJAN != FAGMGGJEEDO.BANDPFPIJAN)
		{
			return false;
		}
		if (IGANCIMPHNK != FAGMGGJEEDO.IGANCIMPHNK)
		{
			return false;
		}
		if (!HACLEDCHPON.Equals(FAGMGGJEEDO.HACLEDCHPON))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
