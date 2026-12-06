using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CCKODKFMBCJ : FNJFJGIKAEC, IMessage<CCKODKFMBCJ>, IMessage, IEquatable<CCKODKFMBCJ>, IDeepCloneable<CCKODKFMBCJ>
{
	private static readonly MessageParser<CCKODKFMBCJ> MMNJJHHIGGP = new MessageParser<CCKODKFMBCJ>(() => new CCKODKFMBCJ());

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int FDKHLMIMDFN = 2;

	private static readonly FieldCodec<uint> KLEDNMLLGBL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KNMOEHPGIFE = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CCKODKFMBCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PptGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public RepeatedField<uint> NIGNAOPNOIE => KNMOEHPGIFE;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CCKODKFMBCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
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
	public CCKODKFMBCJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CCKODKFMBCJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CCKODKFMBCJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			KNMOEHPGIFE.Add(FAGMGGJEEDO.KNMOEHPGIFE);
		}
	}

	[DebuggerNonUserCode]
	public CCKODKFMBCJ Clone()
	{
		return new CCKODKFMBCJ(this);
	}

	public override long GetID()
	{
		return NLCEOGLCJCH;
	}

	[DebuggerNonUserCode]
	public CCKODKFMBCJ(CCKODKFMBCJ FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		return num + KNMOEHPGIFE.CalculateSize(KLEDNMLLGBL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num ^ KNMOEHPGIFE.GetHashCode();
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KNMOEHPGIFE.AddEntriesFrom(NJLELAOLJLP, KLEDNMLLGBL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		KNMOEHPGIFE.WriteTo(PIDKCNDGKEF, KLEDNMLLGBL);
	}
}
