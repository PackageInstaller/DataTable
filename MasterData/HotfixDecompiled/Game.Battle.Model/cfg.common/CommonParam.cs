namespace cfg.common
{
	[Serializable]
	[Name("", 0)]
	public sealed class CommonParam : BeanBase
	{
		[fsSerializeAs("resource_born_effect")]
		[LubanName("resource_born_effect")]
		private string __resource_born_effect;

		[fsSerializeAs("resource_born_anim")]
		[LubanName("resource_born_anim")]
		private string __resource_born_anim;

		[fsSerializeAs("show_resource_name")]
		[LubanName("show_resource_name")]
		private FP __show_resource_name;

		[fsSerializeAs("watered_field_fade_duration")]
		[LubanName("watered_field_fade_duration")]
		private FP __watered_field_fade_duration;

		[fsSerializeAs("watered_duration")]
		[LubanName("watered_duration")]
		private FP __watered_duration;

		[fsSerializeAs("sow_anim_id")]
		[LubanName("sow_anim_id")]
		private int __sow_anim_id;

		[fsSerializeAs("harvest_anim_id")]
		[LubanName("harvest_anim_id")]
		private int __harvest_anim_id;

		[fsSerializeAs("harvest_single_hand_anim_id")]
		[LubanName("harvest_single_hand_anim_id")]
		private int __harvest_single_hand_anim_id;

		[fsSerializeAs("bare_hand_dummy_item_id")]
		[LubanName("bare_hand_dummy_item_id")]
		private int __bare_hand_dummy_item_id;

		[fsSerializeAs("plant_level_standard")]
		[LubanName("plant_level_standard")]
		private int __plant_level_standard;

		[fsSerializeAs("npc_care_count")]
		[LubanName("npc_care_count")]
		private int __npc_care_count;

		[fsSerializeAs("fabricate_create_anim_id")]
		[LubanName("fabricate_create_anim_id")]
		private int __fabricate_create_anim_id;

		[fsSerializeAs("fabricate_upgrade_anim_id")]
		[LubanName("fabricate_upgrade_anim_id")]
		private int __fabricate_upgrade_anim_id;

		[fsSerializeAs("fabricate_anim_id")]
		[LubanName("fabricate_anim_id")]
		private int __fabricate_anim_id;

		[fsSerializeAs("merchant_buy_num")]
		[LubanName("merchant_buy_num")]
		private int[] __merchant_buy_num;

		[fsSerializeAs("home_command_send_duration")]
		[LubanName("home_command_send_duration")]
		private FP __home_command_send_duration;

		[fsSerializeAs("level_names")]
		[LubanName("level_names")]
		private string[] __level_names;

		[fsSerializeAs("enduranceCost")]
		[LubanName("enduranceCost")]
		private FP __enduranceCost;

		[fsSerializeAs("normal_walk_speed")]
		[LubanName("normal_walk_speed")]
		private FP __normal_walk_speed;

		[fsSerializeAs("normal_run_speed")]
		[LubanName("normal_run_speed")]
		private FP __normal_run_speed;

		[fsSerializeAs("normal_sprint_speed")]
		[LubanName("normal_sprint_speed")]
		private FP __normal_sprint_speed;

		[fsSerializeAs("jump_height")]
		[LubanName("jump_height")]
		private FP __jump_height;

		[fsSerializeAs("jump_gravity")]
		[LubanName("jump_gravity")]
		private FP __jump_gravity;

		[fsSerializeAs("jump_timeout")]
		[LubanName("jump_timeout")]
		private FP __jump_timeout;

		[fsSerializeAs("air_speed_rate")]
		[LubanName("air_speed_rate")]
		private FP __air_speed_rate;

		[fsSerializeAs("enable_jump_curve")]
		[LubanName("enable_jump_curve")]
		private bool __enable_jump_curve;

		[fsSerializeAs("jump_cd")]
		[LubanName("jump_cd")]
		private FP __jump_cd;

		[fsSerializeAs("mouse_rotate_speed")]
		[LubanName("mouse_rotate_speed")]
		private FP __mouse_rotate_speed;

		[fsSerializeAs("stick_rotate_speed")]
		[LubanName("stick_rotate_speed")]
		private FP __stick_rotate_speed;

		[fsSerializeAs("island_ai")]
		[LubanName("island_ai")]
		private string __island_ai;

		[fsSerializeAs("pre_input_time")]
		[LubanName("pre_input_time")]
		private FP __pre_input_time;

		[fsSerializeAs("friction")]
		[LubanName("friction")]
		private FP __friction;

		[fsSerializeAs("sprintT1")]
		[LubanName("sprintT1")]
		private FP __sprintT1;

		[fsSerializeAs("sprintT2")]
		[LubanName("sprintT2")]
		private FP __sprintT2;

		[fsSerializeAs("travel_weight")]
		[LubanName("travel_weight")]
		private FP __travel_weight;

		[fsSerializeAs("travel_npc_count")]
		[LubanName("travel_npc_count")]
		private int __travel_npc_count;

		[fsSerializeAs("trade_hotsell_rate")]
		[LubanName("trade_hotsell_rate")]
		private FP __trade_hotsell_rate;

		[fsSerializeAs("travel_currency")]
		[LubanName("travel_currency")]
		private int __travel_currency;

		[fsSerializeAs("interact_expand_value")]
		[LubanName("interact_expand_value")]
		private FP __interact_expand_value;

		[fsSerializeAs("puppet_speed")]
		[LubanName("puppet_speed")]
		private FP __puppet_speed;

		public const int __ID__ = 147880383;

		public string ResourceBornEffect
		{
			get
			{
				return __resource_born_effect;
			}
			set
			{
				__resource_born_effect = value;
			}
		}

		public string ResourceBornAnim
		{
			get
			{
				return __resource_born_anim;
			}
			set
			{
				__resource_born_anim = value;
			}
		}

		public FP ShowResourceName
		{
			get
			{
				return __show_resource_name;
			}
			set
			{
				__show_resource_name = value;
			}
		}

		public FP WateredFieldFadeDuration
		{
			get
			{
				return __watered_field_fade_duration;
			}
			set
			{
				__watered_field_fade_duration = value;
			}
		}

		public FP WateredDuration
		{
			get
			{
				return __watered_duration;
			}
			set
			{
				__watered_duration = value;
			}
		}

		public int SowAnimId
		{
			get
			{
				return __sow_anim_id;
			}
			set
			{
				__sow_anim_id = value;
			}
		}

		public int HarvestAnimId
		{
			get
			{
				return __harvest_anim_id;
			}
			set
			{
				__harvest_anim_id = value;
			}
		}

		public int HarvestSingleHandAnimId
		{
			get
			{
				return __harvest_single_hand_anim_id;
			}
			set
			{
				__harvest_single_hand_anim_id = value;
			}
		}

		public int BareHandDummyItemId
		{
			get
			{
				return __bare_hand_dummy_item_id;
			}
			set
			{
				__bare_hand_dummy_item_id = value;
			}
		}

		public int PlantLevelStandard
		{
			get
			{
				return __plant_level_standard;
			}
			set
			{
				__plant_level_standard = value;
			}
		}

		public int NpcCareCount
		{
			get
			{
				return __npc_care_count;
			}
			set
			{
				__npc_care_count = value;
			}
		}

		public int FabricateCreateAnimId
		{
			get
			{
				return __fabricate_create_anim_id;
			}
			set
			{
				__fabricate_create_anim_id = value;
			}
		}

		public int FabricateUpgradeAnimId
		{
			get
			{
				return __fabricate_upgrade_anim_id;
			}
			set
			{
				__fabricate_upgrade_anim_id = value;
			}
		}

		public int FabricateAnimId
		{
			get
			{
				return __fabricate_anim_id;
			}
			set
			{
				__fabricate_anim_id = value;
			}
		}

		public int[] MerchantBuyNum
		{
			get
			{
				return __merchant_buy_num;
			}
			set
			{
				__merchant_buy_num = value;
			}
		}

		public FP HomeCommandSendDuration
		{
			get
			{
				return __home_command_send_duration;
			}
			set
			{
				__home_command_send_duration = value;
			}
		}

		public string[] LevelNames
		{
			get
			{
				return __level_names;
			}
			set
			{
				__level_names = value;
			}
		}

		public FP EnduranceCost
		{
			get
			{
				return __enduranceCost;
			}
			set
			{
				__enduranceCost = value;
			}
		}

		public FP NormalWalkSpeed
		{
			get
			{
				return __normal_walk_speed;
			}
			set
			{
				__normal_walk_speed = value;
			}
		}

		public FP NormalRunSpeed
		{
			get
			{
				return __normal_run_speed;
			}
			set
			{
				__normal_run_speed = value;
			}
		}

		public FP NormalSprintSpeed
		{
			get
			{
				return __normal_sprint_speed;
			}
			set
			{
				__normal_sprint_speed = value;
			}
		}

		public FP JumpHeight
		{
			get
			{
				return __jump_height;
			}
			set
			{
				__jump_height = value;
			}
		}

		public FP JumpGravity
		{
			get
			{
				return __jump_gravity;
			}
			set
			{
				__jump_gravity = value;
			}
		}

		public FP JumpTimeout
		{
			get
			{
				return __jump_timeout;
			}
			set
			{
				__jump_timeout = value;
			}
		}

		public FP AirSpeedRate
		{
			get
			{
				return __air_speed_rate;
			}
			set
			{
				__air_speed_rate = value;
			}
		}

		public bool EnableJumpCurve
		{
			get
			{
				return __enable_jump_curve;
			}
			set
			{
				__enable_jump_curve = value;
			}
		}

		public FP JumpCd
		{
			get
			{
				return __jump_cd;
			}
			set
			{
				__jump_cd = value;
			}
		}

		public FP MouseRotateSpeed
		{
			get
			{
				return __mouse_rotate_speed;
			}
			set
			{
				__mouse_rotate_speed = value;
			}
		}

		public FP StickRotateSpeed
		{
			get
			{
				return __stick_rotate_speed;
			}
			set
			{
				__stick_rotate_speed = value;
			}
		}

		public string IslandAi
		{
			get
			{
				return __island_ai;
			}
			set
			{
				__island_ai = value;
			}
		}

		public FP PreInputTime
		{
			get
			{
				return __pre_input_time;
			}
			set
			{
				__pre_input_time = value;
			}
		}

		public FP Friction
		{
			get
			{
				return __friction;
			}
			set
			{
				__friction = value;
			}
		}

		public FP SprintT1
		{
			get
			{
				return __sprintT1;
			}
			set
			{
				__sprintT1 = value;
			}
		}

		public FP SprintT2
		{
			get
			{
				return __sprintT2;
			}
			set
			{
				__sprintT2 = value;
			}
		}

		public FP TravelWeight
		{
			get
			{
				return __travel_weight;
			}
			set
			{
				__travel_weight = value;
			}
		}

		public int TravelNpcCount
		{
			get
			{
				return __travel_npc_count;
			}
			set
			{
				__travel_npc_count = value;
			}
		}

		public FP TradeHotsellRate
		{
			get
			{
				return __trade_hotsell_rate;
			}
			set
			{
				__trade_hotsell_rate = value;
			}
		}

		public int TravelCurrency
		{
			get
			{
				return __travel_currency;
			}
			set
			{
				__travel_currency = value;
			}
		}

		public Currency TravelCurrency_Ref { get; private set; }

		public FP InteractExpandValue
		{
			get
			{
				return __interact_expand_value;
			}
			set
			{
				__interact_expand_value = value;
			}
		}

		public FP PuppetSpeed
		{
			get
			{
				return __puppet_speed;
			}
			set
			{
				__puppet_speed = value;
			}
		}

		public CommonParam(ByteBuf _buf)
		{
			int num = 5;
			int num6 = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((CommonParam)(this)).HomeCommandSendDuration = (((ByteBuf)(_buf)).ReadFP64());
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CommonParam)(this)).LevelNames = (new string[num6]);
					num5 = 0;
					goto IL_00f2;
				case 4:
				{
					int num4 = ((ByteBuf)(_buf)).ReadInt();
					((CommonParam)(this)).MerchantBuyNum[num2] = num4;
					num2 += 1;
					goto IL_0116;
				}
				case 1:
				{
					string text = ((ByteBuf)(_buf)).ReadString();
					((CommonParam)(this)).LevelNames[num5] = text;
					num5 += 1;
					goto IL_00f2;
				}
				default:
					base..ctor();
					((CommonParam)(this)).ResourceBornEffect = (string)(((ByteBuf)(_buf)).ReadString());
					((CommonParam)(this)).ResourceBornAnim = (string)(((ByteBuf)(_buf)).ReadString());
					((CommonParam)(this)).ShowResourceName = (((ByteBuf)(_buf)).ReadFP64());
					((CommonParam)(this)).WateredFieldFadeDuration = (((ByteBuf)(_buf)).ReadFP64());
					((CommonParam)(this)).WateredDuration = (((ByteBuf)(_buf)).ReadFP64());
					((CommonParam)(this)).SowAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).HarvestAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).HarvestSingleHandAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).BareHandDummyItemId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).PlantLevelStandard = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).NpcCareCount = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).FabricateCreateAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).FabricateUpgradeAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).FabricateAnimId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CommonParam)(this)).MerchantBuyNum = (new int[num3]);
					num2 = 0;
					goto IL_0116;
				case 3:
					num = ((num5 < num6) ? 1 : 0);
					break;
				case 2:
					num = ((num2 < num3) ? 4 : 6);
					break;
				case 0:
					{
						((CommonParam)(this)).EnduranceCost = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).NormalWalkSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).NormalRunSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).NormalSprintSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).JumpHeight = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).JumpGravity = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).JumpTimeout = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).AirSpeedRate = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).EnableJumpCurve = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((CommonParam)(this)).JumpCd = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).MouseRotateSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).StickRotateSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).IslandAi = (string)(((ByteBuf)(_buf)).ReadString());
						((CommonParam)(this)).PreInputTime = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).Friction = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).SprintT1 = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).SprintT2 = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).TravelWeight = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).TravelNpcCount = (((ByteBuf)(_buf)).ReadInt());
						((CommonParam)(this)).TradeHotsellRate = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).TravelCurrency = (((ByteBuf)(_buf)).ReadInt());
						((CommonParam)(this)).InteractExpandValue = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).PuppetSpeed = (((ByteBuf)(_buf)).ReadFP64());
						return;
					}
					IL_0116:
					num = 2;
					break;
					IL_00f2:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 5;
			int num5 = default;
			int num6 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num5 >= num6) ? 6 : 2);
					break;
				case 4:
					((CommonParam)(this)).HomeCommandSendDuration = (((ByteBuf)(_buf)).ReadFP64());
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CommonParam)(this)).LevelNames = (new string[num6]);
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d8;
				case 2:
				{
					string text = ((ByteBuf)(_buf)).ReadString();
					((CommonParam)(this)).LevelNames[num5] = text;
					num5 = ExprUtility.Add((num5), (1));
					goto IL_00d8;
				}
				case 0:
					num = ((num3 < num4) ? 1 : 4);
					break;
				default:
					((CommonParam)(this)).ResourceBornEffect = (string)(((ByteBuf)(_buf)).ReadString());
					((CommonParam)(this)).ResourceBornAnim = (string)(((ByteBuf)(_buf)).ReadString());
					((CommonParam)(this)).ShowResourceName = (((ByteBuf)(_buf)).ReadFP64());
					((CommonParam)(this)).WateredFieldFadeDuration = (((ByteBuf)(_buf)).ReadFP64());
					((CommonParam)(this)).WateredDuration = (((ByteBuf)(_buf)).ReadFP64());
					((CommonParam)(this)).SowAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).HarvestAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).HarvestSingleHandAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).BareHandDummyItemId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).PlantLevelStandard = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).NpcCareCount = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).FabricateCreateAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).FabricateUpgradeAnimId = (((ByteBuf)(_buf)).ReadInt());
					((CommonParam)(this)).FabricateAnimId = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CommonParam)(this)).MerchantBuyNum = (new int[num4]);
					num3 = 0;
					goto IL_0108;
				case 1:
				{
					int num2 = ((ByteBuf)(_buf)).ReadInt();
					((CommonParam)(this)).MerchantBuyNum[num3] = num2;
					num3 += 1;
					goto IL_0108;
				}
				case 6:
					{
						((CommonParam)(this)).EnduranceCost = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).NormalWalkSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).NormalRunSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).NormalSprintSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).JumpHeight = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).JumpGravity = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).JumpTimeout = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).AirSpeedRate = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).EnableJumpCurve = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((CommonParam)(this)).JumpCd = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).MouseRotateSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).StickRotateSpeed = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).IslandAi = (string)(((ByteBuf)(_buf)).ReadString());
						((CommonParam)(this)).PreInputTime = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).Friction = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).SprintT1 = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).SprintT2 = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).TravelWeight = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).TravelNpcCount = (((ByteBuf)(_buf)).ReadInt());
						((CommonParam)(this)).TradeHotsellRate = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).TravelCurrency = (((ByteBuf)(_buf)).ReadInt());
						((CommonParam)(this)).InteractExpandValue = (((ByteBuf)(_buf)).ReadFP64());
						((CommonParam)(this)).PuppetSpeed = (((ByteBuf)(_buf)).ReadFP64());
						return;
					}
					IL_0108:
					num = 0;
					break;
					IL_00d8:
					num = 3;
					break;
				}
			}
		}

		public static CommonParam DeserializeCommonParam(ByteBuf _buf)
		{
			return new CommonParam(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((319058392), (466880615));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CommonParam)(this)).TravelCurrency_Ref = (Currency)(((TbCurrency)(_tables["currency.TbCurrency"] as TbCurrency)).GetOrDefault((((CommonParam)(this)).TravelCurrency)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((2086151994), (2086152043))];
			array[0] = "{ ResourceBornEffect:";
			array[1] = ((CommonParam)(this)).ResourceBornEffect;
			array[2] = ",ResourceBornAnim:";
			array[3] = ((CommonParam)(this)).ResourceBornAnim;
			array[4] = ",ShowResourceName:";
			array[5] = ((CommonParam)(this)).ShowResourceName.ToString();
			array[6] = ",WateredFieldFadeDuration:";
			array[7] = ((CommonParam)(this)).WateredFieldFadeDuration.ToString();
			array[8] = ",WateredDuration:";
			array[9] = ((CommonParam)(this)).WateredDuration.ToString();
			array[10] = ",SowAnimId:";
			array[11] = ((CommonParam)(this)).SowAnimId.ToString();
			array[12] = ",HarvestAnimId:";
			array[13] = ((CommonParam)(this)).HarvestAnimId.ToString();
			array[14] = ",HarvestSingleHandAnimId:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CommonParam)(this)).HarvestSingleHandAnimId.ToString();
			array[16] = ",BareHandDummyItemId:";
			array[17] = ((CommonParam)(this)).BareHandDummyItemId.ToString();
			array[18] = ",PlantLevelStandard:";
			array[19] = ((CommonParam)(this)).PlantLevelStandard.ToString();
			array[20] = ",NpcCareCount:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((CommonParam)(this)).NpcCareCount.ToString();
			array[22] = ",FabricateCreateAnimId:";
			array[23] = ((CommonParam)(this)).FabricateCreateAnimId.ToString();
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",FabricateUpgradeAnimId:";
			array[25] = ((CommonParam)(this)).FabricateUpgradeAnimId.ToString();
			array[26] = ",FabricateAnimId:";
			array[0x663CB294 ^ 1715253903] = ((CommonParam)(this)).FabricateAnimId.ToString();
			array[28] = ",MerchantBuyNum:";
			array[29] = StringUtil.CollectionToString((IEnumerable<int>)(((CommonParam)(this)).MerchantBuyNum));
			array[0x23965891 ^ 597055631] = ",HomeCommandSendDuration:";
			array[ExprUtility.Add((-883016648), (883016679))] = ((CommonParam)(this)).HomeCommandSendDuration.ToString();
			array[32] = ",LevelNames:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = StringUtil.CollectionToString((IEnumerable<string>)(((CommonParam)(this)).LevelNames));
			array[34] = ",EnduranceCost:";
			array[ExprUtility.Multiply((-1468429859), (1466438143))] = ((CommonParam)(this)).EnduranceCost.ToString();
			array[36] = ",NormalWalkSpeed:";
			array[37] = ((CommonParam)(this)).NormalWalkSpeed.ToString();
			array[38] = ",NormalRunSpeed:";
			array[39] = ((CommonParam)(this)).NormalRunSpeed.ToString();
			array[40] = ",NormalSprintSpeed:";
			array[ExprUtility.Add((589979090), (-589979049))] = ((CommonParam)(this)).NormalSprintSpeed.ToString();
			array[ExprUtility.Add((-890109571), (890109613))] = ",JumpHeight:";
			array[43] = ((CommonParam)(this)).JumpHeight.ToString();
			array[44] = ",JumpGravity:";
			array[ExprUtility.Multiply((-2142949513), (1299177083))] = ((CommonParam)(this)).JumpGravity.ToString();
			array[ExprUtility.Xor((-1358065151), (-1358065105))] = ",JumpTimeout:";
			array[47] = ((CommonParam)(this)).JumpTimeout.ToString();
			array[ExprUtility.Xor((2107430259), (2107430211))] = ",AirSpeedRate:";
			array[49] = ((CommonParam)(this)).AirSpeedRate.ToString();
			array[ExprUtility.Multiply((204414885), (71198922))] = ",EnableJumpCurve:";
			array[51] = ((CommonParam)(this)).EnableJumpCurve.ToString();
			array[52] = ",JumpCd:";
			array[ExprUtility.Xor((-913963586), (-913963637))] = ((CommonParam)(this)).JumpCd.ToString();
			array[ExprUtility.Xor((-246486711), (-246486657))] = ",MouseRotateSpeed:";
			array[55] = ((CommonParam)(this)).MouseRotateSpeed.ToString();
			array[56] = ",StickRotateSpeed:";
			array[57] = ((CommonParam)(this)).StickRotateSpeed.ToString();
			array[58] = ",IslandAi:";
			array[0x7D30D9B4 ^ 2100353423] = ((CommonParam)(this)).IslandAi;
			array[60] = ",PreInputTime:";
			array[61] = ((CommonParam)(this)).PreInputTime.ToString();
			array[ExprUtility.Add((982239153), (-982239091))] = ",Friction:";
			array[ExprUtility.Add((575908696), (-575908633))] = ((CommonParam)(this)).Friction.ToString();
			array[64] = ",SprintT1:";
			array[65] = ((CommonParam)(this)).SprintT1.ToString();
			array[66] = ",SprintT2:";
			array[ExprUtility.Multiply((-2022886147), (-1018384833))] = ((CommonParam)(this)).SprintT2.ToString();
			array[ExprUtility.Xor((-1372218489), (-1372218429))] = ",TravelWeight:";
			array[ExprUtility.Add((1442610990), (-1442610921))] = ((CommonParam)(this)).TravelWeight.ToString();
			array[ExprUtility.Add((2093228793), (-2093228723))] = ",TravelNpcCount:";
			array[71] = ((CommonParam)(this)).TravelNpcCount.ToString();
			array[72] = ",TradeHotsellRate:";
			array[73] = ((CommonParam)(this)).TradeHotsellRate.ToString();
			array[0x21E7AF9D ^ 568831959] = ",TravelCurrency:";
			array[75] = ((CommonParam)(this)).TravelCurrency.ToString();
			array[76] = ",InteractExpandValue:";
			array[77] = ((CommonParam)(this)).InteractExpandValue.ToString();
			array[78] = ",PuppetSpeed:";
			array[79] = ((CommonParam)(this)).PuppetSpeed.ToString();
			array[80] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CommonParam)(this)).ShowResourceName.ToString();
		}
	}
}
