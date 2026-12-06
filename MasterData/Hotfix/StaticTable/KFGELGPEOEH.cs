using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KFGELGPEOEH : global::LINLNMOMNGG<ACDMKNGNKNA>, IMessage<KFGELGPEOEH>, IMessage, IEquatable<KFGELGPEOEH>, IDeepCloneable<KFGELGPEOEH>
{
	private static readonly MessageParser<KFGELGPEOEH> MMNJJHHIGGP = new MessageParser<KFGELGPEOEH>(() => new KFGELGPEOEH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ACDMKNGNKNA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ACDMKNGNKNA.IDHIIDONIOL);

	private readonly RepeatedField<ACDMKNGNKNA> LOMMLHFDEBO = new RepeatedField<ACDMKNGNKNA>();

	[DebuggerNonUserCode]
	public static MessageParser<KFGELGPEOEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsIobjConditionInfoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ACDMKNGNKNA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public KFGELGPEOEH Clone()
	{
		return new KFGELGPEOEH(this);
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

	public override RepeatedField<ACDMKNGNKNA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KFGELGPEOEH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFGELGPEOEH);
	}

	[DebuggerNonUserCode]
	public KFGELGPEOEH()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(KFGELGPEOEH FAGMGGJEEDO)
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
	public KFGELGPEOEH(KFGELGPEOEH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
