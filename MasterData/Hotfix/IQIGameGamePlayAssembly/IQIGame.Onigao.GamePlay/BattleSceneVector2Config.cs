using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BattleSceneConfig)]
public class BattleSceneVector2Config : SerializeCustomConfig
{
	public long x;

	public long y;

	public LVector2 ToLVector2()
	{
		return new LVector2(isUseRawVal: true, x, y);
	}

	public BattleSceneVector2Config()
	{
	}

	public BattleSceneVector2Config(int x, int y)
	{
		this.x = (long)x * 10000L;
		this.y = (long)y * 10000L;
	}

	public static BattleSceneVector2Config FromLVector2(LVector2 vector)
	{
		return new BattleSceneVector2Config
		{
			x = vector.x._val,
			y = vector.y._val
		};
	}

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteLong(x);
		_buf.WriteLong(y);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		x = _buf.ReadLong();
		y = _buf.ReadLong();
		OnDeSerialize(_buf);
	}
}
