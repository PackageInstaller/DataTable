using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KOCMHLMJFHD : global::LINLNMOMNGG<EOKJBFKCOBG>, IMessage<KOCMHLMJFHD>, IMessage, IEquatable<KOCMHLMJFHD>, IDeepCloneable<KOCMHLMJFHD>
{
	private static readonly MessageParser<KOCMHLMJFHD> MMNJJHHIGGP = new MessageParser<KOCMHLMJFHD>(() => new KOCMHLMJFHD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EOKJBFKCOBG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EOKJBFKCOBG.IDHIIDONIOL);

	private readonly RepeatedField<EOKJBFKCOBG> LOMMLHFDEBO = new RepeatedField<EOKJBFKCOBG>();

	[DebuggerNonUserCode]
	public static MessageParser<KOCMHLMJFHD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModPackageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EOKJBFKCOBG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(KOCMHLMJFHD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(KOCMHLMJFHD FAGMGGJEEDO)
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

	public override RepeatedField<EOKJBFKCOBG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOCMHLMJFHD);
	}

	[DebuggerNonUserCode]
	public KOCMHLMJFHD Clone()
	{
		return new KOCMHLMJFHD(this);
	}

	[DebuggerNonUserCode]
	public KOCMHLMJFHD(KOCMHLMJFHD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public KOCMHLMJFHD()
	{
	}
}
