using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHIAHDNGPLI : global::LINLNMOMNGG<GBPBKGDMPIM>, IMessage<CHIAHDNGPLI>, IMessage, IEquatable<CHIAHDNGPLI>, IDeepCloneable<CHIAHDNGPLI>
{
	private static readonly MessageParser<CHIAHDNGPLI> MMNJJHHIGGP = new MessageParser<CHIAHDNGPLI>(() => new CHIAHDNGPLI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GBPBKGDMPIM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GBPBKGDMPIM.IDHIIDONIOL);

	private readonly RepeatedField<GBPBKGDMPIM> LOMMLHFDEBO = new RepeatedField<GBPBKGDMPIM>();

	[DebuggerNonUserCode]
	public static MessageParser<CHIAHDNGPLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TaskListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GBPBKGDMPIM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CHIAHDNGPLI(CHIAHDNGPLI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<GBPBKGDMPIM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public CHIAHDNGPLI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CHIAHDNGPLI FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as CHIAHDNGPLI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CHIAHDNGPLI Clone()
	{
		return new CHIAHDNGPLI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHIAHDNGPLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
