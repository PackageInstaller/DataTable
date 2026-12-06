using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EKNMDMAMHCL : global::LINLNMOMNGG<AFNLIALJFKH>, IMessage<EKNMDMAMHCL>, IMessage, IEquatable<EKNMDMAMHCL>, IDeepCloneable<EKNMDMAMHCL>
{
	private static readonly MessageParser<EKNMDMAMHCL> MMNJJHHIGGP = new MessageParser<EKNMDMAMHCL>(() => new EKNMDMAMHCL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AFNLIALJFKH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AFNLIALJFKH.IDHIIDONIOL);

	private readonly RepeatedField<AFNLIALJFKH> LOMMLHFDEBO = new RepeatedField<AFNLIALJFKH>();

	[DebuggerNonUserCode]
	public static MessageParser<EKNMDMAMHCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovGunConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AFNLIALJFKH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(EKNMDMAMHCL FAGMGGJEEDO)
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
	public void MergeFrom(EKNMDMAMHCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKNMDMAMHCL);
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EKNMDMAMHCL Clone()
	{
		return new EKNMDMAMHCL(this);
	}

	[DebuggerNonUserCode]
	public EKNMDMAMHCL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EKNMDMAMHCL(EKNMDMAMHCL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<AFNLIALJFKH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
