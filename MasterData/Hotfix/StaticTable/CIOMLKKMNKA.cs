using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CIOMLKKMNKA : global::LINLNMOMNGG<FFILLMLEFHB>, IMessage<CIOMLKKMNKA>, IMessage, IEquatable<CIOMLKKMNKA>, IDeepCloneable<CIOMLKKMNKA>
{
	private static readonly MessageParser<CIOMLKKMNKA> MMNJJHHIGGP = new MessageParser<CIOMLKKMNKA>(() => new CIOMLKKMNKA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FFILLMLEFHB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FFILLMLEFHB.IDHIIDONIOL);

	private readonly RepeatedField<FFILLMLEFHB> LOMMLHFDEBO = new RepeatedField<FFILLMLEFHB>();

	[DebuggerNonUserCode]
	public static MessageParser<CIOMLKKMNKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeOpeningSelectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FFILLMLEFHB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIOMLKKMNKA);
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(CIOMLKKMNKA FAGMGGJEEDO)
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
	public CIOMLKKMNKA Clone()
	{
		return new CIOMLKKMNKA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CIOMLKKMNKA FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CIOMLKKMNKA(CIOMLKKMNKA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public CIOMLKKMNKA()
	{
	}

	public override RepeatedField<FFILLMLEFHB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
