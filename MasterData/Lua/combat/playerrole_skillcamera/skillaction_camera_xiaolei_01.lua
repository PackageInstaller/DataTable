-- XiaoLei_01 skill action camera custom script
-- set camera pathLag value(pathLag, smooth, time)




-- XiaoLei_01 skill action camera custom script

function LagChange_XiaoLei_01_AttackSevere_hit_in()
	self:ChangeCameraPathLag(9.5, 0, 1);
end



-- XiaoLei_01 SwitchSkill Action Camera Custom Script

function LagChange_XiaoLei_01_SwitchSkill()
    self:ChangeCameraPathLag(9.9, 0.03, 0.8);
end


function SmoothChange_XiaoLei_01_SwitchSkill()
    self:CamRouter_posSmooth(0.01);
    self:CamRouter_rotSmooth(0.01);
end


function SmoothRestore_XiaoLei_01_SwitchSkill()
    self:CamRouter_posSmoothRestore();
    self:CamRouter_rotSmoothRestore();
end
