using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ShareBookDataSectionNtf : IMessage<ShareBookDataSectionNtf>, IMessage, IEquatable<ShareBookDataSectionNtf>, IDeepCloneable<ShareBookDataSectionNtf>
{
	private static readonly MessageParser<ShareBookDataSectionNtf> _parser = new MessageParser<ShareBookDataSectionNtf>(() => new ShareBookDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private int Version_;

	public const int UnLockPictureAlbumFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_UnLockPictureAlbum_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> UnLockPictureAlbum_ = new RepeatedField<int>();

	public const int SharedPictureAlbumFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SharedPictureAlbum_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> SharedPictureAlbum_ = new RepeatedField<int>();

	public const int PictureAlbumInfosFieldNumber = 4;

	private static readonly FieldCodec<ProShareBookPictureAlbumInfo> _repeated_PictureAlbumInfos_codec = FieldCodec.ForMessage(34u, ProShareBookPictureAlbumInfo.Parser);

	private readonly RepeatedField<ProShareBookPictureAlbumInfo> PictureAlbumInfos_ = new RepeatedField<ProShareBookPictureAlbumInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ShareBookDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> UnLockPictureAlbum => UnLockPictureAlbum_;

	[DebuggerNonUserCode]
	public RepeatedField<int> SharedPictureAlbum => SharedPictureAlbum_;

	[DebuggerNonUserCode]
	public RepeatedField<ProShareBookPictureAlbumInfo> PictureAlbumInfos => PictureAlbumInfos_;

	[DebuggerNonUserCode]
	public ShareBookDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ShareBookDataSectionNtf(ShareBookDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		UnLockPictureAlbum_ = _1.UnLockPictureAlbum_.Clone();
		SharedPictureAlbum_ = _1.SharedPictureAlbum_.Clone();
		PictureAlbumInfos_ = _1.PictureAlbumInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShareBookDataSectionNtf Clone()
	{
		return new ShareBookDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ShareBookDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShareBookDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!UnLockPictureAlbum_.Equals(_1.UnLockPictureAlbum_))
		{
			return false;
		}
		if (!SharedPictureAlbum_.Equals(_1.SharedPictureAlbum_))
		{
			return false;
		}
		if (!PictureAlbumInfos_.Equals(_1.PictureAlbumInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= UnLockPictureAlbum_.GetHashCode();
		num ^= SharedPictureAlbum_.GetHashCode();
		num ^= PictureAlbumInfos_.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Version);
		}
		UnLockPictureAlbum_.WriteTo(_1, _repeated_UnLockPictureAlbum_codec);
		SharedPictureAlbum_.WriteTo(_1, _repeated_SharedPictureAlbum_codec);
		PictureAlbumInfos_.WriteTo(_1, _repeated_PictureAlbumInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Version);
		}
		num += UnLockPictureAlbum_.CalculateSize(_repeated_UnLockPictureAlbum_codec);
		num += SharedPictureAlbum_.CalculateSize(_repeated_SharedPictureAlbum_codec);
		num += PictureAlbumInfos_.CalculateSize(_repeated_PictureAlbumInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ShareBookDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			UnLockPictureAlbum_.Add(_1.UnLockPictureAlbum_);
			SharedPictureAlbum_.Add(_1.SharedPictureAlbum_);
			PictureAlbumInfos_.Add(_1.PictureAlbumInfos_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Version = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				UnLockPictureAlbum_.AddEntriesFrom(_1, _repeated_UnLockPictureAlbum_codec);
				break;
			case 24u:
			case 26u:
				SharedPictureAlbum_.AddEntriesFrom(_1, _repeated_SharedPictureAlbum_codec);
				break;
			case 34u:
				PictureAlbumInfos_.AddEntriesFrom(_1, _repeated_PictureAlbumInfos_codec);
				break;
			}
		}
	}
}
