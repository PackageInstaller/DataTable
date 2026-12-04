using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class SkinUtil
{
	public static bool MatchModule(int skinCid, SkinFuncModuleType type)
	{
		CfgSkin cfgSkin = TableCenter.skin.Get(skinCid);
		switch (type)
		{
		case SkinFuncModuleType.Kanban:
			return cfgSkin.Uni2DModelKanban > 0;
		case SkinFuncModuleType.Girl:
			return cfgSkin.Uni2DModelGirl > 0;
		case SkinFuncModuleType.Hero:
			return cfgSkin.Model > 0;
		case SkinFuncModuleType.Home:
			LogGame.LogError("家园时装类型判断未实现，请程序添加实现。");
			return false;
		default:
			return false;
		}
	}
}
