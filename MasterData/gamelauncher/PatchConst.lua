local PatchConst = {}
PatchConst.__SvnVersion = 263699
PatchConst.__PatchVersion = 160
PatchConst.__PatchShowVersion = "V2.6.2.2_D263699_A263699_C262324"

function PatchConst.GetSvnVersion()
  return PatchConst.__SvnVersion
end

function PatchConst.GetPatchVersion()
  return PatchConst.__PatchVersion
end

function PatchConst.GetShowVersion()
  return PatchConst.__PatchShowVersion
end

return PatchConst
