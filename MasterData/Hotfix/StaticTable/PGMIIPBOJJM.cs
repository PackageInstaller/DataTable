using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGMIIPBOJJM : global::LINLNMOMNGG<GDNBCLFFKIK>, IMessage<PGMIIPBOJJM>, IMessage, IEquatable<PGMIIPBOJJM>, IDeepCloneable<PGMIIPBOJJM>
{
	private static readonly MessageParser<PGMIIPBOJJM> MMNJJHHIGGP = new MessageParser<PGMIIPBOJJM>(() => new PGMIIPBOJJM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GDNBCLFFKIK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GDNBCLFFKIK.IDHIIDONIOL);

	private readonly RepeatedField<GDNBCLFFKIK> LOMMLHFDEBO = new RepeatedField<GDNBCLFFKIK>();

	[DebuggerNonUserCode]
	public static MessageParser<PGMIIPBOJJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTutorialPageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GDNBCLFFKIK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGMIIPBOJJM);
	}

	public override RepeatedField<GDNBCLFFKIK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PGMIIPBOJJM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGMIIPBOJJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PGMIIPBOJJM(PGMIIPBOJJM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(PGMIIPBOJJM FAGMGGJEEDO)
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
	public PGMIIPBOJJM Clone()
	{
		return new PGMIIPBOJJM(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
