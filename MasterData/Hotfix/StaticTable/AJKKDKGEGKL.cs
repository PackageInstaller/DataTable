using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AJKKDKGEGKL : global::LINLNMOMNGG<IPEDLMPGEDD>, IMessage<AJKKDKGEGKL>, IMessage, IEquatable<AJKKDKGEGKL>, IDeepCloneable<AJKKDKGEGKL>
{
	private static readonly MessageParser<AJKKDKGEGKL> MMNJJHHIGGP = new MessageParser<AJKKDKGEGKL>(() => new AJKKDKGEGKL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPEDLMPGEDD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPEDLMPGEDD.IDHIIDONIOL);

	private readonly RepeatedField<IPEDLMPGEDD> LOMMLHFDEBO = new RepeatedField<IPEDLMPGEDD>();

	[DebuggerNonUserCode]
	public static MessageParser<AJKKDKGEGKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivitySigninBpReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPEDLMPGEDD> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IPEDLMPGEDD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJKKDKGEGKL);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public AJKKDKGEGKL()
	{
	}

	[DebuggerNonUserCode]
	public AJKKDKGEGKL Clone()
	{
		return new AJKKDKGEGKL(this);
	}

	[DebuggerNonUserCode]
	public AJKKDKGEGKL(AJKKDKGEGKL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(AJKKDKGEGKL FAGMGGJEEDO)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AJKKDKGEGKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
