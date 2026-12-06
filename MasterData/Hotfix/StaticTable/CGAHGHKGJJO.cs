using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CGAHGHKGJJO : global::LINLNMOMNGG<EGFJKDIKMKM>, IMessage<CGAHGHKGJJO>, IMessage, IEquatable<CGAHGHKGJJO>, IDeepCloneable<CGAHGHKGJJO>
{
	private static readonly MessageParser<CGAHGHKGJJO> MMNJJHHIGGP = new MessageParser<CGAHGHKGJJO>(() => new CGAHGHKGJJO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EGFJKDIKMKM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EGFJKDIKMKM.IDHIIDONIOL);

	private readonly RepeatedField<EGFJKDIKMKM> LOMMLHFDEBO = new RepeatedField<EGFJKDIKMKM>();

	[DebuggerNonUserCode]
	public static MessageParser<CGAHGHKGJJO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameGReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EGFJKDIKMKM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CGAHGHKGJJO(CGAHGHKGJJO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<EGFJKDIKMKM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CGAHGHKGJJO);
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
	public bool Equals(CGAHGHKGJJO FAGMGGJEEDO)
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
	public CGAHGHKGJJO Clone()
	{
		return new CGAHGHKGJJO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CGAHGHKGJJO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CGAHGHKGJJO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
