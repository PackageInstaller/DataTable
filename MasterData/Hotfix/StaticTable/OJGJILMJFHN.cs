using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OJGJILMJFHN : global::LINLNMOMNGG<LMICGFHKGKH>, IMessage<OJGJILMJFHN>, IMessage, IEquatable<OJGJILMJFHN>, IDeepCloneable<OJGJILMJFHN>
{
	private static readonly MessageParser<OJGJILMJFHN> MMNJJHHIGGP = new MessageParser<OJGJILMJFHN>(() => new OJGJILMJFHN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LMICGFHKGKH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LMICGFHKGKH.IDHIIDONIOL);

	private readonly RepeatedField<LMICGFHKGKH> LOMMLHFDEBO = new RepeatedField<LMICGFHKGKH>();

	[DebuggerNonUserCode]
	public static MessageParser<OJGJILMJFHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ExclusiveWeaponAttachmenTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LMICGFHKGKH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public void MergeFrom(OJGJILMJFHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OJGJILMJFHN FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public OJGJILMJFHN Clone()
	{
		return new OJGJILMJFHN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OJGJILMJFHN);
	}

	[DebuggerNonUserCode]
	public OJGJILMJFHN(OJGJILMJFHN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public OJGJILMJFHN()
	{
	}

	public override RepeatedField<LMICGFHKGKH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
