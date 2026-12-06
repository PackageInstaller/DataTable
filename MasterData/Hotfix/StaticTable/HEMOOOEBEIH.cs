using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HEMOOOEBEIH : global::LINLNMOMNGG<KGCDGHEALGI>, IMessage<HEMOOOEBEIH>, IMessage, IEquatable<HEMOOOEBEIH>, IDeepCloneable<HEMOOOEBEIH>
{
	private static readonly MessageParser<HEMOOOEBEIH> MMNJJHHIGGP = new MessageParser<HEMOOOEBEIH>(() => new HEMOOOEBEIH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KGCDGHEALGI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KGCDGHEALGI.IDHIIDONIOL);

	private readonly RepeatedField<KGCDGHEALGI> LOMMLHFDEBO = new RepeatedField<KGCDGHEALGI>();

	[DebuggerNonUserCode]
	public static MessageParser<HEMOOOEBEIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureSystemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KGCDGHEALGI> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(HEMOOOEBEIH FAGMGGJEEDO)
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
	public HEMOOOEBEIH Clone()
	{
		return new HEMOOOEBEIH(this);
	}

	public override RepeatedField<KGCDGHEALGI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public HEMOOOEBEIH()
	{
	}

	[DebuggerNonUserCode]
	public HEMOOOEBEIH(HEMOOOEBEIH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HEMOOOEBEIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HEMOOOEBEIH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
