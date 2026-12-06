using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHNACKKLEKE : global::LINLNMOMNGG<KHLHEMECDPM>, IMessage<CHNACKKLEKE>, IMessage, IEquatable<CHNACKKLEKE>, IDeepCloneable<CHNACKKLEKE>
{
	private static readonly MessageParser<CHNACKKLEKE> MMNJJHHIGGP = new MessageParser<CHNACKKLEKE>(() => new CHNACKKLEKE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KHLHEMECDPM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KHLHEMECDPM.IDHIIDONIOL);

	private readonly RepeatedField<KHLHEMECDPM> LOMMLHFDEBO = new RepeatedField<KHLHEMECDPM>();

	[DebuggerNonUserCode]
	public static MessageParser<CHNACKKLEKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreGoodReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KHLHEMECDPM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public CHNACKKLEKE(CHNACKKLEKE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(CHNACKKLEKE FAGMGGJEEDO)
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
	public CHNACKKLEKE()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CHNACKKLEKE Clone()
	{
		return new CHNACKKLEKE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHNACKKLEKE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHNACKKLEKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<KHLHEMECDPM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
