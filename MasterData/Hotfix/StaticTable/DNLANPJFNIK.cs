using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DNLANPJFNIK : global::LINLNMOMNGG<AGBGLNNAPMG>, IMessage<DNLANPJFNIK>, IMessage, IEquatable<DNLANPJFNIK>, IDeepCloneable<DNLANPJFNIK>
{
	private static readonly MessageParser<DNLANPJFNIK> MMNJJHHIGGP = new MessageParser<DNLANPJFNIK>(() => new DNLANPJFNIK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AGBGLNNAPMG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AGBGLNNAPMG.IDHIIDONIOL);

	private readonly RepeatedField<AGBGLNNAPMG> LOMMLHFDEBO = new RepeatedField<AGBGLNNAPMG>();

	[DebuggerNonUserCode]
	public static MessageParser<DNLANPJFNIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AudioGroundTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AGBGLNNAPMG> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DNLANPJFNIK Clone()
	{
		return new DNLANPJFNIK(this);
	}

	[DebuggerNonUserCode]
	public DNLANPJFNIK(DNLANPJFNIK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DNLANPJFNIK);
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

	public override RepeatedField<AGBGLNNAPMG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DNLANPJFNIK FAGMGGJEEDO)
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
	public void MergeFrom(DNLANPJFNIK FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DNLANPJFNIK()
	{
	}
}
