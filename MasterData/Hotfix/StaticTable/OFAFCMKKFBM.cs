using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFAFCMKKFBM : FNJFJGIKAEC, IMessage<OFAFCMKKFBM>, IMessage, IEquatable<OFAFCMKKFBM>, IDeepCloneable<OFAFCMKKFBM>
{
	private static readonly MessageParser<OFAFCMKKFBM> MMNJJHHIGGP = new MessageParser<OFAFCMKKFBM>(() => new OFAFCMKKFBM());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int ONDBDMNBJLM = 2;

	private static readonly FieldCodec<uint> PFHLBPAOFLG = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KJNLHPJOIAL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OFAFCMKKFBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEffectReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GIJACPNFDLI => KJNLHPJOIAL;

	[DebuggerNonUserCode]
	public OFAFCMKKFBM()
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				KJNLHPJOIAL.AddEntriesFrom(NJLELAOLJLP, PFHLBPAOFLG);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		return num ^ KJNLHPJOIAL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(OFAFCMKKFBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (!KJNLHPJOIAL.Equals(FAGMGGJEEDO.KJNLHPJOIAL))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFAFCMKKFBM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			KJNLHPJOIAL.Add(FAGMGGJEEDO.KJNLHPJOIAL);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFAFCMKKFBM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		return num + KJNLHPJOIAL.CalculateSize(PFHLBPAOFLG);
	}

	[DebuggerNonUserCode]
	public OFAFCMKKFBM Clone()
	{
		return new OFAFCMKKFBM(this);
	}

	[DebuggerNonUserCode]
	public OFAFCMKKFBM(OFAFCMKKFBM FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		KJNLHPJOIAL.WriteTo(PIDKCNDGKEF, PFHLBPAOFLG);
	}
}
