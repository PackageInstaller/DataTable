using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KIIOAJLDBID : global::LINLNMOMNGG<IDEBGNEEBJG>, IMessage<KIIOAJLDBID>, IMessage, IEquatable<KIIOAJLDBID>, IDeepCloneable<KIIOAJLDBID>
{
	private static readonly MessageParser<KIIOAJLDBID> MMNJJHHIGGP = new MessageParser<KIIOAJLDBID>(() => new KIIOAJLDBID());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IDEBGNEEBJG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IDEBGNEEBJG.IDHIIDONIOL);

	private readonly RepeatedField<IDEBGNEEBJG> LOMMLHFDEBO = new RepeatedField<IDEBGNEEBJG>();

	[DebuggerNonUserCode]
	public static MessageParser<KIIOAJLDBID> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzLoadingTipsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IDEBGNEEBJG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KIIOAJLDBID Clone()
	{
		return new KIIOAJLDBID(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(KIIOAJLDBID FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIIOAJLDBID);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KIIOAJLDBID FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KIIOAJLDBID(KIIOAJLDBID FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<IDEBGNEEBJG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KIIOAJLDBID()
	{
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
}
