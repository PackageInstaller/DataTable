using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MHEKGGDFOOC : FNJFJGIKAEC, IMessage<MHEKGGDFOOC>, IMessage, IEquatable<MHEKGGDFOOC>, IDeepCloneable<MHEKGGDFOOC>
{
	private static readonly MessageParser<MHEKGGDFOOC> MMNJJHHIGGP = new MessageParser<MHEKGGDFOOC>(() => new MHEKGGDFOOC());

	public const int KODDNINCJBM = 1;

	private uint BALIJLJHPGD;

	public const int JJKDANJPDPL = 2;

	private static readonly FieldCodec<uint> EPGCDBNJPJJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JGEPHLNKFPF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MHEKGGDFOOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PushIdReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NBEHNODMOJC
	{
		get
		{
			return BALIJLJHPGD;
		}
		set
		{
			BALIJLJHPGD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AOMCNIGLHCH => JGEPHLNKFPF;

	public override long GetID()
	{
		return NBEHNODMOJC;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHEKGGDFOOC);
	}

	[DebuggerNonUserCode]
	public bool Equals(MHEKGGDFOOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NBEHNODMOJC != FAGMGGJEEDO.NBEHNODMOJC)
		{
			return false;
		}
		if (!JGEPHLNKFPF.Equals(FAGMGGJEEDO.JGEPHLNKFPF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NBEHNODMOJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NBEHNODMOJC);
		}
		JGEPHLNKFPF.WriteTo(PIDKCNDGKEF, EPGCDBNJPJJ);
	}

	[DebuggerNonUserCode]
	public MHEKGGDFOOC Clone()
	{
		return new MHEKGGDFOOC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MHEKGGDFOOC(MHEKGGDFOOC FAGMGGJEEDO)
		: this()
	{
		BALIJLJHPGD = FAGMGGJEEDO.BALIJLJHPGD;
		JGEPHLNKFPF = FAGMGGJEEDO.JGEPHLNKFPF.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NBEHNODMOJC != 0)
		{
			num ^= NBEHNODMOJC.GetHashCode();
		}
		return num ^ JGEPHLNKFPF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MHEKGGDFOOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NBEHNODMOJC != 0)
			{
				NBEHNODMOJC = FAGMGGJEEDO.NBEHNODMOJC;
			}
			JGEPHLNKFPF.Add(FAGMGGJEEDO.JGEPHLNKFPF);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NBEHNODMOJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBEHNODMOJC);
		}
		return num + JGEPHLNKFPF.CalculateSize(EPGCDBNJPJJ);
	}

	[DebuggerNonUserCode]
	public MHEKGGDFOOC()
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
				NBEHNODMOJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JGEPHLNKFPF.AddEntriesFrom(NJLELAOLJLP, EPGCDBNJPJJ);
				break;
			}
		}
	}
}
