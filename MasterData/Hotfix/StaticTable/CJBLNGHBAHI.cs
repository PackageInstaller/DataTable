using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CJBLNGHBAHI : global::LINLNMOMNGG<CDJCMGNOEGP>, IMessage<CJBLNGHBAHI>, IMessage, IEquatable<CJBLNGHBAHI>, IDeepCloneable<CJBLNGHBAHI>
{
	private static readonly MessageParser<CJBLNGHBAHI> MMNJJHHIGGP = new MessageParser<CJBLNGHBAHI>(() => new CJBLNGHBAHI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CDJCMGNOEGP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CDJCMGNOEGP.IDHIIDONIOL);

	private readonly RepeatedField<CDJCMGNOEGP> LOMMLHFDEBO = new RepeatedField<CDJCMGNOEGP>();

	[DebuggerNonUserCode]
	public static MessageParser<CJBLNGHBAHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ShortcutKeyReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CDJCMGNOEGP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(CJBLNGHBAHI FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public CJBLNGHBAHI Clone()
	{
		return new CJBLNGHBAHI(this);
	}

	[DebuggerNonUserCode]
	public CJBLNGHBAHI()
	{
	}

	[DebuggerNonUserCode]
	public CJBLNGHBAHI(CJBLNGHBAHI FAGMGGJEEDO)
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
	public void MergeFrom(CJBLNGHBAHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<CDJCMGNOEGP> GHMPEKMPECH()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJBLNGHBAHI);
	}
}
