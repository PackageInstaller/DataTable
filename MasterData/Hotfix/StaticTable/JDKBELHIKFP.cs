using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JDKBELHIKFP : global::LINLNMOMNGG<NFNJDJPCAMC>, IMessage<JDKBELHIKFP>, IMessage, IEquatable<JDKBELHIKFP>, IDeepCloneable<JDKBELHIKFP>
{
	private static readonly MessageParser<JDKBELHIKFP> MMNJJHHIGGP = new MessageParser<JDKBELHIKFP>(() => new JDKBELHIKFP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NFNJDJPCAMC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NFNJDJPCAMC.IDHIIDONIOL);

	private readonly RepeatedField<NFNJDJPCAMC> LOMMLHFDEBO = new RepeatedField<NFNJDJPCAMC>();

	[DebuggerNonUserCode]
	public static MessageParser<JDKBELHIKFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarWorldquestReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NFNJDJPCAMC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JDKBELHIKFP()
	{
	}

	public override RepeatedField<NFNJDJPCAMC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JDKBELHIKFP Clone()
	{
		return new JDKBELHIKFP(this);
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
		return Equals(FAGMGGJEEDO as JDKBELHIKFP);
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
	public JDKBELHIKFP(JDKBELHIKFP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JDKBELHIKFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JDKBELHIKFP FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
