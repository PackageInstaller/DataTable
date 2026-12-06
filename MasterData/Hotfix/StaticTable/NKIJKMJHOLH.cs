using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NKIJKMJHOLH : global::LINLNMOMNGG<ABOBLCKFCBA>, IMessage<NKIJKMJHOLH>, IMessage, IEquatable<NKIJKMJHOLH>, IDeepCloneable<NKIJKMJHOLH>
{
	private static readonly MessageParser<NKIJKMJHOLH> MMNJJHHIGGP = new MessageParser<NKIJKMJHOLH>(() => new NKIJKMJHOLH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ABOBLCKFCBA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ABOBLCKFCBA.IDHIIDONIOL);

	private readonly RepeatedField<ABOBLCKFCBA> LOMMLHFDEBO = new RepeatedField<ABOBLCKFCBA>();

	[DebuggerNonUserCode]
	public static MessageParser<NKIJKMJHOLH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventFreeSkinSpecialHintReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ABOBLCKFCBA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NKIJKMJHOLH(NKIJKMJHOLH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public NKIJKMJHOLH Clone()
	{
		return new NKIJKMJHOLH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NKIJKMJHOLH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NKIJKMJHOLH FAGMGGJEEDO)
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

	public override RepeatedField<ABOBLCKFCBA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NKIJKMJHOLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NKIJKMJHOLH);
	}
}
