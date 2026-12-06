using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FBNGOBPDNKA : global::LINLNMOMNGG<DLDBAFBBOPO>, IMessage<FBNGOBPDNKA>, IMessage, IEquatable<FBNGOBPDNKA>, IDeepCloneable<FBNGOBPDNKA>
{
	private static readonly MessageParser<FBNGOBPDNKA> MMNJJHHIGGP = new MessageParser<FBNGOBPDNKA>(() => new FBNGOBPDNKA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DLDBAFBBOPO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DLDBAFBBOPO.IDHIIDONIOL);

	private readonly RepeatedField<DLDBAFBBOPO> LOMMLHFDEBO = new RepeatedField<DLDBAFBBOPO>();

	[DebuggerNonUserCode]
	public static MessageParser<FBNGOBPDNKA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DLDBAFBBOPO> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<DLDBAFBBOPO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FBNGOBPDNKA);
	}

	[DebuggerNonUserCode]
	public FBNGOBPDNKA Clone()
	{
		return new FBNGOBPDNKA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FBNGOBPDNKA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public FBNGOBPDNKA()
	{
	}

	[DebuggerNonUserCode]
	public FBNGOBPDNKA(FBNGOBPDNKA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(FBNGOBPDNKA FAGMGGJEEDO)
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
}
