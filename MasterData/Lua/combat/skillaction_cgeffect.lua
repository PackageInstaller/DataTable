-- CG skill action custom script

function main0()
	CS.GameLogic.GameModules.CombatModule.LuaConfig.DCombatManager:ScaleTime(0);
	local combater = self:GetCombater();
	combater:ScaleTime(1);
	self:DisableLevelUI(true);
end

function main1()
	CS.GameLogic.GameModules.CombatModule.LuaConfig.DCombatManager:ScaleTime(1);
	self:DisableLevelUI(false);
end

function effect_name()
	local dict =
	{
		[1] = "Prefab/Effect/yougeruier_li_killingskill_cg_anim",
		[2] = "Prefab/Effect/yougeruier_li_dark_killingskill_cg_anim",
		[3] = "Prefab/Effect/yougeruier_li_light_killingskill_cg_anim",
		[51] = "Prefab/Effect/yasina_li_killingskill_cg_anim",
		[52] = "Prefab/Effect/yasina_li_dark_killingskill_cg_anim",
		[53] = "Prefab/Effect/yasina_li_light_killingskill_cg_anim",
		[101] = "Prefab/Effect/xiamier_li_killingskill_cg_anim",
		[102] = "Prefab/Effect/xiamier_li_dark_killingskill_cg_anim",
		[103] = "Prefab/Effect/xiamier_li_light_killingskill_cg_anim",
		[151] = "Prefab/Effect/tailaisi_li_killingskill_cg_anim",
		[152] = "Prefab/Effect/tailaisi_li_dark_killingskill_cg_anim",
		[153] = "Prefab/Effect/tailaisi_li_light_killingskill_cg_anim",
		[201] = "Prefab/Effect/diya_li_killingskill_cg_anim",
		[202] = "Prefab/Effect/diya_li_dark_killingskill_cg_anim",
		[203] = "Prefab/Effect/diya_li_light_killingskill_cg_anim",
	};
	return dict[self:GetCharacterID()];
end