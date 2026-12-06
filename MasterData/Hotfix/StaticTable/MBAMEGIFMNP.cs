using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MBAMEGIFMNP : global::LINLNMOMNGG<IIPNIKLEMEM>, IMessage<MBAMEGIFMNP>, IMessage, IEquatable<MBAMEGIFMNP>, IDeepCloneable<MBAMEGIFMNP>
{
	private static readonly MessageParser<MBAMEGIFMNP> MMNJJHHIGGP = new MessageParser<MBAMEGIFMNP>(() => new MBAMEGIFMNP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IIPNIKLEMEM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IIPNIKLEMEM.IDHIIDONIOL);

	private readonly RepeatedField<IIPNIKLEMEM> LOMMLHFDEBO = new RepeatedField<IIPNIKLEMEM>();

	[DebuggerNonUserCode]
	public static MessageParser<MBAMEGIFMNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IIPNIKLEMEM> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IIPNIKLEMEM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(MBAMEGIFMNP FAGMGGJEEDO)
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
	public MBAMEGIFMNP(MBAMEGIFMNP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MBAMEGIFMNP()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MBAMEGIFMNP Clone()
	{
		return new MBAMEGIFMNP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MBAMEGIFMNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MBAMEGIFMNP);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
