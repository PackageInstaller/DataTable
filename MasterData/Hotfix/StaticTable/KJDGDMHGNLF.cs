using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KJDGDMHGNLF : global::LINLNMOMNGG<MNGHKJIOBKK>, IMessage<KJDGDMHGNLF>, IMessage, IEquatable<KJDGDMHGNLF>, IDeepCloneable<KJDGDMHGNLF>
{
	private static readonly MessageParser<KJDGDMHGNLF> MMNJJHHIGGP = new MessageParser<KJDGDMHGNLF>(() => new KJDGDMHGNLF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MNGHKJIOBKK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MNGHKJIOBKK.IDHIIDONIOL);

	private readonly RepeatedField<MNGHKJIOBKK> LOMMLHFDEBO = new RepeatedField<MNGHKJIOBKK>();

	[DebuggerNonUserCode]
	public static MessageParser<KJDGDMHGNLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RoleTypeCReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MNGHKJIOBKK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KJDGDMHGNLF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KJDGDMHGNLF(KJDGDMHGNLF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KJDGDMHGNLF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KJDGDMHGNLF);
	}

	[DebuggerNonUserCode]
	public KJDGDMHGNLF Clone()
	{
		return new KJDGDMHGNLF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KJDGDMHGNLF FAGMGGJEEDO)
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

	public override RepeatedField<MNGHKJIOBKK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
