using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProShareBookPictureAlbumInfo : IMessage<ProShareBookPictureAlbumInfo>, IMessage, IEquatable<ProShareBookPictureAlbumInfo>, IDeepCloneable<ProShareBookPictureAlbumInfo>
{
	private static readonly MessageParser<ProShareBookPictureAlbumInfo> _parser = new MessageParser<ProShareBookPictureAlbumInfo>(() => new ProShareBookPictureAlbumInfo());

	private UnknownFieldSet _unknownFields;

	public const int idFieldNumber = 1;

	private int id_;

	public const int UnlockedActivitysFieldNumber = 2;

	private static readonly MapField<int, bool>.Codec _map_UnlockedActivitys_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 18u);

	private readonly MapField<int, bool> UnlockedActivitys_ = new MapField<int, bool>();

	[DebuggerNonUserCode]
	public static MessageParser<ProShareBookPictureAlbumInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(388);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, bool> UnlockedActivitys => UnlockedActivitys_;

	[DebuggerNonUserCode]
	public ProShareBookPictureAlbumInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProShareBookPictureAlbumInfo(ProShareBookPictureAlbumInfo p1)
		: this()
	{
		id_ = p1.id_;
		UnlockedActivitys_ = p1.UnlockedActivitys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProShareBookPictureAlbumInfo Clone()
	{
		return new ProShareBookPictureAlbumInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProShareBookPictureAlbumInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProShareBookPictureAlbumInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (id != p1.id)
		{
			return false;
		}
		if (!UnlockedActivitys.Equals(p1.UnlockedActivitys))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (id != 0)
		{
			num ^= id.GetHashCode();
		}
		num ^= UnlockedActivitys.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(id);
		}
		UnlockedActivitys_.WriteTo(p1, _map_UnlockedActivitys_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(id);
		}
		num += UnlockedActivitys_.CalculateSize(_map_UnlockedActivitys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProShareBookPictureAlbumInfo p1)
	{
		if (p1 != null)
		{
			if (p1.id != 0)
			{
				id = p1.id;
			}
			UnlockedActivitys_.Add(p1.UnlockedActivitys_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				id = p1.ReadInt32();
				break;
			case 18u:
				UnlockedActivitys_.AddEntriesFrom(p1, _map_UnlockedActivitys_codec);
				break;
			}
		}
	}
}
