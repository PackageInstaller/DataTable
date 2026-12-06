using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KABHNDIHOPH : global::LINLNMOMNGG<EPJBJKIBECE>, IMessage<KABHNDIHOPH>, IMessage, IEquatable<KABHNDIHOPH>, IDeepCloneable<KABHNDIHOPH>
{
	private static readonly MessageParser<KABHNDIHOPH> MMNJJHHIGGP = new MessageParser<KABHNDIHOPH>(() => new KABHNDIHOPH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EPJBJKIBECE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EPJBJKIBECE.IDHIIDONIOL);

	private readonly RepeatedField<EPJBJKIBECE> LOMMLHFDEBO = new RepeatedField<EPJBJKIBECE>();

	[DebuggerNonUserCode]
	public static MessageParser<KABHNDIHOPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RubyShopReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EPJBJKIBECE> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<EPJBJKIBECE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KABHNDIHOPH);
	}

	[DebuggerNonUserCode]
	public bool Equals(KABHNDIHOPH FAGMGGJEEDO)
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
	public KABHNDIHOPH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public KABHNDIHOPH(KABHNDIHOPH FAGMGGJEEDO)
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
	public KABHNDIHOPH Clone()
	{
		return new KABHNDIHOPH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KABHNDIHOPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
