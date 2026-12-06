using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKFMEAOHOMF : global::LINLNMOMNGG<GJEIOACLKKK>, IMessage<EKFMEAOHOMF>, IMessage, IEquatable<EKFMEAOHOMF>, IDeepCloneable<EKFMEAOHOMF>
{
	private static readonly MessageParser<EKFMEAOHOMF> MMNJJHHIGGP = new MessageParser<EKFMEAOHOMF>(() => new EKFMEAOHOMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GJEIOACLKKK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GJEIOACLKKK.IDHIIDONIOL);

	private readonly RepeatedField<GJEIOACLKKK> LOMMLHFDEBO = new RepeatedField<GJEIOACLKKK>();

	[DebuggerNonUserCode]
	public static MessageParser<EKFMEAOHOMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => IwannaStageReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GJEIOACLKKK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EKFMEAOHOMF(EKFMEAOHOMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EKFMEAOHOMF Clone()
	{
		return new EKFMEAOHOMF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EKFMEAOHOMF FAGMGGJEEDO)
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
	public EKFMEAOHOMF()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<GJEIOACLKKK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKFMEAOHOMF);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKFMEAOHOMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
