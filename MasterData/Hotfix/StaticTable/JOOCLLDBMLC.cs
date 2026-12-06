using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JOOCLLDBMLC : global::LINLNMOMNGG<PHJLMNOALBH>, IMessage<JOOCLLDBMLC>, IMessage, IEquatable<JOOCLLDBMLC>, IDeepCloneable<JOOCLLDBMLC>
{
	private static readonly MessageParser<JOOCLLDBMLC> MMNJJHHIGGP = new MessageParser<JOOCLLDBMLC>(() => new JOOCLLDBMLC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PHJLMNOALBH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PHJLMNOALBH.IDHIIDONIOL);

	private readonly RepeatedField<PHJLMNOALBH> LOMMLHFDEBO = new RepeatedField<PHJLMNOALBH>();

	[DebuggerNonUserCode]
	public static MessageParser<JOOCLLDBMLC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAisysAssaultCommonReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PHJLMNOALBH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JOOCLLDBMLC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<PHJLMNOALBH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(JOOCLLDBMLC FAGMGGJEEDO)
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
	public JOOCLLDBMLC Clone()
	{
		return new JOOCLLDBMLC(this);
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
	public JOOCLLDBMLC(JOOCLLDBMLC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOOCLLDBMLC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JOOCLLDBMLC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
