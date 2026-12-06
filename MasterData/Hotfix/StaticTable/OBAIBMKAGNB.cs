using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBAIBMKAGNB : global::LINLNMOMNGG<NNIFMKEMEAC>, IMessage<OBAIBMKAGNB>, IMessage, IEquatable<OBAIBMKAGNB>, IDeepCloneable<OBAIBMKAGNB>
{
	private static readonly MessageParser<OBAIBMKAGNB> MMNJJHHIGGP = new MessageParser<OBAIBMKAGNB>(() => new OBAIBMKAGNB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NNIFMKEMEAC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NNIFMKEMEAC.IDHIIDONIOL);

	private readonly RepeatedField<NNIFMKEMEAC> LOMMLHFDEBO = new RepeatedField<NNIFMKEMEAC>();

	[DebuggerNonUserCode]
	public static MessageParser<OBAIBMKAGNB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimDrinkReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NNIFMKEMEAC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OBAIBMKAGNB Clone()
	{
		return new OBAIBMKAGNB(this);
	}

	[DebuggerNonUserCode]
	public OBAIBMKAGNB(OBAIBMKAGNB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<NNIFMKEMEAC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(OBAIBMKAGNB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBAIBMKAGNB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBAIBMKAGNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OBAIBMKAGNB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
