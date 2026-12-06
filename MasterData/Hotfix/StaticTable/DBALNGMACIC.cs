using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DBALNGMACIC : global::LINLNMOMNGG<HEMFAFANMBN>, IMessage<DBALNGMACIC>, IMessage, IEquatable<DBALNGMACIC>, IDeepCloneable<DBALNGMACIC>
{
	private static readonly MessageParser<DBALNGMACIC> MMNJJHHIGGP = new MessageParser<DBALNGMACIC>(() => new DBALNGMACIC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HEMFAFANMBN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HEMFAFANMBN.IDHIIDONIOL);

	private readonly RepeatedField<HEMFAFANMBN> LOMMLHFDEBO = new RepeatedField<HEMFAFANMBN>();

	[DebuggerNonUserCode]
	public static MessageParser<DBALNGMACIC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeeklyShopConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HEMFAFANMBN> MDOEPDEILIN => LOMMLHFDEBO;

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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DBALNGMACIC FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<HEMFAFANMBN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DBALNGMACIC);
	}

	[DebuggerNonUserCode]
	public DBALNGMACIC()
	{
	}

	[DebuggerNonUserCode]
	public DBALNGMACIC Clone()
	{
		return new DBALNGMACIC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DBALNGMACIC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DBALNGMACIC(DBALNGMACIC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
