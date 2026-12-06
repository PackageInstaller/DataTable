using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IFMOGFPHPDB : global::LINLNMOMNGG<AHCAKHPDHFF>, IMessage<IFMOGFPHPDB>, IMessage, IEquatable<IFMOGFPHPDB>, IDeepCloneable<IFMOGFPHPDB>
{
	private static readonly MessageParser<IFMOGFPHPDB> MMNJJHHIGGP = new MessageParser<IFMOGFPHPDB>(() => new IFMOGFPHPDB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AHCAKHPDHFF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AHCAKHPDHFF.IDHIIDONIOL);

	private readonly RepeatedField<AHCAKHPDHFF> LOMMLHFDEBO = new RepeatedField<AHCAKHPDHFF>();

	[DebuggerNonUserCode]
	public static MessageParser<IFMOGFPHPDB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreGoodReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AHCAKHPDHFF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IFMOGFPHPDB);
	}

	[DebuggerNonUserCode]
	public IFMOGFPHPDB Clone()
	{
		return new IFMOGFPHPDB(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public IFMOGFPHPDB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IFMOGFPHPDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IFMOGFPHPDB(IFMOGFPHPDB FAGMGGJEEDO)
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

	public override RepeatedField<AHCAKHPDHFF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(IFMOGFPHPDB FAGMGGJEEDO)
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
}
