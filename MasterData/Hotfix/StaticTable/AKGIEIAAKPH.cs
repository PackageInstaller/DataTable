using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AKGIEIAAKPH : global::LINLNMOMNGG<MLKFMDJCJFK>, IMessage<AKGIEIAAKPH>, IMessage, IEquatable<AKGIEIAAKPH>, IDeepCloneable<AKGIEIAAKPH>
{
	private static readonly MessageParser<AKGIEIAAKPH> MMNJJHHIGGP = new MessageParser<AKGIEIAAKPH>(() => new AKGIEIAAKPH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MLKFMDJCJFK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MLKFMDJCJFK.IDHIIDONIOL);

	private readonly RepeatedField<MLKFMDJCJFK> LOMMLHFDEBO = new RepeatedField<MLKFMDJCJFK>();

	[DebuggerNonUserCode]
	public static MessageParser<AKGIEIAAKPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BehaviorMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MLKFMDJCJFK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public AKGIEIAAKPH Clone()
	{
		return new AKGIEIAAKPH(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AKGIEIAAKPH()
	{
	}

	public override RepeatedField<MLKFMDJCJFK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AKGIEIAAKPH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AKGIEIAAKPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
	public bool Equals(AKGIEIAAKPH FAGMGGJEEDO)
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
	public AKGIEIAAKPH(AKGIEIAAKPH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
