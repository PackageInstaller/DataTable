using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMCNCFBFMOC : FNJFJGIKAEC, IMessage<AMCNCFBFMOC>, IMessage, IEquatable<AMCNCFBFMOC>, IDeepCloneable<AMCNCFBFMOC>
{
	private static readonly MessageParser<AMCNCFBFMOC> MMNJJHHIGGP = new MessageParser<AMCNCFBFMOC>(() => new AMCNCFBFMOC());

	public const int OHANCGINIIJ = 1;

	private uint ECEDMPNIKGA;

	public const int FDKHLMIMDFN = 2;

	private static readonly FieldCodec<uint> KLEDNMLLGBL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KNMOEHPGIFE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<AMCNCFBFMOC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventStageTaskGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HMMNLNCAAOB
	{
		get
		{
			return ECEDMPNIKGA;
		}
		set
		{
			ECEDMPNIKGA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NIGNAOPNOIE => KNMOEHPGIFE;

	public override long GetID()
	{
		return HMMNLNCAAOB;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMCNCFBFMOC);
	}

	[DebuggerNonUserCode]
	public bool Equals(AMCNCFBFMOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HMMNLNCAAOB != FAGMGGJEEDO.HMMNLNCAAOB)
		{
			return false;
		}
		if (!KNMOEHPGIFE.Equals(FAGMGGJEEDO.KNMOEHPGIFE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HMMNLNCAAOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HMMNLNCAAOB);
		}
		KNMOEHPGIFE.WriteTo(PIDKCNDGKEF, KLEDNMLLGBL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HMMNLNCAAOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMMNLNCAAOB);
		}
		return num + KNMOEHPGIFE.CalculateSize(KLEDNMLLGBL);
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
				HMMNLNCAAOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KNMOEHPGIFE.AddEntriesFrom(NJLELAOLJLP, KLEDNMLLGBL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AMCNCFBFMOC(AMCNCFBFMOC FAGMGGJEEDO)
		: this()
	{
		ECEDMPNIKGA = FAGMGGJEEDO.ECEDMPNIKGA;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE.Clone();
	}

	[DebuggerNonUserCode]
	public AMCNCFBFMOC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMCNCFBFMOC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HMMNLNCAAOB != 0)
			{
				HMMNLNCAAOB = FAGMGGJEEDO.HMMNLNCAAOB;
			}
			KNMOEHPGIFE.Add(FAGMGGJEEDO.KNMOEHPGIFE);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AMCNCFBFMOC Clone()
	{
		return new AMCNCFBFMOC(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HMMNLNCAAOB != 0)
		{
			num ^= HMMNLNCAAOB.GetHashCode();
		}
		return num ^ KNMOEHPGIFE.GetHashCode();
	}
}
