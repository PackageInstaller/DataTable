using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NJGNNEMHLIE : global::LINLNMOMNGG<JBFOKLHDGGE>, IMessage<NJGNNEMHLIE>, IMessage, IEquatable<NJGNNEMHLIE>, IDeepCloneable<NJGNNEMHLIE>
{
	private static readonly MessageParser<NJGNNEMHLIE> MMNJJHHIGGP = new MessageParser<NJGNNEMHLIE>(() => new NJGNNEMHLIE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JBFOKLHDGGE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JBFOKLHDGGE.IDHIIDONIOL);

	private readonly RepeatedField<JBFOKLHDGGE> LOMMLHFDEBO = new RepeatedField<JBFOKLHDGGE>();

	[DebuggerNonUserCode]
	public static MessageParser<NJGNNEMHLIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarrackInteractReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JBFOKLHDGGE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(NJGNNEMHLIE FAGMGGJEEDO)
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

	public override RepeatedField<JBFOKLHDGGE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJGNNEMHLIE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NJGNNEMHLIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NJGNNEMHLIE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public NJGNNEMHLIE Clone()
	{
		return new NJGNNEMHLIE(this);
	}

	[DebuggerNonUserCode]
	public NJGNNEMHLIE(NJGNNEMHLIE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
}
