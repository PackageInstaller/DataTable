using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKLOJAIFOJN : global::LINLNMOMNGG<KCGABDGICPG>, IMessage<EKLOJAIFOJN>, IMessage, IEquatable<EKLOJAIFOJN>, IDeepCloneable<EKLOJAIFOJN>
{
	private static readonly MessageParser<EKLOJAIFOJN> MMNJJHHIGGP = new MessageParser<EKLOJAIFOJN>(() => new EKLOJAIFOJN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KCGABDGICPG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KCGABDGICPG.IDHIIDONIOL);

	private readonly RepeatedField<KCGABDGICPG> LOMMLHFDEBO = new RepeatedField<KCGABDGICPG>();

	[DebuggerNonUserCode]
	public static MessageParser<EKLOJAIFOJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityEntranceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KCGABDGICPG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EKLOJAIFOJN(EKLOJAIFOJN FAGMGGJEEDO)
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
	public EKLOJAIFOJN()
	{
	}

	[DebuggerNonUserCode]
	public EKLOJAIFOJN Clone()
	{
		return new EKLOJAIFOJN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKLOJAIFOJN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKLOJAIFOJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EKLOJAIFOJN FAGMGGJEEDO)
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

	public override RepeatedField<KCGABDGICPG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
