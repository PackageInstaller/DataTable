using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OFHBMBMJIEE : global::LINLNMOMNGG<BBFHIFFIFEI>, IMessage<OFHBMBMJIEE>, IMessage, IEquatable<OFHBMBMJIEE>, IDeepCloneable<OFHBMBMJIEE>
{
	private static readonly MessageParser<OFHBMBMJIEE> MMNJJHHIGGP = new MessageParser<OFHBMBMJIEE>(() => new OFHBMBMJIEE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BBFHIFFIFEI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BBFHIFFIFEI.IDHIIDONIOL);

	private readonly RepeatedField<BBFHIFFIFEI> LOMMLHFDEBO = new RepeatedField<BBFHIFFIFEI>();

	[DebuggerNonUserCode]
	public static MessageParser<OFHBMBMJIEE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarMapInfoReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BBFHIFFIFEI> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<BBFHIFFIFEI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OFHBMBMJIEE(OFHBMBMJIEE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFHBMBMJIEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public OFHBMBMJIEE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OFHBMBMJIEE FAGMGGJEEDO)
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
	public OFHBMBMJIEE Clone()
	{
		return new OFHBMBMJIEE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFHBMBMJIEE);
	}
}
