using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DMPEAAGFOKE : global::LINLNMOMNGG<IIEJHNLNOJF>, IMessage<DMPEAAGFOKE>, IMessage, IEquatable<DMPEAAGFOKE>, IDeepCloneable<DMPEAAGFOKE>
{
	private static readonly MessageParser<DMPEAAGFOKE> MMNJJHHIGGP = new MessageParser<DMPEAAGFOKE>(() => new DMPEAAGFOKE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IIEJHNLNOJF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IIEJHNLNOJF.IDHIIDONIOL);

	private readonly RepeatedField<IIEJHNLNOJF> LOMMLHFDEBO = new RepeatedField<IIEJHNLNOJF>();

	[DebuggerNonUserCode]
	public static MessageParser<DMPEAAGFOKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzQuestModeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IIEJHNLNOJF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DMPEAAGFOKE(DMPEAAGFOKE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public DMPEAAGFOKE()
	{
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
	public bool Equals(DMPEAAGFOKE FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMPEAAGFOKE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DMPEAAGFOKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<IIEJHNLNOJF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DMPEAAGFOKE Clone()
	{
		return new DMPEAAGFOKE(this);
	}
}
