using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NEIHCFIBCCJ : global::LINLNMOMNGG<IHLEIOAGHII>, IMessage<NEIHCFIBCCJ>, IMessage, IEquatable<NEIHCFIBCCJ>, IDeepCloneable<NEIHCFIBCCJ>
{
	private static readonly MessageParser<NEIHCFIBCCJ> MMNJJHHIGGP = new MessageParser<NEIHCFIBCCJ>(() => new NEIHCFIBCCJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IHLEIOAGHII> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IHLEIOAGHII.IDHIIDONIOL);

	private readonly RepeatedField<IHLEIOAGHII> LOMMLHFDEBO = new RepeatedField<IHLEIOAGHII>();

	[DebuggerNonUserCode]
	public static MessageParser<NEIHCFIBCCJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipBaseSlotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IHLEIOAGHII> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IHLEIOAGHII> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NEIHCFIBCCJ FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as NEIHCFIBCCJ);
	}

	[DebuggerNonUserCode]
	public NEIHCFIBCCJ()
	{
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
	public NEIHCFIBCCJ(NEIHCFIBCCJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NEIHCFIBCCJ Clone()
	{
		return new NEIHCFIBCCJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NEIHCFIBCCJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
