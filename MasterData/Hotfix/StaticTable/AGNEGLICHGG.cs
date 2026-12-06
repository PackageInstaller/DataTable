using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AGNEGLICHGG : global::LINLNMOMNGG<NFHBDOCKHJB>, IMessage<AGNEGLICHGG>, IMessage, IEquatable<AGNEGLICHGG>, IDeepCloneable<AGNEGLICHGG>
{
	private static readonly MessageParser<AGNEGLICHGG> MMNJJHHIGGP = new MessageParser<AGNEGLICHGG>(() => new AGNEGLICHGG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NFHBDOCKHJB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NFHBDOCKHJB.IDHIIDONIOL);

	private readonly RepeatedField<NFHBDOCKHJB> LOMMLHFDEBO = new RepeatedField<NFHBDOCKHJB>();

	[DebuggerNonUserCode]
	public static MessageParser<AGNEGLICHGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModSkinCollectionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NFHBDOCKHJB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AGNEGLICHGG()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AGNEGLICHGG Clone()
	{
		return new AGNEGLICHGG(this);
	}

	public override RepeatedField<NFHBDOCKHJB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(AGNEGLICHGG FAGMGGJEEDO)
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
	public AGNEGLICHGG(AGNEGLICHGG FAGMGGJEEDO)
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
	public void MergeFrom(AGNEGLICHGG FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AGNEGLICHGG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
