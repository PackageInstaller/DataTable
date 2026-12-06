using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class SkillAuxConditionInstant_BeHit : SkillAuxConditionInstant
{
	private string _alias = "";

	private bool _isCounter;

	private int _elemType;

	private string _skillAlias = "";

	public override bool Init(List<string> in_listConditionParam)
	{
		switch (_paramCount)
		{
		case 1:
			return true;
		case 2:
			_alias = in_listConditionParam.get_Item(1);
			goto case 1;
		case 3:
			_isCounter = in_listConditionParam.get_Item(2).ToBool();
			goto case 2;
		case 4:
			_elemType = in_listConditionParam.get_Item(3).ToInt();
			goto case 3;
		case 5:
			_skillAlias = in_listConditionParam.get_Item(4);
			goto case 4;
		default:
			return false;
		}
	}

	public override bool Check(DCombater in_selfNotNull, DCombater in_invoker, DCombater in_suffer, long[] in_extraParamLong, Vector3? in_extraParamVector3, string in_extraParamString)
	{
		if (in_extraParamLong != null && in_extraParamLong.Length >= 3)
		{
			if (_paramCount == 1)
			{
				return true;
			}
			if (_paramCount == 2 && !in_extraParamString.IsNullOrEmpty())
			{
				return in_extraParamString.LineSpliteContain_and(_alias);
			}
			if (_paramCount >= 3)
			{
				GameData_Bullet data = Singleton<DataHub>.Get().GetData<GameData_Bullet>((int)in_extraParamLong[0]);
				if (data == null)
				{
					return false;
				}
				if (!_alias.IsNullOrEmpty(containUnderLine: true) && !in_extraParamString.LineSpliteContain_and(_alias))
				{
					return false;
				}
				if (_isCounter && data.auxInvokeCounter == 0)
				{
					return false;
				}
				if (_elemType > 0 && data.RealDamageType(in_invoker) != _elemType)
				{
					return false;
				}
				if (!_skillAlias.IsNullOrEmpty())
				{
					GameData_Skill data2 = Singleton<DataHub>.Get().GetData<GameData_Skill>((int)in_extraParamLong[2]);
					if (data2 == null)
					{
						return false;
					}
					return !data2.alias.LineSpliteContain_and(_skillAlias);
				}
				return true;
			}
		}
		return false;
	}
}
