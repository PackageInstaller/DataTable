using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OLBMHNHAJJE : global::LINLNMOMNGG<LGBKCHONNGG>, IMessage<OLBMHNHAJJE>, IMessage, IEquatable<OLBMHNHAJJE>, IDeepCloneable<OLBMHNHAJJE>
{
	private static readonly MessageParser<OLBMHNHAJJE> MMNJJHHIGGP = new MessageParser<OLBMHNHAJJE>(() => new OLBMHNHAJJE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LGBKCHONNGG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LGBKCHONNGG.IDHIIDONIOL);

	private readonly RepeatedField<LGBKCHONNGG> LOMMLHFDEBO = new RepeatedField<LGBKCHONNGG>();

	[DebuggerNonUserCode]
	public static MessageParser<OLBMHNHAJJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeOpeningItemReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LGBKCHONNGG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public OLBMHNHAJJE(OLBMHNHAJJE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public OLBMHNHAJJE Clone()
	{
		return new OLBMHNHAJJE(this);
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
	public void MergeFrom(OLBMHNHAJJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OLBMHNHAJJE()
	{
	}

	public override RepeatedField<LGBKCHONNGG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(OLBMHNHAJJE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OLBMHNHAJJE);
	}
}
