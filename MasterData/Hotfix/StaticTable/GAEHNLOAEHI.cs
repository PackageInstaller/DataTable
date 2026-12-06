using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GAEHNLOAEHI : global::LINLNMOMNGG<MHGFGEGDNPI>, IMessage<GAEHNLOAEHI>, IMessage, IEquatable<GAEHNLOAEHI>, IDeepCloneable<GAEHNLOAEHI>
{
	private static readonly MessageParser<GAEHNLOAEHI> MMNJJHHIGGP = new MessageParser<GAEHNLOAEHI>(() => new GAEHNLOAEHI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MHGFGEGDNPI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MHGFGEGDNPI.IDHIIDONIOL);

	private readonly RepeatedField<MHGFGEGDNPI> LOMMLHFDEBO = new RepeatedField<MHGFGEGDNPI>();

	[DebuggerNonUserCode]
	public static MessageParser<GAEHNLOAEHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StarChallengeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MHGFGEGDNPI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(GAEHNLOAEHI FAGMGGJEEDO)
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

	public override RepeatedField<MHGFGEGDNPI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GAEHNLOAEHI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GAEHNLOAEHI(GAEHNLOAEHI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public GAEHNLOAEHI Clone()
	{
		return new GAEHNLOAEHI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(GAEHNLOAEHI FAGMGGJEEDO)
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
	public GAEHNLOAEHI()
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

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
