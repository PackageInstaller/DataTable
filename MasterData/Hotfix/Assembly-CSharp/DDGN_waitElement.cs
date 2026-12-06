using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using GameLogic.WorldModule;
using UnityEngine;

[Serializable]
public class DDGN_waitElement
{
	public static Vector3 LastKilledMonsterPositionCauseWaitElementFulfill;

	public EnumDDGN_waitElement MyType;

	public WorldTrigger.Param Param = new WorldTrigger.Param();

	private bool _fulFill;

	private float _enableTime;

	private int _commonUseCounter;

	private int _exploreMarkProgressMarkId;

	private string _exploreMarkProgressOp = "";

	private int _exploreMarkProgressNum;

	public bool FulFill
	{
		get
		{
			if (MyType == EnumDDGN_waitElement.WaitTime)
			{
				return GLMisc.GetFrameTime() - _enableTime > Param.GetFloat(0);
			}
			if (MyType == EnumDDGN_waitElement.UIClose)
			{
				return !MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Param.GetString(0));
			}
			if (MyType == EnumDDGN_waitElement.ExploreMarkProgress)
			{
				if (_exploreMarkProgressMarkId <= 0)
				{
					return false;
				}
				return Singleton<ExploreManager>.Get().CheckMarkValue(_exploreMarkProgressMarkId, _exploreMarkProgressOp, _exploreMarkProgressNum);
			}
			return _fulFill;
		}
		set
		{
			bool fulFill = _fulFill;
			_fulFill = value;
			if (_fulFill && fulFill != _fulFill)
			{
				Singleton<SignalManager>.Get().RaiseAsync<Signal_DungeonDesignGraph__update>(Array.Empty<object>());
			}
		}
	}

	public void Enable(bool in_enable)
	{
		if (in_enable)
		{
			FulFill = false;
			_enableTime = GLMisc.GetFrameTime();
			_commonUseCounter = 0;
			if (MyType == EnumDDGN_waitElement.CharacterGroupEmpty)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Character__GroupEmpty>(sig_CharacterGroupEmpty);
				Singleton<SignalManager>.Get().Subscribe<Signal_Character__GroupCreate>(sig_CharacterGroupCreate);
			}
			else if (MyType == EnumDDGN_waitElement.CharacterGroupAndAliasKilled)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterFail>(sig_CombatCombaterFail);
			}
			else if (MyType == EnumDDGN_waitElement.GroupNumber || MyType == EnumDDGN_waitElement.CharacterIdDie || MyType == EnumDDGN_waitElement.EnemyKill)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterDying>(sig_CombatCombaterDying);
				string text = Param.GetString(0);
				string text2 = Param.GetString(1);
				if (!text2.IsNullOrEmpty())
				{
					string[] array = text2.Split(' ');
					if (array.Length == 2)
					{
						int num = 0;
						string[] array2 = text.Split('|');
						for (int i = 0; i < array2.Length; i++)
						{
							num += Singleton<DCombatManager>.Get().GetCharacterAliveCountByGroupCode(array2[i]);
						}
						if (int.TryParse(array[1], out var result))
						{
							FulFill = Misc.IntCompare(array[0], num, result);
						}
					}
				}
			}
			else if (MyType == EnumDDGN_waitElement.TriggerComplete)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_DungeonDesignGraph__trigger>(sig_DungeonDesignGraph__trigger);
			}
			else if (MyType == EnumDDGN_waitElement.CharacterIdUseSkill)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Combat__UseSkill>(sig_Combat__UseSkill);
			}
			else if (MyType == EnumDDGN_waitElement.CharacterIdHpRatio)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HpChange>(sig_Combat__HpChange);
			}
			else if (MyType == EnumDDGN_waitElement.LongPressAttackCount)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HarmConfirm>(sig_Combat__HarmConfirm);
			}
			else if (MyType == EnumDDGN_waitElement.WaitOperation)
			{
				switch ((TutorialAction)Param.GetInt(0))
				{
				case TutorialAction.Click:
					Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchBegin>(sig_Input__CommonClick);
					break;
				case TutorialAction.Slide:
				case TutorialAction.Dodge:
					Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLStickSlide>(sig_Input__CombatLStickSlide);
					break;
				case TutorialAction.Attack:
					Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatClick>(sig_Input__CombatClick);
					break;
				case TutorialAction.Move:
					Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLStickMove>(sig_Input__CombatMove);
					break;
				case TutorialAction.Charge:
					Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatLongPress>(sig_Input__CombatCharge);
					break;
				}
			}
			else if (MyType == EnumDDGN_waitElement.TriggerCounter)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_DungeonDesignGraph__addCounter>(sig_DungeonDesignGraph__addCounter);
			}
			else if (MyType == EnumDDGN_waitElement.GuideCompleted)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_GuideDesignGraph__completed>(sig_GuideDesignGraph__completed);
			}
			else if (MyType == EnumDDGN_waitElement.StartBuff)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Combat__StartBuff>(sig_CombatDesignGraph__startBuff);
			}
			else if (MyType == EnumDDGN_waitElement.ElementReaction)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Combat__ElementReaction>(sig_CombatDesignGraph__elementReaction);
			}
			else if (MyType == EnumDDGN_waitElement.WaitSkill)
			{
				if (Param.GetInt(1) == 0)
				{
					if (Param.GetInt(0) == 99)
					{
						Singleton<SignalManager>.Get().Subscribe<Signal_UI_ClickSwitchButton>(sig_CombatDesignGraph__switchPress);
					}
					else
					{
						Singleton<SignalManager>.Get().Subscribe<Signal_Input__CombatKeyPress>(sig_CombatDesignGraph__keyPress);
					}
				}
				else if (Param.GetInt(0) == 99)
				{
					Singleton<SignalManager>.Get().Subscribe<Signal_Combat__SwitchCDStart>(sig_CombatDesignGraph__switch);
				}
				else
				{
					Singleton<SignalManager>.Get().Subscribe<Signal_Combat__AttackBegin>(sig_CombatDesignGraph__skillRelease);
				}
			}
			else if (MyType == EnumDDGN_waitElement.Hit)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HarmConfirm>(sig_CombatDesignGraph__hit);
			}
			else if (MyType == EnumDDGN_waitElement.AutoBattle)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Dungeon__AutoCombatSwitch>(sig_CombatDesignGraph__autoBattle);
			}
			else if (MyType == EnumDDGN_waitElement.ExploreTriggerId)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Explore__sendSceneExplore>(sig_Explore__sendSceneExplore);
			}
			else if (MyType == EnumDDGN_waitElement.ExploreMarkProgress)
			{
				_exploreMarkProgressMarkId = 0;
				_exploreMarkProgressOp = "";
				_exploreMarkProgressNum = 0;
				string text3 = Param.GetString(0);
				if (!text3.IsNullOrEmpty())
				{
					string[] array3 = text3.Split(' ');
					if (array3.Length == 2)
					{
						_exploreMarkProgressOp = array3[0];
						if (int.TryParse(array3[1], out _exploreMarkProgressNum))
						{
							_exploreMarkProgressMarkId = Param.GetInt(0);
						}
					}
				}
			}
			else if (MyType == EnumDDGN_waitElement.ExploreDialogEnd)
			{
				Singleton<SignalManager>.Get().Subscribe<Signal_Explore__exploreDialogEnd>(sig_Explore__dialogEnd);
			}
		}
		else if (MyType == EnumDDGN_waitElement.CharacterGroupEmpty)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__GroupEmpty>(sig_CharacterGroupEmpty);
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Character__GroupCreate>(sig_CharacterGroupCreate);
		}
		else if (MyType == EnumDDGN_waitElement.CharacterGroupAndAliasKilled)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterFail>(sig_CombatCombaterFail);
		}
		else if (MyType == EnumDDGN_waitElement.GroupNumber || MyType == EnumDDGN_waitElement.CharacterIdDie || MyType == EnumDDGN_waitElement.EnemyKill)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterDying>(sig_CombatCombaterDying);
		}
		else if (MyType == EnumDDGN_waitElement.TriggerComplete)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonDesignGraph__trigger>(sig_DungeonDesignGraph__trigger);
		}
		else if (MyType == EnumDDGN_waitElement.CharacterIdUseSkill)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__UseSkill>(sig_Combat__UseSkill);
		}
		else if (MyType == EnumDDGN_waitElement.CharacterIdHpRatio)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HpChange>(sig_Combat__HpChange);
		}
		else if (MyType == EnumDDGN_waitElement.LongPressAttackCount)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HarmConfirm>(sig_Combat__HarmConfirm);
		}
		else if (MyType == EnumDDGN_waitElement.WaitOperation)
		{
			switch ((TutorialAction)Param.GetInt(0))
			{
			case TutorialAction.Click:
				Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchBegin>(sig_Input__CommonClick);
				break;
			case TutorialAction.Slide:
			case TutorialAction.Dodge:
				Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLStickSlide>(sig_Input__CombatLStickSlide);
				break;
			case TutorialAction.Attack:
				Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatClick>(sig_Input__CombatClick);
				break;
			case TutorialAction.Move:
				Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLStickMove>(sig_Input__CombatMove);
				break;
			case TutorialAction.Charge:
				Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatLongPress>(sig_Input__CombatCharge);
				break;
			}
		}
		else if (MyType == EnumDDGN_waitElement.TriggerCounter)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_DungeonDesignGraph__addCounter>(sig_DungeonDesignGraph__addCounter);
		}
		else if (MyType == EnumDDGN_waitElement.GuideCompleted)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_GuideDesignGraph__completed>(sig_GuideDesignGraph__completed);
		}
		else if (MyType == EnumDDGN_waitElement.StartBuff)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__StartBuff>(sig_CombatDesignGraph__startBuff);
		}
		else if (MyType == EnumDDGN_waitElement.ElementReaction)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__ElementReaction>(sig_CombatDesignGraph__elementReaction);
		}
		else if (MyType == EnumDDGN_waitElement.WaitSkill)
		{
			if (Param.GetInt(1) == 0)
			{
				if (Param.GetInt(0) == 99)
				{
					Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_ClickSwitchButton>(sig_CombatDesignGraph__switchPress);
				}
				else
				{
					Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__CombatKeyPress>(sig_CombatDesignGraph__keyPress);
				}
			}
			else if (Param.GetInt(0) == 99)
			{
				Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__SwitchCDStart>(sig_CombatDesignGraph__switch);
			}
			else
			{
				Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__AttackBegin>(sig_CombatDesignGraph__skillRelease);
			}
		}
		else if (MyType == EnumDDGN_waitElement.Hit)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HarmConfirm>(sig_CombatDesignGraph__hit);
		}
		else if (MyType == EnumDDGN_waitElement.AutoBattle)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Dungeon__AutoCombatSwitch>(sig_CombatDesignGraph__autoBattle);
		}
		else if (MyType == EnumDDGN_waitElement.ExploreTriggerId)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Explore__sendSceneExplore>(sig_Explore__sendSceneExplore);
		}
		else if (MyType == EnumDDGN_waitElement.ExploreMarkProgress)
		{
			_exploreMarkProgressMarkId = 0;
			_exploreMarkProgressOp = "";
			_exploreMarkProgressNum = 0;
		}
		else if (MyType == EnumDDGN_waitElement.ExploreDialogEnd)
		{
			Singleton<SignalManager>.Get().Unsubscribe<Signal_Explore__exploreDialogEnd>(sig_Explore__dialogEnd);
		}
		if (MyType != EnumDDGN_waitElement.AutoBattle && MyType != EnumDDGN_waitElement.GuideCompleted)
		{
			return;
		}
		bool flag = Param.GetInt(1) == 1;
		if (MonoSingleton<DungeonSwitchMgr>.Valid())
		{
			DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
			if (((dungeonContext != null) & flag) && dungeonContext.DungeonGameData != null && Singleton<DungeonDataManager>.Get().IsDungeonPassed(dungeonContext.DungeonGameData.ID))
			{
				_fulFill = true;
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

	private void sig_CharacterGroupEmpty(string in_code, Character in_lastCharacter)
	{
		if (FulFill || in_code.IsNullOrEmpty())
		{
			return;
		}
		string text = Param.GetString(0);
		string text2 = Param.GetString(1);
		if (text.IsNullOrEmpty() || !text.Contains(in_code))
		{
			return;
		}
		if (in_lastCharacter != null && in_lastCharacter.ActiveModel != null)
		{
			LastKilledMonsterPositionCauseWaitElementFulfill = in_lastCharacter.Position;
		}
		FulFill = true;
		if (in_lastCharacter != null && in_lastCharacter.ActiveModel != null && !text2.IsNullOrEmpty() && in_lastCharacter.ActiveModel[EnumEffectBindPoint.v_root.ToString()] != null)
		{
			CommonEffect commonEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(ActionEvent_bullet.EFF_SRC_PATH + text2, null);
			if (commonEffect != null)
			{
				commonEffect.transform.position = in_lastCharacter.ActiveModel[EnumEffectBindPoint.v_root.ToString()].position;
				commonEffect.transform.rotation = in_lastCharacter.ActiveModel[EnumEffectBindPoint.v_root.ToString()].rotation;
			}
		}
	}

	private void sig_CharacterGroupCreate(string in_code, CharacterGroup group)
	{
		if (FulFill && !in_code.IsNullOrEmpty())
		{
			string text = Param.GetString(0);
			Param.GetString(1);
			if (!text.IsNullOrEmpty() && text.Contains(in_code))
			{
				FulFill = false;
			}
		}
	}

	private void sig_CombatCombaterFail(DCombater combater)
	{
		if (FulFill)
		{
			return;
		}
		string text = Param.GetString(0);
		string text2 = Param.GetString(1);
		string text3 = Param.GetString(2);
		if (combater != null && combater.BindChar != null && combater.BindChar.ActiveModel != null && combater.BindChar.Data != null && !text.IsNullOrEmpty() && text.Contains(combater.BindChar.GroupCode) && !text2.IsNullOrEmpty() && combater.BindChar.Data.alias.LineSpliteContain_and(text2))
		{
			LastKilledMonsterPositionCauseWaitElementFulfill = combater.BindChar.Position;
			FulFill = true;
			CharacterGroup characterGroup = Singleton<DCombatGroupManager>.Get().GetCharacterGroup(combater.BindChar.GroupCode);
			if ((characterGroup == null || characterGroup.GetNumOfAlias(text2, combater.BindChar) == 0) && !text3.IsNullOrEmpty())
			{
				combater.CreateEffect(ActionEvent_bullet.EFF_SRC_PATH + text3, "", combater.BindChar.ActiveModel[EnumEffectBindPoint.v_root.ToString()], followPos: false, followRot: false, DCombatDefine.EffectSource.None);
			}
		}
	}

	private void sig_CombatCombaterDying(DCombater combater, DCombater sourceCombater)
	{
		if (MyType == EnumDDGN_waitElement.GroupNumber)
		{
			string text = Param.GetString(0);
			string text2 = Param.GetString(1);
			if (!text2.IsNullOrEmpty())
			{
				string[] array = text2.Split(' ');
				if (array.Length == 2 && combater != null && combater.BindChar != null)
				{
					int num = 0;
					string[] array2 = text.Split('|');
					for (int i = 0; i < array2.Length; i++)
					{
						num += Singleton<DCombatManager>.Get().GetCharacterAliveCountByGroupCode(array2[i]);
					}
					if (int.TryParse(array[1], out var result))
					{
						FulFill = Misc.IntCompare(array[0], num, result);
						if (FulFill)
						{
							LastKilledMonsterPositionCauseWaitElementFulfill = combater.BindChar.Position;
						}
					}
				}
			}
		}
		else if (MyType == EnumDDGN_waitElement.CharacterIdDie)
		{
			int num2 = Param.GetInt(0);
			int num3 = Param.GetInt(1);
			if (combater != null && combater.BindChar != null && combater.BindChar.Data != null && combater.BindChar.Data.ID == num2)
			{
				_commonUseCounter++;
				if (_commonUseCounter >= num3)
				{
					LastKilledMonsterPositionCauseWaitElementFulfill = combater.BindChar.Position;
					FulFill = true;
				}
			}
		}
		if (MyType != EnumDDGN_waitElement.EnemyKill)
		{
			return;
		}
		int num4 = Param.GetInt(0);
		if (combater == null || combater.InManual)
		{
			return;
		}
		_commonUseCounter++;
		if (_commonUseCounter >= num4)
		{
			if (combater.BindChar != null)
			{
				LastKilledMonsterPositionCauseWaitElementFulfill = combater.BindChar.Position;
			}
			FulFill = true;
		}
	}

	private void sig_DungeonDesignGraph__trigger()
	{
		if (!FulFill)
		{
			FulFill = true;
		}
	}

	private void sig_Combat__UseSkill(DCombater in_combater, int in_skillId)
	{
		if (!FulFill)
		{
			int num = Param.GetInt(0);
			int num2 = Param.GetInt(1);
			if (in_combater != null && in_combater.BindChar != null && in_combater.BindChar.Data != null && in_combater.BindChar.Data.ID == num && in_skillId == num2)
			{
				FulFill = true;
			}
		}
	}

	private void sig_Combat__HpChange(DCombater in_combater, long in_oldHp, long in_newHp, int damageType)
	{
		if (FulFill)
		{
			return;
		}
		int num = Param.GetInt(0);
		float num2 = Param.GetFloat(0);
		if (in_combater != null && in_combater.BindChar != null && in_combater.BindChar.Data != null && in_combater.BindChar.Data.ID == num)
		{
			long num3 = (long)((float)in_combater.MaxHp * num2);
			if (in_oldHp > num3 && num3 >= in_newHp)
			{
				FulFill = true;
			}
		}
	}

	private void sig_Combat__HarmConfirm(GameData_Bullet bulletData, DCombater in_foot, DCombater in_ass, DCombatBulletSkill in_bullet)
	{
		if (FulFill)
		{
			return;
		}
		int num = Param.GetInt(0);
		if (in_bullet != null && in_bullet.Skill != null && in_bullet.Skill.Data != null && in_bullet.Skill.Data.type == 10)
		{
			_commonUseCounter++;
			if (_commonUseCounter >= num)
			{
				FulFill = true;
			}
		}
	}

	private void sig_Input__CommonClick(Touch touch)
	{
		if (!FulFill)
		{
			FulFill = true;
		}
	}

	private void sig_Input__CombatClick(int index, Vector2 startPos, Vector2 nowPos)
	{
		if (!FulFill)
		{
			FulFill = true;
		}
	}

	private void sig_Input__CombatMove(int index, ControlAxisDegree circle, Vector2 dir, Vector2 startPos, Vector2 nowPos)
	{
		if (!FulFill)
		{
			FulFill = true;
		}
	}

	private void sig_Input__CombatCharge(int index, Vector2 startPos, Vector2 nowPos)
	{
		if (!FulFill)
		{
			FulFill = true;
		}
	}

	private void sig_Input__CombatLStickSlide(int index, Vector2 axis, Vector2 startPos, Vector2 nowPos)
	{
		if (!FulFill)
		{
			FulFill = true;
		}
	}

	private void sig_DungeonDesignGraph__addCounter()
	{
		int num = Param.GetInt(0);
		_commonUseCounter++;
		if (_commonUseCounter >= num)
		{
			FulFill = true;
		}
	}

	private void sig_GuideDesignGraph__completed(int tutNum)
	{
		if (!FulFill && Param.GetInt(0) == tutNum)
		{
			FulFill = true;
		}
	}

	private void sig_CombatDesignGraph__startBuff(DCombater dc, int id, GameData_Buff buff)
	{
		if (!FulFill && buff != null)
		{
			string text = Param.GetString(0);
			string[] src = buff.buffAlias.Split('|');
			if (string.IsNullOrEmpty(text) || src.ArrayContains(text))
			{
				FulFill = true;
			}
		}
	}

	private void sig_CombatDesignGraph__elementReaction(DCombater combater, int oldElementType, int newElementType, int elementReactionId)
	{
		if (FulFill)
		{
			return;
		}
		GameData_Buff data = Singleton<DataHub>.Get().GetData<GameData_Buff>(oldElementType);
		GameData_Buff data2 = Singleton<DataHub>.Get().GetData<GameData_Buff>(newElementType);
		if (data != null && data2 != null)
		{
			bool flag = false;
			string text = Param.GetString(0);
			string text2 = Param.GetString(1);
			string[] src = data.buffAlias.Split('|');
			string[] src2 = data2.buffAlias.Split('|');
			bool num = string.IsNullOrEmpty(text) || src.ArrayContains(text) || src2.ArrayContains(text);
			flag = string.IsNullOrEmpty(text2) || src.ArrayContains(text2) || src2.ArrayContains(text2);
			if (num && flag)
			{
				FulFill = true;
			}
		}
	}

	private void sig_CombatDesignGraph__switchPress(int key)
	{
		if (!FulFill && int.TryParse(Param.GetString(0), out var result) && result == key)
		{
			FulFill = true;
		}
	}

	private void sig_CombatDesignGraph__keyPress(int index, int key)
	{
		if (!FulFill)
		{
			int num = Param.GetInt(0);
			if (num == 0 && key == 2)
			{
				FulFill = true;
			}
			else if (num == 5 && key == 8)
			{
				FulFill = true;
			}
		}
	}

	private void sig_CombatDesignGraph__switch()
	{
		if (!FulFill)
		{
			FulFill = true;
		}
	}

	private void sig_CombatDesignGraph__skillRelease(DCombater combater, SkillAction action, bool withTarget, ActionData ad)
	{
		if (combater != null && combater.Alive && combater.InManual && combater.InFighting && action != null && action.Owner != null && Param.GetInt(0) == action.Owner.Data.type)
		{
			FulFill = true;
		}
	}

	private void sig_CombatDesignGraph__hit(GameData_Bullet bulletData, DCombater foot, DCombater ass, DCombatBulletSkill bullet)
	{
		if (ass == null || foot == null || bullet == null)
		{
			return;
		}
		Skill skill = bullet.Skill;
		if (skill == null)
		{
			return;
		}
		int num = Param.GetInt(0);
		if (Param.GetInt(1) == 1)
		{
			if (foot.InManual || !ass.InManual || !foot.InFighting || !foot.Alive)
			{
				return;
			}
		}
		else if (!foot.InManual || ass.InManual || !ass.InFighting || !ass.Alive)
		{
			return;
		}
		if (num == skill.Data.type)
		{
			FulFill = true;
		}
	}

	private void sig_CombatDesignGraph__autoBattle(bool enable, bool isInit)
	{
		if (Param.GetInt(0) == 1 == enable)
		{
			FulFill = true;
		}
	}

	private void sig_Explore__sendSceneExplore(int in_exploreId)
	{
		string text = Param.GetString(0);
		if (!text.IsNullOrEmpty())
		{
			string[] array = text.Split(' ');
			if (array.Length == 2 && Param.GetInt(0) == in_exploreId && int.TryParse(array[1], out var result))
			{
				FulFill = Misc.IntCompare(array[0], in_exploreId, result);
			}
		}
	}

	private void sig_Explore__dialogEnd(int currentId)
	{
		if (Param.GetInt(0) == currentId && !FulFill)
		{
			FulFill = true;
		}
	}
}
