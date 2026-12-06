using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ACOELMDMNPN : global::LINLNMOMNGG<KMABNABGDJF>, IMessage<ACOELMDMNPN>, IMessage, IEquatable<ACOELMDMNPN>, IDeepCloneable<ACOELMDMNPN>
{
	private static readonly MessageParser<ACOELMDMNPN> MMNJJHHIGGP = new MessageParser<ACOELMDMNPN>(() => new ACOELMDMNPN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KMABNABGDJF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KMABNABGDJF.IDHIIDONIOL);

	private readonly RepeatedField<KMABNABGDJF> LOMMLHFDEBO = new RepeatedField<KMABNABGDJF>();

	[DebuggerNonUserCode]
	public static MessageParser<ACOELMDMNPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ShortcutKeyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KMABNABGDJF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ACOELMDMNPN(ACOELMDMNPN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public ACOELMDMNPN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ACOELMDMNPN FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACOELMDMNPN);
	}

	[DebuggerNonUserCode]
	public bool Equals(ACOELMDMNPN FAGMGGJEEDO)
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
	public ACOELMDMNPN Clone()
	{
		return new ACOELMDMNPN(this);
	}

	public override RepeatedField<KMABNABGDJF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
