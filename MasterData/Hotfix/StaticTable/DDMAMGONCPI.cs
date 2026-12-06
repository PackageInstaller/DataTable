using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDMAMGONCPI : global::LINLNMOMNGG<EELKIIGLNDM>, IMessage<DDMAMGONCPI>, IMessage, IEquatable<DDMAMGONCPI>, IDeepCloneable<DDMAMGONCPI>
{
	private static readonly MessageParser<DDMAMGONCPI> MMNJJHHIGGP = new MessageParser<DDMAMGONCPI>(() => new DDMAMGONCPI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EELKIIGLNDM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EELKIIGLNDM.IDHIIDONIOL);

	private readonly RepeatedField<EELKIIGLNDM> LOMMLHFDEBO = new RepeatedField<EELKIIGLNDM>();

	[DebuggerNonUserCode]
	public static MessageParser<DDMAMGONCPI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovWeatherDurationReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EELKIIGLNDM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DDMAMGONCPI(DDMAMGONCPI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<EELKIIGLNDM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDMAMGONCPI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DDMAMGONCPI Clone()
	{
		return new DDMAMGONCPI(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDMAMGONCPI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DDMAMGONCPI FAGMGGJEEDO)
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
	public DDMAMGONCPI()
	{
	}
}
