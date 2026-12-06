using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OGGCMDEOJCK : global::LINLNMOMNGG<FCMLMNHKGGN>, IMessage<OGGCMDEOJCK>, IMessage, IEquatable<OGGCMDEOJCK>, IDeepCloneable<OGGCMDEOJCK>
{
	private static readonly MessageParser<OGGCMDEOJCK> MMNJJHHIGGP = new MessageParser<OGGCMDEOJCK>(() => new OGGCMDEOJCK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FCMLMNHKGGN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FCMLMNHKGGN.IDHIIDONIOL);

	private readonly RepeatedField<FCMLMNHKGGN> LOMMLHFDEBO = new RepeatedField<FCMLMNHKGGN>();

	[DebuggerNonUserCode]
	public static MessageParser<OGGCMDEOJCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PushPackageTimingTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FCMLMNHKGGN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public bool Equals(OGGCMDEOJCK FAGMGGJEEDO)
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
	public OGGCMDEOJCK()
	{
	}

	[DebuggerNonUserCode]
	public OGGCMDEOJCK(OGGCMDEOJCK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<FCMLMNHKGGN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGGCMDEOJCK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OGGCMDEOJCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OGGCMDEOJCK Clone()
	{
		return new OGGCMDEOJCK(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
