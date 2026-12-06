using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KFDIPNAJEAD : global::LINLNMOMNGG<NGEAPPIOMJD>, IMessage<KFDIPNAJEAD>, IMessage, IEquatable<KFDIPNAJEAD>, IDeepCloneable<KFDIPNAJEAD>
{
	private static readonly MessageParser<KFDIPNAJEAD> MMNJJHHIGGP = new MessageParser<KFDIPNAJEAD>(() => new KFDIPNAJEAD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NGEAPPIOMJD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NGEAPPIOMJD.IDHIIDONIOL);

	private readonly RepeatedField<NGEAPPIOMJD> LOMMLHFDEBO = new RepeatedField<NGEAPPIOMJD>();

	[DebuggerNonUserCode]
	public static MessageParser<KFDIPNAJEAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeGunCollectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NGEAPPIOMJD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KFDIPNAJEAD()
	{
	}

	public override RepeatedField<NGEAPPIOMJD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KFDIPNAJEAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(KFDIPNAJEAD FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFDIPNAJEAD);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KFDIPNAJEAD Clone()
	{
		return new KFDIPNAJEAD(this);
	}

	[DebuggerNonUserCode]
	public KFDIPNAJEAD(KFDIPNAJEAD FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
