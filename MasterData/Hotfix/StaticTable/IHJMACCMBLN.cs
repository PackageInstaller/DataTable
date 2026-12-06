using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IHJMACCMBLN : global::LINLNMOMNGG<EFALLJCKGIH>, IMessage<IHJMACCMBLN>, IMessage, IEquatable<IHJMACCMBLN>, IDeepCloneable<IHJMACCMBLN>
{
	private static readonly MessageParser<IHJMACCMBLN> MMNJJHHIGGP = new MessageParser<IHJMACCMBLN>(() => new IHJMACCMBLN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EFALLJCKGIH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EFALLJCKGIH.IDHIIDONIOL);

	private readonly RepeatedField<EFALLJCKGIH> LOMMLHFDEBO = new RepeatedField<EFALLJCKGIH>();

	[DebuggerNonUserCode]
	public static MessageParser<IHJMACCMBLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MessageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EFALLJCKGIH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(IHJMACCMBLN FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IHJMACCMBLN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHJMACCMBLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public IHJMACCMBLN(IHJMACCMBLN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<EFALLJCKGIH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IHJMACCMBLN Clone()
	{
		return new IHJMACCMBLN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHJMACCMBLN);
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
}
