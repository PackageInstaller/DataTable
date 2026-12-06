using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NCKDJBEHPNO : global::LINLNMOMNGG<IFGMHAGOFKL>, IMessage<NCKDJBEHPNO>, IMessage, IEquatable<NCKDJBEHPNO>, IDeepCloneable<NCKDJBEHPNO>
{
	private static readonly MessageParser<NCKDJBEHPNO> MMNJJHHIGGP = new MessageParser<NCKDJBEHPNO>(() => new NCKDJBEHPNO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IFGMHAGOFKL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IFGMHAGOFKL.IDHIIDONIOL);

	private readonly RepeatedField<IFGMHAGOFKL> LOMMLHFDEBO = new RepeatedField<IFGMHAGOFKL>();

	[DebuggerNonUserCode]
	public static MessageParser<NCKDJBEHPNO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyInterLimitedByInterTypeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IFGMHAGOFKL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(NCKDJBEHPNO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NCKDJBEHPNO(NCKDJBEHPNO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NCKDJBEHPNO Clone()
	{
		return new NCKDJBEHPNO(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NCKDJBEHPNO);
	}

	public override RepeatedField<IFGMHAGOFKL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public NCKDJBEHPNO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NCKDJBEHPNO FAGMGGJEEDO)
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
}
