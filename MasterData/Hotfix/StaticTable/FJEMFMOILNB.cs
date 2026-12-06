using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJEMFMOILNB : global::LINLNMOMNGG<HMFDHNJIIKM>, IMessage<FJEMFMOILNB>, IMessage, IEquatable<FJEMFMOILNB>, IDeepCloneable<FJEMFMOILNB>
{
	private static readonly MessageParser<FJEMFMOILNB> MMNJJHHIGGP = new MessageParser<FJEMFMOILNB>(() => new FJEMFMOILNB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HMFDHNJIIKM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HMFDHNJIIKM.IDHIIDONIOL);

	private readonly RepeatedField<HMFDHNJIIKM> LOMMLHFDEBO = new RepeatedField<HMFDHNJIIKM>();

	[DebuggerNonUserCode]
	public static MessageParser<FJEMFMOILNB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCommandcenterCameraReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HMFDHNJIIKM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FJEMFMOILNB(FJEMFMOILNB FAGMGGJEEDO)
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
	public FJEMFMOILNB Clone()
	{
		return new FJEMFMOILNB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJEMFMOILNB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJEMFMOILNB);
	}

	[DebuggerNonUserCode]
	public bool Equals(FJEMFMOILNB FAGMGGJEEDO)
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

	public override RepeatedField<HMFDHNJIIKM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public FJEMFMOILNB()
	{
	}
}
