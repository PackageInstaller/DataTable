using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LFCBONKMDOK : global::LINLNMOMNGG<EOGNKJGOLKP>, IMessage<LFCBONKMDOK>, IMessage, IEquatable<LFCBONKMDOK>, IDeepCloneable<LFCBONKMDOK>
{
	private static readonly MessageParser<LFCBONKMDOK> MMNJJHHIGGP = new MessageParser<LFCBONKMDOK>(() => new LFCBONKMDOK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EOGNKJGOLKP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EOGNKJGOLKP.IDHIIDONIOL);

	private readonly RepeatedField<EOGNKJGOLKP> LOMMLHFDEBO = new RepeatedField<EOGNKJGOLKP>();

	[DebuggerNonUserCode]
	public static MessageParser<LFCBONKMDOK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackBpTaskGoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EOGNKJGOLKP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LFCBONKMDOK(LFCBONKMDOK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LFCBONKMDOK);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<EOGNKJGOLKP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LFCBONKMDOK Clone()
	{
		return new LFCBONKMDOK(this);
	}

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
	public void MergeFrom(LFCBONKMDOK FAGMGGJEEDO)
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
	public LFCBONKMDOK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LFCBONKMDOK FAGMGGJEEDO)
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
}
