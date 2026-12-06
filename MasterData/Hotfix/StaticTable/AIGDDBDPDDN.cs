using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AIGDDBDPDDN : global::LINLNMOMNGG<KLFKONLGJND>, IMessage<AIGDDBDPDDN>, IMessage, IEquatable<AIGDDBDPDDN>, IDeepCloneable<AIGDDBDPDDN>
{
	private static readonly MessageParser<AIGDDBDPDDN> MMNJJHHIGGP = new MessageParser<AIGDDBDPDDN>(() => new AIGDDBDPDDN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KLFKONLGJND> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KLFKONLGJND.IDHIIDONIOL);

	private readonly RepeatedField<KLFKONLGJND> LOMMLHFDEBO = new RepeatedField<KLFKONLGJND>();

	[DebuggerNonUserCode]
	public static MessageParser<AIGDDBDPDDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NPCstatementReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KLFKONLGJND> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(AIGDDBDPDDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<KLFKONLGJND> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AIGDDBDPDDN FAGMGGJEEDO)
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
	public AIGDDBDPDDN Clone()
	{
		return new AIGDDBDPDDN(this);
	}

	[DebuggerNonUserCode]
	public AIGDDBDPDDN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIGDDBDPDDN);
	}

	[DebuggerNonUserCode]
	public AIGDDBDPDDN(AIGDDBDPDDN FAGMGGJEEDO)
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
}
