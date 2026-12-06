using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BDCBDHPDOOL : global::LINLNMOMNGG<KDBDIANCMJB>, IMessage<BDCBDHPDOOL>, IMessage, IEquatable<BDCBDHPDOOL>, IDeepCloneable<BDCBDHPDOOL>
{
	private static readonly MessageParser<BDCBDHPDOOL> MMNJJHHIGGP = new MessageParser<BDCBDHPDOOL>(() => new BDCBDHPDOOL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KDBDIANCMJB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KDBDIANCMJB.IDHIIDONIOL);

	private readonly RepeatedField<KDBDIANCMJB> LOMMLHFDEBO = new RepeatedField<KDBDIANCMJB>();

	[DebuggerNonUserCode]
	public static MessageParser<BDCBDHPDOOL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportPresetReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KDBDIANCMJB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BDCBDHPDOOL Clone()
	{
		return new BDCBDHPDOOL(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDCBDHPDOOL);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<KDBDIANCMJB> GHMPEKMPECH()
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
	public BDCBDHPDOOL(BDCBDHPDOOL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BDCBDHPDOOL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BDCBDHPDOOL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BDCBDHPDOOL FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
