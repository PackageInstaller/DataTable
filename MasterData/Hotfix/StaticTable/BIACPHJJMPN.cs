using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BIACPHJJMPN : global::LINLNMOMNGG<LEPDNFFINIH>, IMessage<BIACPHJJMPN>, IMessage, IEquatable<BIACPHJJMPN>, IDeepCloneable<BIACPHJJMPN>
{
	private static readonly MessageParser<BIACPHJJMPN> MMNJJHHIGGP = new MessageParser<BIACPHJJMPN>(() => new BIACPHJJMPN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LEPDNFFINIH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LEPDNFFINIH.IDHIIDONIOL);

	private readonly RepeatedField<LEPDNFFINIH> LOMMLHFDEBO = new RepeatedField<LEPDNFFINIH>();

	[DebuggerNonUserCode]
	public static MessageParser<BIACPHJJMPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzActivityPhaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LEPDNFFINIH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BIACPHJJMPN()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BIACPHJJMPN FAGMGGJEEDO)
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
	public BIACPHJJMPN(BIACPHJJMPN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public BIACPHJJMPN Clone()
	{
		return new BIACPHJJMPN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIACPHJJMPN);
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
	public void MergeFrom(BIACPHJJMPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<LEPDNFFINIH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
