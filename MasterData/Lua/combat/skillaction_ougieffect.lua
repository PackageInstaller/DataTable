-- character ougi skill action custom script

function OugiShowStart()
	self:DisableLevelUI(true);
	self:ChangeApperanceLayer("Effect1");
end

function OugiShowEnd()
	self:DisableLevelUI(false);
	self:ChangeApperanceLayer("Character0");
end


function OugiCloaking()
	self:SetCombaterVisible(false);
end

function OugiCloaking_revert()
	self:SetCombaterVisible(true);
end