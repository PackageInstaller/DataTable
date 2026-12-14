local AvgCmdSetWhiteSmokeFallProgress, Super = System.NewClass("AvgCmdSetWhiteSmokeFallProgress", AvgCmdBase)

function AvgCmdSetWhiteSmokeFallProgress:Awake()
  local step = tonumber(self.params[1]) or 0
  local total = tonumber(self.params[2]) or 1
  self.cmdComp.avgModel:SetWhiteSmokeFallProgress(step, total)
end

return AvgCmdSetWhiteSmokeFallProgress
