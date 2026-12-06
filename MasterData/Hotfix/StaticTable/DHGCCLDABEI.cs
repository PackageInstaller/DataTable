using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHGCCLDABEI : global::LINLNMOMNGG<MDCMEMMNOJH>, IMessage<DHGCCLDABEI>, IMessage, IEquatable<DHGCCLDABEI>, IDeepCloneable<DHGCCLDABEI>
{
	private static readonly MessageParser<DHGCCLDABEI> MMNJJHHIGGP = new MessageParser<DHGCCLDABEI>(() => new DHGCCLDABEI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MDCMEMMNOJH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MDCMEMMNOJH.IDHIIDONIOL);

	private readonly RepeatedField<MDCMEMMNOJH> LOMMLHFDEBO = new RepeatedField<MDCMEMMNOJH>();

	[DebuggerNonUserCode]
	public static MessageParser<DHGCCLDABEI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UpdateTipReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MDCMEMMNOJH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DHGCCLDABEI Clone()
	{
		return new DHGCCLDABEI(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(DHGCCLDABEI FAGMGGJEEDO)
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
	public DHGCCLDABEI(DHGCCLDABEI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHGCCLDABEI);
	}

	[DebuggerNonUserCode]
	public DHGCCLDABEI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHGCCLDABEI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<MDCMEMMNOJH> GHMPEKMPECH()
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
