using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LIGFCFNPNNC : global::LINLNMOMNGG<OCFPHHGGCGI>, IMessage<LIGFCFNPNNC>, IMessage, IEquatable<LIGFCFNPNNC>, IDeepCloneable<LIGFCFNPNNC>
{
	private static readonly MessageParser<LIGFCFNPNNC> MMNJJHHIGGP = new MessageParser<LIGFCFNPNNC>(() => new LIGFCFNPNNC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OCFPHHGGCGI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OCFPHHGGCGI.IDHIIDONIOL);

	private readonly RepeatedField<OCFPHHGGCGI> LOMMLHFDEBO = new RepeatedField<OCFPHHGGCGI>();

	[DebuggerNonUserCode]
	public static MessageParser<LIGFCFNPNNC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreCashInteractReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OCFPHHGGCGI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LIGFCFNPNNC);
	}

	[DebuggerNonUserCode]
	public LIGFCFNPNNC Clone()
	{
		return new LIGFCFNPNNC(this);
	}

	public override RepeatedField<OCFPHHGGCGI> GHMPEKMPECH()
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
	public LIGFCFNPNNC(LIGFCFNPNNC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(LIGFCFNPNNC FAGMGGJEEDO)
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
	public void MergeFrom(LIGFCFNPNNC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public LIGFCFNPNNC()
	{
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
	public override string ToString()
	{
		return string.Empty;
	}
}
