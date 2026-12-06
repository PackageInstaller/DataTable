using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GJBKNALECCI : global::LINLNMOMNGG<ENGFPOPDPIL>, IMessage<GJBKNALECCI>, IMessage, IEquatable<GJBKNALECCI>, IDeepCloneable<GJBKNALECCI>
{
	private static readonly MessageParser<GJBKNALECCI> MMNJJHHIGGP = new MessageParser<GJBKNALECCI>(() => new GJBKNALECCI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ENGFPOPDPIL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ENGFPOPDPIL.IDHIIDONIOL);

	private readonly RepeatedField<ENGFPOPDPIL> LOMMLHFDEBO = new RepeatedField<ENGFPOPDPIL>();

	[DebuggerNonUserCode]
	public static MessageParser<GJBKNALECCI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspBuffReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ENGFPOPDPIL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GJBKNALECCI(GJBKNALECCI FAGMGGJEEDO)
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
	public bool Equals(GJBKNALECCI FAGMGGJEEDO)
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
	public GJBKNALECCI Clone()
	{
		return new GJBKNALECCI(this);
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
	public void MergeFrom(GJBKNALECCI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<ENGFPOPDPIL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJBKNALECCI);
	}

	[DebuggerNonUserCode]
	public GJBKNALECCI()
	{
	}
}
