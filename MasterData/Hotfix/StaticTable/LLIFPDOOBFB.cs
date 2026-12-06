using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LLIFPDOOBFB : global::LINLNMOMNGG<ODOGLAAOEFG>, IMessage<LLIFPDOOBFB>, IMessage, IEquatable<LLIFPDOOBFB>, IDeepCloneable<LLIFPDOOBFB>
{
	private static readonly MessageParser<LLIFPDOOBFB> MMNJJHHIGGP = new MessageParser<LLIFPDOOBFB>(() => new LLIFPDOOBFB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ODOGLAAOEFG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ODOGLAAOEFG.IDHIIDONIOL);

	private readonly RepeatedField<ODOGLAAOEFG> LOMMLHFDEBO = new RepeatedField<ODOGLAAOEFG>();

	[DebuggerNonUserCode]
	public static MessageParser<LLIFPDOOBFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarMapReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ODOGLAAOEFG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LLIFPDOOBFB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLIFPDOOBFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<ODOGLAAOEFG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LLIFPDOOBFB(LLIFPDOOBFB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLIFPDOOBFB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public LLIFPDOOBFB Clone()
	{
		return new LLIFPDOOBFB(this);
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
	public bool Equals(LLIFPDOOBFB FAGMGGJEEDO)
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
