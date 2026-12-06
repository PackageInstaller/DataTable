using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IEMOEMOGKKO : global::LINLNMOMNGG<JBBLHKOHMPF>, IMessage<IEMOEMOGKKO>, IMessage, IEquatable<IEMOEMOGKKO>, IDeepCloneable<IEMOEMOGKKO>
{
	private static readonly MessageParser<IEMOEMOGKKO> MMNJJHHIGGP = new MessageParser<IEMOEMOGKKO>(() => new IEMOEMOGKKO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JBBLHKOHMPF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JBBLHKOHMPF.IDHIIDONIOL);

	private readonly RepeatedField<JBBLHKOHMPF> LOMMLHFDEBO = new RepeatedField<JBBLHKOHMPF>();

	[DebuggerNonUserCode]
	public static MessageParser<IEMOEMOGKKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NMoodDefinitionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JBBLHKOHMPF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(IEMOEMOGKKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEMOEMOGKKO);
	}

	[DebuggerNonUserCode]
	public IEMOEMOGKKO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(IEMOEMOGKKO FAGMGGJEEDO)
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
	public IEMOEMOGKKO Clone()
	{
		return new IEMOEMOGKKO(this);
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
	public override string ToString()
	{
		return string.Empty;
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

	public override RepeatedField<JBBLHKOHMPF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IEMOEMOGKKO(IEMOEMOGKKO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
