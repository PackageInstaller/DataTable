using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KGKABCDJFPP : global::LINLNMOMNGG<CGDHPKGCMEG>, IMessage<KGKABCDJFPP>, IMessage, IEquatable<KGKABCDJFPP>, IDeepCloneable<KGKABCDJFPP>
{
	private static readonly MessageParser<KGKABCDJFPP> MMNJJHHIGGP = new MessageParser<KGKABCDJFPP>(() => new KGKABCDJFPP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CGDHPKGCMEG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CGDHPKGCMEG.IDHIIDONIOL);

	private readonly RepeatedField<CGDHPKGCMEG> LOMMLHFDEBO = new RepeatedField<CGDHPKGCMEG>();

	[DebuggerNonUserCode]
	public static MessageParser<KGKABCDJFPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventRankReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CGDHPKGCMEG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(KGKABCDJFPP FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KGKABCDJFPP);
	}

	[DebuggerNonUserCode]
	public KGKABCDJFPP(KGKABCDJFPP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KGKABCDJFPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<CGDHPKGCMEG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public KGKABCDJFPP Clone()
	{
		return new KGKABCDJFPP(this);
	}

	[DebuggerNonUserCode]
	public KGKABCDJFPP()
	{
	}
}
