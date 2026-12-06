using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PCLALLEOIJL : global::LINLNMOMNGG<PDBOHKHEHBN>, IMessage<PCLALLEOIJL>, IMessage, IEquatable<PCLALLEOIJL>, IDeepCloneable<PCLALLEOIJL>
{
	private static readonly MessageParser<PCLALLEOIJL> MMNJJHHIGGP = new MessageParser<PCLALLEOIJL>(() => new PCLALLEOIJL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PDBOHKHEHBN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PDBOHKHEHBN.IDHIIDONIOL);

	private readonly RepeatedField<PDBOHKHEHBN> LOMMLHFDEBO = new RepeatedField<PDBOHKHEHBN>();

	[DebuggerNonUserCode]
	public static MessageParser<PCLALLEOIJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CollectionActivityKeyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PDBOHKHEHBN> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<PDBOHKHEHBN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PCLALLEOIJL);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PCLALLEOIJL(PCLALLEOIJL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PCLALLEOIJL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(PCLALLEOIJL FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PCLALLEOIJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PCLALLEOIJL Clone()
	{
		return new PCLALLEOIJL(this);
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
}
