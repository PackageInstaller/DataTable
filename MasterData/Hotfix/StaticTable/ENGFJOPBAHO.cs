using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ENGFJOPBAHO : global::LINLNMOMNGG<FJLEPBIOPKO>, IMessage<ENGFJOPBAHO>, IMessage, IEquatable<ENGFJOPBAHO>, IDeepCloneable<ENGFJOPBAHO>
{
	private static readonly MessageParser<ENGFJOPBAHO> MMNJJHHIGGP = new MessageParser<ENGFJOPBAHO>(() => new ENGFJOPBAHO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FJLEPBIOPKO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FJLEPBIOPKO.IDHIIDONIOL);

	private readonly RepeatedField<FJLEPBIOPKO> LOMMLHFDEBO = new RepeatedField<FJLEPBIOPKO>();

	[DebuggerNonUserCode]
	public static MessageParser<ENGFJOPBAHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTaskListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FJLEPBIOPKO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ENGFJOPBAHO Clone()
	{
		return new ENGFJOPBAHO(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENGFJOPBAHO);
	}

	[DebuggerNonUserCode]
	public bool Equals(ENGFJOPBAHO FAGMGGJEEDO)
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
	public ENGFJOPBAHO(ENGFJOPBAHO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public ENGFJOPBAHO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public void MergeFrom(ENGFJOPBAHO FAGMGGJEEDO)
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

	public override RepeatedField<FJLEPBIOPKO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
}
