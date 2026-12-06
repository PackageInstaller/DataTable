using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMHAPDCNNDF : global::LINLNMOMNGG<BAMHONKFCEL>, IMessage<NMHAPDCNNDF>, IMessage, IEquatable<NMHAPDCNNDF>, IDeepCloneable<NMHAPDCNNDF>
{
	private static readonly MessageParser<NMHAPDCNNDF> MMNJJHHIGGP = new MessageParser<NMHAPDCNNDF>(() => new NMHAPDCNNDF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BAMHONKFCEL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BAMHONKFCEL.IDHIIDONIOL);

	private readonly RepeatedField<BAMHONKFCEL> LOMMLHFDEBO = new RepeatedField<BAMHONKFCEL>();

	[DebuggerNonUserCode]
	public static MessageParser<NMHAPDCNNDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAisysRusherCommonReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BAMHONKFCEL> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public NMHAPDCNNDF(NMHAPDCNNDF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(NMHAPDCNNDF FAGMGGJEEDO)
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

	public override RepeatedField<BAMHONKFCEL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public NMHAPDCNNDF Clone()
	{
		return new NMHAPDCNNDF(this);
	}

	[DebuggerNonUserCode]
	public NMHAPDCNNDF()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMHAPDCNNDF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMHAPDCNNDF);
	}
}
