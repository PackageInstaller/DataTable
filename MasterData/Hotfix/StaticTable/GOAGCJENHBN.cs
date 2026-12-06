using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GOAGCJENHBN : global::LINLNMOMNGG<FNGNEGKDHFF>, IMessage<GOAGCJENHBN>, IMessage, IEquatable<GOAGCJENHBN>, IDeepCloneable<GOAGCJENHBN>
{
	private static readonly MessageParser<GOAGCJENHBN> MMNJJHHIGGP = new MessageParser<GOAGCJENHBN>(() => new GOAGCJENHBN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FNGNEGKDHFF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FNGNEGKDHFF.IDHIIDONIOL);

	private readonly RepeatedField<FNGNEGKDHFF> LOMMLHFDEBO = new RepeatedField<FNGNEGKDHFF>();

	[DebuggerNonUserCode]
	public static MessageParser<GOAGCJENHBN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FNGNEGKDHFF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GOAGCJENHBN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public GOAGCJENHBN(GOAGCJENHBN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GOAGCJENHBN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GOAGCJENHBN()
	{
	}

	[DebuggerNonUserCode]
	public GOAGCJENHBN Clone()
	{
		return new GOAGCJENHBN(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(GOAGCJENHBN FAGMGGJEEDO)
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

	public override RepeatedField<FNGNEGKDHFF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
