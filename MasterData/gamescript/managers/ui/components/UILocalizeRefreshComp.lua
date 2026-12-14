local UILocalizeRefreshComp = NewClass("UILocalizeRefreshComp")

function UILocalizeRefreshComp:ctor()
end

function UILocalizeRefreshComp:RefreshOpenedPanels(panelList)
  if not panelList then
    return
  end
  for _, panel in ipairs(panelList) do
    self:RefreshPanel(panel)
  end
end

function UILocalizeRefreshComp:RefreshPanel(panel)
  if not panel then
    return
  end
  local ok, err = pcall(function()
    if panel.UpdateLocalize then
      panel:UpdateLocalize()
      return
    end
    if panel.root and panel.binder and panel.binder.UpdateLocalizedTextAndResouce then
      panel.binder:UpdateLocalizedTextAndResouce(panel.root)
      return
    end
    if panel.ui and panel.ui.uiNode and panel.binder and panel.binder.UpdateLocalizedTextAndResouce then
      panel.binder:UpdateLocalizedTextAndResouce(panel.ui.uiNode)
    end
  end)
  if not ok then
    Logger.Warn("UILocalizeRefreshComp.RefreshPanel failed url=%s err=%s", tostring(panel.url), tostring(err))
  end
end

return UILocalizeRefreshComp
