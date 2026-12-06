using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BEEJHOPEPMG : global::LINLNMOMNGG<DGPFFLHFHMA>, IMessage<BEEJHOPEPMG>, IMessage, IEquatable<BEEJHOPEPMG>, IDeepCloneable<BEEJHOPEPMG>
{
	private static readonly MessageParser<BEEJHOPEPMG> MMNJJHHIGGP = new MessageParser<BEEJHOPEPMG>(() => new BEEJHOPEPMG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DGPFFLHFHMA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DGPFFLHFHMA.IDHIIDONIOL);

	private readonly RepeatedField<DGPFFLHFHMA> LOMMLHFDEBO = new RepeatedField<DGPFFLHFHMA>();

	[DebuggerNonUserCode]
	public static MessageParser<BEEJHOPEPMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GameplayRegularReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DGPFFLHFHMA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BEEJHOPEPMG()
	{
	}

	public override RepeatedField<DGPFFLHFHMA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
		return Equals(FAGMGGJEEDO as BEEJHOPEPMG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BEEJHOPEPMG(BEEJHOPEPMG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(BEEJHOPEPMG FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BEEJHOPEPMG Clone()
	{
		return new BEEJHOPEPMG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BEEJHOPEPMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
