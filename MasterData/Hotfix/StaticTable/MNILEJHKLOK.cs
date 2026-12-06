using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNILEJHKLOK : global::LINLNMOMNGG<HLHNPKHPMED>, IMessage<MNILEJHKLOK>, IMessage, IEquatable<MNILEJHKLOK>, IDeepCloneable<MNILEJHKLOK>
{
	private static readonly MessageParser<MNILEJHKLOK> MMNJJHHIGGP = new MessageParser<MNILEJHKLOK>(() => new MNILEJHKLOK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HLHNPKHPMED> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HLHNPKHPMED.IDHIIDONIOL);

	private readonly RepeatedField<HLHNPKHPMED> LOMMLHFDEBO = new RepeatedField<HLHNPKHPMED>();

	[DebuggerNonUserCode]
	public static MessageParser<MNILEJHKLOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTechUpgradeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HLHNPKHPMED> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<HLHNPKHPMED> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNILEJHKLOK);
	}

	[DebuggerNonUserCode]
	public MNILEJHKLOK(MNILEJHKLOK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNILEJHKLOK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MNILEJHKLOK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MNILEJHKLOK()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MNILEJHKLOK Clone()
	{
		return new MNILEJHKLOK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
