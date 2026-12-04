namespace IQIGame.Onigao.Framework.Serialization;

public interface ISerializeCustomPOD
{
	void Serialize(SOutputStream _buf);

	void DeSerialize(SInputStream _buf);
}
