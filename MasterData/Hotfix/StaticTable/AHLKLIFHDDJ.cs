using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AHLKLIFHDDJ : global::LINLNMOMNGG<ABIBPCLHLLM>, IMessage<AHLKLIFHDDJ>, IMessage, IEquatable<AHLKLIFHDDJ>, IDeepCloneable<AHLKLIFHDDJ>
{
	private static readonly MessageParser<AHLKLIFHDDJ> MMNJJHHIGGP = new MessageParser<AHLKLIFHDDJ>(() => new AHLKLIFHDDJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ABIBPCLHLLM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ABIBPCLHLLM.IDHIIDONIOL);

	private readonly RepeatedField<ABIBPCLHLLM> LOMMLHFDEBO = new RepeatedField<ABIBPCLHLLM>();

	[DebuggerNonUserCode]
	public static MessageParser<AHLKLIFHDDJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ElementPropValueReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ABIBPCLHLLM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHLKLIFHDDJ);
	}

	[DebuggerNonUserCode]
	public AHLKLIFHDDJ(AHLKLIFHDDJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public AHLKLIFHDDJ Clone()
	{
		return new AHLKLIFHDDJ(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(AHLKLIFHDDJ FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AHLKLIFHDDJ()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AHLKLIFHDDJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<ABIBPCLHLLM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
