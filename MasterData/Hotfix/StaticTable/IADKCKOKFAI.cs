using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IADKCKOKFAI : global::LINLNMOMNGG<BIMHNPFDLLC>, IMessage<IADKCKOKFAI>, IMessage, IEquatable<IADKCKOKFAI>, IDeepCloneable<IADKCKOKFAI>
{
	private static readonly MessageParser<IADKCKOKFAI> MMNJJHHIGGP = new MessageParser<IADKCKOKFAI>(() => new IADKCKOKFAI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BIMHNPFDLLC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BIMHNPFDLLC.IDHIIDONIOL);

	private readonly RepeatedField<BIMHNPFDLLC> LOMMLHFDEBO = new RepeatedField<BIMHNPFDLLC>();

	[DebuggerNonUserCode]
	public static MessageParser<IADKCKOKFAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleMissionReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BIMHNPFDLLC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(IADKCKOKFAI FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IADKCKOKFAI);
	}

	[DebuggerNonUserCode]
	public IADKCKOKFAI Clone()
	{
		return new IADKCKOKFAI(this);
	}

	[DebuggerNonUserCode]
	public IADKCKOKFAI()
	{
	}

	public override RepeatedField<BIMHNPFDLLC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IADKCKOKFAI FAGMGGJEEDO)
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
	public IADKCKOKFAI(IADKCKOKFAI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
