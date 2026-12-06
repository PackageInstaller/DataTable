using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AAMDMJDGGEA : global::LINLNMOMNGG<AACNJJHLDHM>, IMessage<AAMDMJDGGEA>, IMessage, IEquatable<AAMDMJDGGEA>, IDeepCloneable<AAMDMJDGGEA>
{
	private static readonly MessageParser<AAMDMJDGGEA> MMNJJHHIGGP = new MessageParser<AAMDMJDGGEA>(() => new AAMDMJDGGEA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AACNJJHLDHM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AACNJJHLDHM.IDHIIDONIOL);

	private readonly RepeatedField<AACNJJHLDHM> LOMMLHFDEBO = new RepeatedField<AACNJJHLDHM>();

	[DebuggerNonUserCode]
	public static MessageParser<AAMDMJDGGEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanIngameBuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AACNJJHLDHM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(AAMDMJDGGEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AAMDMJDGGEA Clone()
	{
		return new AAMDMJDGGEA(this);
	}

	[DebuggerNonUserCode]
	public AAMDMJDGGEA()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(AAMDMJDGGEA FAGMGGJEEDO)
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
	public AAMDMJDGGEA(AAMDMJDGGEA FAGMGGJEEDO)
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

	public override RepeatedField<AACNJJHLDHM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAMDMJDGGEA);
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
}
