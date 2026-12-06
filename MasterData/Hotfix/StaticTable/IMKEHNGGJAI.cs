using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMKEHNGGJAI : global::LINLNMOMNGG<CLCJGFIDCEL>, IMessage<IMKEHNGGJAI>, IMessage, IEquatable<IMKEHNGGJAI>, IDeepCloneable<IMKEHNGGJAI>
{
	private static readonly MessageParser<IMKEHNGGJAI> MMNJJHHIGGP = new MessageParser<IMKEHNGGJAI>(() => new IMKEHNGGJAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CLCJGFIDCEL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CLCJGFIDCEL.IDHIIDONIOL);

	private readonly RepeatedField<CLCJGFIDCEL> LOMMLHFDEBO = new RepeatedField<CLCJGFIDCEL>();

	[DebuggerNonUserCode]
	public static MessageParser<IMKEHNGGJAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExclusiveWeaponAttachmentReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CLCJGFIDCEL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<CLCJGFIDCEL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMKEHNGGJAI);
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
	public IMKEHNGGJAI Clone()
	{
		return new IMKEHNGGJAI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IMKEHNGGJAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public IMKEHNGGJAI(IMKEHNGGJAI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IMKEHNGGJAI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IMKEHNGGJAI FAGMGGJEEDO)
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
}
