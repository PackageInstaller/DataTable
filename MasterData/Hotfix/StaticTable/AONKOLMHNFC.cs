using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AONKOLMHNFC : global::LINLNMOMNGG<CNJMDNEAFPH>, IMessage<AONKOLMHNFC>, IMessage, IEquatable<AONKOLMHNFC>, IDeepCloneable<AONKOLMHNFC>
{
	private static readonly MessageParser<AONKOLMHNFC> MMNJJHHIGGP = new MessageParser<AONKOLMHNFC>(() => new AONKOLMHNFC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CNJMDNEAFPH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CNJMDNEAFPH.IDHIIDONIOL);

	private readonly RepeatedField<CNJMDNEAFPH> LOMMLHFDEBO = new RepeatedField<CNJMDNEAFPH>();

	[DebuggerNonUserCode]
	public static MessageParser<AONKOLMHNFC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeGunPoolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CNJMDNEAFPH> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<CNJMDNEAFPH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AONKOLMHNFC);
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
	public AONKOLMHNFC()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AONKOLMHNFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public AONKOLMHNFC(AONKOLMHNFC FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public AONKOLMHNFC Clone()
	{
		return new AONKOLMHNFC(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(AONKOLMHNFC FAGMGGJEEDO)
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
}
