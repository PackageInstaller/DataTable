namespace VGame.YIUI.BattleStatistics
{
	public sealed class BattleStatisticsBuffTokenItem : BattleStatisticsBuffTokenItemBase
	{
		private int _buffId;

		private int _count;

		internal Button TipsButton { get; private set; }

		protected override void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnityEngine.Events.UnityEvent)(((Button)(((BattleStatisticsBuffTokenItem)(this)).TipsButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnIconClicked)));
					return;
				}
				((BattleStatisticsBuffTokenItem)(this)).TipsButton = (Button)(((UnityEngine.Component)(((BattleStatisticsBuffTokenItemBase)(this)).u_ComBuffTokenIconImage)).GetComponent<Button>());
				if ((UnityEngine.Object)(((BattleStatisticsBuffTokenItem)(this)).TipsButton) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((BattleStatisticsBuffTokenItem)(this)).TipsButton) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((UnityEngine.Events.UnityEvent)(((Button)(((BattleStatisticsBuffTokenItem)(this)).TipsButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnIconClicked)));
					return;
				}
				num = 0;
			}
		}

		public void SetData(int buffId, int count)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					((BattleStatisticsBuffTokenItemBase)(this)).ApplyStateColor((BattleStatisticsBuffTokenItemBase.EColor)(2));
					goto IL_005d;
				case 4:
					((BattleStatisticsBuffTokenItemBase)(this)).ApplyStateColor((BattleStatisticsBuffTokenItemBase.EColor)(3));
					goto IL_005d;
				case 1:
					((BattleStatisticsBuffTokenItemBase)(this)).ApplyStateColor((BattleStatisticsBuffTokenItemBase.EColor)(ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_005d;
				case 0:
					((BattleStatisticsBuffTokenItemBase)(this)).ApplyStateColor((BattleStatisticsBuffTokenItemBase.EColor)(0));
					goto IL_005d;
				default:
					_buffId = buffId;
					_count = count;
					((TMP_Text)(((BattleStatisticsBuffTokenItemBase)(this)).u_ComTextCountTextMeshProUGUI)).text = (string)(count.ToString());
					switch (buffId - (0x17CF41DD ^ 399458647))
					{
					case 2:
						num = 5;
						goto end_IL_0007;
					case 3:
						num = 4;
						goto end_IL_0007;
					case 0:
						num = 0;
						goto end_IL_0007;
					case 1:
						num = 1;
						goto end_IL_0007;
					}
					goto IL_005d;
				case 2:
					{
						((ETTask)(((UIBase)(this)).PlayByAnimEventShow())).Coroutine();
						return;
					}
					IL_005d:
					num = 2;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		private unsafe void OnIconClicked()
		{
			int num = default;
			int num2 = default;
			BattleStatisticsBuffTokenItem.GetTokenTextIds((_buffId), out num, out num2);
			BattleStatisticsCharacterSkillGroup.ShowItemTips((Panel_SmallTipsPanelData)(new Panel_SmallTipsPanelData
			{
				target = ((Graphic)(((BattleStatisticsBuffTokenItemBase)(this)).u_ComBuffTokenIconImage)).rectTransform,
				title = Lang.GetText((num), (((byte)(0))) != 0),
				desc = Lang.GetText((num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
				corner = (TipsAlignCorner)(4),
				dir = (TipsAlignDir)3,
				offset = new Vector2(-565044148, 1270270880)
			}));
		}

		private static void GetTokenTextIds(int buffId, out int titleId, out int descId)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					titleId = 414902376 ^ 0x18BE7B87;
					descId = 300550;
					return;
				case 3:
					titleId = 300014;
					descId = ExprUtility.Xor((-400186386), (-400476693));
					return;
				case 2:
					titleId = 300016;
					descId = 300551;
					return;
				case 5:
					titleId = ExprUtility.Multiply((1244373303), (-149154309));
					descId = 300548;
					return;
				case 0:
					titleId = 0;
					descId = 0;
					return;
				}
				num = ExprUtility.Subtract((buffId), (0x17CF41DD ^ 399458647)) switch
				{
					3 => 2, 
					0 => 5, 
					1 => 3, 
					2 => 1, 
					_ => 0, 
				};
			}
		}
	}
}
