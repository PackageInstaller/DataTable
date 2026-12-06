using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PAKAPAKHGFH : global::LINLNMOMNGG<BKJPKCHIDKA>, IMessage<PAKAPAKHGFH>, IMessage, IEquatable<PAKAPAKHGFH>, IDeepCloneable<PAKAPAKHGFH>
{
	private static readonly MessageParser<PAKAPAKHGFH> MMNJJHHIGGP = new MessageParser<PAKAPAKHGFH>(() => new PAKAPAKHGFH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BKJPKCHIDKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BKJPKCHIDKA.IDHIIDONIOL);

	private readonly RepeatedField<BKJPKCHIDKA> LOMMLHFDEBO = new RepeatedField<BKJPKCHIDKA>();

	[DebuggerNonUserCode]
	public static MessageParser<PAKAPAKHGFH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BKJPKCHIDKA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PAKAPAKHGFH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PAKAPAKHGFH(PAKAPAKHGFH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAKAPAKHGFH);
	}

	public override RepeatedField<BKJPKCHIDKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PAKAPAKHGFH Clone()
	{
		return new PAKAPAKHGFH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PAKAPAKHGFH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public PAKAPAKHGFH()
	{
	}
}
