using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_CustomInt : SkillEffectiveAction_ParamBase
{
	public bool isAttacker;

	public ECustomProperty type;

	public string customKey;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteBool(isAttacker);
		_buf.WriteInt((int)type);
		_buf.WriteString(customKey);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		isAttacker = _buf.ReadBool();
		type = (ECustomProperty)_buf.ReadInt();
		customKey = _buf.ReadString();
	}

	public override LFloat GetValueNum(Unit attacker, Unit target, SkillEffectiveContext context)
	{
		CustomPropertyComponent component = (isAttacker ? attacker : target).GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		LFloat zero = LFloat.zero;
		if (!string.IsNullOrEmpty(customKey))
		{
			return component.GetProperty(customKey).ToLFloat();
		}
		return component.GetProperty<int>(type).ToLFloat();
	}
}
