using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JCFPNFKNMPL : global::LINLNMOMNGG<DHEFFNPAPKL>, IMessage<JCFPNFKNMPL>, IMessage, IEquatable<JCFPNFKNMPL>, IDeepCloneable<JCFPNFKNMPL>
{
	private static readonly MessageParser<JCFPNFKNMPL> MMNJJHHIGGP = new MessageParser<JCFPNFKNMPL>(() => new JCFPNFKNMPL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DHEFFNPAPKL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DHEFFNPAPKL.IDHIIDONIOL);

	private readonly RepeatedField<DHEFFNPAPKL> LOMMLHFDEBO = new RepeatedField<DHEFFNPAPKL>();

	[DebuggerNonUserCode]
	public static MessageParser<JCFPNFKNMPL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildQuestCReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DHEFFNPAPKL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JCFPNFKNMPL FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCFPNFKNMPL);
	}

	public override RepeatedField<DHEFFNPAPKL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JCFPNFKNMPL()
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JCFPNFKNMPL FAGMGGJEEDO)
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
	public JCFPNFKNMPL Clone()
	{
		return new JCFPNFKNMPL(this);
	}

	[DebuggerNonUserCode]
	public JCFPNFKNMPL(JCFPNFKNMPL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
