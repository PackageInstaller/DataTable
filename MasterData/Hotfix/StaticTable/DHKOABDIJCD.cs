using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHKOABDIJCD : global::LINLNMOMNGG<HIKNLPBGJDK>, IMessage<DHKOABDIJCD>, IMessage, IEquatable<DHKOABDIJCD>, IDeepCloneable<DHKOABDIJCD>
{
	private static readonly MessageParser<DHKOABDIJCD> MMNJJHHIGGP = new MessageParser<DHKOABDIJCD>(() => new DHKOABDIJCD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HIKNLPBGJDK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HIKNLPBGJDK.IDHIIDONIOL);

	private readonly RepeatedField<HIKNLPBGJDK> LOMMLHFDEBO = new RepeatedField<HIKNLPBGJDK>();

	[DebuggerNonUserCode]
	public static MessageParser<DHKOABDIJCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEnemyGroupConfigReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HIKNLPBGJDK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(DHKOABDIJCD FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DHKOABDIJCD(DHKOABDIJCD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHKOABDIJCD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DHKOABDIJCD()
	{
	}

	public override RepeatedField<HIKNLPBGJDK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DHKOABDIJCD Clone()
	{
		return new DHKOABDIJCD(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHKOABDIJCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
