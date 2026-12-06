using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NHDFIKODJKB : global::LINLNMOMNGG<HKJJBOEJBAJ>, IMessage<NHDFIKODJKB>, IMessage, IEquatable<NHDFIKODJKB>, IDeepCloneable<NHDFIKODJKB>
{
	private static readonly MessageParser<NHDFIKODJKB> MMNJJHHIGGP = new MessageParser<NHDFIKODJKB>(() => new NHDFIKODJKB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HKJJBOEJBAJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HKJJBOEJBAJ.IDHIIDONIOL);

	private readonly RepeatedField<HKJJBOEJBAJ> LOMMLHFDEBO = new RepeatedField<HKJJBOEJBAJ>();

	[DebuggerNonUserCode]
	public static MessageParser<NHDFIKODJKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DormRoomReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HKJJBOEJBAJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<HKJJBOEJBAJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NHDFIKODJKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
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
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public NHDFIKODJKB(NHDFIKODJKB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHDFIKODJKB);
	}

	[DebuggerNonUserCode]
	public NHDFIKODJKB Clone()
	{
		return new NHDFIKODJKB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NHDFIKODJKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NHDFIKODJKB()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
