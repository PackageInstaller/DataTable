using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NBPHGHLAANJ : global::LINLNMOMNGG<NGKKDGMEDHC>, IMessage<NBPHGHLAANJ>, IMessage, IEquatable<NBPHGHLAANJ>, IDeepCloneable<NBPHGHLAANJ>
{
	private static readonly MessageParser<NBPHGHLAANJ> MMNJJHHIGGP = new MessageParser<NBPHGHLAANJ>(() => new NBPHGHLAANJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NGKKDGMEDHC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NGKKDGMEDHC.IDHIIDONIOL);

	private readonly RepeatedField<NGKKDGMEDHC> LOMMLHFDEBO = new RepeatedField<NGKKDGMEDHC>();

	[DebuggerNonUserCode]
	public static MessageParser<NBPHGHLAANJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameIdReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NGKKDGMEDHC> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<NGKKDGMEDHC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NBPHGHLAANJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NBPHGHLAANJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public NBPHGHLAANJ()
	{
	}

	[DebuggerNonUserCode]
	public NBPHGHLAANJ(NBPHGHLAANJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(NBPHGHLAANJ FAGMGGJEEDO)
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
	public NBPHGHLAANJ Clone()
	{
		return new NBPHGHLAANJ(this);
	}
}
