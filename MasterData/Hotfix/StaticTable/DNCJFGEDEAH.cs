using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNCJFGEDEAH : global::LINLNMOMNGG<AEJLJDHDADO>, IMessage<DNCJFGEDEAH>, IMessage, IEquatable<DNCJFGEDEAH>, IDeepCloneable<DNCJFGEDEAH>
{
	private static readonly MessageParser<DNCJFGEDEAH> MMNJJHHIGGP = new MessageParser<DNCJFGEDEAH>(() => new DNCJFGEDEAH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AEJLJDHDADO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AEJLJDHDADO.IDHIIDONIOL);

	private readonly RepeatedField<AEJLJDHDADO> LOMMLHFDEBO = new RepeatedField<AEJLJDHDADO>();

	[DebuggerNonUserCode]
	public static MessageParser<DNCJFGEDEAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameProtocolEffectReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AEJLJDHDADO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<AEJLJDHDADO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DNCJFGEDEAH FAGMGGJEEDO)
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
	public bool Equals(DNCJFGEDEAH FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DNCJFGEDEAH()
	{
	}

	[DebuggerNonUserCode]
	public DNCJFGEDEAH(DNCJFGEDEAH FAGMGGJEEDO)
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
	public DNCJFGEDEAH Clone()
	{
		return new DNCJFGEDEAH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNCJFGEDEAH);
	}
}
