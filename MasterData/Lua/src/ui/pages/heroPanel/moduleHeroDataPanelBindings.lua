local bindings = {}
local INPUT_AREA_DATA_TOGGLE = "DataToggle"
local INPUT_AREA_DEFAULT = "Default"
local NAV_AREA_STORY = "Panel_Story"
local NAV_AREA_VOICE = "Panel_Voice"
local NAV_AREA_DRAMA = "Panel_Drama"

function bindings.bind()
  return {
    goBirthday = true,
    goPetLine = true,
    go_dramaEmpty = true,
    go_dramaContent = false,
    go_dynamicHead = false,
    dynamicHead = "",
    name = "",
    birthday = "",
    nation = "",
    nationActive = true,
    nationOtherActive = false,
    race = "",
    resume = "",
    heroPetList = {
      moduleName = "pages/HeroPanel/hero/cellHeroPetItem"
    },
    nationIcon = "",
    storyItemList = {
      moduleName = "pages/HeroPanel/hero/cellHeroStoryItem"
    },
    voiceItemList = {
      moduleName = "pages/HeroPanel/hero/cellHeroVoiceItem"
    },
    dramaItemList = {
      moduleName = "pages/HeroPanel/hero/cellHeroDramaItem"
    },
    txt_dramaNum = "",
    infoScrollNormalize = 1,
    storyScrollNormalize = 1,
    voiceScrollNormalize = 1,
    img_pet = "",
    txt_petName = "",
    modulePet = {
      moduleName = "pages/pet/modulePetPixelIcon"
    },
    goPetLock = false,
    goPetHouse = false,
    goPetTask = false,
    goPetGet = false,
    txt_petLock = "",
    btn_getPet = L_Const.ModuleInfo.ModuleBtn,
    btn_jumpPetHouse = L_Const.ModuleInfo.ModuleBtn,
    btn_jumpTask = L_Const.ModuleInfo.ModuleBtn
  }
end

bindings.gamepad = {
  infoPanel = {
    {
      component = "UIInputActionBinding",
      areaName = INPUT_AREA_DATA_TOGGLE,
      path = {
        "m_ScrollRectTransform"
      },
      target = "gamepadTarget0"
    }
  },
  storyPanel = {
    {
      component = "UINavigationBinding",
      areaName = NAV_AREA_STORY,
      path = {
        "bindingConfigs",
        0,
        "bindObject"
      },
      target = "gamepadTarget0",
      useGameObject = true
    }
  },
  voicePanel = {
    {
      component = "UINavigationBinding",
      areaName = NAV_AREA_VOICE,
      path = {
        "bindingConfigs",
        0,
        "bindObject"
      },
      target = "gamepadTarget0",
      useGameObject = true
    }
  },
  dramaPanel = {
    {
      component = "UINavigationBinding",
      areaName = NAV_AREA_DRAMA,
      path = {
        "bindingConfigs",
        0,
        "bindObject"
      },
      target = "gamepadTarget0",
      useGameObject = true
    }
  },
  petPanel = {
    {
      component = "UIInputActionBinding",
      areaName = INPUT_AREA_DATA_TOGGLE,
      path = {
        "inputBindConfigs",
        1,
        "bindObject"
      },
      target = "gamepadTarget0"
    },
    {
      component = "UIInputActionBinding",
      areaName = INPUT_AREA_DATA_TOGGLE,
      path = {
        "inputBindConfigs",
        2,
        "bindObject"
      },
      target = "gamepadTarget1"
    },
    {
      component = "UIInputActionBinding",
      areaName = INPUT_AREA_DATA_TOGGLE,
      path = {
        "inputIconBindConfigs",
        1,
        "bindObject"
      },
      target = "gamepadTarget2"
    },
    {
      component = "UIInputActionBinding",
      areaName = INPUT_AREA_DATA_TOGGLE,
      path = {
        "inputIconBindConfigs",
        2,
        "bindObject"
      },
      target = "gamepadTarget3"
    },
    {
      component = "UIInputActionBinding",
      areaName = INPUT_AREA_DEFAULT,
      path = {
        "inputBindConfigs",
        1,
        "bindObject"
      },
      target = "gamepadTarget4"
    },
    {
      component = "UIInputActionBinding",
      areaName = INPUT_AREA_DEFAULT,
      path = {
        "inputBindConfigs",
        2,
        "bindObject"
      },
      target = "gamepadTarget5"
    },
    {
      component = "UIInputActionBinding",
      areaName = INPUT_AREA_DEFAULT,
      path = {
        "inputIconBindConfigs",
        1,
        "bindObject"
      },
      target = "gamepadTarget6"
    },
    {
      component = "UIInputActionBinding",
      areaName = INPUT_AREA_DEFAULT,
      path = {
        "inputIconBindConfigs",
        2,
        "bindObject"
      },
      target = "gamepadTarget7"
    }
  }
}
return bindings
