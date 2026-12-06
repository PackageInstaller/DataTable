using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KOCBEOPKPHL : global::LINLNMOMNGG<IKHLLNMKHGP>, IMessage<KOCBEOPKPHL>, IMessage, IEquatable<KOCBEOPKPHL>, IDeepCloneable<KOCBEOPKPHL>
{
	private static readonly MessageParser<KOCBEOPKPHL> MMNJJHHIGGP = new MessageParser<KOCBEOPKPHL>(() => new KOCBEOPKPHL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IKHLLNMKHGP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IKHLLNMKHGP.IDHIIDONIOL);

	private readonly RepeatedField<IKHLLNMKHGP> LOMMLHFDEBO = new RepeatedField<IKHLLNMKHGP>();

	[DebuggerNonUserCode]
	public static MessageParser<KOCBEOPKPHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerThemeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IKHLLNMKHGP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<IKHLLNMKHGP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOCBEOPKPHL);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(KOCBEOPKPHL FAGMGGJEEDO)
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
	public void MergeFrom(KOCBEOPKPHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public KOCBEOPKPHL Clone()
	{
		return new KOCBEOPKPHL(this);
	}

	[DebuggerNonUserCode]
	public KOCBEOPKPHL()
	{
	}

	[DebuggerNonUserCode]
	public KOCBEOPKPHL(KOCBEOPKPHL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
