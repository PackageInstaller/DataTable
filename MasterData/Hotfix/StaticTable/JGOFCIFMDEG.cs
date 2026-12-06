using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JGOFCIFMDEG : global::LINLNMOMNGG<AOKOAENIODH>, IMessage<JGOFCIFMDEG>, IMessage, IEquatable<JGOFCIFMDEG>, IDeepCloneable<JGOFCIFMDEG>
{
	private static readonly MessageParser<JGOFCIFMDEG> MMNJJHHIGGP = new MessageParser<JGOFCIFMDEG>(() => new JGOFCIFMDEG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AOKOAENIODH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AOKOAENIODH.IDHIIDONIOL);

	private readonly RepeatedField<AOKOAENIODH> LOMMLHFDEBO = new RepeatedField<AOKOAENIODH>();

	[DebuggerNonUserCode]
	public static MessageParser<JGOFCIFMDEG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestTargetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AOKOAENIODH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JGOFCIFMDEG Clone()
	{
		return new JGOFCIFMDEG(this);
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
	public JGOFCIFMDEG()
	{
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGOFCIFMDEG);
	}

	[DebuggerNonUserCode]
	public bool Equals(JGOFCIFMDEG FAGMGGJEEDO)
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
	public void MergeFrom(JGOFCIFMDEG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<AOKOAENIODH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JGOFCIFMDEG(JGOFCIFMDEG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
