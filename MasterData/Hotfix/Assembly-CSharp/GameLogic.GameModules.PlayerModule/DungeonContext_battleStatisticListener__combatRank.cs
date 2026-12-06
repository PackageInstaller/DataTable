using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DungeonContext_battleStatisticListener__combatRank : DungeonContext_battleStatisticListener
{
	private static readonly int COMBATRANK_OPEN_DUNGEON = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_COMBATRANK_OPEN_AFTERLEVEL);

	private int _owner = -1;

	private CommonEffect _odEffect;

	private float _ratioAdd = 1f;

	private float _ratioAutoDecrease = 1f;

	private float _ratioHitDecrease = 1f;

	private int _maxRankPoint = 1;

	private int _maxRankPointInc;

	private List<GameData_CombatRank> _listCombatRankData = new List<GameData_CombatRank>();

	private float _nowRankPoint;

	private float _lastTime;

	public float NowRankPoint
	{
		get
		{
			return _nowRankPoint;
		}
		set
		{
			if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(COMBATRANK_OPEN_DUNGEON))
			{
				return;
			}
			GameData_CombatRank nowRankData = getNowRankData();
			int iD = nowRankData.ID;
			_nowRankPoint = Mathf.Clamp(value, 0f, _maxRankPoint + _maxRankPointInc);
			int num;
			if (iD == 100 && _nowRankPoint < (float)nowRankData.pointMin)
			{
				GameData_CombatRank data = Singleton<DataHub>.Get().GetData<GameData_CombatRank>(nowRankData.downToRank);
				if (data != null)
				{
					_nowRankPoint = data.pointMax;
					num = data.ID;
				}
				else
				{
					num = getNowRank();
				}
			}
			else
			{
				num = getNowRank();
			}
			if (iD == num)
			{
				return;
			}
			doNowRankEffect(iD < num);
			if (num > iD)
			{
				if (num == 100)
				{
					_odEffect = MonoSingleton<EffectMgr>.Get().PlayEffect(ActionEvent_effect.SRC_PATH + "Effect_Buff_XCombatRank_SceneColor", null);
					if (_odEffect != null)
					{
						MonoSingleton<EffectMgr>.Get().MakeInScene(_odEffect);
					}
				}
			}
			else if (iD == 100 && _odEffect != null)
			{
				_odEffect.Term();
			}
			DCombater validCombater = Singleton<DCombatManager>.Get().GetValidCombater(Singleton<CharacterManager>.Get().Target);
			if (validCombater == null || validCombater.Team == null)
			{
				return;
			}
			List<DCombater> allAliveStandingCombater = validCombater.Team.GetAllAliveStandingCombater();
			for (int i = 0; i < allAliveStandingCombater.Count; i++)
			{
				DCombater dCombater = allAliveStandingCombater.get_Item(i);
				if (dCombater != null && dCombater.Alive)
				{
					if (num > iD)
					{
						dCombater.CheckSkillAux(27, null, null);
					}
					else
					{
						dCombater.CheckSkillAux(34, null, null);
					}
				}
			}
		}
	}

	public int NowRankPoint_int => Mathf.RoundToInt(NowRankPoint);

	public DungeonContext_battleStatisticListener__combatRank()
	{
		initCache();
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__HarmConfirm>(sig_CombatHarmConfirm);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombaterDying>(sig_Combat__CombaterDying);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombatRankPointChange>(sig_CombatRankPointChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombatRankRatioChange_add>(sig_CombatRankRatioChange_add);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombatRankRatioChange_autoDecrease>(sig_CombatRankRatioChange_autoDecrease);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombatRankRatioChange_hitDecrease>(sig_CombatRankRatioChange_hitDecrease);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CombatRankMaxPointInc>(sig_CombatRankMaxPointInc);
	}

	public override void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__HarmConfirm>(sig_CombatHarmConfirm);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombaterDying>(sig_Combat__CombaterDying);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombatRankPointChange>(sig_CombatRankPointChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombatRankRatioChange_add>(sig_CombatRankRatioChange_add);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombatRankRatioChange_autoDecrease>(sig_CombatRankRatioChange_autoDecrease);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombatRankRatioChange_hitDecrease>(sig_CombatRankRatioChange_hitDecrease);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CombatRankMaxPointInc>(sig_CombatRankMaxPointInc);
	}

	public override void Init(int in_addedParam)
	{
		base.Init(in_addedParam);
		_owner = in_addedParam;
	}

	public override void UpdateMe()
	{
		update_rankpointAutoDecrease();
	}

	public override int GetValue()
	{
		return getNowRank();
	}

	private void update_rankpointAutoDecrease()
	{
		GameData_CombatRank nowRankData = getNowRankData();
		if (nowRankData == null)
		{
			return;
		}
		if (GLMisc.IsCombatInMovieSHow())
		{
			_lastTime = GLMisc.GetFrameTime();
			return;
		}
		float frameTime = GLMisc.GetFrameTime();
		if (_lastTime == 0f)
		{
			_lastTime = frameTime;
		}
		else if (nowRankData.autoDecrease > 0)
		{
			float num = nowRankData.autoDecrease;
			num *= _ratioAutoDecrease;
			NowRankPoint -= (frameTime - _lastTime) * num;
		}
		_lastTime = frameTime;
	}

	private int getNowRank()
	{
		return getNowRankData()?.ID ?? 1;
	}

	private void doNowRankEffect(bool up)
	{
		GameData_CombatRank nowRankData = getNowRankData();
		if (nowRankData == null)
		{
			return;
		}
		if (up)
		{
			NowRankPoint = Mathf.Min(NowRankPoint + (float)nowRankData.pointUpAdd, nowRankData.pointMax);
		}
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam != null)
		{
			List<DCombater> allAliveStandingCombater = manualCombatTeam.GetAllAliveStandingCombater();
			for (int i = 0; i < allAliveStandingCombater.Count; i++)
			{
				allAliveStandingCombater.get_Item(i).ClearBuffOfAlias(nowRankData.buffGroupAlias);
				allAliveStandingCombater.get_Item(i).CreateBuffGroup(nowRankData.buffGroupId, -1f, null, in_allowNegativeGroup: false, in_allowNegativeBuff: false);
			}
		}
	}

	public GameData_CombatRank GetNowRanData()
	{
		return getNowRankData();
	}

	private GameData_CombatRank getNowRankData()
	{
		if (_listCombatRankData.Count == 0)
		{
			return null;
		}
		GameData_CombatRank result = _listCombatRankData.get_Item(0);
		int nowRankPoint_int = NowRankPoint_int;
		for (int i = 0; i < _listCombatRankData.Count; i++)
		{
			if (_listCombatRankData.get_Item(i).pointMin <= nowRankPoint_int && nowRankPoint_int < _listCombatRankData.get_Item(i).pointMax)
			{
				result = _listCombatRankData.get_Item(i);
				break;
			}
		}
		if (nowRankPoint_int >= _maxRankPoint)
		{
			result = Singleton<DataHub>.Get().GetData<GameData_CombatRank>(100);
		}
		return result;
	}

	private void initCache()
	{
		_listCombatRankData.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CombatRank> dataList);
		if (dataList == null)
		{
			return;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			GameData_CombatRank gameData_CombatRank = dataList.get_Item(i);
			if (gameData_CombatRank != null)
			{
				_maxRankPoint = Mathf.Max(_maxRankPoint, gameData_CombatRank.pointMax - 1);
				int num = 0;
				for (int j = 0; j < _listCombatRankData.Count && gameData_CombatRank.ID >= _listCombatRankData.get_Item(j).ID; j++)
				{
					num++;
				}
				_listCombatRankData.Insert(num, gameData_CombatRank);
			}
		}
	}

	private void sig_CombatHarmConfirm(GameData_Bullet bulletData, DCombater in_foot, DCombater in_ass, DCombatBulletSkill in_bullet)
	{
		if (LC != null && !LC.IsRecordStopped && in_ass != null && in_ass.Team != null && (bulletData == null || !DCombatBulletSkill.InTrait(bulletData.result, DCombatDefine.BulletResult.Heal)))
		{
			GameData_CombatRank nowRankData = getNowRankData();
			if (nowRankData != null && in_ass.Valid && in_ass.Team.ID == _owner)
			{
				float num = nowRankData.hitDecrease;
				num = ((nowRankData.ID != 100) ? (num * _ratioHitDecrease) : (num * 1f));
				NowRankPoint -= num;
			}
		}
	}

	private void sig_Combat__CombaterDying(DCombater in_combater, DCombater sourceCombater)
	{
		if (LC != null && !LC.IsRecordStopped)
		{
			GameData_CombatRank nowRankData = getNowRankData();
			if (nowRankData != null && in_combater != null && in_combater.Team != null && in_combater.Team.ID == _owner)
			{
				NowRankPoint -= nowRankData.deathDecrease;
			}
		}
	}

	private void sig_CombatRankPointChange(int in_point, float in_percent, float in_ratio)
	{
		if (LC == null || LC.IsRecordStopped)
		{
			return;
		}
		GameData_CombatRank nowRankData = getNowRankData();
		if (nowRankData != null && nowRankData.ID != 100)
		{
			int num = in_point;
			float num2 = Mathf.Clamp01(in_percent);
			if (num2 > 0f)
			{
				num += (int)((float)(nowRankData.pointMax - nowRankData.pointMin) * num2);
			}
			if (num > 0)
			{
				num = Mathf.RoundToInt((float)num * (_ratioAdd + in_ratio));
			}
			NowRankPoint += num;
			if (num > 0)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_CombatRank_SetEarnEffect>()?.Invoke((EnumCombatRank)getNowRank());
			}
		}
	}

	private void sig_CombatRankRatioChange_add(float in_ratio)
	{
		if (LC != null && !LC.IsRecordStopped)
		{
			_ = _ratioAdd;
			_ratioAdd += in_ratio;
		}
	}

	private void sig_CombatRankRatioChange_autoDecrease(float in_ratio)
	{
		if (LC != null && !LC.IsRecordStopped)
		{
			_ = _ratioAutoDecrease;
			_ratioAutoDecrease += in_ratio;
		}
	}

	private void sig_CombatRankRatioChange_hitDecrease(float in_ratio)
	{
		if (LC != null && !LC.IsRecordStopped)
		{
			_ = _ratioHitDecrease;
			_ratioHitDecrease += in_ratio;
		}
	}

	private void sig_CombatRankMaxPointInc(int inc)
	{
		if (LC != null && !LC.IsRecordStopped)
		{
			_maxRankPointInc += inc;
		}
	}
}
