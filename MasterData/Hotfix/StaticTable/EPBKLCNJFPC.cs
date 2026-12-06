using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EPBKLCNJFPC : global::LINLNMOMNGG<CPBIPDEPIOA>, IMessage<EPBKLCNJFPC>, IMessage, IEquatable<EPBKLCNJFPC>, IDeepCloneable<EPBKLCNJFPC>
{
	private static readonly MessageParser<EPBKLCNJFPC> MMNJJHHIGGP = new MessageParser<EPBKLCNJFPC>(() => new EPBKLCNJFPC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CPBIPDEPIOA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CPBIPDEPIOA.IDHIIDONIOL);

	private readonly RepeatedField<CPBIPDEPIOA> LOMMLHFDEBO = new RepeatedField<CPBIPDEPIOA>();

	[DebuggerNonUserCode]
	public static MessageParser<EPBKLCNJFPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NrtpvpMatchingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CPBIPDEPIOA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EPBKLCNJFPC Clone()
	{
		return new EPBKLCNJFPC(this);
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
	public bool Equals(EPBKLCNJFPC FAGMGGJEEDO)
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
	public EPBKLCNJFPC()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EPBKLCNJFPC(EPBKLCNJFPC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPBKLCNJFPC);
	}

	public override RepeatedField<CPBIPDEPIOA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPBKLCNJFPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
