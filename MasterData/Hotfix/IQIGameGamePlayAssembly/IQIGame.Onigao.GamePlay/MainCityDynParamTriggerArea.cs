using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.MainCityModuleConfig)]
public class MainCityDynParamTriggerArea : BaseMainCityEntityDynParam, ISerializeByteBuf
{
	public bool isRotatable;

	public RectInt rect;

	public int halfHeight;

	public override MainCityEntityDynParamType type => MainCityEntityDynParamType.TriggerArea;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(isRotatable);
		rect.Serialize(_buf);
		_buf.WriteInt(halfHeight);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		isRotatable = _buf.ReadBool();
		rect = default;
		rect = rect.Deserialize(_buf);
		halfHeight = _buf.ReadInt();
	}
}
