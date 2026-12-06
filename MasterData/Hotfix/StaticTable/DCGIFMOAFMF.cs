using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DCGIFMOAFMF : global::LINLNMOMNGG<COIDLJDMAJC>, IMessage<DCGIFMOAFMF>, IMessage, IEquatable<DCGIFMOAFMF>, IDeepCloneable<DCGIFMOAFMF>
{
	private static readonly MessageParser<DCGIFMOAFMF> MMNJJHHIGGP = new MessageParser<DCGIFMOAFMF>(() => new DCGIFMOAFMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<COIDLJDMAJC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, COIDLJDMAJC.IDHIIDONIOL);

	private readonly RepeatedField<COIDLJDMAJC> LOMMLHFDEBO = new RepeatedField<COIDLJDMAJC>();

	[DebuggerNonUserCode]
	public static MessageParser<DCGIFMOAFMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MnShootSkillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<COIDLJDMAJC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public DCGIFMOAFMF(DCGIFMOAFMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public bool Equals(DCGIFMOAFMF FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCGIFMOAFMF);
	}

	[DebuggerNonUserCode]
	public DCGIFMOAFMF Clone()
	{
		return new DCGIFMOAFMF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCGIFMOAFMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<COIDLJDMAJC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DCGIFMOAFMF()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
