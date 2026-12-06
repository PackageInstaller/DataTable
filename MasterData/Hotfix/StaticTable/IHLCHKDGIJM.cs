using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IHLCHKDGIJM : global::LINLNMOMNGG<KKIDELNELBM>, IMessage<IHLCHKDGIJM>, IMessage, IEquatable<IHLCHKDGIJM>, IDeepCloneable<IHLCHKDGIJM>
{
	private static readonly MessageParser<IHLCHKDGIJM> MMNJJHHIGGP = new MessageParser<IHLCHKDGIJM>(() => new IHLCHKDGIJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KKIDELNELBM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KKIDELNELBM.IDHIIDONIOL);

	private readonly RepeatedField<KKIDELNELBM> LOMMLHFDEBO = new RepeatedField<KKIDELNELBM>();

	[DebuggerNonUserCode]
	public static MessageParser<IHLCHKDGIJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsIobjTypeInfoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KKIDELNELBM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public IHLCHKDGIJM Clone()
	{
		return new IHLCHKDGIJM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IHLCHKDGIJM FAGMGGJEEDO)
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
	public IHLCHKDGIJM(IHLCHKDGIJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<KKIDELNELBM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IHLCHKDGIJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IHLCHKDGIJM);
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

	[DebuggerNonUserCode]
	public IHLCHKDGIJM()
	{
	}
}
