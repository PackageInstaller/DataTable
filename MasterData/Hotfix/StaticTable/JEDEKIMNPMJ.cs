using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JEDEKIMNPMJ : global::LINLNMOMNGG<MLMEIPLHCFE>, IMessage<JEDEKIMNPMJ>, IMessage, IEquatable<JEDEKIMNPMJ>, IDeepCloneable<JEDEKIMNPMJ>
{
	private static readonly MessageParser<JEDEKIMNPMJ> MMNJJHHIGGP = new MessageParser<JEDEKIMNPMJ>(() => new JEDEKIMNPMJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MLMEIPLHCFE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MLMEIPLHCFE.IDHIIDONIOL);

	private readonly RepeatedField<MLMEIPLHCFE> LOMMLHFDEBO = new RepeatedField<MLMEIPLHCFE>();

	[DebuggerNonUserCode]
	public static MessageParser<JEDEKIMNPMJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MLMEIPLHCFE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JEDEKIMNPMJ Clone()
	{
		return new JEDEKIMNPMJ(this);
	}

	public override RepeatedField<MLMEIPLHCFE> GHMPEKMPECH()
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
	public bool Equals(JEDEKIMNPMJ FAGMGGJEEDO)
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
	public JEDEKIMNPMJ(JEDEKIMNPMJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JEDEKIMNPMJ);
	}

	[DebuggerNonUserCode]
	public JEDEKIMNPMJ()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JEDEKIMNPMJ FAGMGGJEEDO)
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
