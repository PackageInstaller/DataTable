using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AMKCPIFPJHN : global::LINLNMOMNGG<OLHEMMFCIDL>, IMessage<AMKCPIFPJHN>, IMessage, IEquatable<AMKCPIFPJHN>, IDeepCloneable<AMKCPIFPJHN>
{
	private static readonly MessageParser<AMKCPIFPJHN> MMNJJHHIGGP = new MessageParser<AMKCPIFPJHN>(() => new AMKCPIFPJHN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OLHEMMFCIDL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OLHEMMFCIDL.IDHIIDONIOL);

	private readonly RepeatedField<OLHEMMFCIDL> LOMMLHFDEBO = new RepeatedField<OLHEMMFCIDL>();

	[DebuggerNonUserCode]
	public static MessageParser<AMKCPIFPJHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessSkillLevelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OLHEMMFCIDL> MDOEPDEILIN => LOMMLHFDEBO;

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
	public AMKCPIFPJHN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AMKCPIFPJHN(AMKCPIFPJHN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AMKCPIFPJHN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AMKCPIFPJHN Clone()
	{
		return new AMKCPIFPJHN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AMKCPIFPJHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(AMKCPIFPJHN FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<OLHEMMFCIDL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
