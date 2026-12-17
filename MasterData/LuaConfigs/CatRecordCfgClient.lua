local FLocText = UE.FLocText
return {
  count = 12,
  rows = {
    ["1"] = {
      Name = "1",
      ID = 1,
      LOC_Desc = FLocText("CatRecordCfgClient", "1_LOC_Desc", "<Pink_Regular_27>{1:team_id}</>出发执行<Pink_Regular_27>{2:task_id}</>，{/placehold}预计<Pink_Regular_27>{3:time}</>后返回。"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "1_LOC_Desc1", "携带了<Pink_Regular_27>{4:clue_id}</>，"),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "1_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "1_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "1_LOC_Desc4", "")
    },
    ["2"] = {
      Name = "2",
      ID = 2,
      LOC_Desc = FLocText("CatRecordCfgClient", "2_LOC_Desc", "{1:team_id}执行了{2:task_id}任务，{3:task_res}。"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "2_LOC_Desc1", "获得奖励：<Pink_Regular_27>{4:item_list}</>\n经验增加：<Pink_Regular_27>{6:cat_list} {5:exp_num}</>"),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "2_LOC_Desc2", "等级提升：<Pink_Regular_27>{7:level_list}</>"),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "2_LOC_Desc3", "心情变化：<Pink_Regular_27>{8:emo_list}</>"),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "2_LOC_Desc4", "")
    },
    ["3"] = {
      Name = "3",
      ID = 3,
      LOC_Desc = FLocText("CatRecordCfgClient", "3_LOC_Desc", "昨天灵泊巴士喵基地驻场卡蕾喵获得的经验："),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "3_LOC_Desc1", "<Pink_Regular_27>{1:cat_list}</>"),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "3_LOC_Desc2", "<Pink_Regular_27>{2:exp_list}</>"),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "3_LOC_Desc3", "<Pink_Regular_27>{3:level_list}</>"),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "3_LOC_Desc4", "")
    },
    ["4"] = {
      Name = "4",
      ID = 4,
      LOC_Desc = FLocText("CatRecordCfgClient", "4_LOC_Desc", "{player}喂了{1:cat_id}<Pink_Regular_27>{2:item_list}</>，<Pink_Regular_27>{1:cat_id}</>获得了<Pink_Regular_27>{3:exp_num}经验</>"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "4_LOC_Desc1", "到达了<Pink_Regular_27>{4:level_num}级</>。"),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "4_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "4_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "4_LOC_Desc4", "")
    },
    ["5"] = {
      Name = "5",
      ID = 5,
      LOC_Desc = FLocText("CatRecordCfgClient", "5_LOC_Desc", "{player}将<Pink_Regular_27>{1:cat_id}</>引入了灵泊巴士。当前房间中的猫是：<Pink_Regular_27>{2:cat_list}</>。"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "5_LOC_Desc1", ""),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "5_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "5_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "5_LOC_Desc4", "")
    },
    ["6"] = {
      Name = "6",
      ID = 6,
      LOC_Desc = FLocText("CatRecordCfgClient", "6_LOC_Desc", "发现了新的卡蕾喵伙伴——<Pink_Regular_27>{1:cat_id}</>！编号为<Pink_Regular_27>{cat_serial}</>。"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "6_LOC_Desc1", ""),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "6_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "6_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "6_LOC_Desc4", "")
    },
    ["7"] = {
      Name = "7",
      ID = 7,
      LOC_Desc = FLocText("CatRecordCfgClient", "7_LOC_Desc", "为<Pink_Regular_27>{1:cat_id}</>拍了一张新照片：<Pink_Regular_27>《{2:photo_id}》</>！"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "7_LOC_Desc1", ""),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "7_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "7_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "7_LOC_Desc4", "")
    },
    ["8"] = {
      Name = "8",
      ID = 8,
      LOC_Desc = FLocText("CatRecordCfgClient", "8_LOC_Desc", "<Pink_Regular_27>{1:cat_id}</>羁绊开花，获得了特长：<Pink_Regular_27>{2:skill_id}</>。"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "8_LOC_Desc1", ""),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "8_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "8_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "8_LOC_Desc4", "")
    },
    ["9"] = {
      Name = "9",
      ID = 9,
      LOC_Desc = FLocText("CatRecordCfgClient", "9_LOC_Desc", "{player}对<Pink_Regular_27>{1:cat_id}</>进行了 训练，它的特长变为：<Pink_Regular_27>{2:skill_id}</>。"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "9_LOC_Desc1", ""),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "9_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "9_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "9_LOC_Desc4", "")
    },
    ["10"] = {
      Name = "10",
      ID = 10,
      LOC_Desc = FLocText("CatRecordCfgClient", "10_LOC_Desc", "<Pink_Regular_27>喵基地</>等级达到了<Pink_Regular_27>{1:base_level}级</>！\n获得了奖励：<Pink_Regular_27>{2:item_list}</>\n<Pink_Regular_27>{reward}</>"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "10_LOC_Desc1", ""),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "10_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "10_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "10_LOC_Desc4", "")
    },
    ["11"] = {
      Name = "11",
      ID = 11,
      LOC_Desc = FLocText("CatRecordCfgClient", "11_LOC_Desc", "<Pink_Regular_27>{2:char_id}</>和{1:cat_id}{3:react_id}玩了一会，<Pink_Regular_27>{1:cat_id}</>的心情变为<Pink_Regular_27>{4:emo_id}</>。"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "11_LOC_Desc1", ""),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "11_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "11_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "11_LOC_Desc4", "")
    },
    ["12"] = {
      Name = "12",
      ID = 12,
      LOC_Desc = FLocText("CatRecordCfgClient", "12_LOC_Desc", "{player}和{1:cat_id}玩了一会，<Pink_Regular_27>{1:cat_id}</>的心情变为<Pink_Regular_27>{2:emo_id}</>。"),
      LOC_Desc1 = FLocText("CatRecordCfgClient", "12_LOC_Desc1", ""),
      LOC_Desc2 = FLocText("CatRecordCfgClient", "12_LOC_Desc2", ""),
      LOC_Desc3 = FLocText("CatRecordCfgClient", "12_LOC_Desc3", ""),
      LOC_Desc4 = FLocText("CatRecordCfgClient", "12_LOC_Desc4", "")
    }
  }
}
