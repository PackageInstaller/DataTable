using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CJJGOIAJJNG : FNJFJGIKAEC, IMessage<CJJGOIAJJNG>, IMessage, IEquatable<CJJGOIAJJNG>, IDeepCloneable<CJJGOIAJJNG>
{
	private static readonly MessageParser<CJJGOIAJJNG> MMNJJHHIGGP = new MessageParser<CJJGOIAJJNG>(() => new CJJGOIAJJNG());

	public const int NBLEOLBNFKJ = 1;

	private uint BALMBFGHHHK;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CJJGOIAJJNG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDualInterSkinIdReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PPELAJBDGDG
	{
		get
		{
			return BALMBFGHHHK;
		}
		set
		{
			BALMBFGHHHK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public CJJGOIAJJNG Clone()
	{
		return new CJJGOIAJJNG(this);
	}

	[DebuggerNonUserCode]
	public CJJGOIAJJNG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CJJGOIAJJNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PPELAJBDGDG != FAGMGGJEEDO.PPELAJBDGDG)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PPELAJBDGDG != 0)
		{
			num ^= PPELAJBDGDG.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	public override long GetID()
	{
		return PPELAJBDGDG;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PPELAJBDGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PPELAJBDGDG);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public CJJGOIAJJNG(CJJGOIAJJNG FAGMGGJEEDO)
		: this()
	{
		BALMBFGHHHK = FAGMGGJEEDO.BALMBFGHHHK;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CJJGOIAJJNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PPELAJBDGDG != 0)
			{
				PPELAJBDGDG = FAGMGGJEEDO.PPELAJBDGDG;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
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
				PPELAJBDGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PPELAJBDGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPELAJBDGDG);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJJGOIAJJNG);
	}
}
