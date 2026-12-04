using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class BaseBattleCommand : ISerializeCustomPOD
{
	public static T Get<T>() where T : BaseBattleCommand, new()
	{
		return new T();
	}

	public virtual void Serialize(SOutputStream _buf)
	{
	}

	public virtual void DeSerialize(SInputStream _buf)
	{
	}

	protected virtual void OnSerialize(SOutputStream _buf)
	{
	}

	protected virtual void OnDeSerialize(SInputStream _buf)
	{
	}
}
