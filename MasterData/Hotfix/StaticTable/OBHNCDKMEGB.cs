using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OBHNCDKMEGB : global::LINLNMOMNGG<DHKGDDDPFEI>, IMessage<OBHNCDKMEGB>, IMessage, IEquatable<OBHNCDKMEGB>, IDeepCloneable<OBHNCDKMEGB>
{
	private static readonly MessageParser<OBHNCDKMEGB> MMNJJHHIGGP = new MessageParser<OBHNCDKMEGB>(() => new OBHNCDKMEGB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DHKGDDDPFEI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DHKGDDDPFEI.IDHIIDONIOL);

	private readonly RepeatedField<DHKGDDDPFEI> LOMMLHFDEBO = new RepeatedField<DHKGDDDPFEI>();

	[DebuggerNonUserCode]
	public static MessageParser<OBHNCDKMEGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SlgTimelineReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DHKGDDDPFEI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OBHNCDKMEGB);
	}

	public override RepeatedField<DHKGDDDPFEI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public OBHNCDKMEGB(OBHNCDKMEGB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public OBHNCDKMEGB Clone()
	{
		return new OBHNCDKMEGB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OBHNCDKMEGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(OBHNCDKMEGB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public OBHNCDKMEGB()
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
}
