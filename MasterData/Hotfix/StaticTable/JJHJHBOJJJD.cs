using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JJHJHBOJJJD : global::LINLNMOMNGG<OMDLMHGHICJ>, IMessage<JJHJHBOJJJD>, IMessage, IEquatable<JJHJHBOJJJD>, IDeepCloneable<JJHJHBOJJJD>
{
	private static readonly MessageParser<JJHJHBOJJJD> MMNJJHHIGGP = new MessageParser<JJHJHBOJJJD>(() => new JJHJHBOJJJD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OMDLMHGHICJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OMDLMHGHICJ.IDHIIDONIOL);

	private readonly RepeatedField<OMDLMHGHICJ> LOMMLHFDEBO = new RepeatedField<OMDLMHGHICJ>();

	[DebuggerNonUserCode]
	public static MessageParser<JJHJHBOJJJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2CustomerReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OMDLMHGHICJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JJHJHBOJJJD()
	{
	}

	[DebuggerNonUserCode]
	public JJHJHBOJJJD(JJHJHBOJJJD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JJHJHBOJJJD FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJHJHBOJJJD);
	}

	public override RepeatedField<OMDLMHGHICJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JJHJHBOJJJD Clone()
	{
		return new JJHJHBOJJJD(this);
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
	public void MergeFrom(JJHJHBOJJJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
