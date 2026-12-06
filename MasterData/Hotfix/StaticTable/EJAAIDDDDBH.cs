using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EJAAIDDDDBH : global::LINLNMOMNGG<DNBCJEEGEMC>, IMessage<EJAAIDDDDBH>, IMessage, IEquatable<EJAAIDDDDBH>, IDeepCloneable<EJAAIDDDDBH>
{
	private static readonly MessageParser<EJAAIDDDDBH> MMNJJHHIGGP = new MessageParser<EJAAIDDDDBH>(() => new EJAAIDDDDBH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DNBCJEEGEMC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DNBCJEEGEMC.IDHIIDONIOL);

	private readonly RepeatedField<DNBCJEEGEMC> LOMMLHFDEBO = new RepeatedField<DNBCJEEGEMC>();

	[DebuggerNonUserCode]
	public static MessageParser<EJAAIDDDDBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbySpecialReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DNBCJEEGEMC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public EJAAIDDDDBH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EJAAIDDDDBH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EJAAIDDDDBH);
	}

	[DebuggerNonUserCode]
	public bool Equals(EJAAIDDDDBH FAGMGGJEEDO)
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
	public EJAAIDDDDBH Clone()
	{
		return new EJAAIDDDDBH(this);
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

	public override RepeatedField<DNBCJEEGEMC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EJAAIDDDDBH(EJAAIDDDDBH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
