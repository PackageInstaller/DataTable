-- character qte skill action timescale custom script
-- ScaleTime(sclae, time)
-- Time = SkillLength + 0.5s


function XiaoLei_01_qte_freeze()
	CS.GameLogic.GameModules.CombatModule.LuaConfig.DCombatManager:ScaleTime(0.2, 1);
	local combater = self:GetCombater();
	combater:ScaleTime(1);
end


function Irene_01_qte_freeze()
	CS.GameLogic.GameModules.CombatModule.LuaConfig.DCombatManager:ScaleTime(0.2, 1);
	local combater = self:GetCombater();
	combater:ScaleTime(1);
end


function Xia_01_qte_freeze()
	CS.GameLogic.GameModules.CombatModule.LuaConfig.DCombatManager:ScaleTime(0.2, 1);
	local combater = self:GetCombater();
	combater:ScaleTime(1);
end

function Shirya_01_qte_freeze()
	CS.GameLogic.GameModules.CombatModule.LuaConfig.DCombatManager:ScaleTime(0.2, 1);
	local combater = self:GetCombater();
	combater:ScaleTime(1);
end

function Isabella_01_qte_freeze()
	CS.GameLogic.GameModules.CombatModule.LuaConfig.DCombatManager:ScaleTime(0.2, 1);
	local combater = self:GetCombater();
	combater:ScaleTime(1);
end

function Raku_01_qte_freeze()
	CS.GameLogic.GameModules.CombatModule.LuaConfig.DCombatManager:ScaleTime(0.2, 1);
	local combater = self:GetCombater();
	combater:ScaleTime(1);
end


function thaw()
	CS.GameLogic.GameModules.CombatModule.LuaConfig.DCombatManager:ScaleTime(1);
end