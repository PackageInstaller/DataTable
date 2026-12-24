namespace cfg.common
{
	public class TbParam : TableBase<CommonParam>
	{
		private readonly CommonParam _data;

		public override string NameSpace => "common";

		public string ResourceBornEffect => ((CommonParam)(_data)).ResourceBornEffect;

		public string ResourceBornAnim => ((CommonParam)(_data)).ResourceBornAnim;

		public FP ShowResourceName => ((CommonParam)(_data)).ShowResourceName;

		public FP WateredFieldFadeDuration => ((CommonParam)(_data)).WateredFieldFadeDuration;

		public FP WateredDuration => ((CommonParam)(_data)).WateredDuration;

		public int SowAnimId => ((CommonParam)(_data)).SowAnimId;

		public int HarvestAnimId => ((CommonParam)(_data)).HarvestAnimId;

		public int HarvestSingleHandAnimId => ((CommonParam)(_data)).HarvestSingleHandAnimId;

		public int BareHandDummyItemId => ((CommonParam)(_data)).BareHandDummyItemId;

		public int PlantLevelStandard => ((CommonParam)(_data)).PlantLevelStandard;

		public int NpcCareCount => ((CommonParam)(_data)).NpcCareCount;

		public int FabricateCreateAnimId => ((CommonParam)(_data)).FabricateCreateAnimId;

		public int FabricateUpgradeAnimId => ((CommonParam)(_data)).FabricateUpgradeAnimId;

		public int FabricateAnimId => ((CommonParam)(_data)).FabricateAnimId;

		public int[] MerchantBuyNum => ((CommonParam)(_data)).MerchantBuyNum;

		public FP HomeCommandSendDuration => ((CommonParam)(_data)).HomeCommandSendDuration;

		public string[] LevelNames => ((CommonParam)(_data)).LevelNames;

		public FP EnduranceCost => ((CommonParam)(_data)).EnduranceCost;

		public FP NormalWalkSpeed => ((CommonParam)(_data)).NormalWalkSpeed;

		public FP NormalRunSpeed => ((CommonParam)(_data)).NormalRunSpeed;

		public FP NormalSprintSpeed => ((CommonParam)(_data)).NormalSprintSpeed;

		public FP JumpHeight => ((CommonParam)(_data)).JumpHeight;

		public FP JumpGravity => ((CommonParam)(_data)).JumpGravity;

		public FP JumpTimeout => ((CommonParam)(_data)).JumpTimeout;

		public FP AirSpeedRate => ((CommonParam)(_data)).AirSpeedRate;

		public bool EnableJumpCurve => ((CommonParam)(_data)).EnableJumpCurve;

		public FP JumpCd => ((CommonParam)(_data)).JumpCd;

		public FP MouseRotateSpeed => ((CommonParam)(_data)).MouseRotateSpeed;

		public FP StickRotateSpeed => ((CommonParam)(_data)).StickRotateSpeed;

		public string IslandAi => ((CommonParam)(_data)).IslandAi;

		public FP PreInputTime => ((CommonParam)(_data)).PreInputTime;

		public FP Friction => ((CommonParam)(_data)).Friction;

		public FP SprintT1 => ((CommonParam)(_data)).SprintT1;

		public FP SprintT2 => ((CommonParam)(_data)).SprintT2;

		public FP TravelWeight => ((CommonParam)(_data)).TravelWeight;

		public int TravelNpcCount => ((CommonParam)(_data)).TravelNpcCount;

		public FP TradeHotsellRate => ((CommonParam)(_data)).TradeHotsellRate;

		public int TravelCurrency => ((CommonParam)(_data)).TravelCurrency;

		public FP InteractExpandValue => ((CommonParam)(_data)).InteractExpandValue;

		public FP PuppetSpeed => ((CommonParam)(_data)).PuppetSpeed;

		public TbParam(ByteBuf _buf)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					throw new Bright.Serialization.SerializationException("table mode=one, but size != 1");
				default:
					base..ctor();
					num = ((((ByteBuf)(_buf)).ReadSize() != (1)) ? 1 : 2);
					break;
				case 2:
					_data = CommonParam.DeserializeCommonParam((ByteBuf)(_buf));
					return;
				}
			}
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((CommonParam)(_data)).Resolve((Dictionary<string, object>)(_tables));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			((CommonParam)(_data)).TranslateText((Func<string, string, string>)(translator));
		}
	}
}
