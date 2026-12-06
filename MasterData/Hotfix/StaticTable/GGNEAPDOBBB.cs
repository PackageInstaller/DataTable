using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GGNEAPDOBBB : global::LINLNMOMNGG<NCJNHLEHOIH>, IMessage<GGNEAPDOBBB>, IMessage, IEquatable<GGNEAPDOBBB>, IDeepCloneable<GGNEAPDOBBB>
{
	private static readonly MessageParser<GGNEAPDOBBB> MMNJJHHIGGP = new MessageParser<GGNEAPDOBBB>(() => new GGNEAPDOBBB());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<NCJNHLEHOIH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, NCJNHLEHOIH.IDHIIDONIOL);

	private readonly RepeatedField<NCJNHLEHOIH> LOMMLHFDEBO = new RepeatedField<NCJNHLEHOIH>();

	[DebuggerNonUserCode]
	public static MessageParser<GGNEAPDOBBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FestivalCareGunGroupCareIdReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<NCJNHLEHOIH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GGNEAPDOBBB(GGNEAPDOBBB FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public GGNEAPDOBBB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(GGNEAPDOBBB FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGNEAPDOBBB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<NCJNHLEHOIH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public GGNEAPDOBBB Clone()
	{
		return new GGNEAPDOBBB(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGNEAPDOBBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
