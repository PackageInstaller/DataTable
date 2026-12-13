using System;
using System.Collections.Generic;
using FixMath.NET;

namespace BlackJack.ConfigData;

public sealed class ActorSignMultHelper
{
	private static Fix64[,] m_restrainedMults;

	private static Fix64[,] m_stormMults;

	public static void Init(IEnumerable<KeyValuePair<int, ConfigDataActorSignRestrainedMultInfo>> _1, IEnumerable<KeyValuePair<int, ConfigDataActorSignStormMultInfo>> _1)
	{
		m_restrainedMults = new Fix64[9, 9];
		foreach (KeyValuePair<int, ConfigDataActorSignRestrainedMultInfo> item in _1)
		{
			ConfigDataActorSignRestrainedMultInfo value = item.Value;
			m_restrainedMults[GetSignIndex(value.SrcSign), GetSignIndex(ActorSign.ActorSign_None)] = new Fix64(value.NoneMult);
			m_restrainedMults[GetSignIndex(value.SrcSign), GetSignIndex(ActorSign.ActorSign_Fire)] = new Fix64(value.FireMult);
			m_restrainedMults[GetSignIndex(value.SrcSign), GetSignIndex(ActorSign.ActorSign_Ice)] = new Fix64(value.IceMult);
			m_restrainedMults[GetSignIndex(value.SrcSign), GetSignIndex(ActorSign.ActorSign_Electricity)] = new Fix64(value.ElectricityMult);
			m_restrainedMults[GetSignIndex(value.SrcSign), GetSignIndex(ActorSign.ActorSign_Light)] = new Fix64(value.LightMult);
			m_restrainedMults[GetSignIndex(value.SrcSign), GetSignIndex(ActorSign.ActorSign_Shadow)] = new Fix64(value.ShadowMult);
			m_restrainedMults[GetSignIndex(value.SrcSign), GetSignIndex(ActorSign.ActorSign_Dusk)] = new Fix64(value.DuskMult);
			m_restrainedMults[GetSignIndex(value.SrcSign), GetSignIndex(ActorSign.ActorSign_God)] = new Fix64(value.GodMult);
			m_restrainedMults[GetSignIndex(value.SrcSign), GetSignIndex(ActorSign.ActorSign_Demon)] = new Fix64(value.DemonMult);
		}
		m_stormMults = new Fix64[9, 9];
		foreach (KeyValuePair<int, ConfigDataActorSignStormMultInfo> item2 in _1)
		{
			ConfigDataActorSignStormMultInfo value2 = item2.Value;
			m_stormMults[GetSignIndex(value2.SrcSign), GetSignIndex(ActorSign.ActorSign_None)] = new Fix64(value2.NoneMult);
			m_stormMults[GetSignIndex(value2.SrcSign), GetSignIndex(ActorSign.ActorSign_Fire)] = new Fix64(value2.FireMult);
			m_stormMults[GetSignIndex(value2.SrcSign), GetSignIndex(ActorSign.ActorSign_Ice)] = new Fix64(value2.IceMult);
			m_stormMults[GetSignIndex(value2.SrcSign), GetSignIndex(ActorSign.ActorSign_Electricity)] = new Fix64(value2.ElectricityMult);
			m_stormMults[GetSignIndex(value2.SrcSign), GetSignIndex(ActorSign.ActorSign_Light)] = new Fix64(value2.LightMult);
			m_stormMults[GetSignIndex(value2.SrcSign), GetSignIndex(ActorSign.ActorSign_Shadow)] = new Fix64(value2.ShadowMult);
			m_stormMults[GetSignIndex(value2.SrcSign), GetSignIndex(ActorSign.ActorSign_Dusk)] = new Fix64(value2.DuskMult);
			m_stormMults[GetSignIndex(value2.SrcSign), GetSignIndex(ActorSign.ActorSign_God)] = new Fix64(value2.GodMult);
			m_stormMults[GetSignIndex(value2.SrcSign), GetSignIndex(ActorSign.ActorSign_Demon)] = new Fix64(value2.DemonMult);
		}
	}

	public static int GetActorSignRestraint(ActorSign _1, ActorSign _1)
	{
		Fix64 fix = m_restrainedMults[GetSignIndex(_1), GetSignIndex(_1)];
		if (fix == Fix64.Zero)
		{
			return 0;
		}
		if (fix > Fix64.Zero)
		{
			return 1;
		}
		return -1;
	}

	public static ActorSign GetRestraintActorSign(ActorSign _1)
	{
		if (_1 <= ActorSign.ActorSign_Unknow)
		{
			return _1;
		}
		foreach (ActorSign value in Enum.GetValues(typeof(ActorSign)))
		{
			if (value > ActorSign.ActorSign_Unknow && GetActorSignRestraint(_1, value) > 0)
			{
				return value;
			}
		}
		return _1;
	}

	public static Fix64 GetActorSignRestrainedMult(ActorSign _1, ActorSign _1)
	{
		return m_restrainedMults[GetSignIndex(_1), GetSignIndex(_1)];
	}

	public static Fix64 GetActorSignRestrainedStormMult(ActorSign _1, ActorSign _1)
	{
		return m_stormMults[GetSignIndex(_1), GetSignIndex(_1)];
	}

	public static PropertiesId? GetActorSignEnhancePropertiesIdFinal(ActorSign _1, ActorSign _1)
	{
		PropertiesId? result = null;
		if (_1 == ActorSign.ActorSign_Ice && _1 == ActorSign.ActorSign_Fire)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Ice2Fire_F;
		}
		else if (_1 == ActorSign.ActorSign_Electricity && _1 == ActorSign.ActorSign_Ice)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Ice_F;
		}
		else if (_1 == ActorSign.ActorSign_Fire && _1 == ActorSign.ActorSign_Electricity)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Fire2Electricity_F;
		}
		else if (_1 == ActorSign.ActorSign_Light && _1 == ActorSign.ActorSign_Shadow)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Light2Shadow_F;
		}
		else if (_1 == ActorSign.ActorSign_Shadow && _1 == ActorSign.ActorSign_Light)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Light_F;
		}
		else if (_1 == ActorSign.ActorSign_Dusk && _1 == ActorSign.ActorSign_Light)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Dusk2Light_F;
		}
		else if (_1 == ActorSign.ActorSign_Shadow && _1 == ActorSign.ActorSign_Dusk)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Shadow2Dusk_F;
		}
		else if (_1 == ActorSign.ActorSign_Fire && _1 == ActorSign.ActorSign_Demon)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Fire2Demon_F;
		}
		else if (_1 == ActorSign.ActorSign_Ice && _1 == ActorSign.ActorSign_Demon)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Ice2Demon_F;
		}
		else if (_1 == ActorSign.ActorSign_Electricity && _1 == ActorSign.ActorSign_Demon)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Electricity2Demon_F;
		}
		else if (_1 == ActorSign.ActorSign_Light && _1 == ActorSign.ActorSign_God)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Light2God_F;
		}
		else if (_1 == ActorSign.ActorSign_Shadow && _1 == ActorSign.ActorSign_God)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Shadow2God_F;
		}
		else if (_1 == ActorSign.ActorSign_Dusk && _1 == ActorSign.ActorSign_God)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Dusk2God_F;
		}
		else if (_1 == ActorSign.ActorSign_God && _1 == ActorSign.ActorSign_Fire)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_God2Fire_F;
		}
		else if (_1 == ActorSign.ActorSign_God && _1 == ActorSign.ActorSign_Ice)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_God2Ice_F;
		}
		else if (_1 == ActorSign.ActorSign_God && _1 == ActorSign.ActorSign_Electricity)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_God2Electricity_F;
		}
		else if (_1 == ActorSign.ActorSign_Demon && _1 == ActorSign.ActorSign_Light)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Demon2Light_F;
		}
		else if (_1 == ActorSign.ActorSign_Demon && _1 == ActorSign.ActorSign_Shadow)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Demon2Shadow_F;
		}
		else if (_1 == ActorSign.ActorSign_Demon && _1 == ActorSign.ActorSign_Dusk)
		{
			result = PropertiesId.PropertiesId_ActorSignEnhance_Demon2Dusk_F;
		}
		return result;
	}

	public static PropertiesId? GetActorSignEnhanceAsTargetPropertiesId(ActorSign _1, ActorSign _1)
	{
		if (_1 == ActorSign.ActorSign_Ice && _1 == ActorSign.ActorSign_Fire)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Ice2Fire_D;
		}
		if (_1 == ActorSign.ActorSign_Electricity && _1 == ActorSign.ActorSign_Ice)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Electricity2Ice_D;
		}
		if (_1 == ActorSign.ActorSign_Fire && _1 == ActorSign.ActorSign_Electricity)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Fire2Electricity_D;
		}
		if (_1 == ActorSign.ActorSign_Light && _1 == ActorSign.ActorSign_Shadow)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Light2Shadow_D;
		}
		if (_1 == ActorSign.ActorSign_Dusk && _1 == ActorSign.ActorSign_Light)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Dusk2Light_D;
		}
		if (_1 == ActorSign.ActorSign_Shadow && _1 == ActorSign.ActorSign_Dusk)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Shadow2Dusk_D;
		}
		if (_1 == ActorSign.ActorSign_God && _1 == ActorSign.ActorSign_Fire)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_God2Fire_D;
		}
		if (_1 == ActorSign.ActorSign_God && _1 == ActorSign.ActorSign_Ice)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_God2Ice_D;
		}
		if (_1 == ActorSign.ActorSign_God && _1 == ActorSign.ActorSign_Electricity)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_God2Electricity_D;
		}
		if (_1 == ActorSign.ActorSign_Demon && _1 == ActorSign.ActorSign_Light)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Demon2Light_D;
		}
		if (_1 == ActorSign.ActorSign_Demon && _1 == ActorSign.ActorSign_Shadow)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Demon2Shadow_D;
		}
		if (_1 == ActorSign.ActorSign_Demon && _1 == ActorSign.ActorSign_Dusk)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Demon2Dusk_D;
		}
		if (_1 == ActorSign.ActorSign_Light && _1 == ActorSign.ActorSign_God)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Light2God_D;
		}
		if (_1 == ActorSign.ActorSign_Shadow && _1 == ActorSign.ActorSign_God)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Shadow2God_D;
		}
		if (_1 == ActorSign.ActorSign_Dusk && _1 == ActorSign.ActorSign_God)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Dusk2God_D;
		}
		if (_1 == ActorSign.ActorSign_Fire && _1 == ActorSign.ActorSign_Demon)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Fire2Demon_D;
		}
		if (_1 == ActorSign.ActorSign_Ice && _1 == ActorSign.ActorSign_Demon)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Ice2Demon_D;
		}
		if (_1 == ActorSign.ActorSign_Electricity && _1 == ActorSign.ActorSign_Demon)
		{
			return PropertiesId.PropertiesId_ActorSignEnhanceAsTarget_Electricity2Demon_D;
		}
		return null;
	}

	public static PropertiesId? GetAny2SignEnhancePropertiesIdBySrcSign(ActorSign _1)
	{
		PropertiesId? result = null;
		switch (_1)
		{
		case ActorSign.ActorSign_Fire:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Electricity_S;
			break;
		case ActorSign.ActorSign_Ice:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Fire_S;
			break;
		case ActorSign.ActorSign_Electricity:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Ice_S;
			break;
		case ActorSign.ActorSign_Light:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Shadow_S;
			break;
		case ActorSign.ActorSign_Shadow:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Dusk_S;
			break;
		case ActorSign.ActorSign_Dusk:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Light_S;
			break;
		case ActorSign.ActorSign_God:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2God_S;
			break;
		case ActorSign.ActorSign_Demon:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Demon_S;
			break;
		}
		return result;
	}

	public static PropertiesId? GetAny2SignEnhancePropertiesIdByTargetSign(ActorSign _1)
	{
		PropertiesId? result = null;
		switch (_1)
		{
		case ActorSign.ActorSign_Fire:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Fire_S;
			break;
		case ActorSign.ActorSign_Ice:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Ice_S;
			break;
		case ActorSign.ActorSign_Electricity:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Electricity_S;
			break;
		case ActorSign.ActorSign_Light:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Light_S;
			break;
		case ActorSign.ActorSign_Shadow:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Shadow_S;
			break;
		case ActorSign.ActorSign_Dusk:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Dusk_S;
			break;
		case ActorSign.ActorSign_God:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2God_S;
			break;
		case ActorSign.ActorSign_Demon:
			result = PropertiesId.PropertiesId_ActorSignEnhance_Any2Demon_S;
			break;
		}
		return result;
	}

	private static int GetSignIndex(ActorSign _1)
	{
		return _1 switch
		{
			ActorSign.ActorSign_None => 0, 
			ActorSign.ActorSign_Fire => 1, 
			ActorSign.ActorSign_Ice => 2, 
			ActorSign.ActorSign_Electricity => 3, 
			ActorSign.ActorSign_Light => 4, 
			ActorSign.ActorSign_Shadow => 5, 
			ActorSign.ActorSign_Dusk => 6, 
			ActorSign.ActorSign_God => 7, 
			ActorSign.ActorSign_Demon => 8, 
			_ => throw new ArgumentOutOfRangeException("sign", _1, null), 
		};
	}
}
