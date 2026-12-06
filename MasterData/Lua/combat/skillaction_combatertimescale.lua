-- BulletTime change scene settings custom script

function BulletTime_SceneChange()
	self:SetCombatTimeScaleScene();
end

function BulletTime_SceneRevert()
	self:ResetCombatTimeScaleScene();
end