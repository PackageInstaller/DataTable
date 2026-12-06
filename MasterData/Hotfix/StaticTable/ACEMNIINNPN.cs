using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ACEMNIINNPN : global::LINLNMOMNGG<HDCKIEBNKKB>, IMessage<ACEMNIINNPN>, IMessage, IEquatable<ACEMNIINNPN>, IDeepCloneable<ACEMNIINNPN>
{
	private static readonly MessageParser<ACEMNIINNPN> MMNJJHHIGGP = new MessageParser<ACEMNIINNPN>(() => new ACEMNIINNPN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HDCKIEBNKKB> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HDCKIEBNKKB.IDHIIDONIOL);

	private readonly RepeatedField<HDCKIEBNKKB> LOMMLHFDEBO = new RepeatedField<HDCKIEBNKKB>();

	[DebuggerNonUserCode]
	public static MessageParser<ACEMNIINNPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityPlatformConditionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HDCKIEBNKKB> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(ACEMNIINNPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public ACEMNIINNPN(ACEMNIINNPN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(ACEMNIINNPN FAGMGGJEEDO)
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

	public override RepeatedField<HDCKIEBNKKB> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ACEMNIINNPN);
	}

	[DebuggerNonUserCode]
	public ACEMNIINNPN Clone()
	{
		return new ACEMNIINNPN(this);
	}

	[DebuggerNonUserCode]
	public ACEMNIINNPN()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
