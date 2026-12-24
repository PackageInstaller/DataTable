namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_ReplaceViewSlot : Item_ReplaceViewSlotBase
	{
		protected override void Initialize()
		{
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
		}

		public void SetData(GloryMemorySlotBriefData data, int tempTargetSlotIndex = -1)
		{
			int num = ((data == null) ? 1 : 10);
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			int num3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 0:
					num = ((num2 < data.MemberBriefList.Count) ? 7 : 11);
					break;
				case 2:
				{
					TextMeshProUGUI textMeshProUGUI4 = ((Item_ReplaceViewSlotBase)(this)).u_ComTxt_TitleTextMeshProUGUI;
					if (data.ShowPosition != 4)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 5;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 4;
					}
					break;
				}
				case 9:
					num = ((num2 >= ((Item_ReplaceViewSlotBase)(this)).Item_TeamCharacterList.Count) ? 2 : 0);
					break;
				case 6:
					((Item_TeamCharacter)(((Item_ReplaceViewSlotBase)(this)).Item_TeamCharacterList[num3])).Empty();
					num3 += 1;
					goto IL_00fd;
				case 10:
					num2 = 0;
					goto IL_00f2;
				case 7:
				{
					GloryMemorySlotMemberBriefData gloryMemorySlotMemberBriefData = data.MemberBriefList[num2];
					((Item_TeamCharacter)(((Item_ReplaceViewSlotBase)(this)).Item_TeamCharacterList[num2])).SetData((gloryMemorySlotMemberBriefData.Vtype), ((((uint)gloryMemorySlotMemberBriefData.DancePerformance > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0173;
				}
				case 11:
					((Item_TeamCharacter)(((Item_ReplaceViewSlotBase)(this)).Item_TeamCharacterList[num2])).Empty();
					goto IL_0173;
				case 3:
					if (num3 < ((Item_ReplaceViewSlotBase)(this)).Item_TeamCharacterList.Count)
					{
						num = 6;
						break;
					}
					return;
				default:
					num3 = 0;
					goto IL_00fd;
				case 5:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("{0}号队伍"), (tempTargetSlotIndex + (1)));
					goto IL_022d;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00f2;
				case 4:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = "临时队伍";
					goto IL_022d;
				case 12:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						((Item_TeamRating_1)(((Item_ReplaceViewSlotBase)(this)).u_UIItem_TeamRating_1)).SetData((data.Point), (data.Grade), (data.ScriptID));
						return;
					}
					IL_022d:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 12;
					break;
					IL_0173:
					num = 8;
					break;
					IL_00f2:
					num = 9;
					break;
					IL_00fd:
					num = 3;
					break;
				}
			}
		}
	}
}
