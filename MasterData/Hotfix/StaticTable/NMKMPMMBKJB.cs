using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMKMPMMBKJB : global::LINLNMOMNGG<KHDJHIKHGEJ>, IMessage<NMKMPMMBKJB>, IMessage, IEquatable<NMKMPMMBKJB>, IDeepCloneable<NMKMPMMBKJB>
{
	private static readonly MessageParser<NMKMPMMBKJB> MMNJJHHIGGP = new MessageParser<NMKMPMMBKJB>(() => new NMKMPMMBKJB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KHDJHIKHGEJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KHDJHIKHGEJ.IDHIIDONIOL);

	private readonly RepeatedField<KHDJHIKHGEJ> LOMMLHFDEBO = new RepeatedField<KHDJHIKHGEJ>();

	[DebuggerNonUserCode]
	public static MessageParser<NMKMPMMBKJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GachaCumulativeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KHDJHIKHGEJ> MDOEPDEILIN => LOMMLHFDEBO;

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
		return Equals(FAGMGGJEEDO as NMKMPMMBKJB);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMKMPMMBKJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public NMKMPMMBKJB(NMKMPMMBKJB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public NMKMPMMBKJB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NMKMPMMBKJB FAGMGGJEEDO)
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

	public override RepeatedField<KHDJHIKHGEJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NMKMPMMBKJB Clone()
	{
		return new NMKMPMMBKJB(this);
	}
}
