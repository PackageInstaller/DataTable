using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OPHFOBOKDHC : global::LINLNMOMNGG<AOBEADGOILL>, IMessage<OPHFOBOKDHC>, IMessage, IEquatable<OPHFOBOKDHC>, IDeepCloneable<OPHFOBOKDHC>
{
	private static readonly MessageParser<OPHFOBOKDHC> MMNJJHHIGGP = new MessageParser<OPHFOBOKDHC>(() => new OPHFOBOKDHC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AOBEADGOILL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AOBEADGOILL.IDHIIDONIOL);

	private readonly RepeatedField<AOBEADGOILL> LOMMLHFDEBO = new RepeatedField<AOBEADGOILL>();

	[DebuggerNonUserCode]
	public static MessageParser<OPHFOBOKDHC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsStoreConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AOBEADGOILL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OPHFOBOKDHC);
	}

	public override RepeatedField<AOBEADGOILL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public override string ToString()
	{
		return string.Empty;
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
	public OPHFOBOKDHC(OPHFOBOKDHC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public OPHFOBOKDHC Clone()
	{
		return new OPHFOBOKDHC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OPHFOBOKDHC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OPHFOBOKDHC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OPHFOBOKDHC FAGMGGJEEDO)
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
}
