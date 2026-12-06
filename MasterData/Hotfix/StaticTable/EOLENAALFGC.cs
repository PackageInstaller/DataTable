using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EOLENAALFGC : global::LINLNMOMNGG<AKLAGOLEIHA>, IMessage<EOLENAALFGC>, IMessage, IEquatable<EOLENAALFGC>, IDeepCloneable<EOLENAALFGC>
{
	private static readonly MessageParser<EOLENAALFGC> MMNJJHHIGGP = new MessageParser<EOLENAALFGC>(() => new EOLENAALFGC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AKLAGOLEIHA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AKLAGOLEIHA.IDHIIDONIOL);

	private readonly RepeatedField<AKLAGOLEIHA> LOMMLHFDEBO = new RepeatedField<AKLAGOLEIHA>();

	[DebuggerNonUserCode]
	public static MessageParser<EOLENAALFGC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEnemySoundConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AKLAGOLEIHA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOLENAALFGC);
	}

	[DebuggerNonUserCode]
	public EOLENAALFGC Clone()
	{
		return new EOLENAALFGC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EOLENAALFGC FAGMGGJEEDO)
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
	public EOLENAALFGC()
	{
	}

	[DebuggerNonUserCode]
	public EOLENAALFGC(EOLENAALFGC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<AKLAGOLEIHA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EOLENAALFGC FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
