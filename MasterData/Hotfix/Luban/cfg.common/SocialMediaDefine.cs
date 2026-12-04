using Luban.Serialization;

namespace cfg.common;

public sealed class SocialMediaDefine : BeanBase
{
	public readonly int Id;

	public readonly string PackageName;

	public readonly string UrlschemeAndroid;

	public readonly string UrlschemeIOS;

	public readonly string Url;

	public const int __ID__ = -1855988817;

	public SocialMediaDefine(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		PackageName = _buf.ReadString();
		UrlschemeAndroid = _buf.ReadString();
		UrlschemeIOS = _buf.ReadString();
		Url = _buf.ReadString();
	}

	public static SocialMediaDefine DeserializeSocialMediaDefine(ByteBuf _buf)
	{
		return new SocialMediaDefine(_buf);
	}

	public override int GetTypeId()
	{
		return -1855988817;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",packageName:" + PackageName + ",urlschemeAndroid:" + UrlschemeAndroid + ",urlschemeIOS:" + UrlschemeIOS + ",url:" + Url + ",}";
	}
}
