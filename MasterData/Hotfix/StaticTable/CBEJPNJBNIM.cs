using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CBEJPNJBNIM : global::LINLNMOMNGG<JGJMOJADGNK>, IMessage<CBEJPNJBNIM>, IMessage, IEquatable<CBEJPNJBNIM>, IDeepCloneable<CBEJPNJBNIM>
{
	private static readonly MessageParser<CBEJPNJBNIM> MMNJJHHIGGP = new MessageParser<CBEJPNJBNIM>(() => new CBEJPNJBNIM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JGJMOJADGNK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JGJMOJADGNK.IDHIIDONIOL);

	private readonly RepeatedField<JGJMOJADGNK> LOMMLHFDEBO = new RepeatedField<JGJMOJADGNK>();

	[DebuggerNonUserCode]
	public static MessageParser<CBEJPNJBNIM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsMapRegionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JGJMOJADGNK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<JGJMOJADGNK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBEJPNJBNIM);
	}

	[DebuggerNonUserCode]
	public CBEJPNJBNIM Clone()
	{
		return new CBEJPNJBNIM(this);
	}

	[DebuggerNonUserCode]
	public CBEJPNJBNIM(CBEJPNJBNIM FAGMGGJEEDO)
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
	public bool Equals(CBEJPNJBNIM FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CBEJPNJBNIM()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBEJPNJBNIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
