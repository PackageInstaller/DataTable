using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PBAOAJAMMFE : global::LINLNMOMNGG<NCDCANOJEDJ>, IMessage<PBAOAJAMMFE>, IMessage, IEquatable<PBAOAJAMMFE>, IDeepCloneable<PBAOAJAMMFE>
{
	private static readonly MessageParser<PBAOAJAMMFE> MMNJJHHIGGP = new MessageParser<PBAOAJAMMFE>(() => new PBAOAJAMMFE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCDCANOJEDJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCDCANOJEDJ.IDHIIDONIOL);

	private readonly RepeatedField<NCDCANOJEDJ> LOMMLHFDEBO = new RepeatedField<NCDCANOJEDJ>();

	[DebuggerNonUserCode]
	public static MessageParser<PBAOAJAMMFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsTriggerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCDCANOJEDJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(PBAOAJAMMFE FAGMGGJEEDO)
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

	public override RepeatedField<NCDCANOJEDJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PBAOAJAMMFE Clone()
	{
		return new PBAOAJAMMFE(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PBAOAJAMMFE(PBAOAJAMMFE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PBAOAJAMMFE()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBAOAJAMMFE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBAOAJAMMFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
