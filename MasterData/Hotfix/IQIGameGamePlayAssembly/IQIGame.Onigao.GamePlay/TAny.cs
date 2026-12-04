using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public interface TAny
{
	void Serialize(SOutputStream _buf);

	void DeSerialize(SInputStream _buf);

	void Free();
}
