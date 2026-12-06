using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDGIPDFHABD : FNJFJGIKAEC, IMessage<DDGIPDFHABD>, IMessage, IEquatable<DDGIPDFHABD>, IDeepCloneable<DDGIPDFHABD>
{
	private static readonly MessageParser<DDGIPDFHABD> MMNJJHHIGGP = new MessageParser<DDGIPDFHABD>(() => new DDGIPDFHABD());

	public const int PNFCLNOFEFE = 1;

	private uint LCIIEOMKFBK;

	public const int OEHOIPAKFDO = 2;

	private static readonly FieldCodec<uint> FLOBEACPLIC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HHMHEAEIJNC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DDGIPDFHABD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyComboReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EIOGAFCGGAF
	{
		get
		{
			return LCIIEOMKFBK;
		}
		set
		{
			LCIIEOMKFBK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KNBIGFFGJJF => HHMHEAEIJNC;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EIOGAFCGGAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EIOGAFCGGAF);
		}
		HHMHEAEIJNC.WriteTo(PIDKCNDGKEF, FLOBEACPLIC);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDGIPDFHABD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EIOGAFCGGAF != 0)
			{
				EIOGAFCGGAF = FAGMGGJEEDO.EIOGAFCGGAF;
			}
			HHMHEAEIJNC.Add(FAGMGGJEEDO.HHMHEAEIJNC);
		}
	}

	[DebuggerNonUserCode]
	public DDGIPDFHABD(DDGIPDFHABD FAGMGGJEEDO)
		: this()
	{
		LCIIEOMKFBK = FAGMGGJEEDO.LCIIEOMKFBK;
		HHMHEAEIJNC = FAGMGGJEEDO.HHMHEAEIJNC.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EIOGAFCGGAF != 0)
		{
			num ^= EIOGAFCGGAF.GetHashCode();
		}
		return num ^ HHMHEAEIJNC.GetHashCode();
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
				EIOGAFCGGAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				HHMHEAEIJNC.AddEntriesFrom(NJLELAOLJLP, FLOBEACPLIC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DDGIPDFHABD()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EIOGAFCGGAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIOGAFCGGAF);
		}
		return num + HHMHEAEIJNC.CalculateSize(FLOBEACPLIC);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDGIPDFHABD);
	}

	public override long GetID()
	{
		return EIOGAFCGGAF;
	}

	[DebuggerNonUserCode]
	public DDGIPDFHABD Clone()
	{
		return new DDGIPDFHABD(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DDGIPDFHABD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EIOGAFCGGAF != FAGMGGJEEDO.EIOGAFCGGAF)
		{
			return false;
		}
		if (!HHMHEAEIJNC.Equals(FAGMGGJEEDO.HHMHEAEIJNC))
		{
			return false;
		}
		return true;
	}
}
