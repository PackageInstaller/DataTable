-- Raku_01 skill action camera custom script
-- set camera pathLag value(pathLag, smooth, time)




-- Raku_01 skill action camera custom script

function LagChange_Raku_01_AttackSevere_hit_in()
    self:ChangeCameraPathLag(8, 0, 0.5);
end



-- Raku_01 SwitchSkill Action Camera Custom Script

function LagChange_Raku_01_SwitchSkill()
    self:ChangeCameraPathLag(10.9, 0.03, 0.8);
end


function SmoothChange_Raku_01_SwitchSkill()
    self:CamRouter_posSmooth(0.01);
    self:CamRouter_rotSmooth(0.01);
end


function SmoothRestore_Raku_01_SwitchSkill()
    self:CamRouter_posSmoothRestore();
    self:CamRouter_rotSmoothRestore();
end
