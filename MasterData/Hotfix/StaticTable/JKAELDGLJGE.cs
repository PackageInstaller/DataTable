using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JKAELDGLJGE : global::LINLNMOMNGG<FFBBIJDNCNP>, IMessage<JKAELDGLJGE>, IMessage, IEquatable<JKAELDGLJGE>, IDeepCloneable<JKAELDGLJGE>
{
	private static readonly MessageParser<JKAELDGLJGE> MMNJJHHIGGP = new MessageParser<JKAELDGLJGE>(() => new JKAELDGLJGE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FFBBIJDNCNP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FFBBIJDNCNP.IDHIIDONIOL);

	private readonly RepeatedField<FFBBIJDNCNP> LOMMLHFDEBO = new RepeatedField<FFBBIJDNCNP>();

	[DebuggerNonUserCode]
	public static MessageParser<JKAELDGLJGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsExclusiveWeaponTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FFBBIJDNCNP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JKAELDGLJGE Clone()
	{
		return new JKAELDGLJGE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKAELDGLJGE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JKAELDGLJGE(JKAELDGLJGE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<FFBBIJDNCNP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKAELDGLJGE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JKAELDGLJGE FAGMGGJEEDO)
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
	public JKAELDGLJGE()
	{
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
}
