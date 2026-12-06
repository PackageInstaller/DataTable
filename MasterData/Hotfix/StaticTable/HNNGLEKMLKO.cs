using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HNNGLEKMLKO : global::LINLNMOMNGG<MKJOAMHJICI>, IMessage<HNNGLEKMLKO>, IMessage, IEquatable<HNNGLEKMLKO>, IDeepCloneable<HNNGLEKMLKO>
{
	private static readonly MessageParser<HNNGLEKMLKO> MMNJJHHIGGP = new MessageParser<HNNGLEKMLKO>(() => new HNNGLEKMLKO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MKJOAMHJICI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MKJOAMHJICI.IDHIIDONIOL);

	private readonly RepeatedField<MKJOAMHJICI> LOMMLHFDEBO = new RepeatedField<MKJOAMHJICI>();

	[DebuggerNonUserCode]
	public static MessageParser<HNNGLEKMLKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestContentReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MKJOAMHJICI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public HNNGLEKMLKO()
	{
	}

	public override RepeatedField<MKJOAMHJICI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNNGLEKMLKO);
	}

	[DebuggerNonUserCode]
	public bool Equals(HNNGLEKMLKO FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HNNGLEKMLKO Clone()
	{
		return new HNNGLEKMLKO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HNNGLEKMLKO(HNNGLEKMLKO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HNNGLEKMLKO FAGMGGJEEDO)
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
