using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GNCFIMJPBDG : global::LINLNMOMNGG<JBJGIOKFECL>, IMessage<GNCFIMJPBDG>, IMessage, IEquatable<GNCFIMJPBDG>, IDeepCloneable<GNCFIMJPBDG>
{
	private static readonly MessageParser<GNCFIMJPBDG> MMNJJHHIGGP = new MessageParser<GNCFIMJPBDG>(() => new GNCFIMJPBDG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JBJGIOKFECL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JBJGIOKFECL.IDHIIDONIOL);

	private readonly RepeatedField<JBJGIOKFECL> LOMMLHFDEBO = new RepeatedField<JBJGIOKFECL>();

	[DebuggerNonUserCode]
	public static MessageParser<GNCFIMJPBDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleIndexReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JBJGIOKFECL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GNCFIMJPBDG()
	{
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GNCFIMJPBDG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GNCFIMJPBDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<JBJGIOKFECL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(GNCFIMJPBDG FAGMGGJEEDO)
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
	public GNCFIMJPBDG Clone()
	{
		return new GNCFIMJPBDG(this);
	}

	[DebuggerNonUserCode]
	public GNCFIMJPBDG(GNCFIMJPBDG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
