namespace VGame.YIUI.SkillActivate
{
	public abstract class SkillActivatePanelBase : BasePanel
	{
		public const string PkgName = "SkillActivate";

		public const string ResName = "SkillActivatePanel";

		public const string ResLoadPath = "VGameUI/SkillActivate/Prefabs/SkillActivatePanel.prefab";

		public static string Item_SkillActivateTips = "VGameUI/SkillActivate/Prefabs/DependentRes/Item_SkillActivateTips.prefab";

		public static string Item_SkillActivateTipsRight = "VGameUI/SkillActivate/Prefabs/DependentRes/Item_SkillActivateTipsRight.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)2;

		public override EPanelOption PanelOption => (EPanelOption)(4);

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		protected override float CachePanelTime => -649406715;

		public YIUIPrefabSlot u_ComSlot_Item_SkillActivateTipsYIUIPrefabSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Item_SkillActivateTipsRightYIUIPrefabSlot { get; private set; }

		public Item_SkillActivateTips u_UISlot_Item_SkillActivateTipsRight { get; private set; }

		public Item_SkillActivateTips u_UISlot_Item_SkillActivateTips { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_SkillActivateTips);
			lstRes.Add(Item_SkillActivateTipsRight);
		}

		protected sealed override void UIBind()
		{
			switch (0)
			{
			default:
			{
				((SkillActivatePanelBase)(this)).u_ComSlot_Item_SkillActivateTipsYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_SkillActivateTipsYIUIPrefabSlot")));
				((SkillActivatePanelBase)(this)).u_ComSlot_Item_SkillActivateTipsRightYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Item_SkillActivateTipsRightYIUIPrefabSlot")));
				((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTipsRight = (Item_SkillActivateTips)(YIUIFactory.Instantiate<Item_SkillActivateTips>((string)("VGameUI/SkillActivate/Prefabs/DependentRes/Item_SkillActivateTipsRight.prefab"), (RectTransform)(((SkillActivatePanelBase)(this)).u_ComSlot_Item_SkillActivateTipsRightYIUIPrefabSlot.rectTransform)));
				using (IEnumerator<SerializedRefKVPair<string, StateBindRecorder>> enumerator = ((SkillActivatePanelBase)(this)).u_ComSlot_Item_SkillActivateTipsRightYIUIPrefabSlot.StateBindRecorderDic.GetEnumerator())
				{
					UIStateBinder uIStateBinder2 = default;
					SerializedRefKVPair<string, StateBindRecorder> current = default;
					while (true)
					{
						IL_00f4:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((UIStateBinder)(uIStateBinder2)).ApplyState((current.Value.state));
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_00ac;
							case 3:
								break;
							default:
							{
								current = enumerator.Current;
								UIStateBinder uIStateBinder = ((UIBindComponentTable)(((UIBase)(((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTipsRight)).CDETable.ComponentTable)).FindComponent<UIStateBinder>((string)(current.Key));
								if ((object)uIStateBinder == null)
								{
									uIStateBinder2 = uIStateBinder;
									num = 3;
								}
								else
								{
									uIStateBinder2 = uIStateBinder;
									num = 1;
								}
								continue;
							}
							}
							goto IL_00f4;
							continue;
							end_IL_00ac:
							break;
						}
						break;
					}
				}
				switch (0)
				{
				default:
				{
					((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTips = (Item_SkillActivateTips)(YIUIFactory.Instantiate<Item_SkillActivateTips>((RectTransform)(((SkillActivatePanelBase)(this)).u_ComSlot_Item_SkillActivateTipsYIUIPrefabSlot.rectTransform)));
					using IEnumerator<SerializedRefKVPair<string, StateBindRecorder>> enumerator = ((SkillActivatePanelBase)(this)).u_ComSlot_Item_SkillActivateTipsYIUIPrefabSlot.StateBindRecorderDic.GetEnumerator();
					UIStateBinder uIStateBinder4 = default;
					SerializedRefKVPair<string, StateBindRecorder> current2 = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
								break;
							case 0:
								((UIStateBinder)(uIStateBinder4)).ApplyState((current2.Value.state));
								break;
							default:
							{
								current2 = enumerator.Current;
								UIStateBinder uIStateBinder3 = ((UIBindComponentTable)(((UIBase)(((SkillActivatePanelBase)(this)).u_UISlot_Item_SkillActivateTips)).CDETable.ComponentTable)).FindComponent<UIStateBinder>((string)(current2.Key));
								if ((object)uIStateBinder3 == null)
								{
									uIStateBinder4 = uIStateBinder3;
									num = 2;
								}
								else
								{
									uIStateBinder4 = uIStateBinder3;
									num = 0;
								}
								continue;
							}
							}
							break;
						}
					}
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
