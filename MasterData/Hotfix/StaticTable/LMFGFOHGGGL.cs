using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMFGFOHGGGL : global::LINLNMOMNGG<CIMIJDFDJGI>, IMessage<LMFGFOHGGGL>, IMessage, IEquatable<LMFGFOHGGGL>, IDeepCloneable<LMFGFOHGGGL>
{
	private static readonly MessageParser<LMFGFOHGGGL> MMNJJHHIGGP = new MessageParser<LMFGFOHGGGL>(() => new LMFGFOHGGGL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CIMIJDFDJGI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CIMIJDFDJGI.IDHIIDONIOL);

	private readonly RepeatedField<CIMIJDFDJGI> LOMMLHFDEBO = new RepeatedField<CIMIJDFDJGI>();

	[DebuggerNonUserCode]
	public static MessageParser<LMFGFOHGGGL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDarkovBadgeFilterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CIMIJDFDJGI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public LMFGFOHGGGL Clone()
	{
		return new LMFGFOHGGGL(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LMFGFOHGGGL FAGMGGJEEDO)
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

	public override RepeatedField<CIMIJDFDJGI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public LMFGFOHGGGL(LMFGFOHGGGL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public LMFGFOHGGGL()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMFGFOHGGGL);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMFGFOHGGGL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
