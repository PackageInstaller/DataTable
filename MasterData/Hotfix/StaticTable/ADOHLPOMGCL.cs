using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ADOHLPOMGCL : global::LINLNMOMNGG<PEMMOHFFODA>, IMessage<ADOHLPOMGCL>, IMessage, IEquatable<ADOHLPOMGCL>, IDeepCloneable<ADOHLPOMGCL>
{
	private static readonly MessageParser<ADOHLPOMGCL> MMNJJHHIGGP = new MessageParser<ADOHLPOMGCL>(() => new ADOHLPOMGCL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PEMMOHFFODA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PEMMOHFFODA.IDHIIDONIOL);

	private readonly RepeatedField<PEMMOHFFODA> LOMMLHFDEBO = new RepeatedField<PEMMOHFFODA>();

	[DebuggerNonUserCode]
	public static MessageParser<ADOHLPOMGCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementChallengeTagReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PEMMOHFFODA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ADOHLPOMGCL Clone()
	{
		return new ADOHLPOMGCL(this);
	}

	[DebuggerNonUserCode]
	public ADOHLPOMGCL(ADOHLPOMGCL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADOHLPOMGCL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ADOHLPOMGCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<PEMMOHFFODA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(ADOHLPOMGCL FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public ADOHLPOMGCL()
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
