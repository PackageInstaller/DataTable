using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNFLAHHDBGE : global::LINLNMOMNGG<GBBGALKHGAE>, IMessage<MNFLAHHDBGE>, IMessage, IEquatable<MNFLAHHDBGE>, IDeepCloneable<MNFLAHHDBGE>
{
	private static readonly MessageParser<MNFLAHHDBGE> MMNJJHHIGGP = new MessageParser<MNFLAHHDBGE>(() => new MNFLAHHDBGE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GBBGALKHGAE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GBBGALKHGAE.IDHIIDONIOL);

	private readonly RepeatedField<GBBGALKHGAE> LOMMLHFDEBO = new RepeatedField<GBBGALKHGAE>();

	[DebuggerNonUserCode]
	public static MessageParser<MNFLAHHDBGE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleUnlockReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GBBGALKHGAE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public MNFLAHHDBGE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MNFLAHHDBGE FAGMGGJEEDO)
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
	public MNFLAHHDBGE Clone()
	{
		return new MNFLAHHDBGE(this);
	}

	[DebuggerNonUserCode]
	public MNFLAHHDBGE(MNFLAHHDBGE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<GBBGALKHGAE> GHMPEKMPECH()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNFLAHHDBGE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNFLAHHDBGE FAGMGGJEEDO)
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
}
