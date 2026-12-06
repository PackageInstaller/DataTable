using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLMEMAOMGCE : global::LINLNMOMNGG<NOBEHBMPDFB>, IMessage<MLMEMAOMGCE>, IMessage, IEquatable<MLMEMAOMGCE>, IDeepCloneable<MLMEMAOMGCE>
{
	private static readonly MessageParser<MLMEMAOMGCE> MMNJJHHIGGP = new MessageParser<MLMEMAOMGCE>(() => new MLMEMAOMGCE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NOBEHBMPDFB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NOBEHBMPDFB.IDHIIDONIOL);

	private readonly RepeatedField<NOBEHBMPDFB> LOMMLHFDEBO = new RepeatedField<NOBEHBMPDFB>();

	[DebuggerNonUserCode]
	public static MessageParser<MLMEMAOMGCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SoundRangeEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NOBEHBMPDFB> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<NOBEHBMPDFB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MLMEMAOMGCE(MLMEMAOMGCE FAGMGGJEEDO)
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
	public void MergeFrom(MLMEMAOMGCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public MLMEMAOMGCE Clone()
	{
		return new MLMEMAOMGCE(this);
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLMEMAOMGCE);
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
	public MLMEMAOMGCE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(MLMEMAOMGCE FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
