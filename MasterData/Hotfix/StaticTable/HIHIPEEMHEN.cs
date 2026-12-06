using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HIHIPEEMHEN : global::LINLNMOMNGG<OMMCFKCOEDG>, IMessage<HIHIPEEMHEN>, IMessage, IEquatable<HIHIPEEMHEN>, IDeepCloneable<HIHIPEEMHEN>
{
	private static readonly MessageParser<HIHIPEEMHEN> MMNJJHHIGGP = new MessageParser<HIHIPEEMHEN>(() => new HIHIPEEMHEN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OMMCFKCOEDG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OMMCFKCOEDG.IDHIIDONIOL);

	private readonly RepeatedField<OMMCFKCOEDG> LOMMLHFDEBO = new RepeatedField<OMMCFKCOEDG>();

	[DebuggerNonUserCode]
	public static MessageParser<HIHIPEEMHEN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponLevelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OMMCFKCOEDG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(HIHIPEEMHEN FAGMGGJEEDO)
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
	public bool Equals(HIHIPEEMHEN FAGMGGJEEDO)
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
	public HIHIPEEMHEN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HIHIPEEMHEN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HIHIPEEMHEN Clone()
	{
		return new HIHIPEEMHEN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public HIHIPEEMHEN(HIHIPEEMHEN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<OMMCFKCOEDG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
