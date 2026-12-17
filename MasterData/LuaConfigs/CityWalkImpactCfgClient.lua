local FLocText = UE.FLocText
return {
  count = 90,
  rows = {
    ["101010"] = {
      Name = "101010",
      ID = 101010,
      Type = 4,
      EventTypes = {6},
      ImpactExpr = [[
{
    "chestcount_probs": [
        {
            "count": 0,
            "node_type": 1,
            "prob": 8000
        },
        {
            "count": 1,
            "node_type": 1,
            "prob": 2000
        },
        {
            "count": 0,
            "node_type": 3,
            "prob": 0
        },
        {
            "count": 1,
            "node_type": 3,
            "prob": 10000
        },
        {
            "count": 0,
            "node_type": 2,
            "prob": 8000
        },
        {
            "count": 1,
            "node_type": 2,
            "prob": 2000
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101010_LOC_Desc", "进入新节点时，有概率额外选取一次奖励。")
    },
    ["101111"] = {
      Name = "101111",
      ID = 101111,
      Type = 4,
      EventTypes = {2},
      ImpactExpr = [[
{
    "chestcount_probs": [
        {
            "count": 0,
            "prob": 8000
        },
        {
            "count": 1,
            "prob": 2000
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101111_LOC_Desc", "每次填满心之容器，有<Pink_Regular_22>{5:%10000}</>概率能够选取两次奖励。")
    },
    ["101112"] = {
      Name = "101112",
      ID = 101112,
      Type = 4,
      EventTypes = {2},
      ImpactExpr = [[
{
    "chestcount_probs": [
        {
            "count": 0,
            "prob": 8000
        },
        {
            "count": 1,
            "prob": 2000
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101112_LOC_Desc", "每次填满心之容器，有<Pink_Regular_22>{5:%10000}</>概率能够选取两次奖励。")
    },
    ["101113"] = {
      Name = "101113",
      ID = 101113,
      Type = 4,
      EventTypes = {2},
      ImpactExpr = [[
{
    "chestcount_probs": [
        {
            "count": 0,
            "prob": 6500
        },
        {
            "count": 1,
            "prob": 3500
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101113_LOC_Desc", "每次填满心之容器，有<Pink_Regular_22>{5:%10000}</>概率能够选取两次奖励。")
    },
    ["101122"] = {
      Name = "101122",
      ID = 101122,
      Type = 4,
      EventTypes = {2},
      ImpactExpr = [[
{
    "update_moodbox_full_chest":true
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101122_LOC_Desc", "填满心之容器后，获得的奖励将更为优质。")
    },
    ["101123"] = {
      Name = "101123",
      ID = 101123,
      Type = 4,
      EventTypes = {2},
      ImpactExpr = [[
{
    "update_moodbox_full_chest":true
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101123_LOC_Desc", "填满心之容器后，获得的奖励将更为优质，并有机会出现<Pink_Regular_22>永久暴击增益效果！</>")
    },
    ["101211"] = {
      Name = "101211",
      ID = 101211,
      Type = 7,
      EventTypes = {4},
      ImpactExpr = [[
{
    "multicount": 5,
    "transform_exp_rate": 0
}]],
      Notice = 1,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101211_LOC_Desc", "能够堆叠所获得的灵感，仅置顶灵感的特殊能力生效，下层灵感触发基础得分后将被【消耗】。")
    },
    ["101212"] = {
      Name = "101212",
      ID = 101212,
      Type = 7,
      EventTypes = {4},
      ImpactExpr = [[
{
    "multicount": 5,
    "transform_exp_rate": 0
}]],
      Notice = 1,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101212_LOC_Desc", "能够堆叠所获得的灵感，仅置顶灵感的特殊能力生效，下层灵感触发基础得分后将被【消耗】。")
    },
    ["101213"] = {
      Name = "101213",
      ID = 101213,
      Type = 7,
      EventTypes = {4},
      ImpactExpr = [[
{
    "multicount": 5,
    "transform_exp_rate": 0
}]],
      Notice = 1,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101213_LOC_Desc", "能够堆叠所获得的灵感，仅置顶灵感的特殊能力生效，下层灵感触发基础得分后将被【消耗】。")
    },
    ["101222"] = {
      Name = "101222",
      ID = 101222,
      Type = 4,
      EventTypes = {5},
      ImpactExpr = [[
{
    "rewardcount_probs": [
        {
            "count": 1,
            "prob": 1000
        },
        {
            "count": 0,
            "prob": 9000
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101222_LOC_Desc", "每次选取奖励时，有<Pink_Regular_22>{3:%10000}</>概率能获得其中两个奖励")
    },
    ["101223"] = {
      Name = "101223",
      ID = 101223,
      Type = 4,
      EventTypes = {5},
      ImpactExpr = [[
{
    "rewardcount_probs": [
        {
            "count": 1,
            "prob": 2000
        },
        {
            "count": 2,
            "prob": 1000
        },
        {
            "count": 0,
            "prob": 7000
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "101223_LOC_Desc", "每次选取奖励时，有<Pink_Regular_22>{3:%10000}</>概率能获得其中两个奖励，有<Pink_Regular_22>{5:%10000}</>概率能获得全部三个奖励！")
    },
    ["102010"] = {
      Name = "102010",
      ID = 102010,
      Type = 1,
      EventTypes = {2},
      ImpactExpr = [[
{
    "optype": 1,
    "opvalue": 8,
    "fixed": true
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102010_LOC_Desc", "填满心之容器时，回复<Pink_Regular_22>{2}</>点精力。")
    },
    ["102111"] = {
      Name = "102111",
      ID = 102111,
      Type = 8,
      EventTypes = {8},
      ImpactExpr = [[
{
"full_restpercent":4400
}]],
      Notice = 1,
      CD = 4,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102111_LOC_Desc", "心之容器得分后，若剩余进度不足<Pink_Regular_22>{1:%10000}</>，将直接填满。冷却：{%CD}回合。")
    },
    ["102112"] = {
      Name = "102112",
      ID = 102112,
      Type = 8,
      EventTypes = {8},
      ImpactExpr = [[
{
"full_restpercent":4400
}]],
      Notice = 1,
      CD = 4,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102112_LOC_Desc", "心之容器得分后，若剩余进度不足<Pink_Regular_22>{1:%10000}</>，将直接填满。冷却：{%CD}回合。")
    },
    ["102113"] = {
      Name = "102113",
      ID = 102113,
      Type = 8,
      EventTypes = {8},
      ImpactExpr = [[
{
"full_restpercent":5400
}]],
      Notice = 1,
      CD = 3,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102113_LOC_Desc", "心之容器得分后，若剩余进度不足<Pink_Regular_22>{1:%10000}</>，将直接填满。冷却：{%CD}回合。")
    },
    ["102122"] = {
      Name = "102122",
      ID = 102122,
      Type = 8,
      EventTypes = {8},
      ImpactExpr = [[
{
"fill_effect_restpercent":4000,
"fill_effect_add_rate":6200
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102122_LOC_Desc", "进度<Pink_Regular_22>低于{1:%10000}</>的心之容器，得分效果提高<Pink_Regular_22>{2:%10000}</>。")
    },
    ["102123"] = {
      Name = "102123",
      ID = 102123,
      Type = 8,
      EventTypes = {8},
      ImpactExpr = [[
{
"fill_effect_restpercent":4000,
"fill_effect_add_rate":10000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102123_LOC_Desc", "进度<Pink_Regular_22>低于{1:%10000}</>的心之容器，得分效果提高<Pink_Regular_22>{2:%10000}</>。")
    },
    ["102211"] = {
      Name = "102211",
      ID = 102211,
      Type = 10,
      EventTypes = {7},
      ImpactExpr = [[
{
    "add_buffs":
    [ 
        {
              "slot_index":[3,4],
              "inspiration_card":false,
              "buffid":10101
        } 
    ]
}]],
      Notice = 1,
      CD = 4,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102211_LOC_Desc", "回合开始时，右侧两枚{4:buffid}冷却：{%CD}回合。")
    },
    ["102212"] = {
      Name = "102212",
      ID = 102212,
      Type = 10,
      EventTypes = {7},
      ImpactExpr = [[
{
    "add_buffs":
    [ 
        {
              "slot_index":[3,4],
              "inspiration_card":false,
              "buffid":10101
        } 
    ]
}]],
      Notice = 1,
      CD = 4,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102212_LOC_Desc", "回合开始时，右侧两枚{4:buffid}冷却：{%CD}回合。")
    },
    ["102213"] = {
      Name = "102213",
      ID = 102213,
      Type = 10,
      EventTypes = {7},
      ImpactExpr = [[
{
    "add_buffs":
    [ 
        {
              "slot_index":[1,2,3,4],
              "inspiration_card":false,
              "buffid":10101
        } 
    ]
}]],
      Notice = 1,
      CD = 3,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102213_LOC_Desc", "回合开始时，所有{4:buffid}冷却：{%CD}回合。")
    },
    ["102222"] = {
      Name = "102222",
      ID = 102222,
      Type = 8,
      EventTypes = {2},
      ImpactExpr = [[
{
    "ultra_skill_fill_value":
    [
         {
             "color":1,
             "sputter_rate":800
          }
    ]
}]],
      Notice = 1,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102222_LOC_Desc", "填满<Pink_Regular_22>粉色</>心之容器后，随机提高其他心之容器的得分。")
    },
    ["102223"] = {
      Name = "102223",
      ID = 102223,
      Type = 8,
      EventTypes = {2},
      ImpactExpr = [[
{
    "ultra_skill_fill_value":
    [
         {
             "color":[1,2,3,4],
             "sputter_rate":1600
          }
    ]
}]],
      Notice = 1,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "102223_LOC_Desc", "填满<Pink_Regular_22>任意</>心之容器后，随机提高其他心之容器的得分。")
    },
    ["103010"] = {
      Name = "103010",
      ID = 103010,
      Type = 11,
      EventTypes = {11},
      ImpactExpr = [[
{
    "option_selected_count": 12
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103010_LOC_Desc", "每有{1}个选项生效，所有灵感触发一次基础得分。")
    },
    ["103111"] = {
      Name = "103111",
      ID = 103111,
      Type = 11,
      EventTypes = {7},
      ImpactExpr = [[
{
    "add_option_count": 1,
    "subhp_rate": -5000,
    "fillvalue_rate": -2000
}]],
      Notice = 1,
      CD = 3,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103111_LOC_Desc", "回合开始时，所有选项精力消耗<Pink_Regular_22>{2:%10000}</>，选项得分<Pink_Regular_22>{3:%10000}</>，并可<Pink_Regular_22>额外选择</>一个选项。冷却：{%CD}回合。")
    },
    ["103112"] = {
      Name = "103112",
      ID = 103112,
      Type = 11,
      EventTypes = {7},
      ImpactExpr = [[
{
    "add_option_count": 1,
    "subhp_rate": -5000,
    "fillvalue_rate": -2000
}]],
      Notice = 1,
      CD = 3,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103112_LOC_Desc", "回合开始时，所有选项精力消耗<Pink_Regular_22>{2:%10000}</>，选项得分<Pink_Regular_22>{3:%10000}</>，并可<Pink_Regular_22>额外选择</>一个选项。冷却：{%CD}回合。")
    },
    ["103113"] = {
      Name = "103113",
      ID = 103113,
      Type = 11,
      EventTypes = {7},
      ImpactExpr = [[
{
    "add_option_count": 1,
    "subhp_rate": -5000,
    "fillvalue_rate": -1300
}]],
      Notice = 1,
      CD = 2,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103113_LOC_Desc", "回合开始时，所有选项精力消耗<Pink_Regular_22>{2:%10000}</>，选项得分<Pink_Regular_22>{3:%10000}</>，并可<Pink_Regular_22>额外选择</>一个选项。冷却：{%CD}回合。")
    },
    ["103122"] = {
      Name = "103122",
      ID = 103122,
      Type = 8,
      EventTypes = {8},
      ImpactExpr = [[
{
    "fill_effect_buff": {
        "add_rate": 2000,
        "max_round": 1,
        "max_layer": 4
    }
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103122_LOC_Desc", "选项生效时，对应颜色的心之容器得分效果提高<Pink_Regular_22>{2:%10000}</>，持续{3}回合，上限{4}层。")
    },
    ["103123"] = {
      Name = "103123",
      ID = 103123,
      Type = 8,
      EventTypes = {8},
      ImpactExpr = [[
{
    "fill_effect_buff": {
        "add_rate": 2000,
        "max_round": 2,
        "max_layer": 4
    }
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103123_LOC_Desc", "选项生效时，对应颜色的心之容器得分效果提高<Pink_Regular_22>{2:%10000}</>，持续{3}回合，上限{4}层。")
    },
    ["103211"] = {
      Name = "103211",
      ID = 103211,
      Type = 11,
      EventTypes = {10},
      ImpactExpr = [[
{
    "option_color": 1,
    "option_count": 1,
    "prob": 10000,
    "add_hp": 0
}]],
      Notice = 1,
      CD = 4,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103211_LOC_Desc", "问答阶段后，一个闲余的<Pink_Regular_22>粉色</>选项会额外生效。冷却：{%CD}回合。")
    },
    ["103212"] = {
      Name = "103212",
      ID = 103212,
      Type = 11,
      EventTypes = {10},
      ImpactExpr = [[
{
    "option_color": 1,
    "option_count": 1,
    "prob": 10000,
    "add_hp": 0
}]],
      Notice = 1,
      CD = 4,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103212_LOC_Desc", "问答阶段后，一个闲余的<Pink_Regular_22>粉色</>选项会额外生效。冷却：{%CD}回合。")
    },
    ["103213"] = {
      Name = "103213",
      ID = 103213,
      Type = 11,
      EventTypes = {10},
      ImpactExpr = [[
{
    "option_color": 1,
    "option_count": 5,
    "prob": 10000,
    "add_hp": 3
}]],
      Notice = 1,
      CD = 3,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103213_LOC_Desc", "问答阶段后，<Pink_Regular_22>所有</>闲余的<Pink_Regular_22>粉色</>选项会额外生效，并回复<Pink_Regular_22>{4}</>点精力。冷却：{%CD}回合。")
    },
    ["103222"] = {
      Name = "103222",
      ID = 103222,
      Type = 8,
      EventTypes = {1},
      ImpactExpr = [[
{
    "normal_skill_fill_value": [
        {
            "color": 1,
            "add_rate": 2500
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103222_LOC_Desc", "<Pink_Regular_22>粉色</>灵感的基础得分，会额外提高心之容器<Pink_Regular_22>{3:%10000}</>上限的得分。")
    },
    ["103223"] = {
      Name = "103223",
      ID = 103223,
      Type = 8,
      EventTypes = {1},
      ImpactExpr = [[
{
    "normal_skill_fill_value": [
        {
            "color": 1,
            "add_rate": 3800
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "103223_LOC_Desc", "<Pink_Regular_22>粉色</>灵感的基础得分，会额外提高心之容器<Pink_Regular_22>{3:%10000}</>上限的得分。")
    },
    ["104010"] = {
      Name = "104010",
      ID = 104010,
      Type = 10,
      EventTypes = {1, 12},
      ImpactExpr = [[
{
    "add_buffs":
    [ 
        {
              "slot_index":[1,2,3,4],
              "inspiration_card":true,
              "buffid":20501
        } 
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "104010_LOC_Desc", "灵感触发得分后，所有{4:buffid}")
    },
    ["104111"] = {
      Name = "104111",
      ID = 104111,
      Type = 12,
      EventTypes = {1},
      ImpactExpr = [[
{
    "critical_attack": {
        "critical_rate": -4000,
        "attack_rate": -5000
    }
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "104111_LOC_Desc", "灵感触发基础得分时，若触发了<Pink_Regular_22>暴击</>，则会额外追加一次得分（<Pink_Regular_22>{2:%10000}</>暴击率）。该能力可连续生效，直至未触发暴击为止。")
    },
    ["104112"] = {
      Name = "104112",
      ID = 104112,
      Type = 12,
      EventTypes = {1},
      ImpactExpr = [[
{
    "critical_attack": {
        "critical_rate": -4000,
        "attack_rate": -5000
    }
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "104112_LOC_Desc", "灵感触发基础得分时，若触发了<Pink_Regular_22>暴击</>，则会额外追加一次得分（<Pink_Regular_22>{2:%10000}</>暴击率）。该能力可连续生效，直至未触发暴击为止。")
    },
    ["104113"] = {
      Name = "104113",
      ID = 104113,
      Type = 12,
      EventTypes = {1},
      ImpactExpr = [[
{
    "critical_attack": {
        "critical_rate": -3000,
        "attack_rate": -2000,
        "add_hp": 1
    }
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "104113_LOC_Desc", "灵感触发基础得分时，若触发了<Pink_Regular_22>暴击</>，则会额外追加一次得分（<Pink_Regular_22>{2:%10000}</>暴击率），并回复<Pink_Regular_22>{4}</>点精力。该能力可连续生效，直至未触发暴击为止。")
    },
    ["104122"] = {
      Name = "104122",
      ID = 104122,
      Type = 10,
      EventTypes = {4},
      ImpactExpr = [[
{
    "add_buffs": [
        {
            "slot_index": [1,2,3,4],
            "inspiration_card_id": 41,
            "inspiration_card": true,
            "buffid": 20201
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "104122_LOC_Desc", "{5:buffid}")
    },
    ["104123"] = {
      Name = "104123",
      ID = 104123,
      Type = 10,
      EventTypes = {4},
      ImpactExpr = [[
{
    "add_buffs": [
        {
            "slot_index": [1,2,3,4],
            "inspiration_card_id": 41,
            "inspiration_card": true,
            "buffid": 20202
        }
    ]
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "104123_LOC_Desc", "{5:buffid}")
    },
    ["104211"] = {
      Name = "104211",
      ID = 104211,
      Type = 12,
      EventTypes = {1},
      ImpactExpr = [[
{
    "resonance_attack": {
        "probs": [
            {
                "inspiration_card_id": 42,
                "prob": 4000
            }
        ],
        "attack_rate": -5000
    }
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "104211_LOC_Desc", "其他灵感触发基础得分时，【情绪共鸣】有<Pink_Regular_22>{4:%10000}</>概率触发【共鸣】进行追加得分。")
    },
    ["104212"] = {
      Name = "104212",
      ID = 104212,
      Type = 12,
      EventTypes = {1},
      ImpactExpr = [[
{
    "resonance_attack": {
        "probs": [
            {
                "inspiration_card_id": 42,
                "prob": 4000
            }
        ],
        "attack_rate": -5000,
        "is_self_slot": true,
        "buff_id": 20401
    }
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "104212_LOC_Desc", "其他灵感触发基础得分时，【情绪共鸣】有<Pink_Regular_22>{4:%10000}</>概率触发【共鸣】进行追加得分。【共鸣】能使自身{7:buffid}")
    },
    ["104213"] = {
      Name = "104213",
      ID = 104213,
      Type = 12,
      EventTypes = {1},
      ImpactExpr = [[
{
    "resonance_attack": {
        "probs": [
            {
                "inspiration_card_id": 42,
                "prob": 4000
            },
            {
                "inspiration_card_id": 0,
                "prob": 900
            }
        ],
        "attack_rate": -5000,
        "is_self_slot": true,
        "buff_id": 20401
    }
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "104213_LOC_Desc", "<Pink_Regular_22>任意</>灵感触发基础得分时，其他灵感均有<Pink_Regular_22>{6:%10000}</>概率触发【共鸣】（【情绪共鸣】的触发概率为<Pink_Regular_22>{4:%10000}</>）。【共鸣】能使自身{9:buffid}")
    },
    ["210101"] = {
      Name = "210101",
      ID = 210101,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 4000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210101_LOC_Desc", "灵感得分率<Pink_Regular_22>+{3:%10000}</>，持续2回合。")
    },
    ["210102"] = {
      Name = "210102",
      ID = 210102,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 8000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210102_LOC_Desc", "灵感得分率+{3:%10000}，持续2回合。")
    },
    ["210199"] = {
      Name = "210199",
      ID = 210199,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 5300
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210199_LOC_Desc", "灵感得分率+{3:%10000}。")
    },
    ["210201"] = {
      Name = "210201",
      ID = 210201,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 3,
    "opvalue": 0
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210201_LOC_Desc", "灵感经验获取率+{3:%10000}，持续2回合。")
    },
    ["210202"] = {
      Name = "210202",
      ID = 210202,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 3,
    "opvalue": 0
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210202_LOC_Desc", "灵感经验获取率+{3:%10000}，持续2回合。")
    },
    ["210299"] = {
      Name = "210299",
      ID = 210299,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 3,
    "opvalue": 0
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210299_LOC_Desc", "灵感经验获取率+{3:%10000}。")
    },
    ["210301"] = {
      Name = "210301",
      ID = 210301,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 7,
    "opvalue": 1
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210301_LOC_Desc", "灵感击破效果+{3}，持续2回合。")
    },
    ["210302"] = {
      Name = "210302",
      ID = 210302,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 7,
    "opvalue": 1
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210302_LOC_Desc", "灵感击破效果+{3}，持续2回合。")
    },
    ["210399"] = {
      Name = "210399",
      ID = 210399,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 7,
    "opvalue": 1
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210399_LOC_Desc", "灵感击破效果+{3}。")
    },
    ["210401"] = {
      Name = "210401",
      ID = 210401,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 4000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210401_LOC_Desc", "灵感暴击率+{3:%10000}，持续2回合。")
    },
    ["210402"] = {
      Name = "210402",
      ID = 210402,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 6000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210402_LOC_Desc", "灵感暴击率+{3:%10000}，持续2回合。")
    },
    ["210499"] = {
      Name = "210499",
      ID = 210499,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 4000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210499_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>。")
    },
    ["210501"] = {
      Name = "210501",
      ID = 210501,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = "{}",
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210501_LOC_Desc", "")
    },
    ["210502"] = {
      Name = "210502",
      ID = 210502,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = "{}",
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210502_LOC_Desc", "")
    },
    ["210599"] = {
      Name = "210599",
      ID = 210599,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = "{}",
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "210599_LOC_Desc", "")
    },
    ["220101"] = {
      Name = "220101",
      ID = 220101,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 5000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220101_LOC_Desc", "灵感暴击率+{3:%10000}，持续2回合。")
    },
    ["220102"] = {
      Name = "220102",
      ID = 220102,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 8000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220102_LOC_Desc", "灵感暴击率+{3:%10000}，持续2回合。")
    },
    ["220201"] = {
      Name = "220201",
      ID = 220201,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 6,
    "opvalue": 5000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220201_LOC_Desc", "灵感暴击加成<Pink_Regular_22>+{3:%10000}</>。")
    },
    ["220202"] = {
      Name = "220202",
      ID = 220202,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 6,
    "opvalue": 6000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220202_LOC_Desc", "灵感暴击加成<Pink_Regular_22>+{3:%10000}</>。")
    },
    ["220301"] = {
      Name = "220301",
      ID = 220301,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 3,
    "opvalue": 2000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220301_LOC_Desc", "灵感经验获取率+{3:%10000}。")
    },
    ["220401"] = {
      Name = "220401",
      ID = 220401,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 6300
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220401_LOC_Desc", "灵感下一次触发基础得分时，得分率<Pink_Regular_22>+{3:%10000}</>。")
    },
    ["220402"] = {
      Name = "220402",
      ID = 220402,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 1400
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220402_LOC_Desc", "灵感下一次触发基础效果时，得分率+{3:%10000}。")
    },
    ["220403"] = {
      Name = "220403",
      ID = 220403,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 2100
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220403_LOC_Desc", "灵感下一次触发基础效果时，得分率+{3:%10000}。")
    },
    ["220404"] = {
      Name = "220404",
      ID = 220404,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 2800
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220404_LOC_Desc", "灵感下一次触发基础效果时，得分率+{3:%10000}。")
    },
    ["220405"] = {
      Name = "220405",
      ID = 220405,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 3500
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220405_LOC_Desc", "灵感下一次触发基础效果时，得分率+{3:%10000}。")
    },
    ["220406"] = {
      Name = "220406",
      ID = 220406,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 4200
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220406_LOC_Desc", "灵感下一次触发基础效果时，得分率+{3:%10000}。")
    },
    ["220407"] = {
      Name = "220407",
      ID = 220407,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 4900
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220407_LOC_Desc", "灵感下一次触发基础效果时，得分率+{3:%10000}。")
    },
    ["220408"] = {
      Name = "220408",
      ID = 220408,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 4,
    "opvalue": 5600
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220408_LOC_Desc", "灵感下一次触发基础效果时，得分率+{3:%10000}。")
    },
    ["220501"] = {
      Name = "220501",
      ID = 220501,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 200
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220501_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220502"] = {
      Name = "220502",
      ID = 220502,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 400
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220502_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220503"] = {
      Name = "220503",
      ID = 220503,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 600
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220503_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220504"] = {
      Name = "220504",
      ID = 220504,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 800
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220504_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220505"] = {
      Name = "220505",
      ID = 220505,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 1000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220505_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220506"] = {
      Name = "220506",
      ID = 220506,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 1200
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220506_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220507"] = {
      Name = "220507",
      ID = 220507,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 1400
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220507_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220508"] = {
      Name = "220508",
      ID = 220508,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 1600
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220508_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220509"] = {
      Name = "220509",
      ID = 220509,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 1800
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220509_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220510"] = {
      Name = "220510",
      ID = 220510,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 2000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220510_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220511"] = {
      Name = "220511",
      ID = 220511,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 2200
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220511_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220512"] = {
      Name = "220512",
      ID = 220512,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 2400
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220512_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220513"] = {
      Name = "220513",
      ID = 220513,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 2600
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220513_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220514"] = {
      Name = "220514",
      ID = 220514,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 2800
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220514_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220515"] = {
      Name = "220515",
      ID = 220515,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 3000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220515_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220516"] = {
      Name = "220516",
      ID = 220516,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 3200
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220516_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220517"] = {
      Name = "220517",
      ID = 220517,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 3400
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220517_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220518"] = {
      Name = "220518",
      ID = 220518,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 3600
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220518_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220519"] = {
      Name = "220519",
      ID = 220519,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 3800
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220519_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    },
    ["220520"] = {
      Name = "220520",
      ID = 220520,
      Type = 3,
      EventTypes = {13},
      ImpactExpr = [[
{
    "optype": 1,
    "attrid": 5,
    "opvalue": 4000
}]],
      Notice = 0,
      CD = 0,
      LOC_Desc = FLocText("CityWalkImpactCfgClient", "220520_LOC_Desc", "灵感暴击率<Pink_Regular_22>+{3:%10000}</>，上限20层。")
    }
  }
}
