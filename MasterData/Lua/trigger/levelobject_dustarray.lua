-- trigger custom script： play effect locate by character position
-- （effect resource , Vector3.x shift , Vector3.y shift , Vector3.z shift , effect alias）

function PlayEffect_DustArrayIn(char)
	local DustState = self:IsNowInAbyss();
	if (DustState == false) then
		self:PlayEffectAtCollisionInScene("Prefab/Effect/Effect_Scene_OtherSpace_Grow", 0, 0, 0,"Effect_Dust");
		self:PlayCameraEffect("Prefab/Effect/Effect_Scene_OtherSpace_camera","Effect_Dust");
	end
end


function PlayEffect_DustArrayOut(char)
	local DustState = self:IsNowInAbyss();
	if (DustState == true) then
		self:SetAbyssOpen(false);
		self:PlayEffectAtCollisionInScene("Prefab/Effect/Effect_Scene_OtherSpace_End", 0, 0, 0,"Effect_Dust");
		self:RemoveEffectOfAlias("DustArray");
	end
end