using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PANFCFPDKLH : global::LINLNMOMNGG<JNHKBCFNBFL>, IMessage<PANFCFPDKLH>, IMessage, IEquatable<PANFCFPDKLH>, IDeepCloneable<PANFCFPDKLH>
{
	private static readonly MessageParser<PANFCFPDKLH> MMNJJHHIGGP = new MessageParser<PANFCFPDKLH>(() => new PANFCFPDKLH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JNHKBCFNBFL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JNHKBCFNBFL.IDHIIDONIOL);

	private readonly RepeatedField<JNHKBCFNBFL> LOMMLHFDEBO = new RepeatedField<JNHKBCFNBFL>();

	[DebuggerNonUserCode]
	public static MessageParser<PANFCFPDKLH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PersonalInformationSettingReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JNHKBCFNBFL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public bool Equals(PANFCFPDKLH FAGMGGJEEDO)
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

	public override RepeatedField<JNHKBCFNBFL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PANFCFPDKLH Clone()
	{
		return new PANFCFPDKLH(this);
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
		return Equals(FAGMGGJEEDO as PANFCFPDKLH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PANFCFPDKLH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public PANFCFPDKLH()
	{
	}

	[DebuggerNonUserCode]
	public PANFCFPDKLH(PANFCFPDKLH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
