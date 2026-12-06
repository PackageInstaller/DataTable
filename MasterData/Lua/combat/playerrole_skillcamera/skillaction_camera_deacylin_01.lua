-- DeacyLin_01 skill action camera custom script
-- set camera pathLag value(pathLag, smooth, time)




-- DeacyLin_01 Skill Action Camera Custom Script

function LagChange_DeacyLin_01_AttackSevere_hit_in()
    self:ChangeCameraPathLag(9.5, 0, 0.8);
end

function LagChange_DeacyLin_01_skill01_hit_in()
    self:ChangeCameraPathLag(3, 0, 0.8);
end



-- DeacyLin_01 SwitchSkill Action Camera Custom Script

function LagChange_DeacyLin_01_SwitchSkill()
    self:ChangeCameraPathLag(9.9, 0.03, 0.8);
end


function SmoothChange_DeacyLin_01_SwitchSkill()
    self:CamRouter_posSmooth(0.01);
    self:CamRouter_rotSmooth(0.01);
end


function SmoothRestore_DeacyLin_01_SwitchSkill()
    self:CamRouter_posSmoothRestore();
    self:CamRouter_rotSmoothRestore();
end





-- 后面的暂时都没有用
-- use in skillaction when character move close target
function DeacyLin_01_SkillState_CameraChange_attack()
    local CamSchema = self:CamRouterSchema_getNowCameraScheme()
    if (CamSchema == 12)
    then

    elseif (CamSchema == 10)
    then
        DeacyLin_01_SkillState_CameraChange010_attack()
    end
end



-- use in skillaction when character in skillaction latter part
function DeacyLin_01_SkillState_CameraChange_stopAll()
    local CamSchema = self:CamRouterSchema_getNowCameraScheme()
    if (CamSchema == 12)
    then

    elseif (CamSchema == 10)
    then
        DeacyLin_01_SkillState_CameraChange010_stopAll()
    end
end


function DeacyLin_01_SkillState_CameraChange_stopRotate()
    local CamSchema = self:CamRouterSchema_getNowCameraScheme()
    if (CamSchema == 12)
    then

    elseif (CamSchema == 10)
    then
        DeacyLin_01_SkillState_CameraChange010_stopRotate()
    end
end



-- use in skillaction when character dodge
function DeacyLin_01_SkillState_CameraChange_dodge()
    local CamSchema = self:CamRouterSchema_getNowCameraScheme()
    if (CamSchema == 12)
    then

    elseif (CamSchema == 10)
    then
        DeacyLin_01_SkillState_CameraChange010_dodge()
    end
end




-- CameraChange010 function
function DeacyLin_01_SkillState_CameraChange010_attack()
    self:CamRouterSchema_010Enable(true);
    self:CamRouterSchema_010EnableRotate(true);
    self:CamRouter_posSmooth(0);
    self:CamRouter_rotSmooth(0);
    self:CamRouterSchema_010MaxRotate(150);
end



function DeacyLin_01_SkillState_CameraChange010_dodge()
    self:CamRouterSchema_010Enable(true);
    self:CamRouterSchema_010EnableRotate(true);
    self:CamRouter_posSmooth(0);
    self:CamRouter_rotSmooth(0);
    self:CamRouterSchema_010MaxRotate(150);
end



function DeacyLin_01_SkillState_CameraChange010_stopAll()
    self:CamRouterSchema_010Enable(false);
end



function DeacyLin_01_SkillState_CameraChange010_stopRotate()
    self:CamRouterSchema_010EnableRotate(false);
end



function DeacyLin_01_SkillState_CameraChange010_Revert()
    self:CamRouterSchema_010Enable(true);
    self:CamRouterSchema_010EnableRotate(true);
    self:CamRouter_posSmooth(0);
    self:CamRouter_rotSmooth(0);
    self:CamRouterSchema_010MaxRotate(150);
end