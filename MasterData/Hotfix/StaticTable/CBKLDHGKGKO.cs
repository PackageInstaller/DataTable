using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CBKLDHGKGKO : global::LINLNMOMNGG<HEOKCNMKBJH>, IMessage<CBKLDHGKGKO>, IMessage, IEquatable<CBKLDHGKGKO>, IDeepCloneable<CBKLDHGKGKO>
{
	private static readonly MessageParser<CBKLDHGKGKO> MMNJJHHIGGP = new MessageParser<CBKLDHGKGKO>(() => new CBKLDHGKGKO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HEOKCNMKBJH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HEOKCNMKBJH.IDHIIDONIOL);

	private readonly RepeatedField<HEOKCNMKBJH> LOMMLHFDEBO = new RepeatedField<HEOKCNMKBJH>();

	[DebuggerNonUserCode]
	public static MessageParser<CBKLDHGKGKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovAttributeInfoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HEOKCNMKBJH> MDOEPDEILIN => LOMMLHFDEBO;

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
	public CBKLDHGKGKO Clone()
	{
		return new CBKLDHGKGKO(this);
	}

	[DebuggerNonUserCode]
	public CBKLDHGKGKO(CBKLDHGKGKO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public CBKLDHGKGKO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(CBKLDHGKGKO FAGMGGJEEDO)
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

	public override RepeatedField<HEOKCNMKBJH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBKLDHGKGKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBKLDHGKGKO);
	}
}
