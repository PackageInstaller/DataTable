using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOKELFHGPDM : global::LINLNMOMNGG<OGICBECHJNO>, IMessage<HOKELFHGPDM>, IMessage, IEquatable<HOKELFHGPDM>, IDeepCloneable<HOKELFHGPDM>
{
	private static readonly MessageParser<HOKELFHGPDM> MMNJJHHIGGP = new MessageParser<HOKELFHGPDM>(() => new HOKELFHGPDM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OGICBECHJNO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OGICBECHJNO.IDHIIDONIOL);

	private readonly RepeatedField<OGICBECHJNO> LOMMLHFDEBO = new RepeatedField<OGICBECHJNO>();

	[DebuggerNonUserCode]
	public static MessageParser<HOKELFHGPDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => T0TimelineReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OGICBECHJNO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOKELFHGPDM);
	}

	[DebuggerNonUserCode]
	public HOKELFHGPDM Clone()
	{
		return new HOKELFHGPDM(this);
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
	public HOKELFHGPDM()
	{
	}

	[DebuggerNonUserCode]
	public HOKELFHGPDM(HOKELFHGPDM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOKELFHGPDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HOKELFHGPDM FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<OGICBECHJNO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
