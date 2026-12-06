-- WarningGhost skill change scene camera settings custom script

function CameraLayerChange()
	self:ChangeSceneCameraLayer("", "Scene0|Scene1|Scene2");
end

function CameraLayerRevert()
	self:ChangeSceneCameraLayer("Scene0|Scene1|Scene2", "");
end