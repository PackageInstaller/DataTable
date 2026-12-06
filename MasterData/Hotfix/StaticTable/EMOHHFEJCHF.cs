using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EMOHHFEJCHF : global::LINLNMOMNGG<DALPJPLAMOO>, IMessage<EMOHHFEJCHF>, IMessage, IEquatable<EMOHHFEJCHF>, IDeepCloneable<EMOHHFEJCHF>
{
	private static readonly MessageParser<EMOHHFEJCHF> MMNJJHHIGGP = new MessageParser<EMOHHFEJCHF>(() => new EMOHHFEJCHF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DALPJPLAMOO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DALPJPLAMOO.IDHIIDONIOL);

	private readonly RepeatedField<DALPJPLAMOO> LOMMLHFDEBO = new RepeatedField<DALPJPLAMOO>();

	[DebuggerNonUserCode]
	public static MessageParser<EMOHHFEJCHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MailAddresserReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DALPJPLAMOO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EMOHHFEJCHF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public EMOHHFEJCHF(EMOHHFEJCHF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMOHHFEJCHF);
	}

	[DebuggerNonUserCode]
	public EMOHHFEJCHF Clone()
	{
		return new EMOHHFEJCHF(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EMOHHFEJCHF FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<DALPJPLAMOO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EMOHHFEJCHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
