__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Tutorial = readonly({
  ["Tutorial_120371_Desc_77ff52af#1"] = {
    Text = "전투 중에 지나온 턴으로 되돌아갈 수 있으며, 전투에서 경험한 임의의 턴까지 되돌아갈 수 있습니다."
  },
  ["Tutorial_120371_Title_6be6cf4f#1"] = {
    Text = "시간 역행"
  },
  ["Tutorial_124999_Desc_1ca5bccb#1"] = {
    Text = "대전 시작 전, 시스템이 랜덤으로 대전 중에 효과가 적용되는 <TutorialHighlight:유물> 1개를 선택합니다. 매 판 유물 효과에 따라 랜덤으로 제시되는 제한된 선택지의 카드풀에서 필요한 각성체, 명륜, 열쇠 지령을 번갈아 선택해 편성을 구성하고 상대와 대전하는 원리죠."
  },
  ["Tutorial_124999_Desc_21adc7b6#1"] = {
    Text = "두 개의 각성체를 클릭하여 위치를 교환함으로써 전투 중 자신의 파티의 위치를 조정합니다. 위치는 앞뒤로 1-4의 순서로 배열되니 참고하세요."
  },
  ["Tutorial_124999_Desc_828d6d22#1"] = {
    Text = "<TutorialHighlight:페이즈 체스-순차 선택 모드>를 선택해 화면 우측 하단의 「매칭 시작」을 누르면 매칭 화면으로 넘어갑니다. 사전 편성 모드와는 다르게 해당 모드에서는 사전 파티 구성은 별도로 필요하지 않습니다."
  },
  ["Tutorial_124999_Title_eae58fce#1"] = {
    Text = "순차 선택 모드"
  },
  ["Tutorial_126878_Desc_97ff3ac9#1"] = {
    Text = "각성체 「최종 법칙」이 해제될 경우, 해당 각성체의 전용 통신기 메시지를 수신할 수 있습니다. 막 두근두근 하지 않나요? 저만 그런가요? 네, 계속 수업을 이어가겠습니다."
  },
  ["Tutorial_126878_Desc_a9316472#1"] = {
    Text = "각성체의 인격 심화가 +12에 도달하면 「최종 법칙」 효과를 얻게 되며, 「최종 법칙」은 각성체의 능력을 강화할 수 있습니다."
  },
  ["Tutorial_126878_Title_1ff711f4#1"] = {
    Text = "전용 메시지"
  },
  ["Tutorial_126878_Title_3512e487#1"] = {
    Text = "최종 법칙"
  },
  ["Tutorial_148475_Desc_5b5eb6ba#1"] = {
    Text = "광채를 적용하면 해당 각성체의 명령 카드가 전투 중 특별하게 표시되며, 교류회를 진행할 때도 다른 수호자에게 보여줄 수도 있다고 하는군요. 이 교수도 말이죠, 저 때는…"
  },
  ["Tutorial_148475_Desc_704feb73#1"] = {
    Text = "각성체 동조율이 <TutorialHighlight:20레벨>을 달성할 시에는 전용 아이템인 <TutorialHighlight:광채>를 획득할 수 있어요."
  },
  ["Tutorial_148475_Desc_7eccde28#1"] = {
    Text = "이 <TutorialHighlight:광채>라는 아이템은 수호자와 각성체가 영육 동조되었다는 증거가 되기도 하죠. 근데 그렇다고, 공부를 소홀히 해서도 안 되겠죠. 학생?"
  },
  ["Tutorial_148475_Title_1127168b#1"] = {
    Text = "영육 동조"
  },
  ["Tutorial_17805_Desc_4f016a31#1"] = {
    Text = "적을 누르면 모든 상태를 확인할 수 있어요. 특히, <TutorialHighlight:경고> 상태는 더욱 신중히 살펴봐야 합니다. 적의 특수한 메커니즘을 나타내기 때문이죠. 학생들이 조사를 원활히 완료하기 못하는 대부분의 원인은 종종 적의 특수한 메커니즘을 주목하지 못했기 때문이라는 연구 결과도 여기, 이렇게 있으니까요."
  },
  ["Tutorial_17805_Title_f193326e#1"] = {Text = "적 상태"},
  ["Tutorial_17806_Desc_9de8d505#1"] = {
    Text = "적을 물리친 후 <TutorialHighlight:각인>을 선택할 수 있으며, <TutorialHighlight:융식 흔적>에서 <TutorialHighlight:검은 인장>을 소모하여 구매할 수도 있습니다. 또한, <TutorialHighlight:각인>은 지정된 카드에 다양한 추가 효과를 부여하죠. 각 지정 카드에는 최대 <TutorialHighlight:1>회까지 각인을 진행할 수 있는 점 참고하세요. 더 자주 사용되는 명령 카드에 우선적으로 각인을 진행하면 각인으로 얻는 수익을 향상시킬 수 있겠죠?"
  },
  ["Tutorial_17806_Title_bb254c5e#1"] = {Text = "각인"},
  ["Tutorial_17807_Desc_5c481f4c#1"] = {
    Text = "각성체에 다양한 속성을 제공하며, <TutorialHighlight:세트>를 구성할 시에는 특별한 효과도 발생됩니다. 총 6개의 부위가 존재하며, 각 부위의 <TutorialHighlight:주 속성>은 모두 다르게 나타납니다. 자, 아래 거는 시험에 나오니까 꼭 알아두세요.\n▶ 크리티컬률과 크리티컬 피해는 <TutorialHighlight:I, II, III 부위>\n▶ 광기 충전 레벨과 은열쇠 충전 레벨은 <TutorialHighlight:I, IV, V 부위>\n▶ 영역 숙련과 검은 인장 드롭률은 <TutorialHighlight:II, IV, VI 부위>\n▶ 피해 증폭과 죽음 저항은 <TutorialHighlight:III, V, VI 부위>\n비밀계약 완성도를 통해 비밀계약과 비밀계약 세트의 강도를 비교적 직관적으로 파악할 수 있습니다. 비밀계약 완성도는 업그레이드와 전사를 통해 강화할 수 있습니다."
  },
  ["Tutorial_17807_Title_cf14e8d1#1"] = {
    Text = "비밀계약"
  },
  ["Tutorial_17808_Desc_b1e54477#1"] = {
    Text = "<TutorialHighlight:환몽 심잠> 컨텐츠에서는 매번 도전 시 랜덤으로 선택된 맵에 진입하게 된다고 합니다. 도전에 성공하면, 도전한 스테이지의 난이도, 강화된 각성체와 그리고 스테이지 내 평가 항목에 따라 적절한 점수를 획득하죠. 매주 도전마다 다른 초기 유물과 강화된 각성체가 제공됩니다."
  },
  ["Tutorial_17808_Desc_e533cd95#1"] = {
    Text = "환몽심잠은 보통 28일마다 시즌이 갱신됩니다. 시즌 내에 환몽심잠을 한 번 클리어하면 <TutorialHighlight:시즌 랭킹>에 참여할 수 있으며, 시즌이 종료되면 순위가 정산되어 우편함으로 순위 보상이 지급됩니다."
  },
  ["Tutorial_17808_Desc_f72e2a3d#1"] = {
    Text = "「심잠 기록」은 여러 도전 목표가 설정되어 있으며, 이를 달성할 시에는 보상을 획득할 수 있습니다. 그리고, 매번 「심잠 기록」 목표를 완료하거나 심잠 도전에 성공할 시에는 <TutorialHighlight:심잠 경험>을 획득할 수 있어요. 심잠 경험이 일정 값에 도달하면 <TutorialHighlight:심잠 레벨>이 상승하여, 풍부한 보상을 획득할 수 있다는 소리죠."
  },
  ["Tutorial_17808_Title_afda4e9e#1"] = {
    Text = "환몽 심잠"
  },
  ["Tutorial_17809_Desc_73b335dd#1"] = {
    Text = "이벤트와 융식 흔적을 통해 <TutorialHighlight:유물>을 획득할 수 있어요. <TutorialHighlight:유물>은 본인의 파티에 전투 능력을 향상시켜 줄 겁니다. 훌륭한 수호자라면, 종종 파티의 필요에 따라 더 적합한 <TutorialHighlight:유물>을 선택하는 건 기본 중 기본이죠."
  },
  ["Tutorial_17809_Title_1f85e712#1"] = {Text = "유물"},
  ["Tutorial_17810_Desc_9699c6d5#1"] = {
    Text = "안개를 걷어내어 지도 내 시야가 <TutorialHighlight:2>칸 증가합니다. 이를 활용해 더 나은 경로 계획을 개척할 수도 있죠."
  },
  ["Tutorial_17810_Title_7f9c9157#1"] = {Text = "조명등"},
  ["Tutorial_17811_Desc_fcc66a95#1"] = {
    Text = "<TutorialHighlight:중독> 상태인 대상은 턴 종료 시 <TutorialHighlight:중독> 스택 수와 동일한 피해를 받을 수 있어요. 다만, <TutorialHighlight:중독> 피해는 <TutorialHighlight:크리티컬이 불가능>하죠."
  },
  ["Tutorial_17811_Title_b635894a#1"] = {Text = "중독"},
  ["Tutorial_17812_Desc_c9cba2d3#1"] = {
    Text = "<TutorialHighlight:취약> 상태인 대상은 받는 피해가 50% 증가하며, 턴 종료 시 자동으로 <TutorialHighlight:취약> 1스택이 제거됩니다. 적이 <TutorialHighlight:취약> 상태일 경우에는 이를 활용하여 더 많은 피해를 입힐 수도 있죠."
  },
  ["Tutorial_17812_Title_c5a59cde#1"] = {Text = "취약"},
  ["Tutorial_17813_Desc_5f08e6ed#1"] = {
    Text = "「융식의 폐허」, 「금지된 기록」, 「초월적 존재」 스테이지를 완료할 경우, 해당 스테이지와 더 낮은 난이도의 스테이지를 린피테이프로 <TutorialHighlight:재현>시킬 수 있어요. 이건 여러분께서 미사그에서 미션을 수행하면서 꼭 알아야 될 중요한 정보라고 할 수 있겠네요. 또, <TutorialHighlight:재현>을 통해 스테이지 보상을 보다 빠르게 획득할 수 있다는 것도 알아두세요."
  },
  ["Tutorial_17813_Title_5ac8a09a#1"] = {Text = "재현"},
  ["Tutorial_17814_Desc_a77fe663#1"] = {
    Text = "<TutorialHighlight:방어막>이라는 건 HP 대신 피해를 감당해낼 수 있는 능력이죠. 턴 종료 시 <TutorialHighlight:자동으로> 모든 방어막이 제거되니 유의하세요. 방어막 상한은 파티의 <TutorialHighlight:HP 상한>과 동일합니다. 가능한 한 <TutorialHighlight:방어막을 해당 턴의 전체 적의 피해 총합과 동일하게 유지하는 것이 중요하다고 볼 수 있겠네요>, 최소한의 비용으로 승리를 쟁취하려면 말이죠."
  },
  ["Tutorial_17814_Title_50f66b03#1"] = {Text = "방어막"},
  ["Tutorial_17815_Desc_6cd58b49#1"] = {
    Text = "반복적으로 각성체를 각성시키다 보면, <TutorialHighlight:파편>이라는 걸 획득하게 될 겁니다. <TutorialHighlight:파편>을 소모해 각성체의 계령 레벨을 높이면 각성체의 스킬에 추가적인 특수 능력을 획득할 수 있다고 하죠. 각성체의 계령 레벨이 상한에 도달한 후 해당 <TutorialHighlight:파편>을 획득할 때에는 이것이 <TutorialHighlight:영혼 회귀 파편>으로 변환됩니다."
  },
  ["Tutorial_17815_Title_01142cbd#1"] = {Text = "파편"},
  ["Tutorial_17816_Desc_18dfbfa7#1"] = {
    Text = "행동력이라는 것은 <TutorialHighlight:전체 파티와 공유>되고, 카드를 드로우할 때 이 <TutorialHighlight:행동력>이라는 걸 소모하게 됩니다. 행동력은 턴 시작 시 <TutorialHighlight:자동으로 상한까지 회복>되고, 턴이 종료되고 나면  <TutorialHighlight:자동으로 초기화>되죠. 행동력의 효율적인 사용을 위해 가능한 한 <TutorialHighlight:모든 행동력을 소모한 후 턴을 종료>하는 것이 좋을 겁니다.\n이거 모르면, 이번 학기에 F가 나갈 수도 있어요. 자자, 얼른 필기합시다."
  },
  ["Tutorial_17816_Title_e23d776c#1"] = {Text = "행동력"},
  ["Tutorial_17817_Desc_01fa092b#1"] = {
    Text = "<TutorialHighlight:초월적 존재>의 적을 처치하면 고급 <TutorialHighlight:스킬 업그레이드 재료>를 획득할 수 있으며, 매주마다 보상을 1회씩 획득할 수 있다 합니다. 여기 밑줄 그어두세요. 그리고, 다양한 재료는 <TutorialHighlight:제련실>에서 합성 및 교환을 진행할 수도 있습니다. 여러분의 교수는 이 내용 강조했습니다. 나중에 딴 소리 하지 마세요."
  },
  ["Tutorial_17817_Title_3e4d82f1#1"] = {
    Text = "초월적 존재"
  },
  ["Tutorial_17818_Desc_9cf126e2#1"] = {
    Text = "획득 후 <TutorialHighlight:물자에서 사용 가능>하며, 미리 설정된 값에 따라 각성체와 스킬의 레벨을 빠르게 상승시킬 수 있습니다. 거기, 졸고 있는 학생. 학점이 두렵지 않으신가 보군요?"
  },
  ["Tutorial_17818_Title_925e8b7c#1"] = {
    Text = "영지 증폭기"
  },
  ["Tutorial_17819_Desc_c68e9db7#1"] = {
    Text = "아까 뭐라고 했죠? 명령 카드를 통해 각성체가 광기라는 걸 획득할 수 있다 했죠?\n이 광기라는 걸 각성체가 <TutorialHighlight:100>까지 도달할 경우에는, <TutorialHighlight:광기 폭발>이라는 걸 사용할 수 있게 됩니다. 각 각성체의 광기 폭발 효과는 모두 다르므로, 적절히 활용하면 <TutorialHighlight:전투 효율을 극대화> 시킬 수 있겠네요."
  },
  ["Tutorial_17819_Title_96ba4839#1"] = {
    Text = "광기 폭발"
  },
  ["Tutorial_17820_Desc_e75c90c2#1"] = {
    Text = "<TutorialHighlight:손상> 상태인 대상은 획득 방어막이 25% 감소하며, 턴 종료 시 자동으로 <TutorialHighlight:손상> 1스택이 제거됩니다. 만약 본인의 파티가 <TutorialHighlight:손상> 상태에 처해있다면, 방어하기 전 <TutorialHighlight:손상> 상태를 제거할 방법을 생각해 보거나, 전략을 변경해 이번 턴에 전력을 다해 공격해 보는 것도 방법입니다."
  },
  ["Tutorial_17820_Title_9c9b4cfd#1"] = {Text = "손상"},
  ["Tutorial_17821_Desc_c314810f#1"] = {
    Text = "여기 있는 이 <TutorialHighlight:명륜>이라는 걸 장착하게 되면, 각성체의 속성을 향상시키고 특별한 능력까지 얻을 수 있어요. 일석이조의 아이템이라 볼 수 있죠."
  },
  ["Tutorial_17821_Title_90fb0b3a#1"] = {Text = "명륜"},
  ["Tutorial_17822_Desc_41ca388f#1"] = {
    Text = "<TutorialHighlight:출혈> 상태인 대상은 턴 종료 시 <TutorialHighlight:출혈>의 스택 수와 동일한 피해를 받고 <TutorialHighlight:출혈 상태가 제거>되죠.\n<TutorialHighlight:HP 회복> 시 회복량의 2배에 해당하는 출혈 스택을 제거할 수도 있습니다. 마찬가지로, 출혈 피해도 <TutorialHighlight:크리티컬이 불가능>합니다."
  },
  ["Tutorial_17822_Title_12c9ea9b#1"] = {Text = "출혈"},
  ["Tutorial_17823_Desc_134cb46a#1"] = {
    Text = "혼돈 각성체는 <TutorialHighlight:영역 제한의 영향을 받지 않아> 다른 영역의 각성체와 편성이 가능하며, 서로 다른 공생 효과도 존재합니다. 임의의 파티에 혼돈 각성체가 존재할 경우, 추가로 죽음 저항을 100% 획득할 수도 있죠."
  },
  ["Tutorial_17823_Desc_6e65d26a#1"] = {
    Text = "다른 영역의 파티와 비교해서, 혼돈 영역 파티는 은열쇠 에너지를 획득하는 속도가 더 빠르죠. 또한 두 번째 열쇠 지령을 사용할 시에는 모든 열쇠 지령 중 원하는 것을 택할 수 있으며, 선택한 열쇠 지령은 2회 발동됩니다. 따라서 혼돈 영역 파티는 열쇠 지령과의 시너지가 매우 중요하다 할 수 있고, 알맞은 열쇠 지령을 선택하면 혼돈 영역 파티의 전투력을 극대화할 수 있어요.\n아직 갈 길이 먼 데, 이렇게나 다들 꿈나라에 가있다니. 자자, 일어납시다. 쉬는 시간 없이 계속 수업을 이어나가죠."
  },
  ["Tutorial_17823_Title_e0984760#1"] = {Text = "혼돈"},
  ["Tutorial_17824_Desc_0aabdde8#1"] = {
    Text = "<TutorialHighlight:방어>를 1pt씩 보유할 때마다, 방어막 획득 시 방어막을 1pt 추가로 획득합니다."
  },
  ["Tutorial_17824_Title_529c8069#1"] = {Text = "방어"},
  ["Tutorial_17825_Desc_c5ee1197#1"] = {
    Text = "첫 조사를 완료하면 <TutorialHighlight:공명 활성화 재료>를 획득할 수 있습니다. 이 재료는 강력한 <TutorialHighlight:공명>을 활성화하는 데에 쓰이죠. 공명은 해당 장의 모든 스테이지에 적용되는 점, 잊지 말고 노트에 필기하세요."
  },
  ["Tutorial_17825_Title_7c4a58ca#1"] = {Text = "공명"},
  ["Tutorial_17826_Desc_6b4370ab#1"] = {
    Text = "본인의 파티가 <TutorialHighlight:광기 봉인> 상태일 때, 광기 폭발을 발동할 수 없게 됩니다. 적이 <TutorialHighlight:광기 봉인>을 발동하기 전에 광기 폭발을 발동해 광기를 낭비하지 않도록 하세요.\n빠르게 진도를 나가야 되니까, 쭉쭉 다음 챕터로 넘어갑시다."
  },
  ["Tutorial_17826_Title_9133bd69#1"] = {
    Text = "광기 봉인"
  },
  ["Tutorial_17827_Desc_c17aab8f#1"] = {
    Text = "<TutorialHighlight:영지 비약>이라는 아이템을 소모하면 각성체의 레벨에 영향을 미칩니다. 각성체의 레벨이 강화되어, 속성을 향상하는 데 도움을 주는 아이템이죠. 하지만, 레벨 상한에 도달하게 된다면 승격을 진행해야 하며, 승격하면 다시 각성체 레벨 상한이 올라가 이 비약을 사용해 계속 레벨을 올릴 수 있어요. 자지 말라고 했을 텐데."
  },
  ["Tutorial_17827_Title_d18f1fcc#1"] = {
    Text = "영지 비약"
  },
  ["Tutorial_17828_Desc_2ee23a6a#1"] = {
    Text = "<TutorialHighlight:힘>이 1pt 감소할 때마다, 그리고 <TutorialHighlight:능동 피해>를 입힐 때마다 피해가 1pt 감소합니다."
  },
  ["Tutorial_17828_Title_5212f3b5#1"] = {Text = "힘 감소"},
  ["Tutorial_17829_Desc_28886e5f#1"] = {
    Text = "피해를 받기 전 피해 면역을 획득해 <TutorialHighlight:장벽> 1스택을 제거할 수 있습니다. 단일 피해가 높을수록 <TutorialHighlight:장벽>의 효율이 더 높아지죠."
  },
  ["Tutorial_17829_Title_f12b439f#1"] = {Text = "장벽"},
  ["Tutorial_17830_Desc_2df19c9e#1"] = {
    Text = "<TutorialHighlight:허약> 상태인 대상은 입히는 피해가 25% 감소하며, 턴 종료 시 자동으로 <TutorialHighlight:허약> 1스택이 제거됩니다. 만약 본인의 파티가 <TutorialHighlight:허약> 상태라고 가정해 본다면, 공격하기 전 <TutorialHighlight:허약> 상태를 제거할 방법을 생각해 내거나, 전략을 변경해 해당 턴에 전력을 다해 방어해 내야 하죠."
  },
  ["Tutorial_17830_Title_8e25e0de#1"] = {Text = "허약"},
  ["Tutorial_17831_Desc_516d041b#1"] = {
    Text = "<TutorialHighlight:금지된 기록>의 적을 처치하면 각성체 능력을 강화시킬 수 있는 <TutorialHighlight:비밀계약>을 획득할 수 있다고 하며, 각 장의 메인 스토리를 클리어하다 보면 새로운 스테이지가 열리는 시스템이라 합니다. 또한, 비밀계약은 상점을 통해 교환하여 획득할 수도 있다 하니, 이 부분은 기억해 두는 게 좋겠죠?"
  },
  ["Tutorial_17831_Title_fdf0408a#1"] = {
    Text = "금지된 기록"
  },
  ["Tutorial_17832_Desc_b42847b2#1"] = {
    Text = "초차원 파티가 매 턴 사용한 <TutorialHighlight:첫 번째> 명령 카드의 임시 복사본이 <TutorialHighlight:초차원 공간>에 진입해 강력한 워프 효과를 발동시킵니다. 그리고, 초차원 공간이 상한에 도달하게 된다면 <TutorialHighlight:초차원 턴>이라는 걸 추가로 1개 획득하게 되며, <TutorialHighlight:초차원 턴은 모든 워프 효과를 발동할 수 있죠>.\n초차원 파티를 잘 운영하는 필승 비결! 교수가 살짝 힌트를 드리자면, 매턴 첫 번째로 사용할 카드는 신중하게 계획한다. 이것이 중요할 겁니다."
  },
  ["Tutorial_17832_Title_cda85704#1"] = {Text = "초차원"},
  ["Tutorial_17833_Desc_c741aa00#1"] = {
    Text = "본인의 파티 HP가 모두 소진된다면, <TutorialHighlight:응급 영지체>를 사용해 모든 HP를 회복할 수 있게 됩니다. 응급 영지체를 매일 자동으로 <TutorialHighlight:1>개씩 회복되며, 최대 <TutorialHighlight:5>개까지 회복할 수 있어요. 응급 영지체는 <TutorialHighlight:고난도 전투>에 합리적으로 사용하도록 하고, 꼭 함부로 낭비하는 일은 없기를 바랍니다."
  },
  ["Tutorial_17833_Title_95c7643e#1"] = {
    Text = "응급 영지체"
  },
  ["Tutorial_17834_Desc_a3c9c987#1"] = {
    Text = "여기 어떤 지점이 보이죠? 이렇게 지도에서 미세하게 빛나는 장소를 찾아가 자세히 조사하다 보면 뜻밖의 수확이 있을 수도 있습니다."
  },
  ["Tutorial_17834_Title_cddb152b#1"] = {
    Text = "조사 지점"
  },
  ["Tutorial_17835_Desc_fbbcedff#1"] = {
    Text = "이것은 전체 적이 이번 턴에 입힌 피해량의 총합이라 할 수 있겠습니다.\n제가 수호자의 전투 경험을 위한 심플하고도 유용한 팁을 드리자면, <TutorialHighlight:가능한 한 방어막을 적의 총 피해량과 동일하게 유지하는 것이 좋을 것 같다는 예감이 드는군요>. 아, 예감이라고 했을 뿐. 팁은 팁입니다."
  },
  ["Tutorial_17835_Title_2bc0f099#1"] = {
    Text = "적의 총 피해량"
  },
  ["Tutorial_17837_Desc_76c0dbbb#1"] = {
    Text = "그리고 매 전투가 끝나고 나면, 최대 HP의 5%에 해당하는 회복량이 진홍빛 용광로라는 곳에 적립되게 됩니다. 사용하지 않은 <TutorialHighlight:「배아」>가 있을 때도, 마찬가지로 각 배아가 최대 HP의 5%에 해당하는 회복량을 용광로에 적립하게 되죠. 진홍빛 용광로는 아군의 HP를 회복하는 데 사용되며, 매 턴마다 한 번 용광로를 HP로 전환시킬 수 있어요. 그러니, 학생들은 진홍빛 용광로의 사용 시기를 합리적으로 계획해야 전투의 판가름을 뒤집을 수 있다, 뭐 그런 의미라고 할 수 있습니다."
  },
  ["Tutorial_17837_Desc_a14f8bc8#1"] = {
    Text = "혈육 파티의 <TutorialHighlight:배아 융합>이 100%를 달성하고 나면, <TutorialHighlight:「배아」>라는 걸 1장 얻게 될 겁니다. 이때, 광기 폭발을 발동하면 <TutorialHighlight:「배아」>를 소모해 강력한 <TutorialHighlight:포식> 효과를 발동할 수 있게 되죠. 그래서, 손패에 <TutorialHighlight:「배아」>가 있을 때 최대한 광기 폭발을 발동하는 것이 전투에 이롭겠군요. 그렇지 않으면 혈육 파티의 최대 실력을 발휘할 수 없을 테니 말입니다."
  },
  ["Tutorial_17837_Title_51a03e21#1"] = {Text = "혈육"},
  ["Tutorial_17838_Desc_4220a0bf#1"] = {
    Text = "연락 지점에서, 수호자는 자신의 파티가 잃은 HP의 50%를 회복하거나 각성체 1명을 지정해 각성시킬 수도 있어요. 본인 파티의 HP가 낮다고 생각된다면 HP 회복을 선택하는 걸 추천하고, 그렇지 않을 경우에는 각성체를 각성시키는 걸 추천합니다."
  },
  ["Tutorial_17838_Title_5befd44f#1"] = {
    Text = "연락 지점"
  },
  ["Tutorial_17839_Desc_245ef617#1"] = {
    Text = "검은 인장을 소모하여 자신의 파티를 강화할 수 있는 장소예요. 일반적으로는 각인 1개, 백은 유물 1개, 황금 유물 1개가 제공된다고 하죠. 만약, 여기에서 필요한 아이템이 없다고 생각된다면 오른쪽 상단의 <TutorialHighlight:갱신>을 이렇게 누르면. 네, 여기 보이듯이 융식 흔적이 수호자에게 새로운 아이템 목록을 건네주게 될 겁니다."
  },
  ["Tutorial_17839_Title_de4754a3#1"] = {
    Text = "융식 흔적"
  },
  ["Tutorial_17840_Desc_696f0ee5#1"] = {
    Text = "강제로 <TutorialHighlight:환상>을 벗어나려 한다면, 「증상」에 감염되니 주의하세요."
  },
  ["Tutorial_17840_Title_b7a9f699#1"] = {Text = "환상"},
  ["Tutorial_17841_Desc_9c06396e#1"] = {
    Text = "명령 카드를 통해서 각성체가 <TutorialHighlight:광기>라는 것을 획득할 수 있어요. 명령 카드의 스킬 레벨이 높아질수록 획득하는 광기도 덩달아 많아지죠."
  },
  ["Tutorial_17841_Title_795ba40a#1"] = {Text = "광기"},
  ["Tutorial_17842_Desc_35e9e711#1"] = {
    Text = "융식 흔적에서 이 <TutorialHighlight:검은 인장>을 소모해 각인과 유물을 구매할 수 있어요. 둘 다 각성체를 각성시킬 수 있는 중요한 요소이죠. 최종전에 진입하기 전, 가능한 모든 검은 인장을 소모해 아군의 파티를 강화하는 것도 중요한 전략입니다."
  },
  ["Tutorial_17842_Desc_50a2da26#1"] = {
    Text = "적을 처치하거나 이벤트를 조사하다 보면  <TutorialHighlight:검은 인장>이라는 걸 획득할 수 있어요. 이때, 각성체가 가지고 있는 <TutorialHighlight:검은 인장 드롭> 속성이라는 걸 향상시키면 획득 가능한 검은 인장의 수량을 늘리는 것도 가능하죠."
  },
  ["Tutorial_17842_Title_0fea7e82#1"] = {
    Text = "검은 인장"
  },
  ["Tutorial_17843_Desc_1b9a4fd7#1"] = {
    Text = "공격을 받을 때, 공격자에게 <TutorialHighlight:반격> 스택 수와 동일한 피해를 입힐 수 있습니다. 다만, <TutorialHighlight:반격> 피해에는 <TutorialHighlight:크리티컬이 불가능>하다는 게 흠이죠."
  },
  ["Tutorial_17843_Title_2331e693#1"] = {Text = "반격"},
  ["Tutorial_17844_Desc_ca024be1#1"] = {
    Text = "<TutorialHighlight:힘>을 1pt 보유하고, 적극적으로 피해를 입힐 때마다 피해가 1pt 추가 적용됩니다."
  },
  ["Tutorial_17844_Title_043b41ab#1"] = {Text = "힘"},
  ["Tutorial_17845_Desc_67c62e75#1"] = {
    Text = "파견한 각성체가 연구 미션을 완료하고 복귀한 후, 확인증을 수호자가 발급하면 파견 보상을 획득할 수 있어요. 파티에 편성된 각성체의 <TutorialHighlight:총 레벨>이 높을수록 보상이 더 풍부해지며, 최대 총 240레벨까지 적용할 수 있다는 점. 중요하지는 않지만, 시험에 안 나온다는 소리는 못 하겠군요."
  },
  ["Tutorial_17845_Title_6296ec05#1"] = {Text = "파견"},
  ["Tutorial_17847_Desc_bc7f07d9#1"] = {
    Text = "치명적인 피해를 입었을 때, <TutorialHighlight:죽음 저항과 동등한 확률>로 해당 피해를 면역하고 HP 1pt를 보존하며, <TutorialHighlight:발동 성공 시에는 죽음 저항이 절반으로 줄어들게 됩니다>. 파티의 죽음 저항은 모든 각성체의 죽음 저항 합계와 동일하며, 파티의 죽음 저항을 증가시키는 건 전투 시의 실수 용인율을 증가시키는 데에 도움을 줄 수 있다고 할 수 있겠습니다."
  },
  ["Tutorial_17847_Title_7a5487e1#1"] = {
    Text = "죽음 저항"
  },
  ["Tutorial_17848_Desc_987e3513#1"] = {
    Text = "심해 파티가 전투를 시작할 시 <TutorialHighlight:촉수>가 1개 생성되며, 여기 이 <TutorialHighlight:촉수>는 턴이 종료될 때 전방의 적에게 공격을 입히죠. 현재 촉수 피해와 공격 횟수는 촉수 아이콘 아래 수식을 통해 확인할 수 있어요. 그리고, 일부 각성체는 촉수 수량과 촉수 피해를 증가시킬 수 있으며, 턴 종료 시 피해를 대량으로 입힐 수도 있다는군요."
  },
  ["Tutorial_17848_Title_e5a813fe#1"] = {Text = "심해"},
  ["Tutorial_17850_Desc_3c5a2aa5#1"] = {
    Text = "손패를 사용하려면 행동력을 소모해야 한다는 건 이제 알고 있겠죠? 그 후, 턴이 종료되고 나면 모든 손패를 <TutorialHighlight:버린 카드 더미>로 들어가게 됩니다. 그래서 <TutorialHighlight:카드 드로우 순서>를 합리적으로 계획하는 것이 전투 승리의 관건이다! 라고 할 수 있겠네요. 방금 이거 강조한 겁니다."
  },
  ["Tutorial_17850_Title_b2c6b4aa#1"] = {Text = "손패"},
  ["Tutorial_17851_Desc_59e22ab9#1"] = {
    Text = "적이 다음 턴에 취할 행동을 대표하며, 해당 턴에서 결정을 내릴 때 <TutorialHighlight:의도>를 활용하는 것이 전투의 핵심 플레이 방법이라 할 수 있겠습니다."
  },
  ["Tutorial_17851_Title_60da68c4#1"] = {
    Text = "적의 의도"
  },
  ["Tutorial_17852_Desc_84b867e7#1"] = {
    Text = "<TutorialHighlight:스킬 강화>는 각성체의 속성을 향상시키고 명령 카드의 효과를 강화할 수 있는 시스템이에요. 각성체 스킬 화면에서 다음 레벨을 누르면 강화되는 효과를 미리 볼 수도 있죠."
  },
  ["Tutorial_17852_Desc_db33a792#1"] = {
    Text = "각성체 강화에서 설명했던 것과 같이, 각 영역 각성체는 각자 다른 <TutorialHighlight:스킬 강화 재료>가 필요하다는 점. 잊지 마세요."
  },
  ["Tutorial_17852_Title_1974b2fc#1"] = {
    Text = "스킬 강화"
  },
  ["Tutorial_20768_Desc_1166e8b9#1"] = {
    Text = "각성체가 행동력을 소모하면, <TutorialHighlight:은열쇠 에너지>라는 걸 획득하게 될 겁니다. 여기 보이는, 각성체의 <TutorialHighlight:은열쇠 충전> 속성은 <TutorialHighlight:은열쇠 에너지>의 획득량을 증가시킬 수 있다는군요."
  },
  ["Tutorial_20768_Title_5cc2912e#1"] = {
    Text = "은열쇠 에너지"
  },
  ["Tutorial_20769_Desc_90aa9511#1"] = {
    Text = "<TutorialHighlight:녹슨 문>은 조사 경로를 막는 아주 귀찮은 녀석입니다. 그럴 때는 지도에서 <TutorialHighlight:녹슨 열쇠>라는 물건을 찾아보도록 하세요. 이 열쇠로 <TutorialHighlight:녹슨 문>을 열 수 있으니까요. 필기하는 게 좋을 텐데."
  },
  ["Tutorial_20769_Title_3bf6966e#1"] = {Text = "녹슨 문"},
  ["Tutorial_20770_Desc_9af15572#1"] = {
    Text = "<TutorialHighlight:녹슨 열쇠>는 당신의 조사를 방해하는 <TutorialHighlight:녹슨 문>을 개방할 수 있는 중요한 아이템이에요. 아까 녹슨 문 설명할 때도 말했었죠?"
  },
  ["Tutorial_20770_Title_acb33453#1"] = {
    Text = "녹슨 열쇠"
  },
  ["Tutorial_20771_Desc_7f3f3a08#1"] = {
    Text = "그리고 다른 영역의 간격 스테이지는 조사 파티에 편성된 각성체 영역에 관한 특정 조건이 존재하며, 그 <TutorialHighlight:조건을 만족하는> 파티만 조사를 진행할 수 있다는 점은 밑줄을 그어놓는 게 좋을 거 같다는 예감이 드네요."
  },
  ["Tutorial_20771_Desc_835ce208#1"] = {
    Text = "<TutorialHighlight:무광의 영역>이라하면 네 개의 영역으로 구성된 일련의 스테이지라 할 수 있죠. 완료하면 은심, 영지 비약 등의 보상을 획득할 수 있는데, 누적 성급이 지정 요구 사항을 충족할 경우에는 추가로 은심, 무구의 은핵 등의 보상도 획득할 수 있다는 점을 기억하세요."
  },
  ["Tutorial_20771_Title_e745b6a8#1"] = {
    Text = "무광의 영역"
  },
  ["Tutorial_20772_Desc_120b55e2#1"] = {
    Text = "은열쇠 에너지가 <TutorialHighlight:1000>을 달성할 시에는 장착한 <TutorialHighlight:열쇠 지령>을 발동시킬 수 있게 됩니다. 매 턴 열쇠 지령을 2회 발동할 수 있지만, 두 번째 발동할 때에는 랜덤 열쇠 지령 3개 중 1개를 선택하는 방식으로 조정되며, 이때 선택한 열쇠 지령은 해당 탐색에서 다시 선택할 수 없게 되니 주의하는 게 좋겠네요. 아, 파티 편성 시 본인의 파티와 시너지가 맞는 열쇠 지령을 선택하면 조사를 훨씬 수월하게 진행할 수 있다는 것까지 꼭 기억해 두세요."
  },
  ["Tutorial_20772_Title_061be83c#1"] = {
    Text = "열쇠 지령"
  },
  ["Tutorial_20773_Desc_348caee2#1"] = {
    Text = "동일한 <TutorialHighlight:명륜>을 소모하여 중첩하거나, <TutorialHighlight:순환의 모본>을 사용하여 <TutorialHighlight:SSR 명륜>을 중첩하면 <TutorialHighlight:명륜>의 속성과 특수 능력을 향상시킬 수 있어요. 1회에서 3회 중첩 시에는 명륜의 효과가 강화되며, 4회에서 15회 중첩 시에는 명륜의 속성이 강화되죠. 중첩 화면에서 「다음 단계」 버튼을 눌러 중첩 후의 변화를 미리 볼 수도 있어요.\n\n각성 등을 통해 이미 보유한 명륜을 획득하면, 시스템이 자동으로 기존 명륜과 중첩하는데, 이때 수호자가 별도로 조작할 필요는 없답니다."
  },
  ["Tutorial_20773_Title_f9749d66#1"] = {
    Text = "명륜 중첩"
  },
  ["Tutorial_22247_Desc_31711841#1"] = {
    Text = "<TutorialHighlight:비밀계약 강화>는 비밀계약의 속성 강도를 상승시킬 수 있으며, 이는 최대 12레벨까지 상승시킬 수 있습니다. 비밀계약 분해를 통해 해당 잔본을 획득할 수 있으며, 물자 → 치환 → 재료 교환에서 <TutorialHighlight:천면인장>을 획득할 수 있습니다. 비밀계약 강화에는 <TutorialHighlight:천면인장>이 소모되며, 강화된 비밀계약을 분해할 시에는 강화에 소모됐던 <TutorialHighlight:천면인장>이 반환됩니다."
  },
  ["Tutorial_22247_Title_1a246b75#1"] = {
    Text = "비밀계약 강화"
  },
  ["Tutorial_22248_Desc_0ef45561#1"] = {
    Text = "전사를 통해 <TutorialHighlight:비밀계약>이 랜덤 종류와 강도의 속성을 획득할 수 있으며, 부속성은 부위와 무관하게 크리티컬률, 크리티컬 피해, 광기 회복 레벨, 은열쇠 충전 레벨, 영역 숙련, 검은 인장 드롭률, 피해 증폭, 죽음 저항까지 이렇게 8종의 효과가 출현하게 됩니다. 만약에 전사할 때 특정 속성을 보존하고 싶다면, <TutorialHighlight:잠금>을 선택할 수도 있습니다. 이때 잠금 된 속성은 전사 시 변하지 않게 되죠."
  },
  ["Tutorial_22248_Title_1ef9452c#1"] = {
    Text = "비밀계약 전사"
  },
  ["Tutorial_23466_Desc_35d07a7c#1"] = {
    Text = "수호자 레벨이 상승함에 따라 <TutorialHighlight:유물과 각인의 강도>도 함께 상승하며, 각성체 <TutorialHighlight:체력 1당 파티 HP에 미치는 영향>도 증가합니다. 조사 작전과 막간 훈련을 통해 많은 수호자 경험치를 얻을 수 있습니다. 행동력을 1 소모할 때마다 수호자 경험치를 1 획득합니다."
  },
  ["Tutorial_23466_Title_45300abe#1"] = {
    Text = "수호자 조사 등급"
  },
  ["Tutorial_47538_Desc_01d71ca2#1"] = {
    Text = "그리고 융재금지구역에는 독특한 규칙에 존재하는데, 이 부분은 꼭 필기해 두도록 하세요.\n동일한 각성체와 계령, 동일한 명륜은 중복 출전이 불가하며, 수호자는 초기 유물, 적 및 추천 레벨에 따라 해당 도전 파티를 유연하게 편성할 수 있다. 전술적으로 최대한 많은 훈련치를 획득하기 위해 전투를 계속 이어나가야 한다.\n다만, <TutorialHighlight:조력>으로 출전한 각성체에 한해서는 이 제한의 영향을 받지 않는다.\n어이쿠, 이렇게 모두 집중할 줄이야. 다들 열정이 넘치는 젊은이들이군요."
  },
  ["Tutorial_47538_Desc_8c5bd8fb#1"] = {
    Text = "<TutorialHighlight:융재 금지 구역>은 난이도가 상당히 높은 컨텐츠입니다. 수호자는 여러 도전 파티를 유연하게 편성하여 훈련 포인트를 최대한 많이 확보해야 더 많은 보상을 받을 수 있습니다. 특히, 고경계 난이도에서는 적 유닛이 더욱 강력해질 뿐만 아니라, 다양한 디버프 효과도 적용되니 유의하세요."
  },
  ["Tutorial_47538_Title_a26bb30b#1"] = {
    Text = "융재금지구역"
  },
  ["Tutorial_54390_Desc_1d41b196#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드 전투 화면 내에서 적과 아군의 각성체가 지닌 <TutorialHighlight:상태>는 HP와 광기 아래에 표기되고, 누르면 구체적인 정보를 확인할 수 있어요."
  },
  ["Tutorial_54390_Desc_31ff351b#1"] = {
    Text = "<TutorialHighlight:긍정 효과(버프)>에 해당하는 내용은 아래와 같습니다.\n눌러보면 효과를 확인할 수 있으니까 눌러서 효과에 대해 공부해 보세요, 학생!\n<TauntKeywords:도발>, <PVPPowerIconKeywords:힘>, <EnergyStorageKeywords:차지>, <PVPProtectiveKeywords:장벽>, <PVPRetaliateIconKeywords:반격>, <ReinforceKeywords:보강>, <StrengthenKeywords:강화>."
  },
  ["Tutorial_54390_Desc_ba7ba5d6#1"] = {
    Text = "<TutorialHighlight:부정 효과(디버프)>에 해당하는 내용은 아래와 같습니다.\n눌러보면 효과를 확인할 수 있으니까 눌러서 효과에 대해 공부해 보세요, 학생!\n<PVPEntanglementKeywords:포박>, <PVPVulnerabilityIconKeywords:취약>, <PVPSlowKeywords:둔화>, <ComaKeywords:석화>, <DisarmKeywords:마비>, <PVPMethysisKeywords:중독>, <PVPEmptinessKeywords:공허>, <PVPBleedingKeywords:출혈>, <PVPSeriousInjuryKeywords:치명타>, <ComaKeywords:기절>."
  },
  ["Tutorial_54390_Title_62e951a6#1"] = {Text = "상태"},
  ["Tutorial_54391_Desc_7a143083#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드 내 일부 각성체의 카드에는 서로 다른 <TutorialHighlight:추가 능력치> 효과가 존재합니다. 이는 <TutorialHighlight:컬렉션> 시스템에서 확인하거나 전투 중 카드를 길게 눌러 확인할 수 있죠.\n\n추가 능력치에 해당하는 내용은 아래와 같습니다.\n눌러보면 효과를 확인할 수 있으니까 눌러서 효과에 대해 공부해 보세요, 학생!\n<PVPPenetrateKeywords:관통>, <PrepareKeywords:준비>, <PVPResurrectionKeywords:부활>, <PVPHoldingKeywords:보유>, <PhantomKeywords:환영>, <PVPRaidKeywords:습격>."
  },
  ["Tutorial_54391_Title_59c504e4#1"] = {
    Text = "추가 능력치"
  },
  ["Tutorial_54392_Desc_2b718988#1"] = {
    Text = "매 시즌 기간 동안에는 <TutorialHighlight:시즌 미션>이라는 것이 개방되며, 시즌 미션을 완료할 시에는 풍성한 보상을 획득할 수 있어요. 다만, 시즌 미션은 시즌 갱신 시에 초기화되니 나중에 보상을 못 받아도 교수 탓하면 안 됩니다.\n하하, 아무도 안 웃는군요."
  },
  ["Tutorial_54392_Desc_4ea77ef2#1"] = {
    Text = "일부 특수 모드에서는 <TutorialHighlight:시즌>이라는 시스템이 존재합니다. 뭐, 말 그대로 특정 기간을 나눠 진행한다는 말인데… 아무튼. 시즌 기간 동안 특수 컨텐츠의 랭킹에 참여하면 시즌이 종료된 후에는 순위에 따라 보상이 정산된다고 하네요.\n조사 작전이 진행됨에 따라, 앞으로 더 많은 컨텐츠가 이 <TutorialHighlight:시즌> 시스템에 참여하게 될 겁니다."
  },
  ["Tutorial_54392_Title_ff2ad0e9#1"] = {Text = "시즌"},
  ["Tutorial_54393_Desc_0dc64079#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드에서 각성체가 전사하면, 손패에 해당 각성체의 카드가 <TutorialHighlight:환상>으로 변환됩니다. <TutorialHighlight:명륜>을 이미 전사한 각성체에게 장착하면 환장을 1장 얻고, 소모된 행동력까지 반환받을 수 있죠. 환상은 특정 명륜의 효과로 <TutorialHighlight:작은 소원>으로 합성될 수도 있는 점. 꼭! 알아두세요, 뒤에서 졸고 있는 학생!"
  },
  ["Tutorial_54393_Title_b7a9f699#1"] = {Text = "환상"},
  ["Tutorial_54394_Desc_d1f2b346#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드의 첫 번째 턴에서는 양쪽 모두 <TutorialHighlight:행동력> 3pt와 상한을 지니고 있고, 후공은 <TutorialHighlight:후공> 카드를 1장 보충돼요. 이후 매 턴 시작 시, 행동력의 한도와 회복량이 1pt씩 증가해 10pt가 될 때까지 계속 증가하죠. 자동으로 증가되는 것 외에도 행동력의 상한을 높이거나 낮추는 수단이 존재하며, 행동력의 상한이 10을 달성한 후 추가로 또 증가하려고 할 경우에는 초과되는 1pt마다 카드를 1장 드로우하는 것으로 대체되니 이 부분 참고하세요."
  },
  ["Tutorial_54394_Title_e23d776c#1"] = {Text = "행동력"},
  ["Tutorial_54395_Desc_897b09d7#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드에서, 각 각성체는 <TutorialHighlight:광기>와 <TutorialHighlight:광기 폭발>을 가지고 있습니다. <TutorialHighlight:타격> 카드나 특정 <TutorialHighlight:스킬> 카드를 사용하여 광기를 획득할 수 있거나, 피해를 받아 HP를 잃을 때도 광기를 획득할 수 있죠(HP의 2% 또는 동일한 양의 방어막을 잃을 때마다 광기를 1pt 획득). 광기가 100에 도달하면 해당 각성체를 클릭하여 광기 폭발을 선택적으로 사용할 수 있어요.\n학생. 방금 내가 뭐라 했죠? 학점이 깎이고 싶은 건가요?"
  },
  ["Tutorial_54395_Title_795ba40a#1"] = {Text = "광기"},
  ["Tutorial_54396_Desc_8a1682b0#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드 내 매칭 대전 중 「대전 기록」의 특정 업적을 달성하면, 해당하는 보상을 획득할 수 있어요. 이 보상은 <TutorialHighlight:일회성 보상>으로 시즌 초기화와 상관없이 계속 유지되니까, 학생들은 참고하세요. 「대전 기록」은 화면 좌측 하단에 보면 선물 모양의 아이콘이 있으니 그걸 누르고요."
  },
  ["Tutorial_54396_Title_62647db1#1"] = {
    Text = "대전 기록"
  },
  ["Tutorial_54397_Desc_60d10ef5#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드 내 화면 좌측 「컬렉션」 탭에서 모든 각성체, 명륜, 열쇠 지령 정보를 볼 수 있습니다.\n학생, 자네 혹시 나랑 학과실에서 팥차 담화를 나눌 생각이 없나요?"
  },
  ["Tutorial_54397_Title_d07cee78#1"] = {Text = "컬렉션"},
  ["Tutorial_54398_Desc_8a42ac8a#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드에서 각 각성체는 <TutorialHighlight:타격> 카드 2장과 <TutorialHighlight:스킬> 카드를 3장 보유하게 됩니다. 그리고 일반적으로, 스킬 카드 각각마다 서로 다른 행동력 소모량을 가지는 있다는 것도 참고하는 게 좋을 겁니다."
  },
  ["Tutorial_54398_Title_53da139b#1"] = {Text = "스킬"},
  ["Tutorial_54399_Desc_dfc293a4#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드 내 매 턴 자동으로 드로우되는 수량은 5장이고, 기본 <TutorialHighlight:손패의 한도>는 10장으로 구성되어 있어요. 전투 화면 우측 아래에서 아군의 현재 손패 수와 손패 상한을 볼 수 있고, 우측 상단에서 적의 상황도 확인할 수 있죠. 거기다가 다른 방법을 이용해 매 턴 드로우 수와 손패의 상한을 변경할 수 있다니, 알아두면 좋겠죠?"
  },
  ["Tutorial_54399_Title_b2c6b4aa#1"] = {Text = "손패"},
  ["Tutorial_54400_Desc_0aa8d8d6#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드 내 각기 다른 각성체는 서로 다른 <TutorialHighlight:포지션>을 가지고 있으며, 총 5개의 포지션이 존재해요. <TutorialHighlight:배치>를 진행할 때는 서로 다른 위치의 각성체 4명을 선택하여 파티를 구성해야 하는 점 기억하세요.\n\n▶ 포지션\n<TutorialHighlight:수호>, <TutorialHighlight:투쟁>, <TutorialHighlight:영지>, <TutorialHighlight:흉성>, <TutorialHighlight:축복>"
  },
  ["Tutorial_54400_Title_84476c81#1"] = {Text = "포지션"},
  ["Tutorial_54401_Desc_886bbea5#1"] = {
    Text = "<TutorialHighlight:페이즈 체스-사전 편성 모드>를 선택해 화면 오른쪽 하단의 「매칭 시작」을 누르면 매칭 화면으로 넘어갑니다. 화면 좌측에 있는 <TutorialHighlight:편성 프리셋>에서 미리 파티를 구성할 수도 있으니, 참고하세요."
  },
  ["Tutorial_54401_Desc_9d39fca9#1"] = {
    Text = "사전 편성은 여러 파티를 저장할 수 있고, 좌측 상단에서 파티 이름도 편집할 수 있어요. 각 파티는 각성체 4명, 명륜 4개, 열쇠 지령 2개로 구성되는데, 왜 각성체 5명을 배치할 수 없냐는 질문은 받지 않겠습니다."
  },
  ["Tutorial_54401_Title_b4e61426#1"] = {
    Text = "사전 편성 모드"
  },
  ["Tutorial_54705_Desc_e90ae62f#1"] = {
    Text = "<TutorialHighlight:페이즈 체스> 모드에서 자신의 <TutorialHighlight:프로필 아이콘>을 누르고, 보내고 싶은 <TutorialHighlight:대전 이모티콘>을 선택하여 대전하는 상대방과 소통해 봅시다!\n하지만, 서로 간의 예의는 필수라고 교수는 늘 강조하지요? ^^"
  },
  ["Tutorial_54705_Title_fecd6640#1"] = {
    Text = "감정 표현"
  },
  ["Tutorial_54706_Desc_713cad62#1"] = {
    Text = "대전을 통해 <TutorialHighlight:사전 편성 경험>과 <TutorialHighlight:순차 선택 경험>을 획득할 수 있으며, 획득한 경험치에 따라 <TutorialHighlight:사전 편성 레벨>과 <TutorialHighlight:순차 선택 레벨>의 <TutorialHighlight:1회성 보상>을 해제할 수 있어요."
  },
  ["Tutorial_54706_Desc_9c6b0fcc#1"] = {
    Text = "<TutorialHighlight:페이즈 체스>는 두 사람이 대전하는 컨텐츠로, 두 사람은 각자 준비한 파티로 <TutorialHighlight:매칭 대전>을 진행합니다. 물론, 매칭 시에는 실력이 비슷한 상대로 매칭이 시도되죠."
  },
  ["Tutorial_54706_Desc_b206a306#1"] = {
    Text = "매 시즌 포인트 순위에 따라 <TutorialHighlight:칭호>를 획득하며, 시즌이 종료되면 순위가 정산되어 우편함으로 순위 보상이 지급됩니다."
  },
  ["Tutorial_54706_Title_33a88bbb#1"] = {
    Text = "페이즈 체스 소개"
  },
  ["Tutorial_74798_Desc_4321afe2#1"] = {
    Text = "각 스테이지에서는 다른 <TutorialHighlight:챕터> 환경이 존재해 전체 규칙과 유물 효과가 크게 조정될 수 있어요. 구체적으로 탐구하고 싶다면, 각 스테이지 화면에서 관련 탭을 눌러 확인할 수 있으니 참고하시고요."
  },
  ["Tutorial_74798_Title_e8eec8c1#1"] = {Text = "챕터"},
  ["Tutorial_81370_Desc_53b9d18c#1"] = {
    Text = "<TutorialHighlight:각성체 회귀>는 각성체의 육성에 든 소모 아이템을 반환할 수 있는 시스템입니다."
  },
  ["Tutorial_81370_Desc_9968603e#1"] = {
    Text = "<TutorialHighlight:블랙풀 회귀>라는 것은 「육성 회귀」의 효과를 포함하면서도, 추가로 각성체 자체도 블랙풀에 회귀되어 만난 적 없던 상태로 되돌아갑니다. 회귀할 때는 꼭 먼저 곰곰이 생각하고 결정하는 것이 좋아 보이는군요."
  },
  ["Tutorial_81370_Desc_9e96a7f1#1"] = {
    Text = "<TutorialHighlight:계령 회귀>는 각성체의 계령 상태를 초기화해, 계령이 가져오는 레벨 상한도 마찬가지로 초기화되죠. 물론, 소모된 재료도 전량 반환되고요."
  },
  ["Tutorial_81370_Desc_a65b116c#1"] = {
    Text = "<TutorialHighlight:육성 회귀>라는 건 말 그대로, 각성체의 레벨/승격/스킬/영지 심화 상태를 초기화해 소모된 재료와 금권은 전량 반환됩니다."
  },
  ["Tutorial_81370_Title_f858f96c#1"] = {
    Text = "각성체 회귀"
  },
  ["Tutorial_81371_Desc_a4b477f6#1"] = {
    Text = "<TutorialHighlight:각성체 강화>는 가장 빠르게 각성체의 속성을 향상시키는 방법 중 하나라고 할 수 있어요. 아까 설명드렸던 <TutorialHighlight:영지 비약>을 소모해 각성체의 레벨을 올릴 수 있죠. 설마, 영지 비약을 모른다고 말하지는 않겠죠. 학생?"
  },
  ["Tutorial_81371_Desc_f9345eca#1"] = {
    Text = "그리고 각성체가 레벨 상한에 도달된 후에는 <TutorialHighlight:승격>을 통해 레벨 상한을 돌파해야 하며, 각 영역마다 다른 <TutorialHighlight:승격 재료>가 소모됩니다. 이렇게 연계하면 내용이 더 이해하기 편할 거예요. 시험에 나오니 강조합니다."
  },
  ["Tutorial_81371_Title_76e3e410#1"] = {
    Text = "각성체 강화"
  },
  ["Tutorial_81372_Desc_1b63f411#1"] = {
    Text = "<TutorialHighlight:계령 활성화>를 통해 각성체의 명령 카드 효과를 크게 향상시킬 수 있습니다. 계령 7 달성 시 <TutorialHighlight:초월 폭발>이 해제되어, 각성체가 광기 폭발을 발동할 시 추가 효과를 획득할 수 있죠. 계령 11과 15에서는 각성체의 레벨 상한을 5레벨씩 높일 수 있는 점을 기억해 둔다면 쓸모가 있을 겁니다."
  },
  ["Tutorial_81372_Title_025204f8#1"] = {
    Text = "계령 활성화"
  }
})
return Text_Tutorial
