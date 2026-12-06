using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MPKNEAANMBB : global::LINLNMOMNGG<KFGDGGJOILA>, IMessage<MPKNEAANMBB>, IMessage, IEquatable<MPKNEAANMBB>, IDeepCloneable<MPKNEAANMBB>
{
	private static readonly MessageParser<MPKNEAANMBB> MMNJJHHIGGP = new MessageParser<MPKNEAANMBB>(() => new MPKNEAANMBB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KFGDGGJOILA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KFGDGGJOILA.IDHIIDONIOL);

	private readonly RepeatedField<KFGDGGJOILA> LOMMLHFDEBO = new RepeatedField<KFGDGGJOILA>();

	[DebuggerNonUserCode]
	public static MessageParser<MPKNEAANMBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassRecommendReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KFGDGGJOILA> MDOEPDEILIN => LOMMLHFDEBO;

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
	public MPKNEAANMBB Clone()
	{
		return new MPKNEAANMBB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<KFGDGGJOILA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public MPKNEAANMBB(MPKNEAANMBB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPKNEAANMBB);
	}

	[DebuggerNonUserCode]
	public bool Equals(MPKNEAANMBB FAGMGGJEEDO)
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
	public MPKNEAANMBB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MPKNEAANMBB FAGMGGJEEDO)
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
}
