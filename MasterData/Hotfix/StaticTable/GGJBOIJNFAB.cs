using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGJBOIJNFAB : global::LINLNMOMNGG<BKHMEGNADHA>, IMessage<GGJBOIJNFAB>, IMessage, IEquatable<GGJBOIJNFAB>, IDeepCloneable<GGJBOIJNFAB>
{
	private static readonly MessageParser<GGJBOIJNFAB> MMNJJHHIGGP = new MessageParser<GGJBOIJNFAB>(() => new GGJBOIJNFAB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BKHMEGNADHA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BKHMEGNADHA.IDHIIDONIOL);

	private readonly RepeatedField<BKHMEGNADHA> LOMMLHFDEBO = new RepeatedField<BKHMEGNADHA>();

	[DebuggerNonUserCode]
	public static MessageParser<GGJBOIJNFAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzRefreshDepotReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BKHMEGNADHA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGJBOIJNFAB);
	}

	[DebuggerNonUserCode]
	public bool Equals(GGJBOIJNFAB FAGMGGJEEDO)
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
	public GGJBOIJNFAB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<BKHMEGNADHA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GGJBOIJNFAB Clone()
	{
		return new GGJBOIJNFAB(this);
	}

	[DebuggerNonUserCode]
	public GGJBOIJNFAB(GGJBOIJNFAB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGJBOIJNFAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
