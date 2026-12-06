using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EHCPFDPIBEA : global::LINLNMOMNGG<INPFDKPJIED>, IMessage<EHCPFDPIBEA>, IMessage, IEquatable<EHCPFDPIBEA>, IDeepCloneable<EHCPFDPIBEA>
{
	private static readonly MessageParser<EHCPFDPIBEA> MMNJJHHIGGP = new MessageParser<EHCPFDPIBEA>(() => new EHCPFDPIBEA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<INPFDKPJIED> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, INPFDKPJIED.IDHIIDONIOL);

	private readonly RepeatedField<INPFDKPJIED> LOMMLHFDEBO = new RepeatedField<INPFDKPJIED>();

	[DebuggerNonUserCode]
	public static MessageParser<EHCPFDPIBEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovAttributeInfoReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<INPFDKPJIED> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EHCPFDPIBEA);
	}

	[DebuggerNonUserCode]
	public bool Equals(EHCPFDPIBEA FAGMGGJEEDO)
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
	public EHCPFDPIBEA()
	{
	}

	public override RepeatedField<INPFDKPJIED> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public EHCPFDPIBEA(EHCPFDPIBEA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EHCPFDPIBEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public EHCPFDPIBEA Clone()
	{
		return new EHCPFDPIBEA(this);
	}
}
