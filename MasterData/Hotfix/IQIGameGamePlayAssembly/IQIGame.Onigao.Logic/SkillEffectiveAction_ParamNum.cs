using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_ParamNum : ISerializeByteBuf
{
	public long dataGuid;

	public int key;

	public int value;

	public int paramType;

	public SkillEffectiveAction_ParamBase dynamicParam;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteLong(dataGuid);
		_buf.WriteInt(key);
		_buf.WriteInt(value);
		_buf.WriteInt(paramType);
		_buf.SerializeObject(dynamicParam);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		dataGuid = _buf.ReadLong();
		key = _buf.ReadInt();
		value = _buf.ReadInt();
		paramType = _buf.ReadInt();
		dynamicParam = SkillEffectiveAction_ParamBase.Create(paramType);
		_buf.DeSerializeObject(ref dynamicParam);
	}

	public LFloat GetValue(Unit attacker, Unit target, SkillEffectiveContext context)
	{
		if (key < 0 && dynamicParam == null)
		{
			return value.ToLFloat();
		}
		if (dynamicParam != null)
		{
			return dynamicParam.GetValueNum(attacker, target, context);
		}
		Dictionary<long, Dictionary<int, TAny>> dictionary = null;
		if (target != null && !context.runtimeData.TryGetValue(target, out dictionary))
		{
			dictionary = context.runtimeWithoutTarget;
		}
		if (dictionary != null && dictionary.TryGetValue(dataGuid, out var dictionary2))
		{
			dictionary2.TryGetValue(key, out var obj);
			return TAnyHelper.GetAny<LFloat>(obj);
		}
		return LFloat.zero;
	}
}
