using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ANAJJDEAPLI : global::LINLNMOMNGG<EBOIADEPIHP>, IMessage<ANAJJDEAPLI>, IMessage, IEquatable<ANAJJDEAPLI>, IDeepCloneable<ANAJJDEAPLI>
{
	private static readonly MessageParser<ANAJJDEAPLI> MMNJJHHIGGP = new MessageParser<ANAJJDEAPLI>(() => new ANAJJDEAPLI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EBOIADEPIHP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EBOIADEPIHP.IDHIIDONIOL);

	private readonly RepeatedField<EBOIADEPIHP> LOMMLHFDEBO = new RepeatedField<EBOIADEPIHP>();

	[DebuggerNonUserCode]
	public static MessageParser<ANAJJDEAPLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IwannaMissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EBOIADEPIHP> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(ANAJJDEAPLI FAGMGGJEEDO)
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

	public override RepeatedField<EBOIADEPIHP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ANAJJDEAPLI Clone()
	{
		return new ANAJJDEAPLI(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANAJJDEAPLI);
	}

	[DebuggerNonUserCode]
	public ANAJJDEAPLI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ANAJJDEAPLI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public ANAJJDEAPLI(ANAJJDEAPLI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
