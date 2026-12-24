namespace VGame.YIUI.SideHud
{
	public abstract class Item_SkillBarRightBase : BaseComponent
	{
		public const string PkgName = "SideHud";

		public const string ResName = "Item_SkillBarRight";

		public const string ResLoadPath = "VGameUI/SideHud/Prefabs/Item_SkillBarRight.prefab";

		public YIUIPrefabSlot u_ComPanel_UltimateSkillYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComPanel_NormalSkillYIUIPrefabSlot { get; private set; }

		public RectTransform u_ComPanel_SupportRectTransform { get; private set; }

		public Image u_ComImg_HeadImage { get; private set; }

		public Item_SkillBar_Skill u_UIPanel_UltimateSkill { get; private set; }

		public List<Item_SkillBar_Skill> u_UIPanel_NormalSkillList { get; private set; }

		protected sealed override void UIBind()
		{
			switch (0)
			{
			default:
			{
				((Item_SkillBarRightBase)(this)).u_ComPanel_UltimateSkillYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComPanel_UltimateSkillYIUIPrefabSlot")));
				((Item_SkillBarRightBase)(this)).u_ComPanel_NormalSkillYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComPanel_NormalSkillYIUIPrefabSlot")));
				((Item_SkillBarRightBase)(this)).u_ComPanel_SupportRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_SupportRectTransform")));
				((Item_SkillBarRightBase)(this)).u_ComImg_HeadImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_HeadImage")));
				((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill = (Item_SkillBar_Skill)(YIUIFactory.Instantiate<Item_SkillBar_Skill>((RectTransform)(((Item_SkillBarRightBase)(this)).u_ComPanel_UltimateSkillYIUIPrefabSlot.rectTransform)));
				using IEnumerator<SerializedRefKVPair<string, StateBindRecorder>> enumerator = ((Item_SkillBarRightBase)(this)).u_ComPanel_UltimateSkillYIUIPrefabSlot.StateBindRecorderDic.GetEnumerator();
				SerializedRefKVPair<string, StateBindRecorder> current = default;
				UIStateBinder uIStateBinder = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						case 3:
							break;
						default:
						{
							current = enumerator.Current;
							UIStateBinder uIStateBinder2 = ((UIBindComponentTable)(((UIBase)(((Item_SkillBarRightBase)(this)).u_UIPanel_UltimateSkill)).CDETable.ComponentTable)).FindComponent<UIStateBinder>((string)(current.Key));
							if ((object)uIStateBinder2 == null)
							{
								uIStateBinder = uIStateBinder2;
								num = 3;
							}
							else
							{
								uIStateBinder = uIStateBinder2;
								num = 2;
							}
							continue;
						}
						case 2:
							((UIStateBinder)(uIStateBinder)).ApplyState((current.Value.state));
							break;
						}
						break;
					}
				}
			}
			}
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
