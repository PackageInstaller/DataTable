using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AAFBKGMGIKI : global::LINLNMOMNGG<JLMMKGPIMCL>, IMessage<AAFBKGMGIKI>, IMessage, IEquatable<AAFBKGMGIKI>, IDeepCloneable<AAFBKGMGIKI>
{
	private static readonly MessageParser<AAFBKGMGIKI> MMNJJHHIGGP = new MessageParser<AAFBKGMGIKI>(() => new AAFBKGMGIKI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JLMMKGPIMCL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JLMMKGPIMCL.IDHIIDONIOL);

	private readonly RepeatedField<JLMMKGPIMCL> LOMMLHFDEBO = new RepeatedField<JLMMKGPIMCL>();

	[DebuggerNonUserCode]
	public static MessageParser<AAFBKGMGIKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarResourceEventReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JLMMKGPIMCL> MDOEPDEILIN => LOMMLHFDEBO;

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
	public AAFBKGMGIKI Clone()
	{
		return new AAFBKGMGIKI(this);
	}

	public override RepeatedField<JLMMKGPIMCL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public AAFBKGMGIKI(AAFBKGMGIKI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(AAFBKGMGIKI FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAFBKGMGIKI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AAFBKGMGIKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public AAFBKGMGIKI()
	{
	}
}
