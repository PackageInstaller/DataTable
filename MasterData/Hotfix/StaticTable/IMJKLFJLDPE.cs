using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IMJKLFJLDPE : global::LINLNMOMNGG<PNENEHKELPM>, IMessage<IMJKLFJLDPE>, IMessage, IEquatable<IMJKLFJLDPE>, IDeepCloneable<IMJKLFJLDPE>
{
	private static readonly MessageParser<IMJKLFJLDPE> MMNJJHHIGGP = new MessageParser<IMJKLFJLDPE>(() => new IMJKLFJLDPE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PNENEHKELPM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PNENEHKELPM.IDHIIDONIOL);

	private readonly RepeatedField<PNENEHKELPM> LOMMLHFDEBO = new RepeatedField<PNENEHKELPM>();

	[DebuggerNonUserCode]
	public static MessageParser<IMJKLFJLDPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportGuildAttributeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PNENEHKELPM> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<PNENEHKELPM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public IMJKLFJLDPE(IMJKLFJLDPE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public IMJKLFJLDPE Clone()
	{
		return new IMJKLFJLDPE(this);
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
	public void MergeFrom(IMJKLFJLDPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IMJKLFJLDPE);
	}

	[DebuggerNonUserCode]
	public IMJKLFJLDPE()
	{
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
	public bool Equals(IMJKLFJLDPE FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
