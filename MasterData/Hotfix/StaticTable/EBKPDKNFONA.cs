using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EBKPDKNFONA : global::LINLNMOMNGG<MADPBNNGJHL>, IMessage<EBKPDKNFONA>, IMessage, IEquatable<EBKPDKNFONA>, IDeepCloneable<EBKPDKNFONA>
{
	private static readonly MessageParser<EBKPDKNFONA> MMNJJHHIGGP = new MessageParser<EBKPDKNFONA>(() => new EBKPDKNFONA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MADPBNNGJHL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MADPBNNGJHL.IDHIIDONIOL);

	private readonly RepeatedField<MADPBNNGJHL> LOMMLHFDEBO = new RepeatedField<MADPBNNGJHL>();

	[DebuggerNonUserCode]
	public static MessageParser<EBKPDKNFONA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildSupplyCReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MADPBNNGJHL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EBKPDKNFONA Clone()
	{
		return new EBKPDKNFONA(this);
	}

	[DebuggerNonUserCode]
	public EBKPDKNFONA()
	{
	}

	public override RepeatedField<MADPBNNGJHL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EBKPDKNFONA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EBKPDKNFONA(EBKPDKNFONA FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EBKPDKNFONA);
	}

	[DebuggerNonUserCode]
	public bool Equals(EBKPDKNFONA FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
