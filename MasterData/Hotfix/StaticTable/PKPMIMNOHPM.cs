using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKPMIMNOHPM : global::LINLNMOMNGG<MBODMMLLPAP>, IMessage<PKPMIMNOHPM>, IMessage, IEquatable<PKPMIMNOHPM>, IDeepCloneable<PKPMIMNOHPM>
{
	private static readonly MessageParser<PKPMIMNOHPM> MMNJJHHIGGP = new MessageParser<PKPMIMNOHPM>(() => new PKPMIMNOHPM());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MBODMMLLPAP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MBODMMLLPAP.IDHIIDONIOL);

	private readonly RepeatedField<MBODMMLLPAP> LOMMLHFDEBO = new RepeatedField<MBODMMLLPAP>();

	[DebuggerNonUserCode]
	public static MessageParser<PKPMIMNOHPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattleBaseReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MBODMMLLPAP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(PKPMIMNOHPM FAGMGGJEEDO)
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
	public PKPMIMNOHPM(PKPMIMNOHPM FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PKPMIMNOHPM()
	{
	}

	public override RepeatedField<MBODMMLLPAP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PKPMIMNOHPM Clone()
	{
		return new PKPMIMNOHPM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKPMIMNOHPM FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKPMIMNOHPM);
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
}
