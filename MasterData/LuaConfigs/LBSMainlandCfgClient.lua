local FLocText = UE.FLocText
return {
  count = 7,
  rows = {
    Asia = {
      Name = "Asia",
      ID = "Asia",
      LOC_Name = FLocText("LBSMainlandCfgClient", "Asia_LOC_Name", "亚洲")
    },
    Africa = {
      Name = "Africa",
      ID = "Africa",
      LOC_Name = FLocText("LBSMainlandCfgClient", "Africa_LOC_Name", "非洲")
    },
    Europe = {
      Name = "Europe",
      ID = "Europe",
      LOC_Name = FLocText("LBSMainlandCfgClient", "Europe_LOC_Name", "欧洲")
    },
    ["South America"] = {
      Name = "South America",
      ID = "South America",
      LOC_Name = FLocText("LBSMainlandCfgClient", "South America_LOC_Name", "南美洲")
    },
    ["North America"] = {
      Name = "North America",
      ID = "North America",
      LOC_Name = FLocText("LBSMainlandCfgClient", "North America_LOC_Name", "北美洲")
    },
    Oceania = {
      Name = "Oceania",
      ID = "Oceania",
      LOC_Name = FLocText("LBSMainlandCfgClient", "Oceania_LOC_Name", "大洋洲")
    },
    Antarctica = {
      Name = "Antarctica",
      ID = "Antarctica",
      LOC_Name = FLocText("LBSMainlandCfgClient", "Antarctica_LOC_Name", "南极洲")
    }
  }
}
