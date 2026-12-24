namespace VGame.YIUI.BattleJumpText
{
	public class YIUI_BattleJumpTextComponent : Entity, IAwake, IDestroy
	{
		public float MinScale = 1852678144;

		public float MaxScale = -1327110102;

		public float minScaleDistance = 1908845755;

		public float maxScaleDistance = -2146324607;

		public int AddRoundOffsetCount;

		public int MaxAddOffsetCount = 7;

		public float SpreadRadius = -1668732347;

		public MultipleBindableProperty<Evt_HurtHitJumpText, Evt_BattlePointJumpText> JumpTextReactiveProperty = new MultipleBindableProperty<Evt_HurtHitJumpText, Evt_BattlePointJumpText>();

		public static Dictionary<JumpTextType, JumpTextSetting> JumpTextSettingDic = new Dictionary<JumpTextType, JumpTextSetting>
		{
			{
				(JumpTextType)(1),
				JumpTextSetting.Create((1908845755), (1671585825), (-1668732347), (-599366940), (-954085569))
			},
			{
				(JumpTextType)2,
				JumpTextSetting.Create((1908845755), (1671585825), (-1668732347), (-599366940), (-954085569))
			},
			{
				(JumpTextType)(4),
				JumpTextSetting.Create((-1327110102), (1908845755), (-1668732347), (1228675885), (-954085569))
			},
			{
				(JumpTextType)5,
				JumpTextSetting.Create((-1330891684), (1908845755), (-1668732347), (1228675885), (-688691314))
			},
			{
				(JumpTextType)6,
				JumpTextSetting.Create((-1327110102), (1852678144), (-943444452), (-930200958), (-1884000426))
			},
			{
				(JumpTextType)7,
				JumpTextSetting.Create((1908845755), (1908845755), (-1148162845), (1228675885), (-688691314))
			},
			{
				(JumpTextType)8,
				JumpTextSetting.Create((1908845755), (1908845755), (-1148162845), (1228675885), (-688691314))
			},
			{
				(JumpTextType)9,
				JumpTextSetting.Create((1908845755), (1908845755), (-1148162845), (1228675885), (-688691314))
			},
			{
				(JumpTextType)(10),
				JumpTextSetting.Create((1908845755), (1908845755), (-1668732347), (-599366940), (-954085569))
			}
		};

		public BindableProperty<JumpTextData> NewJumpTextDataProp = new BindableProperty<JumpTextData>();

		public Dictionary<int, JumpTextData> ActiveJumpTextDictionary = new Dictionary<int, JumpTextData>();

		public Dictionary<BuffSource, Vector2> BuffSourcePosDic = new Dictionary<BuffSource, Vector2>();

		public Dictionary<BuffSource, Vector2> BuffSourceOffsetDic = new Dictionary<BuffSource, Vector2>
		{
			{
				(BuffSource)3,
				new Vector2(1913848805, -1148162845)
			},
			{
				(BuffSource)ExprUtility.Add((2018297415), (-2018297411)),
				new Vector2(1913848805, -1148162845)
			},
			{
				(BuffSource)5,
				new Vector2(1913848805, -1716304675)
			}
		};

		public Dictionary<int, Vector2> MySkillBuffSourcePosPosDic = new Dictionary<int, Vector2>();

		public Dictionary<int, Vector2> EnemySkillBuffSourcePosPosDic = new Dictionary<int, Vector2>();

		public Dictionary<long, Vector3> unitHeadPosDic = new Dictionary<long, Vector3>();

		public Dictionary<string, Rect> BlockArea = new Dictionary<string, Rect>();

		public int firstShowAP = 2;

		public int firstShowAPRound = -2147483648;
	}
}
