using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IKCEJHKIFJK : global::LINLNMOMNGG<DNODHNCNPKI>, IMessage<IKCEJHKIFJK>, IMessage, IEquatable<IKCEJHKIFJK>, IDeepCloneable<IKCEJHKIFJK>
{
	private static readonly MessageParser<IKCEJHKIFJK> MMNJJHHIGGP = new MessageParser<IKCEJHKIFJK>(() => new IKCEJHKIFJK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DNODHNCNPKI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DNODHNCNPKI.IDHIIDONIOL);

	private readonly RepeatedField<DNODHNCNPKI> LOMMLHFDEBO = new RepeatedField<DNODHNCNPKI>();

	[DebuggerNonUserCode]
	public static MessageParser<IKCEJHKIFJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessChapterTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DNODHNCNPKI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<DNODHNCNPKI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(IKCEJHKIFJK FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public IKCEJHKIFJK Clone()
	{
		return new IKCEJHKIFJK(this);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKCEJHKIFJK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IKCEJHKIFJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public IKCEJHKIFJK(IKCEJHKIFJK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IKCEJHKIFJK()
	{
	}
}
