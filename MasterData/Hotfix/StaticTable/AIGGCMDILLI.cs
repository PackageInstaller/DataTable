using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AIGGCMDILLI : global::LINLNMOMNGG<BJCCDKFBOBG>, IMessage<AIGGCMDILLI>, IMessage, IEquatable<AIGGCMDILLI>, IDeepCloneable<AIGGCMDILLI>
{
	private static readonly MessageParser<AIGGCMDILLI> MMNJJHHIGGP = new MessageParser<AIGGCMDILLI>(() => new AIGGCMDILLI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BJCCDKFBOBG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BJCCDKFBOBG.IDHIIDONIOL);

	private readonly RepeatedField<BJCCDKFBOBG> LOMMLHFDEBO = new RepeatedField<BJCCDKFBOBG>();

	[DebuggerNonUserCode]
	public static MessageParser<AIGGCMDILLI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeChipitemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BJCCDKFBOBG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AIGGCMDILLI Clone()
	{
		return new AIGGCMDILLI(this);
	}

	[DebuggerNonUserCode]
	public AIGGCMDILLI(AIGGCMDILLI FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIGGCMDILLI);
	}

	[DebuggerNonUserCode]
	public AIGGCMDILLI()
	{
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

	[DebuggerNonUserCode]
	public void MergeFrom(AIGGCMDILLI FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AIGGCMDILLI FAGMGGJEEDO)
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

	public override RepeatedField<BJCCDKFBOBG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
