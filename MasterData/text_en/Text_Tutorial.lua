__reload_all = true
local System = require("System.System")
local readonly = System.readonly
local Text_Tutorial = readonly({
  ["Tutorial_120371_Desc_77ff52af#1"] = {
    Text = "You can return to any turn you have already gone through in battle."
  },
  ["Tutorial_120371_Title_6be6cf4f#1"] = {
    Text = "Time Reversal"
  },
  ["Tutorial_124999_Desc_1ca5bccb#1"] = {
    Text = "Before the match begins, a random <TutorialHighlight:Relic> is chosen to influence the coming battle. Players then take turns drafting Awakeners, Wheels of Destiny, and Posses from a limited pool to build their lineups. To adjust your strategy, click any two Awakeners to swap their positions (numbered 1–4, from front to back)."
  },
  ["Tutorial_124999_Desc_21adc7b6#1"] = {
    Text = "To adjust your lineup, click any two Awakeners to swap their positions (numbered 1–4, from front to back)."
  },
  ["Tutorial_124999_Desc_828d6d22#1"] = {
    Text = "In <TutorialHighlight:Traphase-Draft Pick> mode, click \"Start Matching\" in the bottom right corner of the interface to enter matchmaking without needing to pre-construct a team."
  },
  ["Tutorial_124999_Title_eae58fce#1"] = {
    Text = "Draft Pick Lineup"
  },
  ["Tutorial_126878_Desc_97ff3ac9#1"] = {
    Text = "After unlocking the Awakener's \"Absolute Axiom,\" you will receive an exclusive message from the Awakener. Remember to check it out!"
  },
  ["Tutorial_126878_Desc_a9316472#1"] = {
    Text = "When an Awakener's Psyche Surge reaches +12, they gain the \"Absolute Axiom\" effect, which enhances the Awakener's abilities."
  },
  ["Tutorial_126878_Title_1ff711f4#1"] = {
    Text = "Exclusive Message"
  },
  ["Tutorial_126878_Title_3512e487#1"] = {
    Text = "Absolute Axiom"
  },
  ["Tutorial_148475_Desc_5b5eb6ba#1"] = {
    Text = "Now, this Awakener's Command Cards will be showcased with a special presentation in battle, and can be displayed to other Keepers in social settings."
  },
  ["Tutorial_148475_Desc_704feb73#1"] = {
    Text = "Once the Awakener's Affinity reaches <TutorialHighlight:Lv20>, you can obtain the exclusive <TutorialHighlight:Scintilla>."
  },
  ["Tutorial_148475_Desc_7eccde28#1"] = {
    Text = "<TutorialHighlight:Scintilla> is proof that you and your Awakener are \"Sacred Union.\""
  },
  ["Tutorial_148475_Title_1127168b#1"] = {
    Text = "Sacred Union"
  },
  ["Tutorial_17805_Desc_4f016a31#1"] = {
    Text = "Tap an enemy to view all its states. <TutorialHighlight:Warning> states require special attention as they represent unique enemy mechanics. The majority of cases where Keepers fail to complete investigations are often due to neglecting these mechanics."
  },
  ["Tutorial_17805_Title_f193326e#1"] = {
    Text = "Enemy State"
  },
  ["Tutorial_17806_Desc_9de8d505#1"] = {
    Text = "After defeating an enemy, you can choose to <TutorialHighlight:Orison>, or spend <TutorialHighlight:Black Sigil> at <TutorialHighlight:D-Mark> to make purchases. Orison grants different additional effects to specific Command Cards. Each specific Command Card can be inscribed with Orison only up to <TutorialHighlight:1> time. Apply Orisons to your most frequently-played Command Cards to maximize the effect."
  },
  ["Tutorial_17806_Title_bb254c5e#1"] = {Text = "Orison"},
  ["Tutorial_17807_Desc_5c481f4c#1"] = {
    Text = "Provides multiple attributes for the Awakener. Special effects are triggered when forming a <TutorialHighlight:set>. There are 6 parts, each with different <TutorialHighlight:main attributes>. Crit. Rate and Crit. DMG appear in parts I, II, and III; Aliemus Regen Lv. and Keyflare Regen Lv. appear in parts I, IV, and V; Realm Mastery and Sigil Yield appear in parts II, IV, and VI; DMG Amplification and Death Resistance appear in parts III, V, and VI."
  },
  ["Tutorial_17807_Title_cf14e8d1#1"] = {Text = "Covenant"},
  ["Tutorial_17808_Desc_b1e54477#1"] = {
    Text = "In the gameplay of <TutorialHighlight:Phantasmal Dive>, each time you challenge a stage, you will randomly enter a map. After successfully completing the challenge, you will earn corresponding points based on the difficulty of the stage, the enhanced Awakeners, and the scoring items within the stage. Each week's challenges will feature different initial relics and enhanced Awakeners."
  },
  ["Tutorial_17808_Desc_e533cd95#1"] = {
    Text = "Phantasmal Dive typically updates its season every 28 days. Clearing Phantasmal Dive once during a season allows you to participate in the <TutorialHighlight:Season Ranking>. At the end of the season, rankings will be finalized and ranking rewards will be sent via mailbox."
  },
  ["Tutorial_17808_Desc_f72e2a3d#1"] = {
    Text = "Deep Dive Record has multiple objectives, and rewards can be obtained upon completion. Each time you complete a \"Deep Dive Records\" objective or win a P-Dive challenge, you can earn <TutorialHighlight:Deep Dive EXP>. When your Deep Dive EXP reaches a certain value, <TutorialHighlight:Deep Dive Level> will increase, allowing you to receive various rewards. You can check your \"Deep Dive Record\" and \"Deep Dive Level\" in the lower left corner of the interface."
  },
  ["Tutorial_17808_Title_afda4e9e#1"] = {
    Text = "Phantasmal Dive"
  },
  ["Tutorial_17809_Desc_73b335dd#1"] = {
    Text = "You can obtain <TutorialHighlight:Relic> through Events and D-Marks. These Relics can enhance team's combat abilities. Skilled Keepers often select more suitable <TutorialHighlight:Relic> based on their team's needs."
  },
  ["Tutorial_17809_Title_1f85e712#1"] = {Text = "Relic"},
  ["Tutorial_17810_Desc_9699c6d5#1"] = {
    Text = "Clears the mist, increases map vision by <TutorialHighlight:2> tiles, enabling better path planning."
  },
  ["Tutorial_17810_Title_7f9c9157#1"] = {
    Text = "Searchlight"
  },
  ["Tutorial_17811_Desc_fcc66a95#1"] = {
    Text = "Targets in the <TutorialHighlight:Poisoned> state take damage equal to the number of <TutorialHighlight:Poison> stacks at turn end. <TutorialHighlight:Poison> damage <TutorialHighlight:cannot crit>."
  },
  ["Tutorial_17811_Title_b635894a#1"] = {Text = "Poison"},
  ["Tutorial_17812_Desc_c9cba2d3#1"] = {
    Text = "Targets in the <TutorialHighlight:Vulnerable> state take 50% increased DMG and automatically lose 1 stack of <TutorialHighlight:Vulnerable> at turn end. Take advantage of enemies' <TutorialHighlight:Vulnerable> state to deal greater DMG."
  },
  ["Tutorial_17812_Title_c5a59cde#1"] = {Text = "Vulnerable"},
  ["Tutorial_17813_Desc_5f08e6ed#1"] = {
    Text = "After clearing the stages of \"Dissolution Ruins,\" \"Verboten Covenant,\" and \"Arcane Dominion,\" you can <TutorialHighlight:Reenact> the stages. By using <TutorialHighlight:Reenact>, you can quickly obtain stage rewards."
  },
  ["Tutorial_17813_Title_5ac8a09a#1"] = {Text = "Reenact"},
  ["Tutorial_17814_Desc_a77fe663#1"] = {
    Text = "<TutorialHighlight:Shield> can block DMG. Shield is <TutorialHighlight:automatically removed> at turn end. The Shield limit equals the team's <TutorialHighlight:Max HP>. Try your best to <TutorialHighlight:match the total Shield to the total incoming DMG this turn> and win the battle."
  },
  ["Tutorial_17814_Title_50f66b03#1"] = {Text = "Shield"},
  ["Tutorial_17815_Desc_6cd58b49#1"] = {
    Text = "Repeatedly obtaining Awakeners will convert them into <TutorialHighlight:Shards>. Consuming <TutorialHighlight:Shards> to enhance the Awakener's Enlighten Level grants additional special abilities to the Awakener's Skills. When the Awakener's Enlighten Level is maxed out, obtaining corresponding Shards will convert them into <TutorialHighlight:Soul Rewind Shard>."
  },
  ["Tutorial_17815_Title_01142cbd#1"] = {Text = "Shard"},
  ["Tutorial_17816_Desc_18dfbfa7#1"] = {
    Text = "Arithmetica is <TutorialHighlight:shared by the entire team>, playing cards consumes <TutorialHighlight:Arithmetica>. Arithmetica <TutorialHighlight:auto-refills to its maximum at each turn start> and <TutorialHighlight:auto-clears> at turn end. To maximize Arithmetica efficiency, please try to <TutorialHighlight:use up all Arithmetica before ending your turn>."
  },
  ["Tutorial_17816_Title_e23d776c#1"] = {
    Text = "Arithmetica"
  },
  ["Tutorial_17817_Desc_01fa092b#1"] = {
    Text = "Defeat enemies in <TutorialHighlight:Arcane Dominion> to obtain premium <TutorialHighlight:Skill Upgrade Materials>. Rewards can be claimed once per week. Various materials can also be synthesized and exchanged in the <TutorialHighlight:Alchemy>."
  },
  ["Tutorial_17817_Title_3e4d82f1#1"] = {
    Text = "Arcane Dominion"
  },
  ["Tutorial_17818_Desc_9cf126e2#1"] = {
    Text = "Can be used in <TutorialHighlight:Supplies> upon acquisition, rapidly increasing Awakener level and skill level according to preset values."
  },
  ["Tutorial_17818_Title_925e8b7c#1"] = {
    Text = "Gnosis Amplifier"
  },
  ["Tutorial_17819_Desc_c68e9db7#1"] = {
    Text = "When an Awakener's Aliemus reaches <TutorialHighlight:100>, they can unleash <TutorialHighlight:Exalt>. Different Awakeners have different Exalt effects. Use them wisely to achieve <TutorialHighlight:twice the result with half the effort>."
  },
  ["Tutorial_17819_Title_96ba4839#1"] = {Text = "Exalt"},
  ["Tutorial_17820_Desc_e75c90c2#1"] = {
    Text = "Targets in the <TutorialHighlight:Fragile> state have their Shield Generation reduced by 25%, and 1 stack of <TutorialHighlight:Fragile> is removed at turn end. If team is in a <TutorialHighlight:Fragile> state, be sure to remove the <TutorialHighlight:Fragile> state before attempting to defend, or adjust your strategy to focus on aggressive offense this turn."
  },
  ["Tutorial_17820_Title_9c9b4cfd#1"] = {Text = "Fragile"},
  ["Tutorial_17821_Desc_c314810f#1"] = {
    Text = "Equipping the Awakener with <TutorialHighlight:Wheel of Destiny> can boost the Awakener's attributes and unlock special abilities."
  },
  ["Tutorial_17821_Title_90fb0b3a#1"] = {
    Text = "Wheel of Destiny"
  },
  ["Tutorial_17822_Desc_41ca388f#1"] = {
    Text = [[
Targets in the <TutorialHighlight:Bleed> state take damage equal to the <TutorialHighlight:Bleed> stacks at turn end, then <TutorialHighlight:remove the Bleed state>.
<TutorialHighlight:HP Recovery> removes an amount of Bleed stacks equal to <TutorialHighlight:twice the Healing amount>. Bleed damage <TutorialHighlight:cannot crit>.]]
  },
  ["Tutorial_17822_Title_12c9ea9b#1"] = {Text = "Bleed"},
  ["Tutorial_17823_Desc_134cb46a#1"] = {
    Text = "Chaos Awakeners can <TutorialHighlight:break through realm restrictions> and form lineups with Awakeners from other realms, providing different symbiotic effects. Any lineup that includes a Chaos Awakener gains an additional 100% Death Resistance."
  },
  ["Tutorial_17823_Desc_6e65d26a#1"] = {
    Text = "Compared to other Realm teams, Chaos Realm teams gain Keyflare faster and can select from all available Porses when releasing the second Posse, and the selected Posse will trigger twice. Therefore, Chaos Realm teams rely more on coordination between Posses, and choosing the right Posse can greatly enhance the strength of a Chaos Realm team!"
  },
  ["Tutorial_17823_Title_e0984760#1"] = {Text = "Chaos"},
  ["Tutorial_17824_Desc_0aabdde8#1"] = {
    Text = "For each point of <TutorialHighlight:Alert>, gain 1 additional Shield when obtaining a Shield."
  },
  ["Tutorial_17824_Title_529c8069#1"] = {Text = "Alert"},
  ["Tutorial_17825_Desc_c5ee1197#1"] = {
    Text = "After completing the first Investigation, you can obtain <TutorialHighlight:Resonance Activation Materials>, which can be used to activate powerful <TutorialHighlight:Resonance>. This Resonance will take effect in all stages of this chapter."
  },
  ["Tutorial_17825_Title_7c4a58ca#1"] = {Text = "Resonance"},
  ["Tutorial_17826_Desc_6b4370ab#1"] = {
    Text = "When team is under the <TutorialHighlight:Aliemus Seal> status, Exalt cannot be used. Use Exalt before the enemy is about to inflict <TutorialHighlight:Aliemus Seal> to avoid wasting Aliemus."
  },
  ["Tutorial_17826_Title_9133bd69#1"] = {
    Text = "Aliemus Seal"
  },
  ["Tutorial_17827_Desc_c17aab8f#1"] = {
    Text = "Consumes <TutorialHighlight:Gnosis Elixir> to increase the Awakener's level. Upgrading improves the Awakener's attributes. Once the level cap is reached, Edify must be performed to raise the Awakener's level cap."
  },
  ["Tutorial_17827_Title_d18f1fcc#1"] = {
    Text = "Gnosis Elixir"
  },
  ["Tutorial_17828_Desc_2ee23a6a#1"] = {
    Text = "For each point of <TutorialHighlight:STR▼>, reduce <TutorialHighlight:Active DMG> dealt by 1."
  },
  ["Tutorial_17828_Title_5212f3b5#1"] = {Text = "STR▼"},
  ["Tutorial_17829_Desc_28886e5f#1"] = {
    Text = "Before taking damage, become Immune to Damage and remove 1 <TutorialHighlight:Barrier>. The higher the single instance of damage, the greater the benefit from the <TutorialHighlight:Barrier>."
  },
  ["Tutorial_17829_Title_f12b439f#1"] = {Text = "Barrier"},
  ["Tutorial_17830_Desc_2df19c9e#1"] = {
    Text = "Targets in the <TutorialHighlight:Weakness> state deal 25% less damage, and 1 stack of <TutorialHighlight:Weakness> is automatically removed at turn end. If team is in the <TutorialHighlight:Weakness> state, remember to try removing the <TutorialHighlight:Weakness> state before attacking, or change the strategy to focus on full defense this turn."
  },
  ["Tutorial_17830_Title_8e25e0de#1"] = {Text = "Weakness"},
  ["Tutorial_17831_Desc_516d041b#1"] = {
    Text = "Defeating enemies in <TutorialHighlight:Verboten Covenant> grants <TutorialHighlight:Covenants> that enhance Awakener abilities. New <TutorialHighlight:Verboten Covenant> stages unlock upon completing each chapter. Covenants can also be redeemed in the shop."
  },
  ["Tutorial_17831_Title_fdf0408a#1"] = {
    Text = "Verboten Covenant"
  },
  ["Tutorial_17832_Desc_b42847b2#1"] = {
    Text = "An Ultra team's temporary copy of the <TutorialHighlight:first> Command Card played each turn enters <TutorialHighlight:Ultra Space> and triggers powerful leap effects. When Ultra Space reaches its limit, gain 1 extra <TutorialHighlight:Ultra Round>, during which <TutorialHighlight:all leap effects are triggered>. The key to mastering the Ultra Team: carefully plan the first card played each turn."
  },
  ["Tutorial_17832_Title_cda85704#1"] = {Text = "Ultra"},
  ["Tutorial_17833_Desc_c741aa00#1"] = {
    Text = "When HP is depleted, activate <TutorialHighlight:Emergency Gnosis> to fully restore your team. Emergency Gnosis automatically recovers <TutorialHighlight:1> per day, with a maximum of <TutorialHighlight:5>. Use Emergency Gnosis wisely in <TutorialHighlight:High Difficulty Battles> and avoid wasting them carelessly."
  },
  ["Tutorial_17833_Title_95c7643e#1"] = {
    Text = "Emergency Gnosis"
  },
  ["Tutorial_17834_Desc_a3c9c987#1"] = {
    Text = "Carefully search for the faintly glowing spots on the map; investigating them might lead to unexpected gains."
  },
  ["Tutorial_17834_Title_cddb152b#1"] = {
    Text = "Extraction Point"
  },
  ["Tutorial_17835_Desc_fbbcedff#1"] = {
    Text = "Represents the total damage from all enemies this turn. A simple and practical Keeper combat tip: <TutorialHighlight:Make your shield equal to the total enemy damage>."
  },
  ["Tutorial_17835_Title_2bc0f099#1"] = {
    Text = "Total Enemy DMG"
  },
  ["Tutorial_17837_Desc_76c0dbbb#1"] = {
    Text = "After each battle, 5% of Max HP Recovery is accumulated into the Crimson Furnace. If there are unused <TutorialHighlight:Embryo>, each Embryo also contributes 5% of Max HP Recovery to the Furnace. The Crimson Furnace can be used to restore the party's HP, and can be converted into healing once per turn. The Keeper must carefully plan when to use the Crimson Furnace to turn the tide of battle."
  },
  ["Tutorial_17837_Desc_a14f8bc8#1"] = {
    Text = "When the <TutorialHighlight:Embryo Fusion> reaches its limit, you will gain 1 <TutorialHighlight:\"Embryo\">. Unleashing Exalt consumes <TutorialHighlight:\"Embryo\"> to trigger a powerful <TutorialHighlight:Devour> Effect. Therefore, try to Unleash Exalt when you have <TutorialHighlight:\"Embryo\"> in hand; otherwise, you won't be able to bring out the full potential of the Caro team."
  },
  ["Tutorial_17837_Title_51a03e21#1"] = {Text = "Caro"},
  ["Tutorial_17838_Desc_4220a0bf#1"] = {
    Text = "At the Junction, you can choose to restore 50% of team's lost HP or Awaken 1 Awakener. Choose HP Recovery when team's HP is low; otherwise, choose to Rouse an Awakener."
  },
  ["Tutorial_17838_Title_5befd44f#1"] = {
    Text = "Contact Point"
  },
  ["Tutorial_17839_Desc_245ef617#1"] = {
    Text = "A facility for consuming Black Sigils to enhance team. It typically offers one slot for an Orison, one for a Silver Relic, and one for a Golden Relic. If no desired items are available, click <TutorialHighlight:Refresh>, and D-Marks will generate new options."
  },
  ["Tutorial_17839_Title_de4754a3#1"] = {Text = "D-Mark"},
  ["Tutorial_17840_Desc_696f0ee5#1"] = {
    Text = "Forcing through <TutorialHighlight:Illusion> will infect you with \"Symptom\"."
  },
  ["Tutorial_17840_Title_b7a9f699#1"] = {Text = "Illusion"},
  ["Tutorial_17841_Desc_9c06396e#1"] = {
    Text = "Using Command Cards allows Awakeners to gain <TutorialHighlight:Aliemus>. The higher the skill level of the Command Card, the more Aliemus is gained."
  },
  ["Tutorial_17841_Title_795ba40a#1"] = {Text = "Aliemus"},
  ["Tutorial_17842_Desc_35e9e711#1"] = {
    Text = "In the D-Mark node, you can consume <TutorialHighlight:Black Sigil> to purchase Orisons and Relics, or awaken Awakeners. Before the Final Battle, be sure to spend all Black Sigils to enhance team."
  },
  ["Tutorial_17842_Desc_50a2da26#1"] = {
    Text = "Defeating enemies or investigating events may grant <TutorialHighlight:Black Sigil>. The <TutorialHighlight:Sigil Yield> attribute of an Awakener increases the number of Black Sigils obtained."
  },
  ["Tutorial_17842_Title_0fea7e82#1"] = {
    Text = "Black Sigil"
  },
  ["Tutorial_17843_Desc_1b9a4fd7#1"] = {
    Text = "When attacked, deal damage to the attacker equal to the number of <TutorialHighlight:Counter> stacks. <TutorialHighlight:Counter> damage cannot critically hit."
  },
  ["Tutorial_17843_Title_2331e693#1"] = {Text = "Counter"},
  ["Tutorial_17844_Desc_ca024be1#1"] = {
    Text = "For each <TutorialHighlight:Strength> point, increase the damage dealt by 1 additional point with each active attack."
  },
  ["Tutorial_17844_Title_043b41ab#1"] = {Text = "Strength"},
  ["Tutorial_17845_Desc_67c62e75#1"] = {
    Text = "Assign Awakeners to complete research tasks to receive corresponding rewards. The higher the <TutorialHighlight:total level> of the assigned Awakeners, the better the rewards, with a maximum calculation based on a total level of 240."
  },
  ["Tutorial_17845_Title_6296ec05#1"] = {Text = "Assignment"},
  ["Tutorial_17847_Desc_bc7f07d9#1"] = {
    Text = "When taking Fatal DMG, there's a <TutorialHighlight:probability equal to Death Resistance> to become immune to the damage and retain 1 HP, <TutorialHighlight:with Death Resistance halved after successful activation>. The team's Death Resistance equals the sum of all Awakener Death Resistance; increasing the team's Death Resistance improves fault tolerance in battle."
  },
  ["Tutorial_17847_Title_7a5487e1#1"] = {
    Text = "Death Resistance"
  },
  ["Tutorial_17848_Desc_987e3513#1"] = {
    Text = "At the start of an Aequor team battle, generate 1 <TutorialHighlight:Tentacle>. The <TutorialHighlight:Tentacle> attacks front-row enemies at turn end. You can check the current Tentacle DMG and attack count via the formula below the Tentacle icon. Some Awakeners can increase the Tentacle Count and their DMG, dealing significant damage at turn end."
  },
  ["Tutorial_17848_Title_e5a813fe#1"] = {Text = "Aequor"},
  ["Tutorial_17850_Desc_3c5a2aa5#1"] = {
    Text = "Playing cards consumes Arithmetica. At turn end, all cards will be moved to the <TutorialHighlight:Discard Pile>. Properly planning the <TutorialHighlight:card play order> will be the key to victory in battle."
  },
  ["Tutorial_17850_Title_b2c6b4aa#1"] = {Text = "Hand"},
  ["Tutorial_17851_Desc_59e22ab9#1"] = {
    Text = "Represents the action the enemy will take in the next turn. Utilizing <TutorialHighlight:Intention> to make decisions during this turn is the core gameplay mechanic of battle."
  },
  ["Tutorial_17851_Title_60da68c4#1"] = {
    Text = "Enemy Intention"
  },
  ["Tutorial_17852_Desc_84b867e7#1"] = {
    Text = "<TutorialHighlight:Skill Upgrade> can enhance Awakener attributes and improve Command Card effects. Clicking \"Next Level\" in the Awakener Skill interface allows you to preview the upgraded effect."
  },
  ["Tutorial_17852_Desc_db33a792#1"] = {
    Text = "Awakeners from different Realms require different <TutorialHighlight:Skill Upgrade Materials>."
  },
  ["Tutorial_17852_Title_1974b2fc#1"] = {
    Text = "Skill Upgrade"
  },
  ["Tutorial_20768_Desc_1166e8b9#1"] = {
    Text = "When an Awakener consumes Arithmetica by playing Command Cards or Rouse Card, they gain <TutorialHighlight:Keyflare>. The <TutorialHighlight:Keyflare Regen> attribute increases the amount of <TutorialHighlight:Keyflare> gained."
  },
  ["Tutorial_20768_Title_5cc2912e#1"] = {Text = "Keyflare"},
  ["Tutorial_20769_Desc_90aa9511#1"] = {
    Text = "<TutorialHighlight:Rusted Door> blocks important investigation routes. Search the map for an item called <TutorialHighlight:Rusted Key>, which can be used to open the <TutorialHighlight:Rusted Door>."
  },
  ["Tutorial_20769_Title_3bf6966e#1"] = {
    Text = "Rusted Door"
  },
  ["Tutorial_20770_Desc_9af15572#1"] = {
    Text = "<TutorialHighlight:Rusted Key> can open the <TutorialHighlight:Rusted Door> blocking your path."
  },
  ["Tutorial_20770_Title_acb33453#1"] = {
    Text = "Rusted Keys"
  },
  ["Tutorial_20771_Desc_7f3f3a08#1"] = {
    Text = "Different Realm Fissure stages will impose requirements on the Awakener's Realm within the investigation team. Only teams that <TutorialHighlight:meet the requirements> can proceed with the investigation."
  },
  ["Tutorial_20771_Desc_835ce208#1"] = {
    Text = "<TutorialHighlight:Lightless Realm> contains a series of stages across four realms. Clearing them grants rewards such as Silver and Gnosis Elixir. Additionally, reaching the required total star rating unlocks extra rewards like Silver and Pure Core!"
  },
  ["Tutorial_20771_Title_e745b6a8#1"] = {
    Text = "Lightless Realm"
  },
  ["Tutorial_20772_Desc_120b55e2#1"] = {
    Text = "When Keyflare reaches <TutorialHighlight:1000>, <TutorialHighlight:Posse> is available. Posse can be unleashed twice per turn. During the second unleashing, 1 out of 3 random Posse can be selected, and the chosen Posse cannot be reused during this investigation. Selecting the appropriate Posse for team during lineup can make the investigation process smoother."
  },
  ["Tutorial_20772_Title_061be83c#1"] = {Text = "Posse"},
  ["Tutorial_20773_Desc_348caee2#1"] = {
    Text = [[
You can Ascend a <TutorialHighlight:Wheel of Destiny> by consuming another copy of the same one, or Ascend an <TutorialHighlight:SSR Wheel of Destiny> by using a <TutorialHighlight:Timeloop Copy>. When Ascended 1 to 3 times, the Wheel of Destiny's effects strengthen; when Ascended 4 to 15 times, its attributes improve. Click the "Next Stage" button on the Ascension interface to preview post-Ascension changes.
When obtaining a Wheel of Destiny you already own through Awakening or other means, the system automatically uses it to Ascend the existing Wheel of Destiny. No separate action is required from the Keeper.]]
  },
  ["Tutorial_20773_Title_f9749d66#1"] = {
    Text = "Wheel of Destiny Ascension"
  },
  ["Tutorial_22247_Desc_31711841#1"] = {
    Text = "<TutorialHighlight:Covenant Upgrade> Enhances Covenant attributes up to level 12. Disassembling Covenants yields corresponding Remnants, which can be exchanged for <TutorialHighlight:Thousand Faces Seal> in the Inventory. Upgrading Covenants consumes <TutorialHighlight:Thousand Faces Seal>, and disassembling upgraded Covenants returns the consumed <TutorialHighlight:Thousand Faces Seal>."
  },
  ["Tutorial_22247_Title_1a246b75#1"] = {
    Text = "Covenant Upgrade"
  },
  ["Tutorial_22248_Desc_0ef45561#1"] = {
    Text = "Transcription allows the <TutorialHighlight:Covenant> to obtain random attributes of various types and strengths. These attributes are not tied to specific equipment parts and may include Crit. Rate, Crit. DMG, Aliemus Regen Lv., Keyflare Regen Lv., Realm Mastery, Sigil Yield, DMG Amplification, and Death Resistance. During transcription, if you wish to retain a specific attribute, you can choose to <TutorialHighlight:Lock> it, ensuring that the locked attribute will remain unchanged during transcription."
  },
  ["Tutorial_22248_Title_1ef9452c#1"] = {
    Text = "Covenant Transcription"
  },
  ["Tutorial_23466_Desc_35d07a7c#1"] = {
    Text = "As your Keeper Level increases, the <TutorialHighlight:strength of Relics and Orisons> improves, and the <TutorialHighlight:impact of each CON point on team HP> for the Awakener increases. Investigations and Interludes yield significant Keeper EXP. Each point of Stamina Consumed grants 1 point of Keeper EXP."
  },
  ["Tutorial_23466_Title_45300abe#1"] = {
    Text = "Keeper Level"
  },
  ["Tutorial_47538_Desc_01d71ca2#1"] = {
    Text = "The D-Effect Zone has unique restriction rules: the same Awakener and Posse, as well as identically named Wheels of Destiny, cannot be deployed repeatedly. The Keeper can flexibly choose the team for this challenge based on the initial Relics, Monsters, and recommended Levels, using a strategy similar to the horse race of Tian Ji to maximize the Training Points obtained. Awakeners deployed through the <TutorialHighlight:Support> system are not affected by this restriction."
  },
  ["Tutorial_47538_Desc_8c5bd8fb#1"] = {
    Text = "The D-Effect Zone is a high-difficulty gameplay system. Keepers need to flexibly coordinate multiple challenge teams to obtain as many Training Points as possible and thus earn more rewards. In High Alert difficulty, enemy units not only become stronger but also suffer from various debuff effects."
  },
  ["Tutorial_47538_Title_a26bb30b#1"] = {
    Text = "D-Effect Zone"
  },
  ["Tutorial_54390_Desc_1d41b196#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, the <TutorialHighlight:states> possessed by both enemy and allied Awakeners in the battle interface will be displayed below their HP and Aliemus. Click to view the specific effects."
  },
  ["Tutorial_54390_Desc_31ff351b#1"] = {
    Text = "The following belongs to <TutorialHighlight:Positive State> (click to see details): <TauntKeywords:Taunt>, <PVPPowerIconKeywords:STR>, <EnergyStorageKeywords:Charge>, <PVPProtectiveKeywords:Barrier>, <PVPRetaliateIconKeywords:Counter>, <ReinforceKeywords:Fortress>, <StrengthenKeywords:Enhance>."
  },
  ["Tutorial_54390_Desc_ba7ba5d6#1"] = {
    Text = "Belongs to <TutorialHighlight:Negative States> as follows (click for details): <PVPEntanglementKeywords:Entwined>, <PVPVulnerabilityIconKeywords:Vulnerable>, <PVPSlowKeywords:Stagnation>, <ComaKeywords:Petrify>, <DisarmKeywords:Paralysis>, <PVPMethysisKeywords:Poison>, <PVPEmptinessKeywords:Void>, <PVPBleedingKeywords:Bleed>, <PVPSeriousInjuryKeywords:Blighten>, <ComaKeywords:Fainted>."
  },
  ["Tutorial_54390_Title_62e951a6#1"] = {Text = "State"},
  ["Tutorial_54391_Desc_7a143083#1"] = {
    Text = "In the <TutorialHighlight:Traphase> mode, some Awakener cards will have different <TutorialHighlight:affix> effects, which can be viewed in the <TutorialHighlight:Collection> system or by long-pressing the card during battle. The affixes include (click to view details): <PVPPenetrateKeywords:Pierce>, <PrepareKeywords:Prepare>, <PVPResurrectionKeywords:Revival>, <PVPHoldingKeywords:In Hand>, <PhantomKeywords:Phantasm>, <PVPRaidKeywords:Ambush>."
  },
  ["Tutorial_54391_Title_59c504e4#1"] = {Text = "Affix"},
  ["Tutorial_54392_Desc_2b718988#1"] = {
    Text = "During each season, there will be <TutorialHighlight:Seasonal Missions>. Complete Seasonal Missions to claim rich rewards. Seasonal Missions will reset when the season refreshes."
  },
  ["Tutorial_54392_Desc_4ea77ef2#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, match points will reset at the end of each season and at the start of a new one. Information such as season names and durations can be viewed on the right side of the interface. When points are reset, players who had over 1,000 points in the previous season will have the excess portion halved."
  },
  ["Tutorial_54392_Title_ff2ad0e9#1"] = {Text = "Season"},
  ["Tutorial_54393_Desc_0dc64079#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, when an Awakener dies, the cards in hand that belong to that Awakener turn into <TutorialHighlight:Illusion>. Equipping the <TutorialHighlight:Wheel of Destiny> to a deceased Awakener grants 1 Illusion and refunds the consumed Arithmetica. Illusions can be combined with specific effects of the Wheel of Destiny to form <TutorialHighlight:Tiny Wish>."
  },
  ["Tutorial_54393_Title_b7a9f699#1"] = {Text = "Illusion"},
  ["Tutorial_54394_Desc_d1f2b346#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, both players start with 3 <TutorialHighlight:Arithmetica> and a cap in the first turn. The second player receives a <TutorialHighlight:Strike Last, Strike Best> card. At the start of each subsequent turn, the Arithmetica Limit and recovery amount increase by 1 until reaching 10. In addition to automatic growth, other methods can also increase or decrease the Arithmetica Limit. Once the cap reaches 10, each additional point of cap overflow converts into drawing 1 card."
  },
  ["Tutorial_54394_Title_e23d776c#1"] = {
    Text = "Arithmetica"
  },
  ["Tutorial_54395_Desc_897b09d7#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, each Awakener also has <TutorialHighlight:Aliemus> and <TutorialHighlight:Exalt>. Aliemus can be gained by using <TutorialHighlight:Strike> cards or specific <TutorialHighlight:Skill> cards, and by losing HP from damage (gain 1 Aliemus for every 2% HP or equivalent Shield lost). When Aliemus reaches 100, click the corresponding Awakener to unleash Exalt."
  },
  ["Tutorial_54395_Title_795ba40a#1"] = {Text = "Aliemus"},
  ["Tutorial_54396_Desc_8a1682b0#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, completing the specified objectives in the \"Match Records\" during matchmaking will allow you to receive corresponding rewards. This reward is a one-time reward and will not reset with the season. You can check it through the \"Match Records\" in the lower left corner of the interface."
  },
  ["Tutorial_54396_Title_62647db1#1"] = {
    Text = "Traphase Record"
  },
  ["Tutorial_54397_Desc_60d10ef5#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, the \"Collection\" tab on the left side of the interface allows you to browse all information related to Awakeners, Wheels of Destiny, and Posses."
  },
  ["Tutorial_54397_Title_d07cee78#1"] = {
    Text = "Collections"
  },
  ["Tutorial_54398_Desc_8a42ac8a#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, each Awakener has 2 <TutorialHighlight:Strike> cards and 3 <TutorialHighlight:Skill> cards. Usually, different Skill Cards have different Arithmetica Cost values."
  },
  ["Tutorial_54398_Title_53da139b#1"] = {Text = "Skill"},
  ["Tutorial_54399_Desc_dfc293a4#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, you automatically draw 5 cards each turn, and the default <TutorialHighlight:Hand Limit> is also 10. You can view your current hand count and maximum hand size at the bottom right of the battle interface, and the opponent's information is displayed at the top right. Other methods can change the number of cards drawn per turn and the maximum hand size."
  },
  ["Tutorial_54399_Title_b2c6b4aa#1"] = {Text = "Hand"},
  ["Tutorial_54400_Desc_0aa8d8d6#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, different Awakeners have different <TutorialHighlight:roles>, totaling five. Specifically, they are <TutorialHighlight:Guardian>, <TutorialHighlight:Warborn>, <TutorialHighlight:Luminis>, <TutorialHighlight:Malphas>, and <TutorialHighlight:Blessing>. When forming a <TutorialHighlight:Lineup>, select 4 Awakeners with distinct roles to compose team."
  },
  ["Tutorial_54400_Title_84476c81#1"] = {
    Text = "Traphase Roles"
  },
  ["Tutorial_54401_Desc_886bbea5#1"] = {
    Text = "In <TutorialHighlight:Traphase-All Pick>, clicking on \"Start Matching\" in the lower right corner of the interface will take you to the Lineup screen. You can also build team in advance in the <TutorialHighlight:All Pick> on the left side of the interface."
  },
  ["Tutorial_54401_Desc_9d39fca9#1"] = {
    Text = "Pre-built lineups support saving multiple configurations. The upper left corner allows editing of team names. Each team consists of 4 Awakeners, 4 Wheels of Destiny, and 2 Posses."
  },
  ["Tutorial_54401_Title_b4e61426#1"] = {
    Text = "Preset Lineup"
  },
  ["Tutorial_54705_Desc_e90ae62f#1"] = {
    Text = "In <TutorialHighlight:Traphase> mode, click your <TutorialHighlight:avatar>, select the desired <TutorialHighlight:Traphase Emote> to send, and express your feelings to your rival!"
  },
  ["Tutorial_54705_Title_fecd6640#1"] = {Text = "Emote"},
  ["Tutorial_54706_Desc_713cad62#1"] = {
    Text = "You can gain <TutorialHighlight:All Pick EXP> and <TutorialHighlight:Draft Pick EXP> through battles. Unlock higher <TutorialHighlight:All Pick Level> and <TutorialHighlight:Draft Pick Level> for <TutorialHighlight:One-Time Rewards>!"
  },
  ["Tutorial_54706_Desc_9c6b0fcc#1"] = {
    Text = "<TutorialHighlight:Traphase> is a two-player competitive game where each player uses their pre-constructed team for <TutorialHighlight:Match Battle>. The matchmaking system pairs you with opponents of similar skill levels."
  },
  ["Tutorial_54706_Desc_b206a306#1"] = {
    Text = "Every season, based on points ranking, you will receive a <TutorialHighlight:Title>. Rankings are settled at season end with rewards sent via mail."
  },
  ["Tutorial_54706_Title_33a88bbb#1"] = {
    Text = "Traphase Introduction"
  },
  ["Tutorial_74798_Desc_4321afe2#1"] = {
    Text = "Different stages have different <TutorialHighlight:Chapter Environments>, which significantly change the overall rules and relic effects. Specific details can be viewed on each stage screen by clicking the relevant tab."
  },
  ["Tutorial_74798_Title_e8eec8c1#1"] = {
    Text = "Investigation Chapters"
  },
  ["Tutorial_81370_Desc_53b9d18c#1"] = {
    Text = "<TutorialHighlight:Awakener Reset> can refund various cultivation resources consumed by Awakeners."
  },
  ["Tutorial_81370_Desc_9968603e#1"] = {
    Text = "<TutorialHighlight:Genesis Return> will include the \"Development Reset\" effect and additionally reset the Awakener itself to an unlocked state."
  },
  ["Tutorial_81370_Desc_9e96a7f1#1"] = {
    Text = "<TutorialHighlight:Enlightenment Reset> will reset the Awakener's Enlightenment state and the Level Cap gained through Enlightenment. All consumed Materials will be fully returned."
  },
  ["Tutorial_81370_Desc_a65b116c#1"] = {
    Text = "<TutorialHighlight:Development Reset> will reset the Awakener's Level, Edify, Skills, and Gnostic Advance state. All consumed Materials and Gold Vouchers will be fully returned."
  },
  ["Tutorial_81370_Title_f858f96c#1"] = {
    Text = "Awakener Reset"
  },
  ["Tutorial_81371_Desc_a4b477f6#1"] = {
    Text = "<TutorialHighlight:Awakener Upgrade> is one of the fastest ways to enhance Awakener attributes. Consumes <TutorialHighlight:Gnosis Elixir> to increase Awakener level."
  },
  ["Tutorial_81371_Desc_f9345eca#1"] = {
    Text = "Awakeners need to undergo <TutorialHighlight:Edify> to raise their Level Cap after reaching it, and Awakeners from different Realms require different <TutorialHighlight:Edify Materials>."
  },
  ["Tutorial_81371_Title_76e3e410#1"] = {
    Text = "Awakener Upgrade"
  },
  ["Tutorial_81372_Desc_1b63f411#1"] = {
    Text = "<TutorialHighlight:Enlighten Activation> can greatly enhance the Command Card effects of Awakeners. Enlighten Level 7 unlocks <TutorialHighlight:Over-Exaltation>, granting additional effects when Awakeners enter Exalt. Enlighten Levels 11 and 15 increase the Level Cap of Awakeners by 5 levels."
  },
  ["Tutorial_81372_Title_025204f8#1"] = {
    Text = "Enlighten Activation"
  }
})
return Text_Tutorial
