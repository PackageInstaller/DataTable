using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EGEOCCBGNKD : global::LINLNMOMNGG<FGBAOCEIGOG>, IMessage<EGEOCCBGNKD>, IMessage, IEquatable<EGEOCCBGNKD>, IDeepCloneable<EGEOCCBGNKD>
{
	private static readonly MessageParser<EGEOCCBGNKD> MMNJJHHIGGP = new MessageParser<EGEOCCBGNKD>(() => new EGEOCCBGNKD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FGBAOCEIGOG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FGBAOCEIGOG.IDHIIDONIOL);

	private readonly RepeatedField<FGBAOCEIGOG> LOMMLHFDEBO = new RepeatedField<FGBAOCEIGOG>();

	[DebuggerNonUserCode]
	public static MessageParser<EGEOCCBGNKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameCReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FGBAOCEIGOG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public EGEOCCBGNKD(EGEOCCBGNKD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public EGEOCCBGNKD()
	{
	}

	[DebuggerNonUserCode]
	public EGEOCCBGNKD Clone()
	{
		return new EGEOCCBGNKD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EGEOCCBGNKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<FGBAOCEIGOG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(EGEOCCBGNKD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGEOCCBGNKD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
}
