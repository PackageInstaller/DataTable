using Luban.Serialization;

namespace cfg.common;

public sealed class LocalizationOpen : BeanBase
{
	public readonly int LanguageId;

	public readonly string Desc;

	public readonly string LanguageName;

	public readonly bool Open;

	public const int __ID__ = 1004871238;

	public LocalizationOpen(ByteBuf _buf)
	{
		LanguageId = _buf.ReadInt();
		Desc = _buf.ReadString();
		LanguageName = _buf.ReadString();
		Open = _buf.ReadBool();
	}

	public static LocalizationOpen DeserializeLocalizationOpen(ByteBuf _buf)
	{
		return new LocalizationOpen(_buf);
	}

	public override int GetTypeId()
	{
		return 1004871238;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ languageId:" + LanguageId + ",desc:" + Desc + ",languageName:" + LanguageName + ",open:" + Open + ",}";
	}
}
