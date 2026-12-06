using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGNBGOEONBM : global::LINLNMOMNGG<FAOEEJDPKPM>, IMessage<PGNBGOEONBM>, IMessage, IEquatable<PGNBGOEONBM>, IDeepCloneable<PGNBGOEONBM>
{
	private static readonly MessageParser<PGNBGOEONBM> MMNJJHHIGGP = new MessageParser<PGNBGOEONBM>(() => new PGNBGOEONBM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FAOEEJDPKPM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FAOEEJDPKPM.IDHIIDONIOL);

	private readonly RepeatedField<FAOEEJDPKPM> LOMMLHFDEBO = new RepeatedField<FAOEEJDPKPM>();

	[DebuggerNonUserCode]
	public static MessageParser<PGNBGOEONBM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UnderCombatTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FAOEEJDPKPM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(PGNBGOEONBM FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as PGNBGOEONBM);
	}

	[DebuggerNonUserCode]
	public PGNBGOEONBM()
	{
	}

	[DebuggerNonUserCode]
	public PGNBGOEONBM Clone()
	{
		return new PGNBGOEONBM(this);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PGNBGOEONBM(PGNBGOEONBM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGNBGOEONBM FAGMGGJEEDO)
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

	public override RepeatedField<FAOEEJDPKPM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
