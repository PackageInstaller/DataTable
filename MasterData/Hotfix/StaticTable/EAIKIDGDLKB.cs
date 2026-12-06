using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EAIKIDGDLKB : global::LINLNMOMNGG<NANIFIFGJCN>, IMessage<EAIKIDGDLKB>, IMessage, IEquatable<EAIKIDGDLKB>, IDeepCloneable<EAIKIDGDLKB>
{
	private static readonly MessageParser<EAIKIDGDLKB> MMNJJHHIGGP = new MessageParser<EAIKIDGDLKB>(() => new EAIKIDGDLKB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NANIFIFGJCN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NANIFIFGJCN.IDHIIDONIOL);

	private readonly RepeatedField<NANIFIFGJCN> LOMMLHFDEBO = new RepeatedField<NANIFIFGJCN>();

	[DebuggerNonUserCode]
	public static MessageParser<EAIKIDGDLKB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TpsshootCharReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NANIFIFGJCN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EAIKIDGDLKB(EAIKIDGDLKB FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EAIKIDGDLKB Clone()
	{
		return new EAIKIDGDLKB(this);
	}

	[DebuggerNonUserCode]
	public EAIKIDGDLKB()
	{
	}

	public override RepeatedField<NANIFIFGJCN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAIKIDGDLKB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EAIKIDGDLKB FAGMGGJEEDO)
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
	public void MergeFrom(EAIKIDGDLKB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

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
}
