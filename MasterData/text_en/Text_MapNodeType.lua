__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_MapNodeType = readonly({
  MapNodeType_116420_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_116420_Name = {
    Text = "Random Node"
  },
  MapNodeType_116421_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_116421_Name = {
    Text = "Random Battle"
  },
  MapNodeType_116422_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_116422_Name = {
    Text = "Random Event"
  },
  MapNodeType_121329_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_121329_Name = {
    Text = "Murphy's Illusion"
  },
  MapNodeType_128222_Name = {
    Text = "Command Node"
  },
  MapNodeType_130326_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_130326_Name = {
    Text = "Theater of Fate"
  },
  MapNodeType_149067_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_149067_Name = {
    Text = "Skyward Mirage"
  },
  MapNodeType_151501_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_151501_Name = {
    Text = "Skyward Mirage"
  },
  MapNodeType_18391_Desc = {
    Text = "Danger or opportunity, the choice is yours."
  },
  MapNodeType_18391_Name = {Text = "Event"},
  MapNodeType_18392_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_18392_Name = {
    Text = "Strange Pustule"
  },
  MapNodeType_18393_Desc = {
    Text = "The spirit mist is intangible yet firm, allowing no penetration."
  },
  MapNodeType_18393_Name = {Text = "Illusion"},
  MapNodeType_18394_Desc = {
    Text = "Danger or opportunity, the choice is yours."
  },
  MapNodeType_18394_Name = {Text = "Event"},
  MapNodeType_18395_Desc = {
    Text = "An encounter, a crisis, or a memory."
  },
  MapNodeType_18395_Name = {Text = "Plot"},
  MapNodeType_18396_Desc = {
    Text = "Ultimately, the strongest enemy. Defeat them to conclude this investigation."
  },
  MapNodeType_18396_Name = {
    Text = "Final Battle"
  },
  MapNodeType_18397_Desc = {
    Text = "Enter the D-Mark Store, where a mysterious presence would take your Black Sigils and offer power in return."
  },
  MapNodeType_18397_Name = {
    Text = "Custom Relic D-Mark"
  },
  MapNodeType_18398_Desc = {
    Text = "Trigger to receive help from Mythag University, restoring HP."
  },
  MapNodeType_18398_Name = {
    Text = "Contact Point"
  },
  MapNodeType_18399_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_18399_Name = {Text = "Honey Mead"},
  MapNodeType_18400_Desc = {
    Text = "The depths of the Shadow Pool are unfathomable and full of the unknown. Triggering it grants random rewards."
  },
  MapNodeType_18400_Name = {
    Text = "Shadow Pool"
  },
  MapNodeType_18401_Desc = {
    Text = "Danger or opportunity, the choice is yours."
  },
  MapNodeType_18401_Name = {Text = "Event"},
  MapNodeType_18402_Desc = {
    Text = "Player starting point. You shouldn't see this node. If you do, it's a BUG!"
  },
  MapNodeType_18402_Name = {Text = "Start"},
  MapNodeType_18403_Desc = {
    Text = "Luminance Spectacle"
  },
  MapNodeType_18403_Name = {
    Text = "Luminance Spectacle"
  },
  MapNodeType_18404_Desc = {
    Text = "Gain Black Sigil, a currency in Dreamscape."
  },
  MapNodeType_18404_Name = {
    Text = "Black Sigil"
  },
  MapNodeType_18405_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_18405_Name = {
    Text = "Unfinished Statue"
  },
  MapNodeType_18406_Desc = {
    Text = "The One-Way Passage's exit. It has already collapsed, making it impossible to go back."
  },
  MapNodeType_18406_Name = {
    Text = "Secret Passage Exit"
  },
  MapNodeType_18407_Desc = {
    Text = "Obtain Relic."
  },
  MapNodeType_18407_Name = {Text = "Relic"},
  MapNodeType_18408_Desc = {
    Text = "An unstable one-way path; once entered, there is no way to return from the exit."
  },
  MapNodeType_18408_Name = {
    Text = "One-Way Path"
  },
  MapNodeType_18409_Desc = {
    Text = "Test Crystal Ball"
  },
  MapNodeType_18409_Name = {
    Text = "Test Crystal Ball"
  },
  MapNodeType_18410_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_18410_Name = {
    Text = "Rite of Surrogacy"
  },
  MapNodeType_18411_Desc = {
    Text = "Some moderately challenging enemies will trigger a tougher battle."
  },
  MapNodeType_18411_Name = {Text = "Elite"},
  MapNodeType_18412_Desc = {
    Text = "Enter the D-Mark Store, where a mysterious presence would take your Black Sigils and offer power in return."
  },
  MapNodeType_18412_Name = {
    Text = "Custom Orison D-Mark"
  },
  MapNodeType_18413_Desc = {
    Text = "Trigger to obtain assistance from Mythag University: Restore HP or Rouse an Awakener."
  },
  MapNodeType_18413_Name = {
    Text = "Contact Point"
  },
  MapNodeType_18414_Desc = {
    Text = "Enter the D-Mark Store, where a mysterious presence would take your Black Sigils and offer power in return."
  },
  MapNodeType_18414_Name = {
    Text = "Orison D-Mark"
  },
  MapNodeType_18415_Desc = {
    Text = "Hidden Reward"
  },
  MapNodeType_18415_Name = {
    Text = "Hidden Reward"
  },
  MapNodeType_18416_Desc = {
    Text = "Enter the D-Mark Store, where a mysterious presence would take your Black Sigils and offer power in return."
  },
  MapNodeType_18416_Name = {
    Text = "Relic D-Mark"
  },
  MapNodeType_18417_Desc = {
    Text = "The pitch-black road leads to the unknown, and upon entry, it will transport you to the other end of the passage."
  },
  MapNodeType_18417_Name = {Text = "Tunnel"},
  MapNodeType_18419_Desc = {
    Text = "Test Timed Collapsing Floor"
  },
  MapNodeType_18419_Name = {
    Text = "Timed Collapsing Floor"
  },
  MapNodeType_18420_Desc = {
    Text = "Test Hidden Passage"
  },
  MapNodeType_18420_Name = {
    Text = "Test Hidden Passage"
  },
  MapNodeType_18421_Desc = {
    Text = "An ancient lighting device that can dispel the surrounding thick fog."
  },
  MapNodeType_18421_Name = {
    Text = "Searchlight"
  },
  MapNodeType_18422_Desc = {
    Text = "A sturdy, silent door. Requires a Rusted Key to open."
  },
  MapNodeType_18422_Name = {
    Text = "Rusted Door"
  },
  MapNodeType_18423_Desc = {
    Text = "Enter the D-Mark Store, where a mysterious presence would take your Black Sigils and offer power in return."
  },
  MapNodeType_18423_Name = {Text = "D-Mark"},
  MapNodeType_18424_Desc = {
    Text = "Unstable Floor"
  },
  MapNodeType_18424_Name = {
    Text = "Unstable Floor"
  },
  MapNodeType_18425_Desc = {
    Text = "It patiently searches for its Door."
  },
  MapNodeType_18425_Name = {
    Text = "Rusted Keys"
  },
  MapNodeType_18426_Desc = {
    Text = "Avatar Replacement"
  },
  MapNodeType_18426_Name = {
    Text = "Avatar Replacement"
  },
  MapNodeType_18427_Desc = {
    Text = "A twisted illusion blocks your path; choosing to break it will infect you with an unknown symptom"
  },
  MapNodeType_18427_Name = {Text = "Illusion"},
  MapNodeType_18428_Desc = {
    Text = "Extract some Silver from the air."
  },
  MapNodeType_18428_Name = {Text = "Silver"},
  MapNodeType_18429_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_18429_Name = {
    Text = "Gift of Kindness"
  },
  MapNodeType_18430_Desc = {
    Text = "Test special shop node. Seeing this means you are not in an official stage."
  },
  MapNodeType_18430_Name = {
    Text = "Special Shop"
  },
  MapNodeType_18431_Desc = {
    Text = "Some unexpected enemies will trigger a battle."
  },
  MapNodeType_18431_Name = {Text = "Battle"},
  MapNodeType_18432_Desc = {
    Text = "Dangerous Dissolution Zone, do not enter lightly."
  },
  MapNodeType_18432_Name = {Text = "Evil Swamp"},
  MapNodeType_24876_Desc = {
    Text = "Some moderately challenging enemies will trigger a tougher battle."
  },
  MapNodeType_24876_Name = {Text = "Elite"},
  MapNodeType_35056_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_35056_Name = {
    Text = "Producer's Dilemma"
  },
  MapNodeType_35889_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_35889_Name = {
    Text = "Pure White Sails"
  },
  MapNodeType_37987_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_37987_Name = {Text = "Proxy Code"},
  MapNodeType_38711_Desc = {
    Text = "Enter the D-Mark Store, where a mysterious presence would take your Black Sigils and offer power in return."
  },
  MapNodeType_38711_Name = {
    Text = "Charich Market"
  },
  MapNodeType_44838_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_44838_Name = {Text = "Desire"},
  MapNodeType_44839_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_44839_Name = {Text = "Redemption"},
  MapNodeType_44840_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_44840_Name = {Text = "Repentance"},
  MapNodeType_46149_Desc = {
    Text = "Enter the D-Mark Store, where a mysterious presence would take your Black Sigils and offer power in return."
  },
  MapNodeType_46149_Name = {Text = "D-Mark"},
  MapNodeType_47473_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_47473_Name = {
    Text = "Lucid Dream"
  },
  MapNodeType_47474_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_47474_Name = {
    Text = "Core Fusion"
  },
  MapNodeType_47475_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_47475_Name = {
    Text = "Hypnotic Snake"
  },
  MapNodeType_48144_Desc = {
    Text = "Danger or opportunity, the choice is yours."
  },
  MapNodeType_48144_Name = {
    Text = "Own-Becoming"
  },
  MapNodeType_49058_Desc = {
    Text = "Something seems to be hidden in the pool, its color a deep red verging on black."
  },
  MapNodeType_49058_Name = {
    Text = "Pool of Gore"
  },
  MapNodeType_49100_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_49100_Name = {
    Text = "Nourishing Mother"
  },
  MapNodeType_52484_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_52484_Name = {Text = "Calamity"},
  MapNodeType_52485_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_52485_Name = {Text = "Calamity"},
  MapNodeType_52486_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_52486_Name = {Text = "Calamity"},
  MapNodeType_52487_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_52487_Name = {
    Text = "Ultimate Sacrifice"
  },
  MapNodeType_55797_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_55797_Name = {
    Text = "Gift of Spring"
  },
  MapNodeType_55798_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_55798_Name = {
    Text = "The Muse's Favor"
  },
  MapNodeType_57740_Desc = {
    Text = "This area, devoid of any obstructions, is completely exposed to the Committee's surveillance."
  },
  MapNodeType_57740_Name = {Text = "Watchpoint"},
  MapNodeType_57741_Desc = {
    Text = "The committee's guards are lax; perhaps this could be a usable path?"
  },
  MapNodeType_57741_Name = {
    Text = "Detention Point"
  },
  MapNodeType_57742_Desc = {
    Text = "Juliette's enforcers seem endless. Another team of Committee agents is blocking your way."
  },
  MapNodeType_57742_Name = {
    Text = "Committee Agent"
  },
  MapNodeType_59662_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_59662_Name = {
    Text = "Entrance Ceremony"
  },
  MapNodeType_65469_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_65469_Name = {Text = "Safe Exit"},
  MapNodeType_74221_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_74221_Name = {
    Text = "Lingering Consciousness"
  },
  MapNodeType_76256_Desc = {
    Text = "The sunken ruins of Limoria, where the presence behind them desires to exchange mysterious powers for Black Sigil in your hands."
  },
  MapNodeType_76256_Name = {
    Text = "Ashen Ruins"
  },
  MapNodeType_76417_Desc = {
    Text = "A section of pale bone, half-submerged in black D-Slime"
  },
  MapNodeType_76417_Name = {
    Text = "Faded Bones"
  },
  MapNodeType_80599_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_80599_Name = {
    Text = "Metempsychosis"
  },
  MapNodeType_90661_Desc = {
    Text = "The Silver Key has guided you here. Resonate with what exists in this place."
  },
  MapNodeType_90661_Name = {
    Text = "Perfect Taste"
  }
})
return Text_MapNodeType
