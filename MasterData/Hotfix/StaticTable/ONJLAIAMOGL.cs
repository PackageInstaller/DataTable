using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONJLAIAMOGL : global::LINLNMOMNGG<CMEPIAILFAA>, IMessage<ONJLAIAMOGL>, IMessage, IEquatable<ONJLAIAMOGL>, IDeepCloneable<ONJLAIAMOGL>
{
	private static readonly MessageParser<ONJLAIAMOGL> MMNJJHHIGGP = new MessageParser<ONJLAIAMOGL>(() => new ONJLAIAMOGL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CMEPIAILFAA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CMEPIAILFAA.IDHIIDONIOL);

	private readonly RepeatedField<CMEPIAILFAA> LOMMLHFDEBO = new RepeatedField<CMEPIAILFAA>();

	[DebuggerNonUserCode]
	public static MessageParser<ONJLAIAMOGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyBedroomTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CMEPIAILFAA> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONJLAIAMOGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public ONJLAIAMOGL Clone()
	{
		return new ONJLAIAMOGL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ONJLAIAMOGL()
	{
	}

	[DebuggerNonUserCode]
	public ONJLAIAMOGL(ONJLAIAMOGL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<CMEPIAILFAA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONJLAIAMOGL);
	}

	[DebuggerNonUserCode]
	public bool Equals(ONJLAIAMOGL FAGMGGJEEDO)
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
