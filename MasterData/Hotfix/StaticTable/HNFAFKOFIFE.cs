using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HNFAFKOFIFE : global::LINLNMOMNGG<GKKMIAGNAHD>, IMessage<HNFAFKOFIFE>, IMessage, IEquatable<HNFAFKOFIFE>, IDeepCloneable<HNFAFKOFIFE>
{
	private static readonly MessageParser<HNFAFKOFIFE> MMNJJHHIGGP = new MessageParser<HNFAFKOFIFE>(() => new HNFAFKOFIFE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GKKMIAGNAHD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GKKMIAGNAHD.IDHIIDONIOL);

	private readonly RepeatedField<GKKMIAGNAHD> LOMMLHFDEBO = new RepeatedField<GKKMIAGNAHD>();

	[DebuggerNonUserCode]
	public static MessageParser<HNFAFKOFIFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaCumulativeCsReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GKKMIAGNAHD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HNFAFKOFIFE()
	{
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

	public override RepeatedField<GKKMIAGNAHD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HNFAFKOFIFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNFAFKOFIFE);
	}

	[DebuggerNonUserCode]
	public bool Equals(HNFAFKOFIFE FAGMGGJEEDO)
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
	public HNFAFKOFIFE Clone()
	{
		return new HNFAFKOFIFE(this);
	}

	[DebuggerNonUserCode]
	public HNFAFKOFIFE(HNFAFKOFIFE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
