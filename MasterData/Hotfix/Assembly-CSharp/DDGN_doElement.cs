using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using GameLogic.WorldModule;
using UnityEngine;

[Serializable]
public class DDGN_doElement
{
	private const string EclipseMonsterIdPrefix = "81";

	public static readonly string PATH_CONFIG_RESOURCE_FOLDER = "DungeonDesignGraph_config/";

	public EnumDDGN_doElement MyType;

	public float DelayTime;

	public WorldTrigger.Param Param = new WorldTrigger.Param();

	[SerializeField]
	public List<GraphSceneObject> ListSceneObject = new List<GraphSceneObject>();

	private DungeonDesignGraph _ddg;

	private DDGN_do _ddgn;

	private List<int> _tmpUsedPoolIndex = new List<int>();

	public void ResizeObjectList(int in_newCount)
	{
		if (ListSceneObject.Count == in_newCount)
		{
			return;
		}
		if (ListSceneObject.Count > in_newCount)
		{
			for (int num = ListSceneObject.Count - 1; num >= in_newCount; num--)
			{
				ListSceneObject.RemoveAt(num);
			}
		}
		else
		{
			int num2 = in_newCount - ListSceneObject.Count;
			for (int i = 0; i < num2; i++)
			{
				ListSceneObject.Add(new GraphSceneObject());
			}
		}
	}

	public void InitParam<T>(ref T[] src, int count)
	{
		T[] array = new T[count];
		int num = ((src.Length < count) ? src.Length : count);
		if (num != 0)
		{
			Array.Copy(src, array, num);
		}
		src = array;
	}

	public void Init(DungeonDesignGraph mo_ddg, DDGN_do mo_ddgn)
	{
		_ddg = mo_ddg;
		_ddgn = mo_ddgn;
	}

	public void ExecuteMe()
	{
		if (!MonoSingleton<UIMgr>.Valid())
		{
			return;
		}
		if (MyType == EnumDDGN_doElement.ToggleObject)
		{
			for (int i = 0; i < ListSceneObject.Count; i++)
			{
				if (ListSceneObject.get_Item(i) != null && ListSceneObject.get_Item(i).Value != null)
				{
					ListSceneObject.get_Item(i).Value.SetActive(Param.GetInt(0) != 0);
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.EnableTriggerObject)
		{
			if (ListSceneObject.Count <= 0 || ListSceneObject.get_Item(0) == null)
			{
				return;
			}
			GameObject value = ListSceneObject.get_Item(0).Value;
			if (!(value != null))
			{
				return;
			}
			value.SetActive(value: true);
			if (Param.GetInt(0) == 0)
			{
				return;
			}
			BoxCollider component = value.GetComponent<BoxCollider>();
			if (component != null && MonoSingleton<DDGMgr>.Valid())
			{
				BoxCollider nowDungeonDesignGraphBaseCollider = MonoSingleton<DDGMgr>.Get().GetNowDungeonDesignGraphBaseCollider();
				if (nowDungeonDesignGraphBaseCollider != null)
				{
					component.transform.position = nowDungeonDesignGraphBaseCollider.transform.position;
					component.transform.rotation = nowDungeonDesignGraphBaseCollider.transform.rotation;
					component.transform.localScale = nowDungeonDesignGraphBaseCollider.transform.localScale;
					component.size = nowDungeonDesignGraphBaseCollider.size;
					component.center = nowDungeonDesignGraphBaseCollider.center;
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.ChangeCameraPath)
		{
			if (MonoSingleton<WorldCameraCradle>.Valid())
			{
				MonoSingleton<WorldCameraCradle>.Get().ChangePath(Param.GetInt(0));
			}
		}
		else if (MyType == EnumDDGN_doElement.ChangeCameraRouter)
		{
			if (MonoSingleton<WorldCameraCradle>.Valid() && ListSceneObject.Count > 0 && ListSceneObject.get_Item(0) != null)
			{
				GameObject value2 = ListSceneObject.get_Item(0).Value;
				if (value2 != null)
				{
					MonoSingleton<WorldCameraCradle>.Get().SwitchVC(value2);
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.GenMonster || MyType == EnumDDGN_doElement.GenMonsterEclipse)
		{
			_ddg.WaveCounter++;
			int num = Param.GetInt(0);
			float num2 = Mathf.Clamp01(1f - Param.GetFloat(num));
			GroupMember[] array = new GroupMember[num];
			for (int j = 0; j < num; j++)
			{
				float initHpRatio = num2;
				if (Singleton<RotateActivityManager>.Get().IsNowDungeonIsRotate())
				{
					initHpRatio = Singleton<RotateActivityManager>.Get().GetEnemyWaveHpBonus();
				}
				array[j] = new GroupMember
				{
					CharacterID = GetGenMonsterCharacterId(j),
					DelayTime = Param.GetFloat(j),
					DdgnExrtaInfoStr = _ddgn.ddgnExrtaInfoStr,
					InitHpRatio = initHpRatio
				};
				if (j < ListSceneObject.Count)
				{
					GameObject value3 = ListSceneObject.get_Item(j).Value;
					if (value3 == null)
					{
						Debug.LogError("missing marker: " + j);
						continue;
					}
					array[j].MarkerPos = value3.transform.position;
					array[j].MarkerRot = value3.transform.rotation;
				}
			}
			if (MonoSingleton<DungeonMonsterController>.Valid())
			{
				MonoSingleton<DungeonMonsterController>.Get().AddMonsterIds(array.Select((GroupMember x) => x.CharacterID).ToList());
			}
			Camp camp = (Camp)Param.GetInt(num + 1);
			camp = ((camp == Camp.Void) ? Camp.Blue : camp);
			beforeGenMonster(array);
			CharacterGroup.Create(Param.GetString(0), camp, array, CharacterTag.Zero, null, immediate: true);
			AssetPath assetPath = Param.GetAssetPath(0);
			if (!string.IsNullOrEmpty(assetPath))
			{
				MonoSingleton<EffectMgr>.Get().PlayEffect(assetPath, null);
			}
		}
		else if (MyType == EnumDDGN_doElement.GenRandomMonster)
		{
			_ddg.WaveCounter++;
			int[] randomMonsterPool = getRandomMonsterPool(Param.GetString(1));
			if (randomMonsterPool == null)
			{
				return;
			}
			int num3 = Param.GetInt(0);
			float num4 = 1f;
			float num5 = 1f;
			switch (Param.GetInt(2))
			{
			case 0:
				num4 = Mathf.Clamp01(1f - Param.GetFloat(num3));
				num5 = 1f;
				break;
			case 1:
			{
				float num8 = Param.GetFloat(num3);
				if (num8 > 1f && _ddg.WaveCounter > 1)
				{
					num4 = Mathf.Pow(num8, _ddg.WaveCounter - 1);
				}
				num5 = 1f;
				break;
			}
			case 2:
			{
				float num6 = Param.GetFloat(num3);
				if (num6 > 1f && _ddg.WaveCounter > 1)
				{
					num4 = Mathf.Pow(num6, _ddg.WaveCounter - 1);
				}
				float num7 = Param.GetFloat(num3 + 1);
				if (num7 == 0f)
				{
					num7 = 1f;
				}
				if (num7 > 1f && _ddg.WaveCounter > 1)
				{
					num5 = Mathf.Pow(num7, _ddg.WaveCounter - 1);
				}
				break;
			}
			}
			GroupMember[] array2 = new GroupMember[num3];
			for (int num9 = 0; num9 < num3; num9++)
			{
				int randomMonsterId = getRandomMonsterId(randomMonsterPool, num9);
				if (randomMonsterId < 0)
				{
					continue;
				}
				float initHpRatio2 = num4;
				float initAttackRatio = num5;
				if (Singleton<RotateActivityManager>.Get().IsNowDungeonIsRotate())
				{
					initHpRatio2 = Singleton<RotateActivityManager>.Get().GetEnemyWaveHpBonus();
				}
				array2[num9] = new GroupMember
				{
					CharacterID = randomMonsterId,
					DelayTime = Param.GetFloat(num9),
					DdgnExrtaInfoStr = _ddgn.ddgnExrtaInfoStr,
					InitHpRatio = initHpRatio2,
					InitAttackRatio = initAttackRatio
				};
				if (num9 < ListSceneObject.Count)
				{
					GameObject value4 = ListSceneObject.get_Item(num9).Value;
					if (value4 == null)
					{
						Debug.LogError("missing marker: " + num9);
						continue;
					}
					array2[num9].MarkerPos = value4.transform.position;
					array2[num9].MarkerRot = value4.transform.rotation;
				}
			}
			if (MonoSingleton<DungeonMonsterController>.Valid())
			{
				MonoSingleton<DungeonMonsterController>.Get().AddMonsterIds(array2.Select((GroupMember x) => x.CharacterID).ToList());
			}
			Camp camp2 = (Camp)Param.GetInt(1);
			camp2 = ((camp2 == Camp.Void) ? Camp.Blue : camp2);
			beforeGenMonster(array2);
			CharacterGroup.Create(Param.GetString(0), camp2, array2, CharacterTag.Zero, null, immediate: true);
			AssetPath assetPath2 = Param.GetAssetPath(0);
			if (!string.IsNullOrEmpty(assetPath2))
			{
				MonoSingleton<EffectMgr>.Get().PlayEffect(assetPath2, null);
			}
		}
		else if (MyType == EnumDDGN_doElement.DramaSelector)
		{
			if (MonoSingleton<BehaviacMgr>.Valid())
			{
				MonoSingleton<BehaviacMgr>.Get().CreateDramaSelectorAgent(Param.GetString(0));
			}
		}
		else if (MyType == EnumDDGN_doElement.StageTip)
		{
			int type = Param.GetInt(0);
			string text = Param.GetString(0);
			float duration = Param.GetFloat(0);
			float result = 0f;
			float result2 = 0f;
			float.TryParse(Param.GetString(1), out result);
			float.TryParse(Param.GetString(2), out result2);
			Vector3 position = new Vector3(result, result2, 0f);
			int fontSize = Param.GetInt(1);
			Singleton<SignalManager>.Get().Find<Signal_Flush_StageTip_ShowTriggerTip>()?.Invoke(type, position, fontSize, text, duration);
			if (Singleton<HoldUpManager>.Get().IsNowDungeonIsHoldUp() && !GLMisc.CheckTagNotValid("HOLD_UP_GUIDE"))
			{
				GameTimer.Create(3f, null, () =>
				{
					GLMisc.SetTagNotValid("HOLD_UP_GUIDE");
					int groupId2 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_HOLD_UP_GUIDE_ID);
					int num29 = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_HOLD_UP_GUIDE_NUM);
					List<GameData_Guide> guideGroup2 = DataMisc.GetGuideGroup(groupId2);
					Singleton<DataModelManager>.Get().GetModel<GuideModel>().RefreshGuideData(guideGroup2);
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Guide });
					Singleton<SignalManager>.Get().Find<Signal_Flush_Guide_RefreshNum>()?.Invoke(num29);
				});
			}
		}
		else if (MyType == EnumDDGN_doElement.PlayScenario)
		{
			Singleton<ScenarioManager>.Get().PlayScenario(Param.GetString(0));
		}
		else if (MyType == EnumDDGN_doElement.CameraMode)
		{
			bool fight = Param.GetInt(0) == 1;
			Singleton<SignalManager>.Get().Find<Signal_Combat__CombatStatusChange>()?.Invoke(fight);
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			validCombater?.CheckSkillAux(8, validCombater, null);
		}
		else if (MyType == EnumDDGN_doElement.AbyssSwitch)
		{
			bool in_on = Param.GetInt(0) == 1;
			int num10 = Param.GetInt(1) - 1;
			for (int num11 = 1; num11 < num10; num11++)
			{
				GameObject gameObject = Param.GetGameObject(num11);
				if (!(gameObject == null))
				{
					CommonEffect component2 = gameObject.GetComponent<CommonEffect>();
					if (!(component2 == null))
					{
						component2.enabled = true;
					}
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_EnvironmentEffect_abyss>()?.Invoke(in_on);
		}
		else if (MyType == EnumDDGN_doElement.QuickDialog)
		{
			int dialogGroup = Param.GetInt(0);
			Singleton<SignalManager>.Get().Find<Signal_Play__PlayQuickDialog>()?.Invoke(dialogGroup, DialogType.UI);
		}
		else if (MyType == EnumDDGN_doElement.SetCanAtt)
		{
			MonoSingleton<DungeonSwitchMgr>.Get()?.GetDungeonContext()?.SetCanAtt(Param.GetInt(0), Param.GetFloat(0), Param.GetFloat(1));
		}
		else if (MyType == EnumDDGN_doElement.WaveRadio)
		{
			int num12 = Param.GetInt(0);
			int num13 = Param.GetInt(1);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_WaveRadio });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_WaveRadio__SetContent>(new object[2] { num12, num13 });
		}
		else if (MyType == EnumDDGN_doElement.CommonTips)
		{
			string text2 = Param.GetString(0);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2] { text2, null });
		}
		else if (MyType == EnumDDGN_doElement.TargetTips)
		{
			bool flag = Param.GetInt(0) == 1;
			int id = Param.GetInt(1);
			string path = Param.GetString(0);
			float num14 = 0f;
			num14 = ((Param.GetInt(2) != 0) ? Param.GetFloat(0) : 5f);
			if (flag)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BattleTarget });
				Singleton<SignalManager>.Get().Find<Signal_UI_BattleTips_InitDesc>()?.Invoke(id);
				Singleton<SignalManager>.Get().Find<Signal_UI_BattleTarget_RefreshIcon>()?.Invoke(path, isItem: false);
				if (!(num14 > 0f))
				{
					return;
				}
				GameTimer.Create(num14, null, () =>
				{
					if (MonoSingleton<UIMgr>.Valid())
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_BattleTarget });
					}
				});
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_BattleTarget });
			}
		}
		else if (MyType == EnumDDGN_doElement.MoveObject)
		{
			for (int num15 = 0; num15 < ListSceneObject.Count; num15++)
			{
				if (ListSceneObject.get_Item(num15) != null && ListSceneObject.get_Item(num15).Value != null)
				{
					ListSceneObject.get_Item(num15).Value.transform.localPosition = new Vector3(Param.GetFloat(0), Param.GetFloat(1), Param.GetFloat(2));
					ListSceneObject.get_Item(num15).Value.transform.localEulerAngles = new Vector3(Param.GetFloat(3), Param.GetFloat(4), Param.GetFloat(5));
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.GenMonsterParam)
		{
			_ddgn.ddgnExrtaInfoStr = Param.GetString(0);
		}
		else if (MyType == EnumDDGN_doElement.PauseGame)
		{
			bool pause = Param.GetInt(0) == 1;
			if (MonoSingleton<DCombatFramePlayer>.Valid())
			{
				MonoSingleton<DCombatFramePlayer>.Get().Pause(pause);
			}
		}
		else if (MyType == EnumDDGN_doElement.PlayerUseSkill)
		{
			int num16 = Param.GetInt(0);
			Character target = Singleton<CharacterManager>.Get().Target;
			if (!(target != null))
			{
				return;
			}
			DCombater combater = Singleton<DCombatManager>.Get().GetCombater(target.RemoteSerial);
			if (combater == null || !(combater.BindChar != null) || combater.BindChar.SkillSystem == null)
			{
				return;
			}
			Skill[] selected = combater.BindChar.SkillSystem.Selected;
			for (int num17 = 0; num17 < selected.Length; num17++)
			{
				if (selected[num17] != null && selected[num17].Data != null && selected[num17].Data.ID == num16)
				{
					combater.RequestAttack(selected[num17].EntryAction, DCombatDefine.SkillInvoke.State);
					break;
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.ActiveUI)
		{
			bool flag2 = Param.GetInt(0) == 1;
			bool flag3 = false;
			string text3 = Param.GetString(0);
			string[] array3 = text3.Split('|');
			if (array3.Length == 2)
			{
				text3 = array3[0];
				flag3 = array3[1] == "1";
			}
			if (MonoSingleton<UIMgr>.Valid())
			{
				if (flag2)
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { text3 });
				}
				else if (!flag3)
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { text3 });
				}
				else
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { text3 });
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.ControlEnable)
		{
			bool in_enable = Param.GetInt(0) == 1;
			if (Param.GetInt(3) == 1)
			{
				UIChildNode in_node = (UIChildNode)Param.GetInt(2);
				Singleton<SignalManager>.Get().Find<Signal_Tutorial__nodeChange>()?.Invoke(in_node, in_enable);
			}
			else
			{
				int in_control = Param.GetInt(1);
				Singleton<TutorialManager>.Get().SetControl(in_control, in_enable);
			}
		}
		else if (MyType == EnumDDGN_doElement.PlayerControlEnable)
		{
			bool flag4 = Param.GetInt(0) == 1;
			Singleton<SignalManager>.Get().Find<Signal_Input__Enable>()?.Invoke(flag4);
			if (flag4)
			{
				return;
			}
			Character target2 = Singleton<CharacterManager>.Get().Target;
			if (target2 != null)
			{
				DCombater dCombater = Singleton<DCombatManager>.Get()?.GetValidCombater(target2);
				if (dCombater != null)
				{
					dCombater.RequestStop();
				}
				else
				{
					target2.Stop();
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.GuideNew)
		{
			if (Singleton<HoldUpManager>.Get().IsNowDungeonIsHoldUp())
			{
				return;
			}
			bool flag5 = Param.GetInt(26) == 1;
			if (MonoSingleton<DungeonSwitchMgr>.Valid())
			{
				DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
				if (((dungeonContext != null) & flag5) && dungeonContext.DungeonGameData != null && Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonContext.DungeonGameData.ID))
				{
					return;
				}
			}
			if (Param.GetInt(0) != 1)
			{
				return;
			}
			int id2 = Param.GetInt(23);
			Param.GetInt(1);
			float duration2 = Param.GetFloat(0);
			string dialog = GLMisc.StringText(Param.GetString(0));
			string portrait = Param.GetString(2);
			bool isEnemy = Param.GetInt(24) == 1;
			string voice = Param.GetString(4);
			bool flag6 = Param.GetInt(4) == 1;
			Rect rect = new Rect(Param.GetInt(5), Param.GetInt(6), Param.GetInt(7), Param.GetInt(8));
			string tips = string.Empty;
			if (flag6)
			{
				tips = Param.GetString(1);
			}
			int closeType = Param.GetInt(1);
			bool mask = Param.GetInt(12) == 1;
			bool pause2 = Param.GetInt(13) == 1;
			bool circle = Param.GetInt(14) == 1;
			UIAnchorPosition uIAnchorPosition = UIAnchorPosition.MiddleCenter;
			uIAnchorPosition = ((Param.GetInt(6) > 0) ? UIAnchorPosition.TopCenter : UIAnchorPosition.BottomCenter);
			MaskParams maskParam = new MaskParams(rect, string.Empty, mask, circle, (TutorialEffect)Param.GetInt(22), 0f, 0f, search: false);
			bool arrow = Param.GetInt(18) == 1;
			bool pin = Param.GetInt(19) == 1;
			bool reverse = Param.GetInt(20) == 1;
			PinDirection dir = (PinDirection)Param.GetInt(21);
			DialogParams dialogParam = new DialogParams(portrait, isEnemy, voice, dialog, Param.GetInt(16), Param.GetInt(17), Param.GetInt(2), Param.GetInt(3), arrow, pin, reverse, dir, uIAnchorPosition);
			if (Param.GetInt(25) == 1)
			{
				GLMisc.OpenTutorial(id2, maskParam, dialogParam, tips, pause2, closeType, duration2, skip: false, "");
				TutorialAction type2 = (TutorialAction)Param.GetInt(9);
				Vector2 pos = new Vector2(Param.GetInt(10), Param.GetInt(11));
				Singleton<SignalManager>.Get().Find<Signal_Tutorial_Combat_ActivateAction>()?.Invoke(type2, pos, Param.GetInt(15) == 1, (int)uIAnchorPosition);
				return;
			}
			if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_DungeonSpeak))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
				{
					UIOpenOption.NoAnim,
					null,
					new string[1] { Name_UI.UI_DungeonSpeak }
				});
			}
			Singleton<SignalManager>.Get().Find<Signal_DungeonSpeak_SetContent>()?.Invoke(dialogParam, duration2);
		}
		else if (MyType == EnumDDGN_doElement.FloatText)
		{
			float num18 = Param.GetFloat(0);
			string text4 = Param.GetString(0);
			string text5 = string.Empty;
			if (Param.GetInt(0) == 1)
			{
				text5 = (_ddg.WaveCounter + 1).ToString();
			}
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContentDelay>(new object[3] { text4, text5, num18 });
		}
		else if (MyType == EnumDDGN_doElement.GuideFocus)
		{
			if (!Singleton<HoldUpManager>.Get().IsNowDungeonIsHoldUp())
			{
				float lag = Param.GetFloat(0);
				float smooth = Param.GetFloat(1);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CameraFocus });
				Singleton<SignalManager>.Get().Find<Signal_Tutorial_Combat_FocusOn>()?.Invoke(lag, smooth);
			}
		}
		else if (MyType == EnumDDGN_doElement.FakeCharge)
		{
			DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
			if (manualCombater != null)
			{
				Singleton<DCombatManager>.Get().ManualAttack(manualCombater, ControlButton.B, pressButton: false);
			}
		}
		else if (MyType == EnumDDGN_doElement.FakeTimeScale)
		{
			DCombater manualCombater2 = Singleton<DCombatManager>.Get().GetManualCombater();
			if (manualCombater2 != null)
			{
				float in_scale = Param.GetFloat(0);
				float in_length = Param.GetFloat(1);
				if (MonoSingleton<DCombatFramePlayer>.Valid())
				{
					MonoSingleton<DCombatFramePlayer>.Get().AddCombaterScale(manualCombater2, in_scale, in_length, 0);
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.GuidePic)
		{
			if (Singleton<HoldUpManager>.Get().IsNowDungeonIsHoldUp())
			{
				return;
			}
			bool flag7 = Param.GetInt(3) == 1;
			if (MonoSingleton<DungeonSwitchMgr>.Valid())
			{
				DungeonContext dungeonContext2 = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
				if (((dungeonContext2 != null) & flag7) && dungeonContext2.DungeonGameData != null && Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonContext2.DungeonGameData.ID))
				{
					return;
				}
			}
			Param.GetInt(0);
			int groupId = Param.GetInt(1);
			int num19 = Param.GetInt(2);
			List<GameData_Guide> guideGroup = DataMisc.GetGuideGroup(groupId);
			Singleton<DataModelManager>.Get().GetModel<GuideModel>().RefreshGuideData(guideGroup);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Guide });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Guide_RefreshNum>()?.Invoke(num19);
		}
		else if (MyType == EnumDDGN_doElement.KillMonsterGroup)
		{
			string text6 = Param.GetString(0);
			if (text6.IsNullOrEmpty())
			{
				return;
			}
			string[] src = text6.Split('|');
			List<DCombater> combaterPool = Singleton<DCombatManager>.Get().GetCombaterPool();
			for (int num20 = 0; num20 < combaterPool.Count; num20++)
			{
				DCombater dCombater2 = combaterPool.get_Item(num20);
				if (dCombater2 != null && dCombater2.Valid && dCombater2.Alive && dCombater2.BindChar != null && !dCombater2.BindChar.GroupCode.IsNullOrEmpty() && src.ArrayContains(dCombater2.BindChar.GroupCode))
				{
					dCombater2.ClearBuffOfType(DCombatDefine.BuffType.LockHp);
					dCombater2.ClearBuffOfType(DCombatDefine.BuffType.LockHpAtRatio);
					dCombater2.CreateBuff(DCombatDefine.BuffTerminate, -1f, null);
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.SceneAnimation)
		{
			int msgId = Param.GetInt(0);
			string msgStr = Param.GetString(0);
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(2, msgId, msgStr);
		}
		else if (MyType == EnumDDGN_doElement.ExploreDialog)
		{
			int num21 = Param.GetInt(0);
			Singleton<SignalManager>.Get().Find<Signal_ExploreDialog_LoadDialogGroup>()?.Invoke(num21);
		}
		else if (MyType == EnumDDGN_doElement.ExploreSaveMark)
		{
			int in_markId = Param.GetInt(1);
			int in_markProgress = Param.GetInt(0);
			Singleton<ExploreManager>.Get().SetMarkProgress(in_markId, in_markProgress);
		}
		else if (MyType == EnumDDGN_doElement.ExploreTip)
		{
			bool flag8 = Param.GetInt(0) == 1;
			int in_groupId = Param.GetInt(1);
			string path2 = Param.GetString(0);
			var (title, exploreMarkType) = Singleton<ExploreManager>.Get().GetMarkExtraInfo(in_groupId);
			if (exploreMarkType == ExploreMarkType.None || exploreMarkType == ExploreMarkType.Battle)
			{
				return;
			}
			float num22 = 0f;
			num22 = ((Param.GetInt(2) != 0) ? Param.GetFloat(0) : 5f);
			if (flag8)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BattleTarget });
				Singleton<SignalManager>.Get().Find<Signal_UI_BattleTarget_RefreshIcon>()?.Invoke(path2, isItem: true);
				Vector2Int groupProgress = Singleton<ExploreManager>.Get().GetGroupProgress(in_groupId);
				Singleton<SignalManager>.Get().Find<Signal_DungeonExplore__addCounter>()?.Invoke(title, groupProgress.x, groupProgress.y);
				if (!(num22 > 0f))
				{
					return;
				}
				GameTimer.Create(num22, null, () =>
				{
					if (MonoSingleton<UIMgr>.Valid())
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_BattleTarget });
					}
				});
			}
			else
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_BattleTarget });
			}
		}
		else if (MyType == EnumDDGN_doElement.ExploreSwitchUI)
		{
			bool flag9 = Param.GetInt(0) == 1;
			Singleton<SignalManager>.Get().Find<Signal_Explore__switchBattleUI>()?.Invoke(!flag9);
		}
		else if (MyType == EnumDDGN_doElement.ExploreSceneControl)
		{
			int msgId2 = Param.GetInt(0);
			Singleton<SignalManager>.Get().Find<Signal_Combat__CommonUseMessage>()?.Invoke(6, msgId2, "");
		}
		else if (MyType == EnumDDGN_doElement.ScreenMask)
		{
			float duration3 = Param.GetFloat(0);
			Singleton<SignalManager>.Get()?.Find<Signal_UI_EnableWorldUI>()?.Invoke(enable: false);
			MonoSingleton<UITransitionMgr>.Get().ShowFadeOut(0.6f, () =>
			{
				GameTimer.Create(duration3, null, () =>
				{
					if (MonoSingleton<UITransitionMgr>.Valid())
					{
						MonoSingleton<UITransitionMgr>.Get().ShowFadeIn(0.6f, () =>
						{
							Singleton<SignalManager>.Get().Find<Signal_UI_EnableWorldUI>()?.Invoke(enable: true);
						});
					}
				});
			});
		}
		else if (MyType == EnumDDGN_doElement.CharacterFacePlayer)
		{
			int in_roleID = Param.GetInt(0);
			Singleton<CharacterManager>.Get().CharacterFacePlayer(in_roleID);
		}
		else if (MyType == EnumDDGN_doElement.BgmSwitch)
		{
			bool flag10 = Param.GetInt(0) == 1;
			if (!MonoSingleton<WwiseAudioMgr>.Valid())
			{
				return;
			}
			if (flag10)
			{
				if (MonoSingleton<WorldSceneMgr>.Valid())
				{
					GameData_World currentWorldData = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldData;
					if (currentWorldData != null)
					{
						MonoSingleton<WwiseAudioMgr>.Get().PlayBGM(currentWorldData.bgm);
					}
				}
			}
			else
			{
				string text7 = Param.GetString(0);
				if (!text7.IsNullOrEmpty())
				{
					MonoSingleton<WwiseAudioMgr>.Get().PlayBGM(text7);
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.PlayerFaceObject)
		{
			if (ListSceneObject.Count <= 0 || ListSceneObject.get_Item(0) == null)
			{
				return;
			}
			GameObject value5 = ListSceneObject.get_Item(0).Value;
			if (value5 != null)
			{
				DCombater validCombater2 = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
				if (validCombater2 != null && validCombater2.BindChar != null)
				{
					validCombater2.BindChar.Face(value5.transform.position, SmoothType.Fatest);
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.HideMonsterGroupAndKill)
		{
			string text8 = Param.GetString(0);
			if (text8.IsNullOrEmpty())
			{
				return;
			}
			string[] src2 = text8.Split('|');
			List<DCombater> combaterPool2 = Singleton<DCombatManager>.Get().GetCombaterPool();
			for (int num23 = 0; num23 < combaterPool2.Count; num23++)
			{
				DCombater dCombater3 = combaterPool2.get_Item(num23);
				if (dCombater3 != null && dCombater3.Valid && dCombater3.Alive && dCombater3.BindChar != null && !dCombater3.BindChar.GroupCode.IsNullOrEmpty() && src2.ArrayContains(dCombater3.BindChar.GroupCode))
				{
					if (dCombater3.BindChar.ActiveModel != null)
					{
						Misc.SetLayer(dCombater3.BindChar.ActiveModel.gameObject, 31);
						dCombater3.BindChar.ActiveModel.CanRecycle = false;
					}
					dCombater3.ClearBuffOfType(DCombatDefine.BuffType.LockHp);
					dCombater3.ClearBuffOfType(DCombatDefine.BuffType.LockHpAtRatio);
					dCombater3.ClearBuffOfType(DCombatDefine.BuffType.GhostInvincible);
					dCombater3.CreateBuff(DCombatDefine.BuffTerminate, -1f, null);
				}
			}
		}
		else if (MyType == EnumDDGN_doElement.HideMonsterGroup)
		{
			bool in_hide = Param.GetInt(0) == 1;
			string text9 = Param.GetString(0);
			if (!text9.IsNullOrEmpty())
			{
				string[] array4 = text9.Split('|');
				for (int num24 = 0; num24 < array4.Length; num24++)
				{
					Singleton<DCombatManager>.Get().HideCharacterByGroupCode(array4[num24], in_hide);
				}
			}
		}
		else
		{
			if (MyType != EnumDDGN_doElement.PlayEclipseEffect)
			{
				return;
			}
			Transform transform = MonoSingleton<GameMain>.Get().MainCamera?.transform;
			if (transform == null)
			{
				return;
			}
			int num25 = Mathf.Clamp((EclipseRuntime.GetCurrentDepth() - 1) / 60 + 2, 2, 6);
			for (int num26 = transform.childCount - 1; num26 >= 0; num26--)
			{
				Transform child = transform.GetChild(num26);
				if (child.name.Contains("OtherSpace") && child.name.Contains("_camera"))
				{
					CommonEffect component3 = child.GetComponent<CommonEffect>();
					if (component3 != null)
					{
						component3.Term(in_timeEnd: true);
					}
				}
			}
			int num27 = Param.GetInt(0);
			if (num27 >= 1 && num27 <= 5 && MonoSingleton<GameMain>.Valid())
			{
				for (int num28 = 1; num28 <= num27; num28++)
				{
					string text10 = $"Effect_Scene_OtherSpace{num25:D2}_Lv{num28:D2}_camera";
					string path3 = "Prefab/Effect/" + text10;
					MonoSingleton<EffectMgr>.Get().PlayEffect(path3, transform);
				}
			}
		}
	}

	private int[] getRandomMonsterPool(string in_randomPoolString)
	{
		int[] result = null;
		if (!in_randomPoolString.IsNullOrEmpty())
		{
			string[] array = in_randomPoolString.Split('|');
			if (array.Length != 0)
			{
				if (_tmpUsedPoolIndex.Count == array.Length)
				{
					_tmpUsedPoolIndex.Clear();
				}
				int num = UnityEngine.Random.Range(0, array.Length);
				for (int i = 0; i < array.Length; i++)
				{
					int num2 = (num + i) % array.Length;
					if (!_tmpUsedPoolIndex.Contains(num2))
					{
						_tmpUsedPoolIndex.Add(num2);
						string text = array[num2];
						DungeonDesignGraph_config dungeonDesignGraph_config = Singleton<AssetsManager>.Get().Load<DungeonDesignGraph_config>(PATH_CONFIG_RESOURCE_FOLDER + text);
						if (dungeonDesignGraph_config == null)
						{
							Debug.LogError("load DungeonDesignGraph_config fail: " + text);
						}
						else
						{
							result = dungeonDesignGraph_config.MonsterIds;
						}
						break;
					}
				}
			}
		}
		return result;
	}

	private int getRandomMonsterId(int[] in_randomPool, int in_index)
	{
		int result = -1;
		if (in_randomPool != null && in_randomPool.Length != 0 && in_index >= 0)
		{
			int num = in_index % in_randomPool.Length;
			result = in_randomPool[num];
		}
		return result;
	}

	private int GetGenMonsterCharacterId(int index)
	{
		int num = Param.GetInt(index + 1);
		if (MyType == EnumDDGN_doElement.GenMonsterEclipse)
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get()?.GetDungeonContext();
			int value = 0;
			if (dungeonContext != null)
			{
				value = ((dungeonContext.DungeonGameData == null) ? dungeonContext.DungeonId : dungeonContext.DungeonGameData.ID);
			}
			string text = (Math.Abs(value) % 10000).ToString("D4");
			string text2 = Math.Abs(num).ToString("D2");
			string text3 = "81" + text + text2;
			if (int.TryParse(text3, out var result))
			{
				return result;
			}
			Debug.LogError("[DDGN] GenMonsterEclipse character id parse failed: " + text3);
		}
		return num;
	}

	private void beforeGenMonster(GroupMember[] mo_mps)
	{
		if (mo_mps == null || mo_mps.Length == 0)
		{
			return;
		}
		bool flag = false;
		Singleton<DCombatManager>.Get().RandomNpcSpawnCounter = Singleton<DCombatManager>.Get().RandomNpcSpawnCounter - 1;
		if (Singleton<DCombatManager>.Get().RandomNpcSpawnCounter == 0)
		{
			Dungeon currentDungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
			if (currentDungeon != null && currentDungeon.DungeonContext != null && currentDungeon.DungeonContext.DungeonGameData != null && currentDungeon.DungeonContext.DungeonGameData.randomNpcId > 0)
			{
				GameData_RandomNpc randomNpcCharacterId = GLMisc.GetRandomNpcCharacterId(currentDungeon.DungeonContext.DungeonGameData.randomNpcId);
				if (randomNpcCharacterId != null)
				{
					mo_mps[0].CharacterID = randomNpcCharacterId.characterId;
					mo_mps[0].RandomEffectId = randomNpcCharacterId.effectId;
					flag = true;
				}
			}
		}
		int num = 0;
		if (flag)
		{
			num = 1;
		}
		if (_ddgn.ddgnRandomNpcCharacterId > 0)
		{
			GameData_RandomNpc randomNpcCharacterId2 = GLMisc.GetRandomNpcCharacterId(_ddgn.ddgnRandomNpcCharacterId);
			if (randomNpcCharacterId2 != null && mo_mps.Length > num)
			{
				_ddgn.ddgnRandomNpcCharacterId = -1;
				mo_mps[num].CharacterID = randomNpcCharacterId2.characterId;
				mo_mps[num].RandomEffectId = randomNpcCharacterId2.effectId;
			}
		}
	}
}
