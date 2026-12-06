using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PAJBHBHKCCA : global::LINLNMOMNGG<KHBOOABEOGJ>, IMessage<PAJBHBHKCCA>, IMessage, IEquatable<PAJBHBHKCCA>, IDeepCloneable<PAJBHBHKCCA>
{
	private static readonly MessageParser<PAJBHBHKCCA> MMNJJHHIGGP = new MessageParser<PAJBHBHKCCA>(() => new PAJBHBHKCCA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KHBOOABEOGJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KHBOOABEOGJ.IDHIIDONIOL);

	private readonly RepeatedField<KHBOOABEOGJ> LOMMLHFDEBO = new RepeatedField<KHBOOABEOGJ>();

	[DebuggerNonUserCode]
	public static MessageParser<PAJBHBHKCCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CashEnemiesReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KHBOOABEOGJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(PAJBHBHKCCA FAGMGGJEEDO)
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
	public PAJBHBHKCCA Clone()
	{
		return new PAJBHBHKCCA(this);
	}

	public override RepeatedField<KHBOOABEOGJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public PAJBHBHKCCA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PAJBHBHKCCA FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAJBHBHKCCA);
	}

	[DebuggerNonUserCode]
	public PAJBHBHKCCA(PAJBHBHKCCA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
