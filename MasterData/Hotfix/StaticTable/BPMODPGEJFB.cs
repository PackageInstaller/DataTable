using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BPMODPGEJFB : global::LINLNMOMNGG<GKOGOPKKGDD>, IMessage<BPMODPGEJFB>, IMessage, IEquatable<BPMODPGEJFB>, IDeepCloneable<BPMODPGEJFB>
{
	private static readonly MessageParser<BPMODPGEJFB> MMNJJHHIGGP = new MessageParser<BPMODPGEJFB>(() => new BPMODPGEJFB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GKOGOPKKGDD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GKOGOPKKGDD.IDHIIDONIOL);

	private readonly RepeatedField<GKOGOPKKGDD> LOMMLHFDEBO = new RepeatedField<GKOGOPKKGDD>();

	[DebuggerNonUserCode]
	public static MessageParser<BPMODPGEJFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzExploreModeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GKOGOPKKGDD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BPMODPGEJFB()
	{
	}

	[DebuggerNonUserCode]
	public BPMODPGEJFB Clone()
	{
		return new BPMODPGEJFB(this);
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
	public bool Equals(BPMODPGEJFB FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPMODPGEJFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<GKOGOPKKGDD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPMODPGEJFB);
	}

	[DebuggerNonUserCode]
	public BPMODPGEJFB(BPMODPGEJFB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
