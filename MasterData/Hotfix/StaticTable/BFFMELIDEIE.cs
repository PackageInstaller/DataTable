using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BFFMELIDEIE : global::LINLNMOMNGG<GGLBONEKAKJ>, IMessage<BFFMELIDEIE>, IMessage, IEquatable<BFFMELIDEIE>, IDeepCloneable<BFFMELIDEIE>
{
	private static readonly MessageParser<BFFMELIDEIE> MMNJJHHIGGP = new MessageParser<BFFMELIDEIE>(() => new BFFMELIDEIE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GGLBONEKAKJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GGLBONEKAKJ.IDHIIDONIOL);

	private readonly RepeatedField<GGLBONEKAKJ> LOMMLHFDEBO = new RepeatedField<GGLBONEKAKJ>();

	[DebuggerNonUserCode]
	public static MessageParser<BFFMELIDEIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiChatPushGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GGLBONEKAKJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BFFMELIDEIE(BFFMELIDEIE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(BFFMELIDEIE FAGMGGJEEDO)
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
	public void MergeFrom(BFFMELIDEIE FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFFMELIDEIE);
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
	public BFFMELIDEIE()
	{
	}

	[DebuggerNonUserCode]
	public BFFMELIDEIE Clone()
	{
		return new BFFMELIDEIE(this);
	}

	public override RepeatedField<GGLBONEKAKJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
