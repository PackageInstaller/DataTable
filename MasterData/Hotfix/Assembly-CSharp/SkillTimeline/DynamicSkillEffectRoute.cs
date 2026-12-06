using System;
using UnityEngine;

namespace SkillTimeline;

[Serializable]
public class DynamicSkillEffectRoute
{
	public OIBGDOCOIBC StartType;

	public uint StartMultiPartBodyId;

	public uint StartBattleItemId;

	public PIMILFHPNJI StartLogicPoint;

	public OIBGDOCOIBC MiddleType;

	public uint MiddleMultiPartBodyId;

	public uint MiddleBattleItemId;

	public PIMILFHPNJI MiddleLogicPoint;

	public OIBGDOCOIBC EndType;

	public uint EndMultiPartBodyId;

	public uint EndBattleItemId;

	public PIMILFHPNJI EndLogicPoint;

	[Obsolete]
	[HideInInspector]
	public AnimationCurve Curve;

	public static bool OMOCBIOEBKH(GKHCOJPIBEF PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case GKHCOJPIBEF.CasterToTargetByGridXZOrthogonal:
			return true;
		case GKHCOJPIBEF.None:
		case GKHCOJPIBEF.EffectBindLogicRotation:
		case GKHCOJPIBEF.EffectRandom:
		case GKHCOJPIBEF.OrthogonalDirections:
		case GKHCOJPIBEF.TowardsCastTargetWithHeight:
		case GKHCOJPIBEF.TowardsCastTargetWithoutHeight:
		case GKHCOJPIBEF.OrthogonalDirectionsToTarget:
			return false;
		default:
			throw new Exception($"新增的类型{PAPJDGEPNMB}，请在上面表明是否支持获取角色逻辑节点");
		}
	}

	public static bool FEFFNGDNDMM(OIBGDOCOIBC PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case OIBGDOCOIBC.BattleItem:
			return true;
		case OIBGDOCOIBC.None:
		case OIBGDOCOIBC.Maker:
		case OIBGDOCOIBC.MakerGrid:
		case OIBGDOCOIBC.Target:
		case OIBGDOCOIBC.TargetGrid:
		case OIBGDOCOIBC.Camera:
		case OIBGDOCOIBC.MultiMainBody:
		case OIBGDOCOIBC.MultiPartBody:
		case OIBGDOCOIBC.CameraEffectRoot:
		case OIBGDOCOIBC.SkillRangeShapeRandomGrid:
		case OIBGDOCOIBC.TriggerBuffOwner:
		case OIBGDOCOIBC.BattleFieldCenterGrid:
		case OIBGDOCOIBC.CasterVolleySummon:
			return false;
		default:
			throw new Exception($"新增的类型{PAPJDGEPNMB}，请在上面表明是否支持获取角色逻辑节点");
		}
	}

	public static FOLIEOFGDCF KLAPECIODPM(GDEKFHEBPLB OODGHJHLMFL)
	{
		return (OODGHJHLMFL as CNOPAMEFNCC)?.OOMLONCEHBP;
	}

	public static FOLIEOFGDCF ODNHGNAIADA(GDEKFHEBPLB OODGHJHLMFL, OIBGDOCOIBC PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case OIBGDOCOIBC.Maker:
			return OODGHJHLMFL.HDNOFLPMLOE;
		case OIBGDOCOIBC.Target:
			return OODGHJHLMFL.MEPGNAHLAMK;
		case OIBGDOCOIBC.TriggerBuffOwner:
			return OODGHJHLMFL.GPNGAKCBBHE;
		case OIBGDOCOIBC.CasterVolleySummon:
			return KLAPECIODPM(OODGHJHLMFL);
		case OIBGDOCOIBC.None:
		case OIBGDOCOIBC.MakerGrid:
		case OIBGDOCOIBC.TargetGrid:
		case OIBGDOCOIBC.Camera:
		case OIBGDOCOIBC.CameraEffectRoot:
		case OIBGDOCOIBC.SkillRangeShapeRandomGrid:
		case OIBGDOCOIBC.BattleItem:
		case OIBGDOCOIBC.BattleFieldCenterGrid:
			throw new Exception($"不支持获取角色的类型{PAPJDGEPNMB}");
		default:
			throw new Exception($"新增的类型{PAPJDGEPNMB}，请在上面实现获取对应的角色获取逻辑");
		}
	}

	public static bool PGOMALFMFKF(OIBGDOCOIBC PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case OIBGDOCOIBC.MultiPartBody:
			return true;
		case OIBGDOCOIBC.None:
		case OIBGDOCOIBC.Maker:
		case OIBGDOCOIBC.MakerGrid:
		case OIBGDOCOIBC.Target:
		case OIBGDOCOIBC.TargetGrid:
		case OIBGDOCOIBC.Camera:
		case OIBGDOCOIBC.MultiMainBody:
		case OIBGDOCOIBC.CameraEffectRoot:
		case OIBGDOCOIBC.SkillRangeShapeRandomGrid:
		case OIBGDOCOIBC.BattleItem:
		case OIBGDOCOIBC.TriggerBuffOwner:
		case OIBGDOCOIBC.BattleFieldCenterGrid:
		case OIBGDOCOIBC.CasterVolleySummon:
			return false;
		default:
			throw new Exception($"新增的类型{PAPJDGEPNMB}，请在上面表明是否支持获取角色逻辑节点");
		}
	}

	public DynamicSkillEffectRoute()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool PGNLCPOOHBH(OIBGDOCOIBC PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case OIBGDOCOIBC.Maker:
		case OIBGDOCOIBC.Target:
		case OIBGDOCOIBC.MultiMainBody:
		case OIBGDOCOIBC.MultiPartBody:
		case OIBGDOCOIBC.BattleItem:
		case OIBGDOCOIBC.TriggerBuffOwner:
		case OIBGDOCOIBC.CasterVolleySummon:
			return true;
		case OIBGDOCOIBC.None:
		case OIBGDOCOIBC.MakerGrid:
		case OIBGDOCOIBC.TargetGrid:
		case OIBGDOCOIBC.Camera:
		case OIBGDOCOIBC.CameraEffectRoot:
		case OIBGDOCOIBC.SkillRangeShapeRandomGrid:
		case OIBGDOCOIBC.BattleFieldCenterGrid:
			return false;
		default:
			throw new Exception($"新增的类型{PAPJDGEPNMB}，请在上面表明是否支持获取角色逻辑节点");
		}
	}

	public static ENCNFDNCNNN GDFLNIDPMGD(GDEKFHEBPLB OODGHJHLMFL, OIBGDOCOIBC PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case OIBGDOCOIBC.Maker:
			if (OODGHJHLMFL.EKOGLCCPAPK == 0L)
			{
				return OODGHJHLMFL.HDNOFLPMLOE?.JILALONNJLE;
			}
			return OODGHJHLMFL.HDNOFLPMLOE?.LJLHJLABMOC(OODGHJHLMFL.EKOGLCCPAPK)?.KANGBKKPBOB();
		case OIBGDOCOIBC.Target:
			if (OODGHJHLMFL.DCKKIEOLELD == 0L)
			{
				return OODGHJHLMFL.MEPGNAHLAMK?.JILALONNJLE;
			}
			return OODGHJHLMFL.MEPGNAHLAMK?.LJLHJLABMOC(OODGHJHLMFL.DCKKIEOLELD)?.KANGBKKPBOB();
		case OIBGDOCOIBC.TriggerBuffOwner:
			return OODGHJHLMFL.GPNGAKCBBHE?.JILALONNJLE;
		case OIBGDOCOIBC.CasterVolleySummon:
			return KLAPECIODPM(OODGHJHLMFL)?.JILALONNJLE;
		case OIBGDOCOIBC.None:
		case OIBGDOCOIBC.MakerGrid:
		case OIBGDOCOIBC.TargetGrid:
		case OIBGDOCOIBC.Camera:
		case OIBGDOCOIBC.CameraEffectRoot:
		case OIBGDOCOIBC.SkillRangeShapeRandomGrid:
		case OIBGDOCOIBC.BattleItem:
		case OIBGDOCOIBC.BattleFieldCenterGrid:
			throw new Exception($"不支持获取角色的类型{PAPJDGEPNMB}");
		default:
			throw new Exception($"新增的类型{PAPJDGEPNMB}，请在上面实现获取对应的角色获取逻辑");
		}
	}
}
