-- BerserkBomber_01 skill change scene camera settings custom script

function BossOugiShowStart()
	self:DisableLevelUI(true);
end

function BossOugiShowEnd()
	self:DisableLevelUI(false);
end


function BossOugiChargeCameraEffect()
	self:PlayCameraEffect("Prefab/Effect/Effect_BerserkBomber_01_ougi_skill_8_1_2_camera", "BerserkBomber_01_ougiSkillCharge");
end

function BossOugiDischargeCameraEffect()
	self:PlayCameraEffect("Prefab/Effect/Effect_BerserkBomber_01_ougi_skill_8_4_camera", "BerserkBomber_01_ougiSkillEnd");
end