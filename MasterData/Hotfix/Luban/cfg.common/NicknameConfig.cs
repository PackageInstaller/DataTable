using Luban.Serialization;

namespace cfg.common;

public sealed class NicknameConfig : BeanBase
{
	public readonly int Id;

	public readonly string FirstNameZhCn;

	public readonly string LastNameZhCn;

	public readonly string FirstNameEn;

	public readonly string LastNameEn;

	public readonly string FirstNameRu;

	public readonly string LastNameRu;

	public readonly string FirstNameTh;

	public readonly string LastNameTh;

	public readonly string FirstNameId;

	public readonly string LastNameId;

	public const int __ID__ = 808375251;

	public NicknameConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		FirstNameZhCn = _buf.ReadString();
		LastNameZhCn = _buf.ReadString();
		FirstNameEn = _buf.ReadString();
		LastNameEn = _buf.ReadString();
		FirstNameRu = _buf.ReadString();
		LastNameRu = _buf.ReadString();
		FirstNameTh = _buf.ReadString();
		LastNameTh = _buf.ReadString();
		FirstNameId = _buf.ReadString();
		LastNameId = _buf.ReadString();
	}

	public static NicknameConfig DeserializeNicknameConfig(ByteBuf _buf)
	{
		return new NicknameConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 808375251;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",firstNameZhCn:" + FirstNameZhCn + ",lastNameZhCn:" + LastNameZhCn + ",firstNameEn:" + FirstNameEn + ",lastNameEn:" + LastNameEn + ",firstNameRu:" + FirstNameRu + ",lastNameRu:" + LastNameRu + ",firstNameTh:" + FirstNameTh + ",lastNameTh:" + LastNameTh + ",firstNameId:" + FirstNameId + ",lastNameId:" + LastNameId + ",}";
	}
}
