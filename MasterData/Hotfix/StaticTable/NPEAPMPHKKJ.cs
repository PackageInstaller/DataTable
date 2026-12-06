using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NPEAPMPHKKJ : global::LINLNMOMNGG<LLAIJEBBHED>, IMessage<NPEAPMPHKKJ>, IMessage, IEquatable<NPEAPMPHKKJ>, IDeepCloneable<NPEAPMPHKKJ>
{
	private static readonly MessageParser<NPEAPMPHKKJ> MMNJJHHIGGP = new MessageParser<NPEAPMPHKKJ>(() => new NPEAPMPHKKJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LLAIJEBBHED> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LLAIJEBBHED.IDHIIDONIOL);

	private readonly RepeatedField<LLAIJEBBHED> LOMMLHFDEBO = new RepeatedField<LLAIJEBBHED>();

	[DebuggerNonUserCode]
	public static MessageParser<NPEAPMPHKKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTechUpgradeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LLAIJEBBHED> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<LLAIJEBBHED> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public NPEAPMPHKKJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NPEAPMPHKKJ(NPEAPMPHKKJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NPEAPMPHKKJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(NPEAPMPHKKJ FAGMGGJEEDO)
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
	public NPEAPMPHKKJ Clone()
	{
		return new NPEAPMPHKKJ(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NPEAPMPHKKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
